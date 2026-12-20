using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Controls;
using NationalInstruments.Restricted;
using NationalInstruments.ShellControls.Internal;

namespace NationalInstruments.ShellControls;

[TemplatePart(Name = "PART_CoreNumeric", Type = typeof(Control))]
[TemplatePart(Name = "PART_Watermark", Type = typeof(FrameworkElement))]
public class NullableNumericTextBox<TData> : Control where TData : struct
{
	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public const string ButtonsLocationPropertyName = "ButtonsLocation";

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public const string InteractionModePropertyName = "InteractionMode";

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public const string CoercionModePropertyName = "CoercionMode";

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public const string TextAlignmentPropertyName = "TextAlignment";

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public const string ValuePropertyName = "Value";

	private Control _privateBackingFieldForProperty_CoreNumeric;

	private FrameworkElement _privateBackingFieldForProperty_Watermark;

	private EventHandler<ValueChangedEventArgs<TData?>> _privateBackingFieldForEvent_ValueChanged;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty ButtonsLocationProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty InteractionModeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty CoercionModeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty TextAlignmentProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty ValueProperty;

	private bool _nullableValueChanging;

	private NumericTextBox<TData> _coreNumeric;

	private static readonly Range<TData> _defaultRange;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty RangeProperty;

	private static INullableNumericTextBoxOperations<TData> _ops;

	private static readonly TData _defaultInterval;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty IntervalProperty;

	private Control CoreNumeric => _privateBackingFieldForProperty_CoreNumeric;

	private FrameworkElement Watermark => _privateBackingFieldForProperty_Watermark;

