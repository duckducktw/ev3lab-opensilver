using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_MouseInteractionArea", Type = typeof(Thumb))]
public sealed class AttitudeIndicator : Control
{
	internal const double PitchInterval = 5.0;

	internal const double RollInterval = 10.0;

	private bool _dragging;

	private bool _clicking;

	private double _lastRoll = double.NaN;

	private double _originalRoll = double.NaN;

	private Point _lastMousePosition = default;

	private double _lastMousePositionRawAngle = double.NaN;

	private ThumbCompensator _thumbCompensator;

	private readonly Size _privateBackingFieldForProperty_InteractionAreaFallbackSize;

	public static readonly DependencyProperty PitchProperty;

	public static readonly DependencyProperty RollProperty;

	public static readonly DependencyProperty LowerBackgroundProperty;

	public static readonly DependencyProperty LowerForegroundProperty;

	public static readonly DependencyProperty UpperBackgroundProperty;

	public static readonly DependencyProperty UpperForegroundProperty;

	public static readonly DependencyProperty InteractionModeProperty;

	private Thumb _privateBackingFieldForProperty_MouseInteractionArea;

	private static readonly DependencyProperty CoercedPitchPropertyKey;

	internal static readonly DependencyProperty CoercedPitchProperty;

	private static readonly DependencyProperty CoercedRollPropertyKey;

	internal static readonly DependencyProperty CoercedRollProperty;

	private static readonly DependencyProperty IsInvertedPropertyKey;

	internal static readonly DependencyProperty IsInvertedProperty;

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

