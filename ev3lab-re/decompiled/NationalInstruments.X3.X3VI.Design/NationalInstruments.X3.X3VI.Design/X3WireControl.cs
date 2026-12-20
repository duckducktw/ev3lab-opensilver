using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.ContextHelp;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.Designer;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design;

public class X3WireControl : WireControl
{
	public const double ScalarWireThickness = 4.0;

	public const double ArrayWireThickness = 8.0;

	public static readonly DependencyProperty DarkerWireStrokeThicknessProperty = DependencyProperty.Register("DarkerWireStrokeThickness", typeof(double), typeof(X3WireControl), new PropertyMetadata((object)1.0));

	public static readonly DependencyProperty DarkerStrokeProperty = DependencyProperty.Register("DarkerStroke", typeof(Brush), typeof(WireControl), new PropertyMetadata((object)Brushes.Black));

	private ItemsControl _endpoints;

	public Brush DarkerStroke
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(DarkerStrokeProperty);
			return (Brush)((value is Brush) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(DarkerStrokeProperty, (object)value);
		}
	}

	public double DarkerWireStrokeThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(DarkerWireStrokeThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DarkerWireStrokeThicknessProperty, (object)value);
		}
	}

	protected Path LighterWire { get; private set; }

	protected Path DarkerWire { get; private set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public X3WireControl()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(X3WireControl);
		((FrameworkElement)this).Loaded += X3WireControl_Loaded;
		DesigntimeCanvas.AddPreviewMouseDoubleClick((DependencyObject)(object)this, X3WireControlMouseDoubleClickHandler);
	}

	private void X3WireControl_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= X3WireControl_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			editSite.Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	private void X3WireControlMouseDoubleClickHandler(object sender, MouseButtonEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		DiagramCanvas diagramCanvas = (DiagramCanvas)(object)DesignerNodeHelpers.PanelFromPosition((DependencyObject)(object)this, ((MouseEventArgs)e).GetPosition((UIElement)(object)this), null);
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)diagramCanvas);
		Diagram d = (Diagram)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)diagramCanvas);
		IEnumerable<NearWireChild> nearWireChildren = Wire.GetWiringBehavior().GetNearWireChildren(Wire, new DiagramPoint(d, position), 5.0);
		IEnumerable<WireSegment> source = from c in nearWireChildren
			where (object)c.Child.GetType() == typeof(WireSegment)
			select c.Child as WireSegment;
		WireSegment wireSegment = source.FirstOrDefault();
		List<WireableTerminal> list = new List<WireableTerminal>();
		List<WireTerminal> list2 = new List<WireTerminal>();
		if (wireSegment != null)
		{
			IList<WireSegment> branchWithSegment = Wire.GetBranchWithSegment(wireSegment);
			foreach (WireSegment item in branchWithSegment)
			{
				if (item.FirstJoint.Terminating)
				{
					list.Add(item.FirstJoint.Terminal.ConnectedWireableTerminal);
					list2.Add(item.FirstJoint.Terminal);
				}
				if (item.SecondJoint.Terminating)
				{
					list.Add(item.SecondJoint.Terminal.ConnectedWireableTerminal);
					list2.Add(item.SecondJoint.Terminal);
				}
			}
			list.Distinct();
			list2.Distinct();
			list.Remove(Wire.SourceTerminal.ConnectedWireableTerminal);
			list2.Remove(Wire.SourceTerminal);
		}
		if (list.Count != 1)
		{
			return;
		}
		using IActiveTransaction activeTransaction = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager.BeginTransaction("Cleanup Wire", TransactionPurpose.User);
		if (Wire != null && Wire.Joints.Count > 0)
		{
			ManhattanWiringBehavior manhattanWiringBehavior = Wire.GetWiringBehavior() as ManhattanWiringBehavior;
			manhattanWiringBehavior.CleanUpBranch(list2.First(), Wire);
		}
		activeTransaction.Commit();
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_endpoints = (ItemsControl)base.GetTemplateChild("PART_endpoints");
	}

	protected override WireViewModel CreateViewModel(Element element)
	{
		X3WireViewModel x3WireViewModel = new X3WireViewModel(element);
		if (x3WireViewModel.Wire != null)
		{
			if (x3WireViewModel.Wire.DataType == X3SequenceWireDataType.DataType)
			{
				AttachedProperties.SetHelpId((DependencyObject)(object)this, "ProgrammingSequenceWire");
			}
			else
			{
				AttachedProperties.SetHelpId((DependencyObject)(object)this, "ProgrammingDataWire");
			}
		}
		return x3WireViewModel;
	}

	public override FrameworkElement CreateSelectionVisual()
	{
		return (FrameworkElement)(object)new X3WireSegmentHighlightPanel(this);
	}

	protected override void MoveSelectedSegments(double deltaX, double deltaY, bool round)
	{
		DesignerEditControl editControl = ViewModel.EditControl;
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)editControl);
		X3Log.DebugLog.Assert(selectionTool != null, "Warning: selectionTool == null in MoveSelectedSegments");
		IEnumerable<Element> selectedElements = selectionTool.SelectedElements;
		X3Log.DebugLog.Assert(selectedElements != null, "Warning: No elements selected in MoveSelectedSegments");
		Wire wire = selectedElements.First() as Wire;
		if (selectedElements.Any() && !selectedElements.Skip(1).Any() && wire != null)
		{
			if (ViewModel.SelectedSegments == null || !ViewModel.SelectedSegments.Any() || ViewModel.SelectedSegments.Skip(1).Any())
			{
				return;
			}
			WireSegment selectedSegment = ViewModel.SelectedSegment;
			if (MovableSegment(selectedSegment))
			{
				if (selectedSegment.Orientation == SpatialOrientation.Horizontal)
				{
					deltaX = 0.0;
				}
				else if (selectedSegment.Orientation == SpatialOrientation.Vertical)
				{
					deltaY = 0.0;
				}
				MoveSegmentCore(selectedSegment, deltaX, deltaY, round);
			}
		}
		else
		{
			wire = ViewModel.Wire;
			IEnumerable<Wireable> source = wire.ConnectedWireables.Select((Wireable t) => (!(t is BorderNode)) ? t : ((BorderNode)t).Structure);
			if (!source.Any((Wireable c) => !selectionTool.IsItemSelected((DependencyObject)(object)editControl.TryGetVisualForModel(c))))
			{
				base.MoveSelectedSegments(deltaX, deltaY, round);
			}
		}
	}

	private bool MovableSegment(WireSegment selectedSegment)
	{
		if (selectedSegment.IsEitherJointConnectedToTerminal())
		{
			WireableTerminal wireableTerminal = ((selectedSegment.FirstJoint.Terminal != null) ? selectedSegment.FirstJoint.Terminal.ConnectedWireableTerminal : selectedSegment.SecondJoint.Terminal.ConnectedWireableTerminal);
			if ((selectedSegment.Orientation == SpatialOrientation.Horizontal && (wireableTerminal.Side == TerminalSide.Left || wireableTerminal.Side == TerminalSide.Right)) || (selectedSegment.Orientation == SpatialOrientation.Vertical && (wireableTerminal.Side == TerminalSide.Top || wireableTerminal.Side == TerminalSide.Bottom)))
			{
				return false;
			}
		}
		return true;
	}

	protected override void UpdateStrokeBrush(WirePathPresentationState state)
	{
		if (ConfigTokens == null)
		{
			if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				return;
			}
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			editSite.Host.CompositionContainer.SatisfyImportsOnce(this);
		}
		if (!ConfigTokens.DeveloperMode)
		{
			Brush stroke = (Brush)(object)Brushes.Black;
			Wire wire = (Wire)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this);
			if (wire != null && wire.DataType != null && PathCanvas != null)
			{
				IValueConverter dataTypeToBrushConverter = DataTypeToBrushConverter;
				if (dataTypeToBrushConverter != null)
				{
					object obj = dataTypeToBrushConverter.Convert((object)wire.DataType, typeof(Brush), (object)null, CultureInfo.InvariantCulture);
					Brush val = (Brush)((obj is Brush) ? obj : null);
					if (val != null)
					{
						stroke = val;
					}
				}
				Stroke = stroke;
			}
		}
		else
		{
			base.UpdateStrokeBrush(state);
		}
		if (Wire.DataType == X3SequenceWireDataType.DataType)
		{
			Stroke = GetLighterStrokeForDataType(Wire.DataType);
		}
		DarkerStroke = GetDarkerStrokeForDataType(Wire.DataType);
	}

	protected override void UpdateStrokeDash(WirePathPresentationState state)
	{
		if (ConfigTokens == null)
		{
			if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				return;
			}
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			editSite.Host.CompositionContainer.SatisfyImportsOnce(this);
		}
		if (!ConfigTokens.DeveloperMode)
		{
			InnerWireStrokeDashArray = null;
		}
		else
		{
			base.UpdateStrokeDash(state);
		}
	}

	protected override void UpdateStrokeThickness(WirePathPresentationState state)
	{
		if (ConfigTokens == null)
		{
			if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				return;
			}
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			editSite.Host.CompositionContainer.SatisfyImportsOnce(this);
		}
		if (!ConfigTokens.DeveloperMode)
		{
			double num = 4.0;
			Wire wire = (Wire)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this);
			if (wire != null && wire.DataType != null && PathCanvas != null)
			{
				IValueConverter dataTypeToWidthConverter = DataTypeToWidthConverter;
				if (dataTypeToWidthConverter != null)
				{
					double? num2 = dataTypeToWidthConverter.Convert((object)wire.DataType, typeof(double), (object)null, CultureInfo.InvariantCulture) as double?;
					if (num2.HasValue)
					{
						num = num2.Value;
					}
				}
				InnerWireStrokeThickness = num;
				OuterWireStrokeThickness = num + 4.0;
				HighlightWireStrokeThickness = num + 2.0;
			}
		}
		else
		{
			base.UpdateStrokeThickness(state);
		}
		DarkerWireStrokeThickness = Math.Floor(InnerWireStrokeThickness / 2.0);
	}

	private Brush GetLighterStrokeForDataType(IDataType type)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		if (type == null || type == BuiltinDataType.Void)
		{
			return (Brush)(object)Brushes.Black;
		}
		if (type == X3SequenceWireDataType.DataType)
		{
			Color color = GetColor(220, 220, 220);
			return (Brush)new SolidColorBrush(color);
		}
		return type.TypeCode switch
		{
			_ => (Brush)(object)Brushes.Black, 
		};
	}

	private Brush GetDarkerStrokeForDataType(IDataType type)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		if (type == null || type == BuiltinDataType.Void)
		{
			return (Brush)(object)Brushes.Black;
		}
		if (type == X3SequenceWireDataType.DataType)
		{
			Color color = GetColor(164, 164, 164);
			return (Brush)new SolidColorBrush(color);
		}
		switch (type.TypeCode)
		{
		case TypeCode.Object:
			if (type.IsArray)
			{
				return GetDarkerStrokeForDataType(type.GetElementType());
			}
			return (Brush)(object)Brushes.DarkCyan;
		case TypeCode.Empty:
		case TypeCode.DBNull:
		case TypeCode.Char:
		case TypeCode.DateTime:
			return (Brush)(object)Brushes.Black;
		case TypeCode.Boolean:
		{
			Color color2 = GetColor(0, 144, 96);
			return (Brush)new SolidColorBrush(color2);
		}
		case TypeCode.SByte:
		case TypeCode.Byte:
		case TypeCode.Int16:
		case TypeCode.UInt16:
		case TypeCode.Int32:
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
		{
			Color color2 = GetColor(248, 200, 0);
			return (Brush)new SolidColorBrush(color2);
		}
		case TypeCode.String:
		{
			Color color2 = GetColor(248, 120, 0);
			return (Brush)new SolidColorBrush(color2);
		}
		default:
			return (Brush)(object)Brushes.Black;
		}
	}

	private Color GetColor(byte red, byte green, byte blue)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Color result = default;
		result.A = byte.MaxValue;
		result.R = red;
		result.G = green;
		result.B = blue;
		return result;
	}

	public override Collection<Adorner> GetSoftSelectAdorners()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		Collection<Adorner> collection = new Collection<Adorner>();
		foreach (object item2 in (PresentationFrameworkCollection<object>)(object)_endpoints.Items)
		{
			DependencyObject val = _endpoints.ItemContainerGenerator.ContainerFromItem(item2);
			FrameworkElement val2 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
			if (val2 != null)
			{
				val2 = (FrameworkElement)VisualTreeHelper.GetChild((DependencyObject)(object)val2, 0);
				X3PlugVisual x3PlugVisual = (X3PlugVisual)(object)val2;
				X3PlugVisual x3PlugVisual2 = new X3PlugVisual();
				((FrameworkElement)x3PlugVisual2).DataContext = new X3PlugViewModel(x3PlugVisual.WireJoint);
				ZoomableDiagramAdorner item = new ZoomableDiagramAdorner((UIElement)(object)val2, (FrameworkElement)(object)x3PlugVisual2);
				collection.Add(item);
			}
		}
		return collection;
	}

	public override bool RubberBandSelect(Rect selectionRect)
	{
		return false;
	}

	static X3WireControl()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
	}
}