	[Category("Layout")]
	public HorizontalLocation ButtonsLocation
	{
		get
		{
			return (HorizontalLocation)((DependencyObject)this).GetValue(ButtonsLocationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ButtonsLocationProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public NumericTextBoxInteractionModes InteractionMode
	{
		get
		{
			return (NumericTextBoxInteractionModes)((DependencyObject)this).GetValue(InteractionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InteractionModeProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public NumericCoercionMode CoercionMode
	{
		get
		{
			return (NumericCoercionMode)((DependencyObject)this).GetValue(CoercionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CoercionModeProperty, (object)value);
		}
	}

	[Category("Layout")]
	public TextAlignment TextAlignment
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (TextAlignment)((DependencyObject)this).GetValue(TextAlignmentProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TextAlignmentProperty, (object)value);
		}
	}

	[Category("Data")]
	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "Desired.")]
	public TData? Value
	{
		get
		{
			return (TData?)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
		}
	}

	public Range<TData> Range
	{
		get
		{
			return (Range<TData>)((DependencyObject)this).GetValue(RangeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RangeProperty, (object)value);
		}
	}

	private static INullableNumericTextBoxOperations<TData> Ops
	{
		get
		{
			if (_ops == null)
			{
				_ops = NullableNumericTextBoxOperationsFactory.GetOps<TData>();
			}
			return _ops;
		}
	}

	public TData Interval
	{
		get
		{
			return (TData)((DependencyObject)this).GetValue(IntervalProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IntervalProperty, (object)value);
		}
	}

	public event EventHandler<ValueChangedEventArgs<TData?>> ValueChanged
	{
		add
		{
			_privateBackingFieldForEvent_ValueChanged = (EventHandler<ValueChangedEventArgs<TData?>>)Delegate.Combine(_privateBackingFieldForEvent_ValueChanged, value);
		}
		remove
		{
			_privateBackingFieldForEvent_ValueChanged = (EventHandler<ValueChangedEventArgs<TData?>>)Delegate.Remove(_privateBackingFieldForEvent_ValueChanged, value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static NullableNumericTextBox()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected Obj, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected Obj, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected Obj, but got Unknown
		_defaultRange = GenerateDefaultRange();
		RangeProperty = DependencyProperty.Register("Range", typeof(Range<TData>), typeof(NullableNumericTextBox<TData>), new PropertyMetadata((object)_defaultRange, (PropertyChangedCallback)RangeChanged));
		_defaultInterval = GenerateDefaultInterval();
		IntervalProperty = DependencyProperty.Register("Interval", typeof(TData), typeof(NullableNumericTextBox<TData>), new PropertyMetadata((object)_defaultInterval, (PropertyChangedCallback)IntervalChanged));
		InteractionModeProperty = DependencyProperty.Register("InteractionMode", typeof(NumericTextBoxInteractionModes), typeof(NullableNumericTextBox<TData>), new PropertyMetadata((object)(NumericTextBoxInteractionModes.ArrowKeys | NumericTextBoxInteractionModes.ScrollWheel | NumericTextBoxInteractionModes.ButtonClicks | NumericTextBoxInteractionModes.TextInput)));
		CoercionModeProperty = DependencyProperty.Register("CoercionMode", typeof(NumericCoercionMode), typeof(NullableNumericTextBox<TData>), new PropertyMetadata((object)NumericCoercionMode.None));
		TextAlignmentProperty = DependencyProperty.Register("TextAlignment", typeof(TextAlignment), typeof(NullableNumericTextBox<TData>), new PropertyMetadata((object)(TextAlignment)2));
		ButtonsLocationProperty = DependencyProperty.Register("ButtonsLocation", typeof(HorizontalLocation), typeof(NullableNumericTextBox<TData>), new PropertyMetadata((object)HorizontalLocation.Left, (PropertyChangedCallback)ButtonsLocationChangedShim));
		ValueProperty = DependencyProperty.Register("Value", typeof(TData?), typeof(NullableNumericTextBox<TData>), new PropertyMetadata((object)(TData?)null, (PropertyChangedCallback)ValueChangedShim));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		Control coreNumeric = CoreNumeric;
		DependencyObject templateChild = base.GetTemplateChild("PART_CoreNumeric");
		_privateBackingFieldForProperty_CoreNumeric = (Control)(object)((templateChild is Control) ? templateChild : null);
		InitializeCoreNumeric(coreNumeric, CoreNumeric);
		_ = Watermark;
		DependencyObject templateChild2 = base.GetTemplateChild("PART_Watermark");
		_privateBackingFieldForProperty_Watermark = (FrameworkElement)(object)((templateChild2 is FrameworkElement) ? templateChild2 : null);
		InitializeTemplateParts();
	}

	private static void ButtonsLocationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		object newValue = e.NewValue;
		bool condition = IsValidEnum<HorizontalLocation>(newValue);
		newValue.GuardParam("value").Satisfies(condition, "'{0}' is not a valid value for property 'ButtonsLocation'.", newValue);
	}

	private static void ValueChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NullableNumericTextBox<TData> nullableNumericTextBox = (NullableNumericTextBox<TData>)(object)d;
		nullableNumericTextBox.OnValueChanged((TData?)e.OldValue, (TData?)e.NewValue);
	}

	protected virtual void OnValueChanged(TData? oldValue, TData? newValue)
	{
		OnValueChanged();
	}

	private static bool IsValidEnum<T>(object value) where T : struct
	{
		T val = (T)value;
		Enum value2 = val as Enum;
		return value2.IsDefined();
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	protected virtual void OnValueChanged(ValueChangedEventArgs<TData?> e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		EventHandler<ValueChangedEventArgs<TData?>> privateBackingFieldForEvent_ValueChanged = _privateBackingFieldForEvent_ValueChanged;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_ValueChanged, null))
		{
			privateBackingFieldForEvent_ValueChanged(this, e);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal NullableNumericTextBox(NumericTextBox<TData> coreNumeric, FrameworkElement watermark)
	{
		_privateBackingFieldForProperty_CoreNumeric = (Control)(object)coreNumeric;
		_privateBackingFieldForProperty_Watermark = watermark;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal NullableNumericTextBox(NumericTextBox<TData> oldCoreNumeric, NumericTextBox<TData> newCoreNumeric)
	{
		_privateBackingFieldForProperty_CoreNumeric = (Control)(object)newCoreNumeric;
		InitializeCoreNumeric((Control)(object)oldCoreNumeric, CoreNumeric);
	}

	public NullableNumericTextBox()
	{
	}

	private void OnValueChanged()
	{
		UpdateTemplatePartsForValue();
		ValueChangedEventArgs<TData?> e = new ValueChangedEventArgs<TData?>(Value, PropertyChangeSource.Interactive);
		OnValueChanged(e);
	}

	private void UpdateTemplatePartsForValue()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		_nullableValueChanging = true;
		if (!Value.HasValue)
		{
			if (_coreNumeric != null)
			{
				_coreNumeric.Value = default;
				((Control)_coreNumeric).Foreground = (Brush)new SolidColorBrush(Colors.Transparent);
			}
			if (Watermark != null)
			{
				((UIElement)Watermark).Opacity = 1.0;
			}
		}
		else
		{
			if (_coreNumeric != null)
			{
				_coreNumeric.Value = Value.Value;
				BindCoreForegroundToForeground();
			}
			if (Watermark != null)
			{
				((UIElement)Watermark).Opacity = 0.0;
			}
		}
		_nullableValueChanging = false;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeCoreNumeric(Control oldCoreNumeric, Control newCoreNumeric)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		_coreNumeric = (NumericTextBox<TData>)(object)newCoreNumeric;
		NumericTextBox<TData> numericTextBox = (NumericTextBox<TData>)(object)oldCoreNumeric;
		if (numericTextBox != null)
		{
			((UIElement)numericTextBox).GotFocus -= CoreNumericGotFocus;
			((UIElement)numericTextBox).LostFocus -= CoreNumericLostFocus;
			numericTextBox.ValueChanged -= CoreNumericValueChanged;
		}
		if (_coreNumeric != null)
		{
			((UIElement)_coreNumeric).GotFocus += CoreNumericGotFocus;
			((UIElement)_coreNumeric).LostFocus += CoreNumericLostFocus;
			_coreNumeric.ValueChanged += CoreNumericValueChanged;
		}
	}

	private void InitializeTemplateParts()
	{
		UpdateTemplatePartsForValue();
	}

	private void CoreNumericValueChanged(object sender, ValueChangedEventArgs<TData> e)
	{
		if (!_nullableValueChanging)
		{
			Value = _coreNumeric.CoercedValue;
		}
	}

	private void CoreNumericGotFocus(object sender, RoutedEventArgs e)
	{
		((UIElement)Watermark).Opacity = 0.0;
		object originalSource = e.OriginalSource;
		TextBox val = (TextBox)((originalSource is TextBox) ? originalSource : null);
		if (val != null)
		{
			val.SelectionStart = 0;
			val.SelectionLength = val.Text.Length;
		}
		BindCoreForegroundToForeground();
	}

	private void BindCoreForegroundToForeground()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		Binding val = new Binding("Foreground");
		val.Source = this;
		val.Mode = (BindingMode)1;
		((FrameworkElement)_coreNumeric).SetBinding(Control.ForegroundProperty, val);
	}

	private void CoreNumericLostFocus(object sender, RoutedEventArgs e)
	{
		if (!object.Equals(Value, _coreNumeric.CoercedValue))
		{
			Value = _coreNumeric.CoercedValue;
		}
	}

	private static Range<TData> GenerateDefaultRange()
	{
		return Ops.DefaultRange;
	}

	private static void RangeChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		NullableNumericTextBox<TData> nullableNumericTextBox = (NullableNumericTextBox<TData>)sender;
		nullableNumericTextBox.OnRangeChanged((Range<TData>)args.NewValue);
	}

	protected virtual void OnRangeChanged(Range<TData> newValue)
	{
	}

	private static TData GenerateDefaultInterval()
	{
		return Ops.DefaultInterval;
	}

	private static void IntervalChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		NullableNumericTextBox<TData> nullableNumericTextBox = (NullableNumericTextBox<TData>)sender;
		nullableNumericTextBox.OnIntervalChanged((TData)args.NewValue);
	}

	protected virtual void OnIntervalChanged(TData newValue)
	{
	}
}
