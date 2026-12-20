using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Microsoft.Silverlight.Testing.Controls;

[TemplateVisualState(Name = "MouseOver", GroupName = "CommonStates")]
[StyleTypedProperty(Property = "PreviewStyle", StyleTargetType = typeof(Control))]
[TemplateVisualState(Name = "Unfocused", GroupName = "FocusStates")]
[TemplatePart(Name = "HorizontalTemplate", Type = typeof(FrameworkElement))]
[TemplateVisualState(Name = "Normal", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Disabled", GroupName = "CommonStates")]
[TemplatePart(Name = "VerticalTemplate", Type = typeof(FrameworkElement))]
[TemplateVisualState(Name = "Focused", GroupName = "FocusStates")]
public class GridSplitter : Control
{
	internal class DefinitionAbstraction
	{
		public RowDefinition AsRowDefinition { get; private set; }

		public ColumnDefinition AsColumnDefinition { get; private set; }

		public double MaxSize
		{
			get
			{
				if (AsRowDefinition != null)
				{
					return AsRowDefinition.MaxHeight;
				}
				return AsColumnDefinition.MaxWidth;
			}
		}

		public double MinSize
		{
			get
			{
				if (AsRowDefinition != null)
				{
					return AsRowDefinition.MinHeight;
				}
				return AsColumnDefinition.MinWidth;
			}
		}

		public GridLength Size
		{
			get
			{
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				if (AsRowDefinition != null)
				{
					return AsRowDefinition.Height;
				}
				return AsColumnDefinition.Width;
			}
		}

		public DefinitionAbstraction(DependencyObject definition)
		{
			AsRowDefinition = (RowDefinition)(object)((definition is RowDefinition) ? definition : null);
			if (AsRowDefinition == null)
			{
				AsColumnDefinition = (ColumnDefinition)(object)((definition is ColumnDefinition) ? definition : null);
			}
		}
	}

	internal static class DoubleUtil
	{
		private const double Epsilon = 1.192093E-07;

		private const double ScalarAdjustment = 10.0;

		public static bool AreClose(double value1, double value2)
		{
			if (value1 == value2)
			{
				return true;
			}
			double num = (Math.Abs(value1) + Math.Abs(value2) + 10.0) * 1.192093E-07;
			double num2 = value1 - value2;
			if (0.0 - num < num2)
			{
				return num > num2;
			}
			return false;
		}
	}

	internal enum GridResizeBehavior
	{
		BasedOnAlignment,
		CurrentAndNext,
		PreviousAndCurrent,
		PreviousAndNext
	}

	internal enum GridResizeDirection
	{
		Auto,
		Columns,
		Rows
	}

	internal class ResizeData
	{
		public PreviewControl PreviewControl { get; set; }

		public DefinitionAbstraction Definition1 { get; set; }

		public int Definition1Index { get; set; }

		public DefinitionAbstraction Definition2 { get; set; }

		public int Definition2Index { get; set; }

		public Grid Grid { get; set; }

		public double MaxChange { get; set; }

		public double MinChange { get; set; }

		public double OriginalDefinition1ActualLength { get; set; }

		public GridLength OriginalDefinition1Length
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public double OriginalDefinition2ActualLength { get; set; }

		public GridLength OriginalDefinition2Length
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public GridResizeBehavior ResizeBehavior { get; set; }

		public GridResizeDirection ResizeDirection { get; set; }

		public bool ShowsPreview { get; set; }

		public SplitBehavior SplitBehavior { get; set; }

		public int SplitterIndex { get; set; }

		public double SplitterLength { get; set; }
	}

	internal enum SplitBehavior
	{
		Split,
		ResizeDefinition1,
		ResizeDefinition2
	}

	internal class InternalTestHook
	{
		private GridSplitter _gridSplitter;

		internal GridResizeDirection GridResizeDirection => _gridSplitter._currentGridResizeDirection;

		internal Canvas PreviewLayer => _gridSplitter._previewLayer;

		internal ResizeData ResizeData => _gridSplitter.ResizeDataInternal;

		internal InternalTestHook(GridSplitter gridSplitter)
		{
			_gridSplitter = gridSplitter;
		}

		internal void DragValidator_DragCompletedEvent(object sender, DragCompletedEventArgs e)
		{
			_gridSplitter.DragValidator_DragCompletedEvent(sender, e);
		}

		internal void DragValidator_DragDeltaEvent(object sender, DragDeltaEventArgs e)
		{
			_gridSplitter.DragValidator_DragDeltaEvent(sender, e);
		}

		internal void DragValidator_DragStartedEvent(object sender, DragStartedEventArgs e)
		{
			_gridSplitter.DragValidator_DragStartedEvent(sender, e);
		}

		internal bool KeyboardMoveSplitter(double horizontalChange, double verticalChange)
		{
			return _gridSplitter.KeyboardMoveSplitter(horizontalChange, verticalChange);
		}
	}

	internal const string ElementHorizontalTemplateName = "HorizontalTemplate";

	internal const string ElementVerticalTemplateName = "VerticalTemplate";

	private const double DragIncrement = 1.0;

	private const double KeyboardIncrement = 10.0;

	public static readonly DependencyProperty ShowsPreviewProperty = DependencyProperty.Register("ShowsPreview", typeof(bool), typeof(GridSplitter), (PropertyMetadata)null);

	public static readonly DependencyProperty PreviewStyleProperty = DependencyProperty.Register("PreviewStyle", typeof(Style), typeof(GridSplitter), (PropertyMetadata)null);

	private Canvas _previewLayer;

	private DragValidator _dragValidator;

	private GridResizeDirection _currentGridResizeDirection;

	private bool _isMouseOver;

	private InternalTestHook _testHook;

	internal FrameworkElement ElementHorizontalTemplateFrameworkElement { get; set; }

	internal FrameworkElement ElementVerticalTemplateFrameworkElement { get; set; }

	internal ResizeData ResizeDataInternal { get; set; }

	public bool ShowsPreview
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowsPreviewProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowsPreviewProperty, (object)value);
		}
	}

	public Style PreviewStyle
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Style)((DependencyObject)this).GetValue(PreviewStyleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PreviewStyleProperty, (object)value);
		}
	}

	private bool HasKeyboardFocus => FocusManager.GetFocusedElement() == this;

	internal InternalTestHook TestHook
	{
		get
		{
			if (_testHook == null)
			{
				_testHook = new InternalTestHook(this);
			}
			return _testHook;
		}
	}

	private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (!(bool)e.NewValue)
		{
			_isMouseOver = false;
		}
		ChangeVisualState();
	}

	public GridSplitter()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
		MouseEventHandler val = null;
		MouseEventHandler val2 = null;
		RoutedEventHandler val3 = null;
		RoutedEventHandler val4 = null;

		((Control)this).IsEnabledChanged += OnIsEnabledChanged;
		((UIElement)this).KeyDown += GridSplitter_KeyDown;
		EventHandler eventHandler = delegate
		{
			UpdateTemplateOrientation();
		};
		((FrameworkElement)this).LayoutUpdated += eventHandler;
		_dragValidator = new DragValidator((UIElement)(object)this);
		_dragValidator.DragStartedEvent += DragValidator_DragStartedEvent;
		_dragValidator.DragDeltaEvent += DragValidator_DragDeltaEvent;
		_dragValidator.DragCompletedEvent += DragValidator_DragCompletedEvent;
		if (val == null)
		{
			val = (object sender, MouseEventArgs e) =>
			{
				_isMouseOver = true;
				ChangeVisualState();
			};
		}
		((UIElement)this).MouseEnter += val;
		if (val2 == null)
		{
			val2 = (object sender, MouseEventArgs e) =>
			{
				_isMouseOver = false;
				if (ResizeDataInternal == null)
				{
					ChangeVisualState();
				}
			};
		}
		((UIElement)this).MouseLeave += val2;
		if (val3 == null)
		{
			val3 = (object sender, RoutedEventArgs e) =>
			{
				ChangeVisualState();
			};
		}
		((UIElement)this).GotFocus += val3;
		if (val4 == null)
		{
			val4 = (object sender, RoutedEventArgs e) =>
			{
				ChangeVisualState();
			};
		}
		((UIElement)this).LostFocus += val4;
		base.DefaultStyleKey = typeof(GridSplitter);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("HorizontalTemplate");
		ElementHorizontalTemplateFrameworkElement = (FrameworkElement)(object)((templateChild is FrameworkElement) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("VerticalTemplate");
		ElementVerticalTemplateFrameworkElement = (FrameworkElement)(object)((templateChild2 is FrameworkElement) ? templateChild2 : null);
		_currentGridResizeDirection = GridResizeDirection.Auto;
		UpdateTemplateOrientation();
		ChangeVisualState(useTransitions: false);
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		return (AutomationPeer)(object)new GridSplitterAutomationPeer(this);
	}

	private void ChangeVisualState()
	{
		ChangeVisualState(useTransitions: true);
	}

	private void ChangeVisualState(bool useTransitions)
	{
		if (!((Control)this).IsEnabled)
		{
			VisualStates.GoToState((Control)(object)this, useTransitions, "Disabled", "Normal");
		}
		else if (_isMouseOver)
		{
			VisualStates.GoToState((Control)(object)this, useTransitions, "MouseOver", "Normal");
		}
		else
		{
			VisualStates.GoToState((Control)(object)this, useTransitions, "Normal");
		}
		if (HasKeyboardFocus && ((Control)this).IsEnabled)
		{
			VisualStates.GoToState((Control)(object)this, useTransitions, "Focused", "Unfocused");
		}
		else
		{
			VisualStates.GoToState((Control)(object)this, useTransitions, "Unfocused");
		}
		if (GetEffectiveResizeDirection() == GridResizeDirection.Columns)
		{
			((FrameworkElement)this).Cursor = Cursors.SizeWE;
		}
		else
		{
			((FrameworkElement)this).Cursor = Cursors.SizeNS;
		}
	}

	internal void DragValidator_DragCompletedEvent(object sender, DragCompletedEventArgs e)
	{
		if (ResizeDataInternal != null)
		{
			if (e.Canceled)
			{
				CancelResize();
			}
			else if (ResizeDataInternal.ShowsPreview)
			{
				MoveSplitter(ResizeDataInternal.PreviewControl.OffsetX, ResizeDataInternal.PreviewControl.OffsetY);
				RemovePreviewControl();
			}
			ResizeDataInternal = null;
		}
		ChangeVisualState();
	}

	internal void DragValidator_DragDeltaEvent(object sender, DragDeltaEventArgs e)
	{
		if (ResizeDataInternal == null)
		{
			return;
		}
		double horizontalChange = e.HorizontalChange;
		double verticalChange = e.VerticalChange;
		if (ResizeDataInternal.ShowsPreview)
		{
			if (ResizeDataInternal.ResizeDirection == GridResizeDirection.Columns)
			{
				ResizeDataInternal.PreviewControl.OffsetX = Math.Min(Math.Max(horizontalChange, ResizeDataInternal.MinChange), ResizeDataInternal.MaxChange);
			}
			else
			{
				ResizeDataInternal.PreviewControl.OffsetY = Math.Min(Math.Max(verticalChange, ResizeDataInternal.MinChange), ResizeDataInternal.MaxChange);
			}
		}
		else
		{
			MoveSplitter(horizontalChange, verticalChange);
		}
	}

	internal void DragValidator_DragStartedEvent(object sender, DragStartedEventArgs e)
	{
		if (((Control)this).IsEnabled)
		{
			((Control)this).Focus();
			InitializeData(ShowsPreview);
		}
	}

	internal void GridSplitter_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		Key key = e.Key;
		if ((int)key != 8)
		{
			switch ((int)key - 14)
			{
			case 0:
				e.Handled = KeyboardMoveSplitter(-10.0, 0.0);
				break;
			case 1:
				e.Handled = KeyboardMoveSplitter(0.0, -10.0);
				break;
			case 2:
				e.Handled = KeyboardMoveSplitter(10.0, 0.0);
				break;
			case 3:
				e.Handled = KeyboardMoveSplitter(0.0, 10.0);
				break;
			}
		}
		else if (ResizeDataInternal != null)
		{
			CancelResize();
			e.Handled = true;
		}
	}

	internal bool InitializeAndMoveSplitter(double horizontalChange, double verticalChange)
	{
		if (ResizeDataInternal != null)
		{
			return false;
		}
		InitializeData(showsPreview: false);
		if (ResizeDataInternal == null)
		{
			return false;
		}
		MoveSplitter(horizontalChange, verticalChange);
		ResizeDataInternal = null;
		return true;
	}

	private bool KeyboardMoveSplitter(double horizontalChange, double verticalChange)
	{
		if (HasKeyboardFocus && ((Control)this).IsEnabled)
		{
			return InitializeAndMoveSplitter(horizontalChange, verticalChange);
		}
		return false;
	}

	private void CreatePreviewLayer(Grid parentGrid)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		_previewLayer = new Canvas();
		if (((PresentationFrameworkCollection<RowDefinition>)(object)parentGrid.RowDefinitions).Count > 0)
		{
			((DependencyObject)_previewLayer).SetValue(Grid.RowSpanProperty, (object)((PresentationFrameworkCollection<RowDefinition>)(object)parentGrid.RowDefinitions).Count);
		}
		if (((PresentationFrameworkCollection<ColumnDefinition>)(object)parentGrid.ColumnDefinitions).Count > 0)
		{
			((DependencyObject)_previewLayer).SetValue(Grid.ColumnSpanProperty, (object)((PresentationFrameworkCollection<ColumnDefinition>)(object)parentGrid.ColumnDefinitions).Count);
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)parentGrid).Children).Add((UIElement)(object)_previewLayer);
	}

	private void SetupPreview()
	{
		if (ResizeDataInternal.ShowsPreview)
		{
			if (_previewLayer == null)
			{
				CreatePreviewLayer(ResizeDataInternal.Grid);
			}
			ResizeDataInternal.PreviewControl = new PreviewControl();
			ResizeDataInternal.PreviewControl.Bind(this);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_previewLayer).Children).Add((UIElement)(object)ResizeDataInternal.PreviewControl);
			double[] deltaConstraints = GetDeltaConstraints();
			ResizeDataInternal.MinChange = deltaConstraints[0];
			ResizeDataInternal.MaxChange = deltaConstraints[1];
		}
	}

	private void RemovePreviewControl()
	{
		if (ResizeDataInternal.PreviewControl != null && _previewLayer != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_previewLayer).Children).Remove((UIElement)(object)ResizeDataInternal.PreviewControl);
		}
	}

	private void InitializeData(bool showsPreview)
	{
		DependencyObject parent = ((FrameworkElement)this).Parent;
		Grid val = (Grid)(object)((parent is Grid) ? parent : null);
		if (val != null)
		{
			ResizeDataInternal = new ResizeData();
			ResizeDataInternal.Grid = val;
			ResizeDataInternal.ShowsPreview = showsPreview;
			ResizeDataInternal.ResizeDirection = GetEffectiveResizeDirection();
			ResizeDataInternal.ResizeBehavior = GetEffectiveResizeBehavior(ResizeDataInternal.ResizeDirection);
			ResizeDataInternal.SplitterLength = Math.Min(((FrameworkElement)this).ActualWidth, ((FrameworkElement)this).ActualHeight);
			if (!SetupDefinitionsToResize())
			{
				ResizeDataInternal = null;
			}
			else
			{
				SetupPreview();
			}
		}
	}

	private void MoveSplitter(double horizontalChange, double verticalChange)
	{
		double val = ((ResizeDataInternal.ResizeDirection == GridResizeDirection.Columns) ? horizontalChange : verticalChange);
		DefinitionAbstraction definition = ResizeDataInternal.Definition1;
		DefinitionAbstraction definition2 = ResizeDataInternal.Definition2;
		if (definition != null && definition2 != null)
		{
			double actualLength = GetActualLength(definition);
			double actualLength2 = GetActualLength(definition2);
			if (ResizeDataInternal.SplitBehavior == SplitBehavior.Split && !DoubleUtil.AreClose(actualLength + actualLength2, ResizeDataInternal.OriginalDefinition1ActualLength + ResizeDataInternal.OriginalDefinition2ActualLength))
			{
				CancelResize();
				return;
			}
			double[] deltaConstraints = GetDeltaConstraints();
			double val2 = deltaConstraints[0];
			double val3 = deltaConstraints[1];
			val = Math.Min(Math.Max(val, val2), val3);
			double definition1Pixels = actualLength + val;
			double definition2Pixels = actualLength2 - val;
			SetLengths(definition1Pixels, definition2Pixels);
		}
	}

	private bool SetupDefinitionsToResize()
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)((DependencyObject)this).GetValue((ResizeDataInternal.ResizeDirection == GridResizeDirection.Columns) ? Grid.ColumnSpanProperty : Grid.RowSpanProperty);
		if (num == 1)
		{
			int num2 = (int)((DependencyObject)this).GetValue((ResizeDataInternal.ResizeDirection == GridResizeDirection.Columns) ? Grid.ColumnProperty : Grid.RowProperty);
			int num3;
			int num4;
			switch (ResizeDataInternal.ResizeBehavior)
			{
			case GridResizeBehavior.CurrentAndNext:
				num3 = num2;
				num4 = num2 + 1;
				break;
			case GridResizeBehavior.PreviousAndCurrent:
				num3 = num2 - 1;
				num4 = num2;
				break;
			default:
				num3 = num2 - 1;
				num4 = num2 + 1;
				break;
			}
			int num5 = ((ResizeDataInternal.ResizeDirection == GridResizeDirection.Columns) ? ((PresentationFrameworkCollection<ColumnDefinition>)(object)ResizeDataInternal.Grid.ColumnDefinitions).Count : ((PresentationFrameworkCollection<RowDefinition>)(object)ResizeDataInternal.Grid.RowDefinitions).Count);
			if (num3 >= 0 && num4 < num5)
			{
				ResizeDataInternal.SplitterIndex = num2;
				ResizeDataInternal.Definition1Index = num3;
				ResizeDataInternal.Definition1 = GetGridDefinition(ResizeDataInternal.Grid, num3, ResizeDataInternal.ResizeDirection);
				ResizeDataInternal.OriginalDefinition1Length = ResizeDataInternal.Definition1.Size;
				ResizeDataInternal.OriginalDefinition1ActualLength = GetActualLength(ResizeDataInternal.Definition1);
				ResizeDataInternal.Definition2Index = num4;
				ResizeDataInternal.Definition2 = GetGridDefinition(ResizeDataInternal.Grid, num4, ResizeDataInternal.ResizeDirection);
				ResizeDataInternal.OriginalDefinition2Length = ResizeDataInternal.Definition2.Size;
				ResizeDataInternal.OriginalDefinition2ActualLength = GetActualLength(ResizeDataInternal.Definition2);
				bool flag = IsStar(ResizeDataInternal.Definition1);
				bool flag2 = IsStar(ResizeDataInternal.Definition2);
				if (flag && flag2)
				{
					ResizeDataInternal.SplitBehavior = SplitBehavior.Split;
				}
				else
				{
					ResizeDataInternal.SplitBehavior = ((!flag) ? SplitBehavior.ResizeDefinition1 : SplitBehavior.ResizeDefinition2);
				}
				return true;
			}
		}
		return false;
	}

	private void CancelResize()
	{
		if (ResizeDataInternal.ShowsPreview)
		{
			RemovePreviewControl();
		}
		else
		{
			SetLengths(ResizeDataInternal.OriginalDefinition1ActualLength, ResizeDataInternal.OriginalDefinition2ActualLength);
		}
		ResizeDataInternal = null;
	}

	private static double GetActualLength(DefinitionAbstraction definition)
	{
		if (definition.AsColumnDefinition != null)
		{
			return definition.AsColumnDefinition.ActualWidth;
		}
		return definition.AsRowDefinition.ActualHeight;
	}

	private double[] GetDeltaConstraints()
	{
		double actualLength = GetActualLength(ResizeDataInternal.Definition1);
		double num = ResizeDataInternal.Definition1.MinSize;
		double maxSize = ResizeDataInternal.Definition1.MaxSize;
		double actualLength2 = GetActualLength(ResizeDataInternal.Definition2);
		double num2 = ResizeDataInternal.Definition2.MinSize;
		double maxSize2 = ResizeDataInternal.Definition2.MaxSize;
		if (ResizeDataInternal.SplitterIndex == ResizeDataInternal.Definition1Index)
		{
			num = Math.Max(num, ResizeDataInternal.SplitterLength);
		}
		else if (ResizeDataInternal.SplitterIndex == ResizeDataInternal.Definition2Index)
		{
			num2 = Math.Max(num2, ResizeDataInternal.SplitterLength);
		}
		double num3;
		double num4;
		if (ResizeDataInternal.SplitBehavior == SplitBehavior.Split)
		{
			num3 = 0.0 - Math.Min(actualLength - num, maxSize2 - actualLength2);
			num4 = Math.Min(maxSize - actualLength, actualLength2 - num2);
		}
		else if (ResizeDataInternal.SplitBehavior == SplitBehavior.ResizeDefinition1)
		{
			num3 = num - actualLength;
			num4 = maxSize - actualLength;
		}
		else
		{
			num3 = actualLength2 - maxSize2;
			num4 = actualLength2 - num2;
		}
		return new double[2] { num3, num4 };
	}

	private GridResizeBehavior GetEffectiveResizeBehavior(GridResizeDirection direction)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected I4, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		if (direction != GridResizeDirection.Columns)
		{
			VerticalAlignment verticalAlignment = ((FrameworkElement)this).VerticalAlignment;
			return ((int)verticalAlignment) switch
			{
				0 => GridResizeBehavior.PreviousAndCurrent, 
				2 => GridResizeBehavior.CurrentAndNext, 
				_ => GridResizeBehavior.PreviousAndNext, 
			};
		}
		HorizontalAlignment horizontalAlignment = ((FrameworkElement)this).HorizontalAlignment;
		return ((int)horizontalAlignment) switch
		{
			0 => GridResizeBehavior.PreviousAndCurrent, 
			2 => GridResizeBehavior.CurrentAndNext, 
			_ => GridResizeBehavior.PreviousAndNext, 
		};
	}

	private GridResizeDirection GetEffectiveResizeDirection()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if ((int)((FrameworkElement)this).HorizontalAlignment != 3)
		{
			return GridResizeDirection.Columns;
		}
		if ((int)((FrameworkElement)this).VerticalAlignment == 3 && ((FrameworkElement)this).ActualWidth <= ((FrameworkElement)this).ActualHeight)
		{
			return GridResizeDirection.Columns;
		}
		return GridResizeDirection.Rows;
	}

	private static DefinitionAbstraction GetGridDefinition(Grid grid, int index, GridResizeDirection direction)
	{
		if (direction != GridResizeDirection.Columns)
		{
			return new DefinitionAbstraction((DependencyObject)(object)((PresentationFrameworkCollection<RowDefinition>)(object)grid.RowDefinitions)[index]);
		}
		return new DefinitionAbstraction((DependencyObject)(object)((PresentationFrameworkCollection<ColumnDefinition>)(object)grid.ColumnDefinitions)[index]);
	}

	private void SetLengths(double definition1Pixels, double definition2Pixels)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (ResizeDataInternal.SplitBehavior == SplitBehavior.Split)
		{
			object obj;
			if (ResizeDataInternal.ResizeDirection != GridResizeDirection.Columns)
			{
				IEnumerable rowDefinitions = (IEnumerable)ResizeDataInternal.Grid.RowDefinitions;
				obj = rowDefinitions;
			}
			else
			{
				obj = ResizeDataInternal.Grid.ColumnDefinitions;
			}
			IEnumerable enumerable = (IEnumerable)obj;
			int num = 0;
			{
				foreach (DependencyObject item in enumerable)
				{
					DependencyObject definition = item;
					DefinitionAbstraction definition2 = new DefinitionAbstraction(definition);
					if (num == ResizeDataInternal.Definition1Index)
					{
						SetDefinitionLength(definition2, new GridLength(definition1Pixels, (GridUnitType)2));
					}
					else if (num == ResizeDataInternal.Definition2Index)
					{
						SetDefinitionLength(definition2, new GridLength(definition2Pixels, (GridUnitType)2));
					}
					else if (IsStar(definition2))
					{
						SetDefinitionLength(definition2, new GridLength(GetActualLength(definition2), (GridUnitType)2));
					}
					num++;
				}
				return;
			}
		}
		if (ResizeDataInternal.SplitBehavior == SplitBehavior.ResizeDefinition1)
		{
			SetDefinitionLength(ResizeDataInternal.Definition1, new GridLength(definition1Pixels));
		}
		else
		{
			SetDefinitionLength(ResizeDataInternal.Definition2, new GridLength(definition2Pixels));
		}
	}

	private static void SetDefinitionLength(DefinitionAbstraction definition, GridLength length)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (definition.AsColumnDefinition != null)
		{
			((DependencyObject)definition.AsColumnDefinition).SetValue(ColumnDefinition.WidthProperty, (object)length);
		}
		else
		{
			((DependencyObject)definition.AsRowDefinition).SetValue(RowDefinition.HeightProperty, (object)length);
		}
	}

	private static bool IsStar(DefinitionAbstraction definition)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (definition.AsColumnDefinition != null)
		{
			GridLength width = definition.AsColumnDefinition.Width;
			return width.IsStar;
		}
		GridLength height = definition.AsRowDefinition.Height;
		return height.IsStar;
	}

	private void UpdateTemplateOrientation()
	{
		GridResizeDirection effectiveResizeDirection = GetEffectiveResizeDirection();
		if (_currentGridResizeDirection == effectiveResizeDirection)
		{
			return;
		}
		if (effectiveResizeDirection == GridResizeDirection.Columns)
		{
			if (ElementHorizontalTemplateFrameworkElement != null)
			{
				((UIElement)ElementHorizontalTemplateFrameworkElement).Visibility = (Visibility)1;
			}
			if (ElementVerticalTemplateFrameworkElement != null)
			{
				((UIElement)ElementVerticalTemplateFrameworkElement).Visibility = (Visibility)0;
			}
		}
		else
		{
			if (ElementHorizontalTemplateFrameworkElement != null)
			{
				((UIElement)ElementHorizontalTemplateFrameworkElement).Visibility = (Visibility)0;
			}
			if (ElementVerticalTemplateFrameworkElement != null)
			{
				((UIElement)ElementVerticalTemplateFrameworkElement).Visibility = (Visibility)1;
			}
		}
		_currentGridResizeDirection = effectiveResizeDirection;
	}
}
