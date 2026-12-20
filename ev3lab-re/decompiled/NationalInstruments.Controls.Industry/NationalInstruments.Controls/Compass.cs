using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_RotationAnimationStoryboard", Type = typeof(Storyboard))]
[TemplatePart(Name = "PART_MouseInteractionArea", Type = typeof(Thumb))]
[TemplatePart(Name = "PART_CompassRose", Type = typeof(UIElement))]
public sealed class Compass : NumericControl<double, double>
{
	private const int TickGroup = 0;

	private const int LabelGroup = 1;

	private const double MajorTickLength = 8.0;

	private const double MinorTickLength = 4.0;

	private const int TickCount = 36;

	private const int AngleLabelCount = 12;

	private readonly Size _privateBackingFieldForProperty_InteractionAreaFallbackSize;

	public static readonly DependencyProperty ReverseNeedleVisibilityProperty;

	public static readonly DependencyProperty NumericHeadingVisibilityProperty;

	public static readonly DependencyProperty UseAnimationProperty;

	public static readonly DependencyProperty InteractionModeProperty;

	private Storyboard _privateBackingFieldForProperty_RotationAnimationStoryboard;

	private UIElement _privateBackingFieldForProperty_CompassRose;

	private Thumb _privateBackingFieldForProperty_MouseInteractionArea;

	private readonly LazyMap<DependencyProperty, Binding> _privateBackingFieldForProperty_Bindings;

	private static readonly Range<double> _actualRangeBackingField;

	private static readonly TimeSpan _animationTime;

	private bool _dragging;

	private bool _clicking;

	private double _lastCoercedValue = double.NaN;

	private double _originalCoercedValue = double.NaN;

	private Point _lastMousePosition = default;

	private double _lastMousePositionRawAngle = double.NaN;

	private DoubleAnimation _rotationAnimation;

	private double _previousDisplayAngle;

	private ThumbCompensator _thumbCompensator;

