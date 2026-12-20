using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
[TemplatePart(Name = "PART_pathCanvas", Type = typeof(Canvas))]
[TemplatePart(Name = "PART_innerWire", Type = typeof(Path))]
[TemplatePart(Name = "PART_outerWire", Type = typeof(Path))]
public class WireControl : Control, IElementPresentation, INotifyPropertyChanged, ISelectableSubItems, ISelectableItem, IProvideRibbonContent, IProvideModelElementSelection, ICustomizeMessageHighlight, IWirePathPresentation
{
	public static readonly RibbonCommand SelectSegmentCommand = DocumentCommands.CreateRibbonCommand("Select Segment", typeof(WireControl), "Designer/Resources/SelectSegment_32x32.png", "Designer/Resources/SelectSegment_16x16.png");

	public static readonly RibbonCommand SelectBranchCommand = DocumentCommands.CreateRibbonCommand("Select Branch", typeof(WireControl), "Designer/Resources/SelectBranch_32x32.png", "Designer/Resources/SelectBranch_16x16.png");

	public static readonly RibbonCommand SelectWireCommand = DocumentCommands.CreateRibbonCommand("Select Wire", typeof(WireControl), "Designer/Resources/SelectWire_32x32.png", "Designer/Resources/SelectWire_16x16.png");

	public static readonly RibbonCommand DeleteSelectedSegmentsCommand = DocumentCommands.CreateRibbonCommand("Delete Selected Segments", typeof(WireControl), "Designer/Resources/DeleteSelectedSegments_32x32.png", "Designer/Resources/Delete_16x16.png");

	public static readonly RibbonCommand CleanupWireCommand = DocumentCommands.CreateRibbonCommand("Cleanup Wire", typeof(WireControl), "Designer/Resources/CleanUpWire_32x32.png", "Designer/Resources/CleanUpWire_16x16.png");