	private Size InteractionAreaFallbackSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _privateBackingFieldForProperty_InteractionAreaFallbackSize;
		}
	}

	[Category("Value")]
	public double Pitch
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(PitchProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PitchProperty, (object)value);
		}
	}

	[Category("Value")]
	public double CoercedPitch
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CoercedPitchProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(CoercedPitchPropertyKey, (object)value);
		}
	}

	[Category("Value")]
	public double Roll
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RollProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RollProperty, (object)value);
		}
	}

	[Category("Value")]
	public double CoercedRoll
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CoercedRollProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(CoercedRollPropertyKey, (object)value);
		}
	}

	[Category("Value")]
	public bool IsInverted
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsInvertedProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsInvertedPropertyKey, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush LowerBackground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(LowerBackgroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LowerBackgroundProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush LowerForeground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(LowerForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LowerForegroundProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush UpperBackground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(UpperBackgroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UpperBackgroundProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush UpperForeground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(UpperForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UpperForegroundProperty, (object)value);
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

	private Thumb MouseInteractionArea => _privateBackingFieldForProperty_MouseInteractionArea;

	public AttitudeIndicator()
		: this(Size.Empty)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		if (!e.Handled && InteractionMode.HasFlag(NumericPointerInteractionModes.ArrowKeys))
		{
			e.Handled = ((Control)this).Focus();
		}
	}

	private void InitializeInstance()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		((UIElement)this).KeyDown += ArrowKeyDownHandler;
		((UIElement)this).MouseWheel += MouseWheelHandler;
		OnInteractionModeChanged();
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

	private void OnPitchChanged()
	{
		CoercePitchAndRoll();
	}

	private void OnRollChanged()
	{
		CoercePitchAndRoll();
	}

	private void CoercePitchAndRoll()
	{
		double pitch = Pitch;
		double roll = Roll;
		double num = pitch.NearestModulus(360.0);
		bool flag = Math.Abs(num) > 90.0;
		if (!flag)
		{
			CoercedPitch = num;
			double coercedRoll = roll.NearestModulus(360.0);
			CoercedRoll = coercedRoll;
		}
		else
		{
			double coercedPitch = (double)Math.Sign(num) * (180.0 - Math.Abs(num));
			CoercedPitch = coercedPitch;
			double value = roll + 180.0;
			double coercedRoll2 = value.NearestModulus(360.0);
			CoercedRoll = coercedRoll2;
		}
		IsInverted = flag;
	}

	private void OnInteractionModeChanged()
	{
		if (_dragging && !InteractionMode.HasFlag(NumericPointerInteractionModes.DragPointer) && MouseInteractionArea != null)
		{
			MouseInteractionArea.CancelDrag();
		}
	}

	private void ChangePitchByInterval(int intervals)
	{
		double num = (double)intervals * 5.0;
		Pitch += num;
	}

	private void ArrowKeyDownHandler(object sender, KeyEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (TryHandleKey(e.Key))
		{
			e.Handled = true;
		}
	}

	internal bool TryHandleKey(Key key)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		if (InteractionMode.HasFlag(NumericPointerInteractionModes.ArrowKeys))
		{
			switch ((int)key - 14)
			{
			case 1:
				ChangePitchByInterval(1);
				return true;
			case 3:
				ChangePitchByInterval(-1);
				return true;
			case 2:
				Roll += 10.0;
				return true;
			case 0:
				Roll -= 10.0;
				return true;
			}
		}
		return false;
	}

	private void MouseWheelHandler(object sender, MouseWheelEventArgs e)
	{
		MouseWheelHandlerCore(e.Delta);
		e.Handled = true;
	}

	internal void MouseWheelHandlerCore(double delta)
	{
		if (InteractionMode.HasFlag(NumericPointerInteractionModes.ScrollWheel))
		{
			ChangePitchByInterval(Math.Sign(delta));
		}
	}

	internal void OnDragStarted(object sender, DragStartedEventArgs e)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		_clicking = InteractionMode.HasFlag(NumericPointerInteractionModes.SnapPointer);
		_originalRoll = Roll;
		_lastRoll = Roll;
		_thumbCompensator = new ThumbCompensator(MouseInteractionArea);
		_lastMousePosition = _thumbCompensator.GetPosition(e.HorizontalOffset, e.VerticalOffset);
		_lastMousePositionRawAngle = AngleUtility.GetInverseAngle(_lastMousePosition, InteractionAreaActualSize);
		if (InteractionMode.HasFlag(NumericPointerInteractionModes.ArrowKeys))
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
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		_clicking = false;
		if (InteractionMode.HasFlag(NumericPointerInteractionModes.DragPointer))
		{
			_dragging = true;
			Point val = _thumbCompensator.AdjustPosition(_lastMousePosition, e.HorizontalChange, e.VerticalChange);
			double inverseAngle = AngleUtility.GetInverseAngle(val, InteractionAreaActualSize);
			double num = _lastMousePositionRawAngle - inverseAngle;
			Roll = _lastRoll + num;
			_lastMousePosition = val;
			_lastMousePositionRawAngle = AngleUtility.GetInverseAngle(_lastMousePosition, InteractionAreaActualSize);
			_lastRoll = Roll;
		}
	}

	internal void OnDragCompleted(object sender, DragCompletedEventArgs e)
	{
		if (_clicking)
		{
			double roll = 90.0 - _lastMousePositionRawAngle;
			Roll = roll;
		}
		else if (_dragging && e.Canceled)
		{
			Roll = _originalRoll;
		}
		_dragging = false;
		_clicking = false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static AttitudeIndicator()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected Obj, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected Obj, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected Obj, but got Unknown
		LowerBackgroundProperty = DependencyProperty.Register("LowerBackground", typeof(Brush), typeof(AttitudeIndicator), new PropertyMetadata((object)null));
		LowerForegroundProperty = DependencyProperty.Register("LowerForeground", typeof(Brush), typeof(AttitudeIndicator), new PropertyMetadata((object)null));
		UpperBackgroundProperty = DependencyProperty.Register("UpperBackground", typeof(Brush), typeof(AttitudeIndicator), new PropertyMetadata((object)null));
		UpperForegroundProperty = DependencyProperty.Register("UpperForeground", typeof(Brush), typeof(AttitudeIndicator), new PropertyMetadata((object)null));
		PitchProperty = DependencyProperty.Register("Pitch", typeof(double), typeof(AttitudeIndicator), new PropertyMetadata((object)0.0, (PropertyChangedCallback)PitchChangedShim));
		CoercedPitchPropertyKey = DependencyProperty.Register("CoercedPitch", typeof(double), typeof(AttitudeIndicator), new PropertyMetadata((object)0.0));
		CoercedPitchProperty = CoercedPitchPropertyKey;
		RollProperty = DependencyProperty.Register("Roll", typeof(double), typeof(AttitudeIndicator), new PropertyMetadata((object)0.0, (PropertyChangedCallback)RollChangedShim));
		CoercedRollPropertyKey = DependencyProperty.Register("CoercedRoll", typeof(double), typeof(AttitudeIndicator), new PropertyMetadata((object)0.0));
		CoercedRollProperty = CoercedRollPropertyKey;
		IsInvertedPropertyKey = DependencyProperty.Register("IsInverted", typeof(bool), typeof(AttitudeIndicator), new PropertyMetadata((object)false));
		IsInvertedProperty = IsInvertedPropertyKey;
		InteractionModeProperty = DependencyProperty.Register("InteractionMode", typeof(NumericPointerInteractionModes), typeof(AttitudeIndicator), new PropertyMetadata((object)NumericPointerInteractionModes.ReadOnly, (PropertyChangedCallback)InteractionModeChangedShim));
	}

	internal AttitudeIndicator(Size interactionAreaFallbackSize)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_privateBackingFieldForProperty_InteractionAreaFallbackSize = interactionAreaFallbackSize;
		base.DefaultStyleKey = typeof(AttitudeIndicator);
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		Thumb mouseInteractionArea = MouseInteractionArea;
		DependencyObject templateChild = base.GetTemplateChild("PART_MouseInteractionArea");
		_privateBackingFieldForProperty_MouseInteractionArea = (Thumb)(object)((templateChild is Thumb) ? templateChild : null);
		InitializeMouseInteractionArea(mouseInteractionArea, MouseInteractionArea);
	}

	private static void PitchChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AttitudeIndicator attitudeIndicator = (AttitudeIndicator)(object)d;
		attitudeIndicator.OnPitchChanged();
	}

	private static void RollChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AttitudeIndicator attitudeIndicator = (AttitudeIndicator)(object)d;
		attitudeIndicator.OnRollChanged();
	}

	private static void InteractionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AttitudeIndicator attitudeIndicator = (AttitudeIndicator)(object)d;
		attitudeIndicator.OnInteractionModeChanged();
	}
}