	private Size InteractionAreaFallbackSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _privateBackingFieldForProperty_InteractionAreaFallbackSize;
		}
	}

	[Category("Appearance")]
	public Visibility ReverseNeedleVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(ReverseNeedleVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ReverseNeedleVisibilityProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Visibility NumericHeadingVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(NumericHeadingVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(NumericHeadingVisibilityProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public bool UseAnimation
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(UseAnimationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UseAnimationProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public NumericPointerInteractionModes InteractionMode
	{
		get
		{
			return (NumericPointerInteractionModes)((DependencyObject)this).GetValue(InteractionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InteractionModeProperty, (object)value);
		}
	}

	private Storyboard RotationAnimationStoryboard => _privateBackingFieldForProperty_RotationAnimationStoryboard;

	private UIElement CompassRose => _privateBackingFieldForProperty_CompassRose;

	private Thumb MouseInteractionArea => _privateBackingFieldForProperty_MouseInteractionArea;

	private LazyMap<DependencyProperty, Binding> Bindings => _privateBackingFieldForProperty_Bindings;

	private Size InteractionAreaActualSize
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (MouseInteractionArea == null)
			{
				return InteractionAreaFallbackSize;
			}
			return new Size(((FrameworkElement)MouseInteractionArea).ActualWidth, ((FrameworkElement)MouseInteractionArea).ActualHeight);
		}
	}

	protected override Range<double> ActualRange => _actualRangeBackingField;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static Compass()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		_actualRangeBackingField = new Range<double>(0.0, 360.0);
		_animationTime = TimeSpan.FromSeconds(3.0);
		ReverseNeedleVisibilityProperty = DependencyProperty.Register("ReverseNeedleVisibility", typeof(Visibility), typeof(Compass), new PropertyMetadata((object)(Visibility)0));
		NumericHeadingVisibilityProperty = DependencyProperty.Register("NumericHeadingVisibility", typeof(Visibility), typeof(Compass), new PropertyMetadata((object)(Visibility)0));
		UseAnimationProperty = DependencyProperty.Register("UseAnimation", typeof(bool), typeof(Compass), new PropertyMetadata((object)true));
		InteractionModeProperty = DependencyProperty.Register("InteractionMode", typeof(NumericPointerInteractionModes), typeof(Compass), new PropertyMetadata((object)NumericPointerInteractionModes.ReadOnly, (PropertyChangedCallback)InteractionModeChanged));
	}

	internal Compass(Size interactionAreaFallbackSize)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_privateBackingFieldForProperty_InteractionAreaFallbackSize = interactionAreaFallbackSize;
		_privateBackingFieldForProperty_Bindings = GetBindingsCache();
		base.DefaultStyleKey = typeof(Compass);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_ = RotationAnimationStoryboard;
		DependencyObject templateChild = base.GetTemplateChild("PART_RotationAnimationStoryboard");
		_privateBackingFieldForProperty_RotationAnimationStoryboard = (Storyboard)(object)((templateChild is Storyboard) ? templateChild : null);
		_ = CompassRose;
		DependencyObject templateChild2 = base.GetTemplateChild("PART_CompassRose");
		_privateBackingFieldForProperty_CompassRose = (UIElement)(object)((templateChild2 is UIElement) ? templateChild2 : null);
		Thumb mouseInteractionArea = MouseInteractionArea;
		DependencyObject templateChild3 = base.GetTemplateChild("PART_MouseInteractionArea");
		_privateBackingFieldForProperty_MouseInteractionArea = (Thumb)(object)((templateChild3 is Thumb) ? templateChild3 : null);
		InitializeMouseInteractionArea(mouseInteractionArea, MouseInteractionArea);
		InitializeTemplateParts();
	}

	public Compass()
		: this(Size.Empty)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	private void InitializeInstance()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		UpdateAvailableInteractions(InteractionMode);
		((FrameworkElement)this).Loaded += OnLoaded;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		((Control)this).ApplyTemplate();
		RotateCompassToCoercedValue(useAnimation: false);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeMouseInteractionArea(Thumb oldMouseInteractionArea, Thumb newMouseInteractionArea)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		if (oldMouseInteractionArea != null)
		{
			oldMouseInteractionArea.DragStarted -= OnDragStarted;
			oldMouseInteractionArea.DragDelta -= OnDragDelta;
			oldMouseInteractionArea.DragCompleted -= OnDragCompleted;
		}
		if (newMouseInteractionArea != null)
		{
			newMouseInteractionArea.DragStarted += OnDragStarted;
			newMouseInteractionArea.DragDelta += OnDragDelta;
			newMouseInteractionArea.DragCompleted += OnDragCompleted;
		}
	}

	private void InitializeTemplateParts()
	{
		if (RotationAnimationStoryboard != null)
		{
			_rotationAnimation = ((IEnumerable)RotationAnimationStoryboard.Children).OfType<DoubleAnimation>().FirstOrDefault();
		}
		if (CompassRose is EdgeRegion edgeRegion)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)edgeRegion).Children).Clear();
			CreateTicks(edgeRegion);
			CreateLabels(edgeRegion);
		}
	}

	internal void OnDragStarted(object sender, DragStartedEventArgs e)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		_clicking = InteractionMode.HasFlag(NumericPointerInteractionModes.SnapPointer);
		_originalCoercedValue = CoercedValue;
		_lastCoercedValue = CoercedValue;
		_thumbCompensator = new ThumbCompensator(MouseInteractionArea);
		_lastMousePosition = _thumbCompensator.GetPosition(e.HorizontalOffset, e.VerticalOffset);
		_lastMousePositionRawAngle = AngleUtility.GetInverseAngle(_lastMousePosition, InteractionAreaActualSize);
		if (IsKeyboardIncrementDecrementEnabled)
		{
			((Control)this).Focus();
		}
	}

	internal void OnDragDelta(object sender, DragDeltaEventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		_clicking = false;
		if (InteractionMode.HasFlag(NumericPointerInteractionModes.DragPointer))
		{
			_dragging = true;
			Point val = _thumbCompensator.AdjustPosition(_lastMousePosition, e.HorizontalChange, e.VerticalChange);
			double inverseAngle = AngleUtility.GetInverseAngle(val, InteractionAreaActualSize);
			double num = _lastMousePositionRawAngle - inverseAngle;
			ChangeValue(_lastCoercedValue - num, PropertyChangeSource.Interactive);
			_lastMousePosition = val;
			_lastMousePositionRawAngle = AngleUtility.GetInverseAngle(_lastMousePosition, InteractionAreaActualSize);
			_lastCoercedValue = CoercedValue;
		}
	}

	internal void OnDragCompleted(object sender, DragCompletedEventArgs e)
	{
		if (_clicking)
		{
			double num = 90.0 - _lastMousePositionRawAngle;
			ChangeValue(CoercedValue + num, PropertyChangeSource.Interactive);
		}
		else if (_dragging && e.Canceled)
		{
			ChangeValue(_originalCoercedValue, PropertyChangeSource.Interactive);
		}
		_dragging = false;
		_clicking = false;
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (TryOnKeyDown(e.Key))
		{
			e.Handled = true;
		}
	}

	internal bool TryOnKeyDown(Key key)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected I4, but got Unknown
		if (IsKeyboardIncrementDecrementEnabled)
		{
			switch ((int)key - 14)
			{
			case 2:
				IncrementByMultiple(1, PropertyChangeSource.Interactive);
				return true;
			case 0:
				IncrementByMultiple(-1, PropertyChangeSource.Interactive);
				return true;
			}
		}
		return false;
	}

	protected override double CoerceValueCore(double value)
	{
		return value.PositiveModulus(360.0);
	}

	protected override void OnCoercedValueChanged(double oldValue, double newValue)
	{
		base.OnCoercedValueChanged(oldValue, newValue);
		bool useAnimation = !_dragging && UseAnimation;
		RotateCompassToCoercedValue(useAnimation);
	}

	private void RotateCompassToCoercedValue(bool useAnimation)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (RotationAnimationStoryboard != null && CompassRose != null && _rotationAnimation != null)
		{
			double minimumCircularAngle = AngleUtility.GetMinimumCircularAngle(0.0 - CoercedValue, _previousDisplayAngle);
			double num = _previousDisplayAngle + minimumCircularAngle;
			RotationAnimationStoryboard.Pause();
			((Timeline)_rotationAnimation).Duration = (useAnimation ? _animationTime : TimeSpan.Zero);
			_rotationAnimation.To = num;
			RotationAnimationStoryboard.Begin();
			_previousDisplayAngle = num;
		}
	}

	private static void InteractionModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((Compass)(object)d).InteractionModeChanged((NumericPointerInteractionModes)e.NewValue);
	}

	private void InteractionModeChanged(NumericPointerInteractionModes newMode)
	{
		UpdateAvailableInteractions(newMode);
		if (_dragging && !newMode.HasFlag(NumericPointerInteractionModes.DragPointer) && MouseInteractionArea != null)
		{
			MouseInteractionArea.CancelDrag();
		}
	}

	private void UpdateAvailableInteractions(NumericPointerInteractionModes mode)
	{
		IsKeyboardIncrementDecrementEnabled = mode.HasFlag(NumericPointerInteractionModes.ArrowKeys);
		IsScrollWheelIncrementDecrementEnabled = mode.HasFlag(NumericPointerInteractionModes.ScrollWheel);
		IsReadOnly = mode == NumericPointerInteractionModes.ReadOnly;
	}

	private void CreateTicks(EdgeRegion compassRoseEdgeRegion)
	{
		for (double num = 0.0; num < 1.0; num += 1.0 / 36.0)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)compassRoseEdgeRegion).Children).Add((UIElement)(object)CreateTickLine(8.0, num));
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)compassRoseEdgeRegion).Children).Add((UIElement)(object)CreateTickLine(4.0, num + 1.0 / 72.0));
		}
	}

	private static void CreateLabels(EdgeRegion compassRoseEdgeRegion)
	{
		for (int i = 0; i < 360; i += 30)
		{
			double position = (double)i * (1.0 / 360.0);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)compassRoseEdgeRegion).Children).Add((UIElement)(object)CreateLabel(GetDirectionName(i), position));
		}
	}

	private static string GetDirectionName(int degrees)
	{
		return degrees switch
		{
			0 => "N", 
			90 => "E", 
			180 => "S", 
			270 => "W", 
			_ => (degrees / 10).ToString(CultureInfo.CurrentCulture), 
		};
	}

	private static TextBlock CreateLabel(string label, double position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		TextBlock val = new TextBlock();
		val.Text = label;
		TextBlock val2 = val;
		EdgeRegion.SetRelativePosition((UIElement)(object)val2, position);
		EdgeRegion.SetRelativeOrientation((UIElement)(object)val2, RelativeOrientation.Perpendicular);
		EdgeRegion.SetGroup((UIElement)(object)val2, 1);
		return val2;
	}

	private Line CreateTickLine(double length, double position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Line val = new Line();
		val.Y2 = length;
		Line val2 = val;
		((FrameworkElement)val2).SetBinding(Shape.StrokeProperty, Bindings[Control.ForegroundProperty]);
		EdgeRegion.SetRelativePosition((UIElement)(object)val2, position);
		EdgeRegion.SetRelativeOrientation((UIElement)(object)val2, RelativeOrientation.Perpendicular);
		EdgeRegion.SetGroup((UIElement)(object)val2, 0);
		return val2;
	}

	private LazyMap<DependencyProperty, Binding> GetBindingsCache()
	{
		return new LazyMap<DependencyProperty, Binding>((DependencyProperty dp) => this.CreateBinding(dp));
	}
}