	public static readonly DependencyProperty MouseOverBrushProperty = DependencyProperty.Register("MouseOverBrush", typeof(Brush), typeof(WireControl), new PropertyMetadata((object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)38, (byte)57, (byte)76))));

	public static readonly DependencyProperty SecondarySelectedSegmentBrushProperty = DependencyProperty.Register("SecondarySelectedSegmentBrush", typeof(Brush), typeof(WireControl), new PropertyMetadata((object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)38, (byte)57, (byte)76))));

	public static readonly DependencyProperty PrimarySelectedSegmentBrushProperty = DependencyProperty.Register("PrimarySelectedSegmentBrush", typeof(Brush), typeof(WireControl), new PropertyMetadata((object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)38, (byte)57, (byte)76))));

	public static readonly DependencyProperty WireTargetSegmentBrushProperty = DependencyProperty.Register("WireTargetSegmentBrush", typeof(Brush), typeof(WireControl), new PropertyMetadata((object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)119, (byte)119, (byte)119))));

	public static readonly DependencyProperty InnerWireStrokeThicknessProperty = DependencyProperty.Register("InnerWireStrokeThickness", typeof(double), typeof(WireControl), new PropertyMetadata((object)1.0));

	public static readonly DependencyProperty InnerWireStrokeDashArrayProperty = DependencyProperty.Register("InnerWireStrokeDashArray", typeof(DoubleCollection), typeof(WireControl), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty OuterWireStrokeThicknessProperty = DependencyProperty.Register("OuterWireStrokeThickness", typeof(double), typeof(WireControl), new PropertyMetadata((object)1.0));

	public static readonly DependencyProperty HighlightWireStrokeThicknessProperty = DependencyProperty.Register("HighlightWireStrokeThickness", typeof(double), typeof(WireControl), new PropertyMetadata((object)1.0));

	public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(WireControl), new PropertyMetadata((object)Brushes.Black));

	private bool _isBroken;

	private List<Terminal> _messageTerminals;

	private Wire _wire;

	private IValueConverter _typeToBrushConverter;

	private IValueConverter _typeToWidthConverter;

	private FrameworkElement _selectionVisual;

	private bool _inMakeSpace;

	private List<WireSegment> _makeSpaceRightSegments;

	private List<WireSegment> _makeSpaceDownSegments;

	private WireViewModel _viewModel;

	private bool _loaded;

	protected Canvas PathCanvas { get; private set; }

	protected Path InnerWire { get; private set; }

	protected Path OuterWire { get; private set; }

	public Point Offset
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _viewModel.Offset;
		}
	}

	public WireViewModel ViewModel => _viewModel;

	public Brush MouseOverBrush
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(MouseOverBrushProperty);
			return (Brush)((value is Brush) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(MouseOverBrushProperty, (object)value);
		}
	}

	public Brush SecondarySelectedSegmentBrush
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(SecondarySelectedSegmentBrushProperty);
			return (Brush)((value is Brush) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(SecondarySelectedSegmentBrushProperty, (object)value);
		}
	}

	public Brush PrimarySelectedSegmentBrush
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(PrimarySelectedSegmentBrushProperty);
			return (Brush)((value is Brush) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(PrimarySelectedSegmentBrushProperty, (object)value);
		}
	}

	public Brush WireTargetSegmentBrush
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(WireTargetSegmentBrushProperty);
			return (Brush)((value is Brush) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(WireTargetSegmentBrushProperty, (object)value);
		}
	}

	public Brush Stroke
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(StrokeProperty);
			return (Brush)((value is Brush) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeProperty, (object)value);
		}
	}

	public double InnerWireStrokeThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(InnerWireStrokeThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InnerWireStrokeThicknessProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public DoubleCollection InnerWireStrokeDashArray
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DoubleCollection)((DependencyObject)this).GetValue(InnerWireStrokeDashArrayProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InnerWireStrokeDashArrayProperty, (object)value);
		}
	}

	public double OuterWireStrokeThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(OuterWireStrokeThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(OuterWireStrokeThicknessProperty, (object)value);
		}
	}

	public double HighlightWireStrokeThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(HighlightWireStrokeThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HighlightWireStrokeThicknessProperty, (object)value);
		}
	}

	public Wire Wire => _wire;

	protected IValueConverter DataTypeToBrushConverter
	{
		get
		{
			if (_typeToBrushConverter == null && PathCanvas != null)
			{
				object obj = ((FrameworkElement)(object)PathCanvas).TryFindResource("TypeToBrush");
				_typeToBrushConverter = (IValueConverter)((obj is IValueConverter) ? obj : null);
			}
			return _typeToBrushConverter;
		}
	}

	protected IValueConverter DataTypeToWidthConverter
	{
		get
		{
			if (_typeToWidthConverter == null && PathCanvas != null)
			{
				object obj = ((FrameworkElement)(object)PathCanvas).TryFindResource("DataTypeToWidth");
				_typeToWidthConverter = (IValueConverter)((obj is IValueConverter) ? obj : null);
			}
			return _typeToWidthConverter;
		}
	}

	protected virtual double MovementDelta
	{
		get
		{
			if (KeyboardHelpers.IsShiftKeyDown())
			{
				return 7.0;
			}
			return 1.0;
		}
	}

	public bool Reparentable
	{
		get
		{
			PlacementTool placementTool = PlacementTool.GetPlacementTool((FrameworkElement)(object)this);
			if (placementTool != null)
			{
				IEnumerable<Wireable> source = placementTool.CurrentElements.OfType<Wireable>();
				foreach (Wireable connectedWireable in Wire.ConnectedWireables)
				{
					if (source.Contains(connectedWireable))
					{
						return true;
					}
				}
			}
			SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
			if (selectionTool != null)
			{
				if (Wire.ConnectedWireables.Any((Wireable w) => w is BorderNode || w is IStructureBuiltIn))
				{
					return false;
				}
				IEnumerable<Wireable> source2 = selectionTool.SelectedElements.OfType<Wireable>();
				foreach (Wireable connectedWireable2 in Wire.ConnectedWireables)
				{
					if (!source2.Contains(connectedWireable2))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}
	}

	public bool ShowStandardSelectionAdorner => false;

	public Point MessagePosition
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			Point val = default;
			WireJoint startJoint = _wire.StartJoint;
			if (startJoint != null)
			{
				WireSegment wireSegment = _wire.Segments.Where((WireSegment segment) => segment.FirstJoint == startJoint || segment.SecondJoint == startJoint).FirstOrDefault();
				if (wireSegment != null)
				{
					double num = Math.Min(wireSegment.FirstJoint.X, wireSegment.SecondJoint.X);
					double num2 = Math.Max(wireSegment.FirstJoint.X, wireSegment.SecondJoint.X);
					double num3 = Math.Min(wireSegment.FirstJoint.Y, wireSegment.SecondJoint.Y);
					double num4 = Math.Max(wireSegment.FirstJoint.Y, wireSegment.SecondJoint.Y);
					val.X = ((num == num2) ? num : (num + Math.Abs(num2 - num) / 2.0));
					val.Y = ((num3 == num4) ? num3 : (num3 + Math.Abs(num4 - num3) / 2.0));
				}
			}
			double x = val.X;
			Point offset = Offset;
			double num5 = x - offset.X;
			double y = val.Y;
			Point offset2 = Offset;
			return new Point(num5, y - offset2.Y);
		}
	}

	public double StrokeThickness
	{
		get
		{
			IValueConverter dataTypeToWidthConverter = DataTypeToWidthConverter;
			if (dataTypeToWidthConverter != null)
			{
				double? num = dataTypeToWidthConverter.Convert((object)_wire, typeof(double), (object)null, CultureInfo.CurrentUICulture) as double?;
				if (num.HasValue)
				{
					return num.Value;
				}
			}
			return 1.0;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public WireControl()
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(WireControl);
		_isBroken = false;
		_messageTerminals = new List<Terminal>();
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(SelectSegmentCommand, HandleSelectSegment, CanSelectSegment));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(SelectBranchCommand, HandleSelectBranch, CanSelectBranch));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(SelectWireCommand, HandleSelectWire, CanSelectWire));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DeleteSelectedSegmentsCommand, HandleDeleteSelectedSegments, CanDeleteSelectedSegments));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(CleanupWireCommand, HandleCleanupWire, CanCleanupWire));
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		PathCanvas = (Canvas)base.GetTemplateChild("PART_pathCanvas");
		InnerWire = (Path)base.GetTemplateChild("PART_innerWire");
		OuterWire = (Path)base.GetTemplateChild("PART_outerWire");
		if (((FrameworkElement)PathCanvas).Resources.Contains((object)"self"))
		{
			BindingHelper bindingHelper = (BindingHelper)((FrameworkElement)PathCanvas).Resources[(object)"self"];
			bindingHelper.Value = this;
		}
		UpdateStrokeBrush(WirePathPresentationState.Normal);
		UpdateStrokeThickness(WirePathPresentationState.Normal);
		UpdateTerminalMessages();
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		if (_viewModel == null)
		{
			_viewModel = CreateViewModel(element);
			((FrameworkElement)this).DataContext = _viewModel;
		}
		DesignerNodeProperties.SetModelElement((DependencyObject)(object)this, element);
		if (_loaded)
		{
			DetachFromWire();
		}
		_wire = (Wire)element;
		if (_loaded)
		{
			AttachToWire();
		}
		else
		{
			UpdateBounds();
		}
		return _viewModel;
	}

	protected virtual WireViewModel CreateViewModel(Element element)
	{
		return new WireViewModel(element);
	}

	public void InitializeElement(Element element)
	{
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		_loaded = true;
		AttachToWire();
	}

	private void AttachToWire()
	{
		_viewModel.PropertyChanged += HandleWirePropertyChanged;
		_wire.Terminals.CollectionChanged += Terminals_CollectionChanged;
		_wire.Messages.CollectionChanged += Messages_CollectionChanged;
		UpdateStrokeBrush(WirePathPresentationState.Normal);
		UpdateStrokeThickness(WirePathPresentationState.Normal);
		UpdateTerminalMessages();
		UpdateBounds();
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		_loaded = false;
		DetachFromWire();
	}

	private void DetachFromWire()
	{
		_viewModel.PropertyChanged -= HandleWirePropertyChanged;
		_wire.Terminals.CollectionChanged -= Terminals_CollectionChanged;
		_wire.Messages.CollectionChanged -= Messages_CollectionChanged;
		if (_messageTerminals == null)
		{
			return;
		}
		foreach (Terminal messageTerminal in _messageTerminals)
		{
			messageTerminal.Messages.CollectionChanged -= Messages_CollectionChanged;
		}
		_messageTerminals.Clear();
	}

	private void Terminals_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		UpdateTerminalMessages();
	}

	private void Messages_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		UpdateWireStatus();
	}

	private ICompletedTransaction TransactMoveSelectedSegments(double deltaX, double deltaY, bool round)
	{
		if (!WireJoint.JointEqual(deltaX, 0.0) || !WireJoint.JointEqual(deltaY, 0.0))
		{
			using (IActiveTransaction activeTransaction = Wire.TransactionManager.BeginTransaction("Move", TransactionPurpose.User))
			{
				MoveSelectedSegments(deltaX, deltaY, round);
				return activeTransaction.Commit();
			}
		}
		return null;
	}

	protected virtual void MoveSelectedSegments(double deltaX, double deltaY, bool round)
	{
		foreach (WireSegment validSelectedSegment in _viewModel.ValidSelectedSegments)
		{
			MoveSegmentCore(validSelectedSegment, deltaX, deltaY, round);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "round", Justification = "TODO")]
	protected void MoveSegmentCore(WireSegment segment, double deltaX, double deltaY, bool round)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (segment != null && segment.Wire != null)
		{
			Rect bounds = segment.Bounds;
			bounds.X += deltaX;
			bounds.Y += deltaY;
			segment.Bounds = bounds;
		}
	}

	private void HandleWirePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "DataType")
		{
			WiringTool wiringTool = WiringTool.GetWiringTool((FrameworkElement)(object)this);
			if (wiringTool != null && wiringTool.InWireOperation)
			{
				UpdateStrokeBrush(WirePathPresentationState.Wiring);
				UpdateStrokeThickness(WirePathPresentationState.Wiring);
				UpdateStrokeDash(WirePathPresentationState.Wiring);
			}
			else
			{
				UpdateStrokeBrush(WirePathPresentationState.Normal);
				UpdateStrokeThickness(WirePathPresentationState.Normal);
				UpdateStrokeDash(WirePathPresentationState.Normal);
			}
		}
		else if (e.PropertyName == "Bounds")
		{
			UpdateBounds();
		}
	}

	internal void UpdateBounds()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = _viewModel.Bounds;
		((FrameworkElement)this).Width = bounds.Width;
		Rect bounds2 = _viewModel.Bounds;
		((FrameworkElement)this).Height = bounds2.Height;
	}

	private void UpdateTerminalMessages()
	{
		foreach (Terminal messageTerminal in _messageTerminals)
		{
			messageTerminal.Messages.CollectionChanged -= Messages_CollectionChanged;
		}
		_messageTerminals.Clear();
		foreach (Terminal terminal in _wire.Terminals)
		{
			if (terminal.ConnectedTerminal != null)
			{
				terminal.ConnectedTerminal.Messages.CollectionChanged += Messages_CollectionChanged;
				_messageTerminals.Add(terminal.ConnectedTerminal);
			}
		}
		UpdateWireStatus();
	}

	private void UpdateWireStatus()
	{
		if (InnerWire == null)
		{
			return;
		}
		bool flag = _wire.Messages.Any((Message m) => m.Severity == MessageSeverity.Error);
		if (!flag)
		{
			foreach (Terminal messageTerminal in _messageTerminals)
			{
				if (messageTerminal.Messages.Any((Message m) => m is TypeMismatchMessage))
				{
					flag = true;
				}
			}
		}
		if (_isBroken != flag)
		{
			_isBroken = flag;
			UpdateStrokeDash(WirePathPresentationState.Normal);
			UpdateStrokeBrush(WirePathPresentationState.Normal);
			UpdateStrokeThickness(WirePathPresentationState.Normal);
		}
	}

	public virtual FrameworkElement CreateSelectionVisual()
	{
		return (FrameworkElement)(object)new WireSegmentHighlightPanel(this);
	}

	protected virtual void UpdateStrokeThickness(WirePathPresentationState state)
	{
		double num = 1.0;
		if (!_isBroken || state == WirePathPresentationState.Wiring)
		{
			Wire wire = (Wire)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this);
			if (wire != null && wire.DataType != null && PathCanvas != null)
			{
				IValueConverter dataTypeToWidthConverter = DataTypeToWidthConverter;
				if (dataTypeToWidthConverter != null)
				{
					double? num2 = dataTypeToWidthConverter.Convert((object)wire.DataType, typeof(double), (object)null, CultureInfo.CurrentUICulture) as double?;
					if (num2.HasValue)
					{
						num = num2.Value;
					}
				}
			}
		}
		InnerWireStrokeThickness = num;
		OuterWireStrokeThickness = num + 4.0;
		HighlightWireStrokeThickness = num + 2.0;
	}

	protected virtual void UpdateStrokeBrush(WirePathPresentationState state)
	{
		Brush stroke = (Brush)(object)Brushes.Black;
		if (!_isBroken || state == WirePathPresentationState.Wiring)
		{
			Wire wire = (Wire)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this);
			if (wire != null && wire.DataType != null && PathCanvas != null)
			{
				IValueConverter dataTypeToBrushConverter = DataTypeToBrushConverter;
				if (dataTypeToBrushConverter != null)
				{
					object obj = dataTypeToBrushConverter.Convert((object)wire.DataType, typeof(Brush), (object)null, CultureInfo.CurrentUICulture);
					Brush val = (Brush)((obj is Brush) ? obj : null);
					if (val != null)
					{
						stroke = val;
					}
				}
			}
		}
		Stroke = stroke;
	}

	protected virtual void UpdateStrokeDash(WirePathPresentationState state)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		_ = Brushes.Black;
		if (!_isBroken || state == WirePathPresentationState.Wiring)
		{
			InnerWireStrokeDashArray = null;
			return;
		}
		DoubleCollection val = new DoubleCollection();
		((PresentationFrameworkCollection<double>)(object)val).Add(7.0);
		((PresentationFrameworkCollection<double>)(object)val).Add(2.0);
		InnerWireStrokeDashArray = val;
	}

	protected virtual void CanSelectSegment(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = _viewModel.SelectedSegments.Any();
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = _viewModel.SelectionMode == WireSelectionMode.SelectSegment;
		}
	}

	protected virtual void HandleSelectSegment(object sender, ExecutedRoutedEventArgs e)
	{
		_viewModel.SelectSegment();
	}

	protected virtual void CanSelectBranch(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = _viewModel.SelectedSegments.Any();
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = _viewModel.SelectionMode == WireSelectionMode.SelectBranch;
		}
	}

	protected virtual void HandleSelectBranch(object sender, ExecutedRoutedEventArgs e)
	{
		_viewModel.SelectBranch();
	}

	protected virtual void CanSelectWire(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = _viewModel.SelectedSegments.Any();
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = _viewModel.SelectionMode == WireSelectionMode.SelectWire;
		}
	}

	protected virtual void HandleSelectWire(object sender, ExecutedRoutedEventArgs e)
	{
		_viewModel.SelectWire();
	}

	protected virtual void HandleDeleteSelectedSegments(object sender, ExecutedRoutedEventArgs e)
	{
		using IActiveTransaction activeTransaction = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager.BeginTransaction("Delete selected wire segments", TransactionPurpose.User);
		DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this);
		ElementSelection elementSelection = new ElementSelection();
		AddToSelection(elementSelection);
		elementSelection.Delete();
		activeTransaction.Commit();
	}

	protected virtual void HandleCleanupWire(object sender, ExecutedRoutedEventArgs e)
	{
		Wire wire = (Wire)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this);
		using (IActiveTransaction activeTransaction = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager.BeginTransaction("Cleanup Wire", TransactionPurpose.User))
		{
			wire.GetWiringBehavior().CleanUpWire(wire);
			if (wire != null && wire.Joints.Count > 0)
			{
				SelectionTool.GetSelectionTool((DependencyObject)(object)this).SelectItem((Element)wire, true);
			}
			activeTransaction.Commit();
		}
		if (wire != null && Enumerable.Count(wire.Joints) > 0)
		{
			SelectionTool.GetSelectionTool((DependencyObject)(object)this).DeselectAll();
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				SelectionTool.GetSelectionTool((DependencyObject)(object)this).SelectItem((Element)wire, true);
			}));
		}
	}

	protected virtual void CanDeleteSelectedSegments(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
	}

	protected virtual void CanCleanupWire(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public void BeginMakeSpace(UIPosition startPosition, MovementDirection direction)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		_inMakeSpace = true;
		switch (direction)
		{
		case MovementDirection.LeftRight:
			_makeSpaceRightSegments = new List<WireSegment>();
			break;
		case MovementDirection.UpDown:
			_makeSpaceDownSegments = new List<WireSegment>();
			break;
		}
		Point asModelPosition = startPosition.GetAsModelPosition((FrameworkElement)(object)DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)this));
		foreach (WireSegment segment in Wire.Segments)
		{
			switch (direction)
			{
			case MovementDirection.LeftRight:
				if (segment.FirstJoint.X >= asModelPosition.X && segment.SecondJoint.X > asModelPosition.X)
				{
					_makeSpaceRightSegments.Add(segment);
				}
				break;
			case MovementDirection.UpDown:
				if (segment.FirstJoint.Y >= asModelPosition.Y && segment.SecondJoint.Y > asModelPosition.Y)
				{
					_makeSpaceDownSegments.Add(segment);
				}
				break;
			}
		}
	}

	public void EndMakeSpace()
	{
		_inMakeSpace = false;
		_makeSpaceRightSegments = null;
		_makeSpaceDownSegments = null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public virtual bool RubberBandSelect(Rect selectionRect)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		Wire wire = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this) as Wire;
		IList<WireSegment> segments = wire.Segments;
		foreach (WireSegment item in segments)
		{
			Point point = item.FirstJoint.Point;
			double x = point.X;
			Point point2 = item.SecondJoint.Point;
			double num = (x + point2.X) / 2.0;
			Point point3 = item.FirstJoint.Point;
			double y = point3.Y;
			Point point4 = item.SecondJoint.Point;
			Point val = new Point(num, (y + point4.Y) / 2.0);
			if (selectionRect.Contains(val))
			{
				_viewModel.AddToSelection(item);
				result = true;
			}
		}
		return result;
	}

	public void MoveDelta(double deltaX, double deltaY, bool round)
	{
		if (_inMakeSpace)
		{
			if (deltaX != 0.0)
			{
				foreach (WireSegment makeSpaceRightSegment in _makeSpaceRightSegments)
				{
					makeSpaceRightSegment.Left += deltaX;
				}
			}
			if (deltaY == 0.0)
			{
				return;
			}
			{
				foreach (WireSegment makeSpaceDownSegment in _makeSpaceDownSegments)
				{
					makeSpaceDownSegment.Top += deltaY;
				}
				return;
			}
		}
		if (_viewModel.ValidSelectedSegments.Any())
		{
			MoveSelectedSegments(deltaX, deltaY, round);
		}
		else
		{
			_wire.OffsetJoints(deltaX, deltaY);
		}
	}

	public bool MoveSelectedLeft()
	{
		if (_viewModel.ValidSelectedSegments.Any())
		{
			TransactMoveSelectedSegments(-1.0 * MovementDelta, 0.0, round: true);
			return true;
		}
		return false;
	}

	public bool MoveSelectedRight()
	{
		if (_viewModel.ValidSelectedSegments.Any())
		{
			TransactMoveSelectedSegments(1.0 * MovementDelta, 0.0, round: true);
			return true;
		}
		return false;
	}

	public bool MoveSelectedUp()
	{
		if (_viewModel.ValidSelectedSegments.Any())
		{
			TransactMoveSelectedSegments(0.0, -1.0 * MovementDelta, round: true);
			return true;
		}
		return false;
	}

	public bool MoveSelectedDown()
	{
		if (_viewModel.ValidSelectedSegments.Any())
		{
			TransactMoveSelectedSegments(0.0, 1.0 * MovementDelta, round: true);
			return true;
		}
		return false;
	}

	public virtual void Deselect()
	{
		_viewModel.ClearSelection();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	public virtual void Select(bool hardSelect, FrameworkElement source, ElementSelection selection)
	{
		if (selection != null && selection.SelectedWires.Keys.Contains(Wire))
		{
			_viewModel.AddToSelection(selection.SelectedWires[Wire]);
		}
		else if (hardSelect && !_viewModel.HardSelected)
		{
			ViewModel.SelectWire();
		}
	}

	public FrameworkElement GetSelectionVisual()
	{
		if (_selectionVisual == null)
		{
			_selectionVisual = CreateSelectionVisual();
		}
		return _selectionVisual;
	}

	public virtual Collection<Adorner> GetSoftSelectAdorners()
	{
		return null;
	}

	public virtual Collection<Adorner> GetHardSelectAdorners()
	{
		return null;
	}

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> selection)
	{
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		if (elements.Count() == 1)
		{
			return new string[1] { "DefaultWireEditingContext" };
		}
		return null;
	}

	public void AddToSelection(ElementSelection selection)
	{
		Wire wire = (Wire)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this);
		if (_viewModel.ValidSelectedSegments.Count() == wire.Segments.Count)
		{
			selection.SelectedElements.Add(wire);
			return;
		}
		KeyValuePair<Wire, List<WireSegment>> item = new KeyValuePair<Wire, List<WireSegment>>(wire, new List<WireSegment>());
		foreach (WireSegment validSelectedSegment in _viewModel.ValidSelectedSegments)
		{
			item.Value.Add(validSelectedSegment);
		}
		selection.SelectedWires.Add(item);
	}

	public void UpdateStroke(WirePathPresentationState state)
	{
		UpdateStrokeBrush(state);
		UpdateStrokeThickness(state);
		UpdateStrokeDash(state);
	}

	static WireControl()
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected Obj, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected Obj, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected Obj, but got Unknown
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected Obj, but got Unknown
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected Obj, but got Unknown
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected Obj, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected Obj, but got Unknown
	}
}
