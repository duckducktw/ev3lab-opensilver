using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_ValueInput", Type = typeof(TextBox))]
[TemplatePart(Name = "PART_IncrementButton", Type = typeof(ButtonBase))]
[TemplatePart(Name = "PART_DecrementButton", Type = typeof(ButtonBase))]
public abstract class NumericTextBase<TValue, TOffset> : NumericControl<TValue, TOffset>, INumericTextBaseInteractorTarget, IRangedNumeric<TValue>
{
	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty RangeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty MinimumProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty MaximumProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty ButtonsLocationProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty InteractionModeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty CoercionModeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty TextAlignmentProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty SelectOnFocusProperty;

	private readonly NumericTextBaseInteractor _privateBackingFieldForProperty_Interactor;

	private TextBox _privateBackingFieldForProperty_ValueInput;

	private ButtonBase _privateBackingFieldForProperty_IncrementButton;

	private ButtonBase _privateBackingFieldForProperty_DecrementButton;

	private static readonly DependencyProperty FormattedValuePropertyKey;

	internal static readonly DependencyProperty FormattedValueProperty;

	private bool _privateBackingFieldForProperty_Minimum_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Maximum_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_ButtonsLocation_RevertingDependencyPropertyChange_SL;

	private static readonly INumericTextBaseOperations<TValue> _ops;

	private static readonly Range<TValue> _defaultRange;

	private static readonly TValue _defaultMinimum;

	private static readonly TValue _defaultMaximum;

	private Lazy<NumericRangeHelper<TValue>> _minMaxHelper;

	[Category("Behavior")]
	public Range<TValue> Range
	{
		get
		{
			return (Range<TValue>)((DependencyObject)this).GetValue(RangeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RangeProperty, (object)value);
		}
	}

	[Category("Behavior")]
	[SuppressMessage("Microsoft.Security", "CA2119:SealMethodsThatSatisfyPrivateInterfaces", Justification = "Required to add Silverlight type converters to generic fields")]
	public virtual TValue Minimum
	{
		get
		{
			return (TValue)((DependencyObject)this).GetValue(MinimumProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinimumProperty, (object)value);
		}
	}

	[Category("Behavior")]
	[SuppressMessage("Microsoft.Security", "CA2119:SealMethodsThatSatisfyPrivateInterfaces", Justification = "Required to add Silverlight type converters to generic fields")]
	public virtual TValue Maximum
	{
		get
		{
			return (TValue)((DependencyObject)this).GetValue(MaximumProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MaximumProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public string FormattedValue
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(FormattedValueProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(FormattedValuePropertyKey, (object)value);
		}
	}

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

	[Category("Behavior")]
	public bool SelectOnFocus
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(SelectOnFocusProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectOnFocusProperty, (object)value);
		}
	}

	internal NumericTextBaseInteractor Interactor => _privateBackingFieldForProperty_Interactor;

	protected TextBox ValueInput => _privateBackingFieldForProperty_ValueInput;

	protected ButtonBase IncrementButton => _privateBackingFieldForProperty_IncrementButton;

	protected ButtonBase DecrementButton => _privateBackingFieldForProperty_DecrementButton;

	protected sealed override Range<TValue> ActualRange => Range;

	protected virtual bool HandleExponentialInput => true;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static NumericTextBase()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected Obj, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected Obj, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected Obj, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected Obj, but got Unknown
		_ops = GetNumericTextBaseOperations();
		_defaultRange = _ops.DefaultRange;
		_defaultMinimum = _defaultRange.Minimum;
		_defaultMaximum = _defaultRange.Maximum;
		TextAlignmentProperty = DependencyProperty.Register("TextAlignment", typeof(TextAlignment), typeof(NumericTextBase<TValue, TOffset>), new PropertyMetadata((object)(TextAlignment)2));
		SelectOnFocusProperty = DependencyProperty.Register("SelectOnFocus", typeof(bool), typeof(NumericTextBase<TValue, TOffset>), new PropertyMetadata((object)false));
		RangeProperty = DependencyProperty.Register("Range", typeof(Range<TValue>), typeof(NumericTextBase<TValue, TOffset>), new PropertyMetadata((object)_defaultRange, (PropertyChangedCallback)RangeChangedShim));
		MinimumProperty = DependencyProperty.Register("Minimum", typeof(TValue), typeof(NumericTextBase<TValue, TOffset>), new PropertyMetadata((object)_defaultMinimum, (PropertyChangedCallback)MinimumChangedShim));
		MaximumProperty = DependencyProperty.Register("Maximum", typeof(TValue), typeof(NumericTextBase<TValue, TOffset>), new PropertyMetadata((object)_defaultMaximum, (PropertyChangedCallback)MaximumChangedShim));
		FormattedValuePropertyKey = DependencyProperty.Register("FormattedValue", typeof(string), typeof(NumericTextBase<TValue, TOffset>), new PropertyMetadata((object)null));
		FormattedValueProperty = FormattedValuePropertyKey;
		ButtonsLocationProperty = DependencyProperty.Register("ButtonsLocation", typeof(HorizontalLocation), typeof(NumericTextBase<TValue, TOffset>), new PropertyMetadata((object)HorizontalLocation.Right, (PropertyChangedCallback)ButtonsLocationChangedShim));
		InteractionModeProperty = DependencyProperty.Register("InteractionMode", typeof(NumericTextBoxInteractionModes), typeof(NumericTextBase<TValue, TOffset>), new PropertyMetadata((object)(NumericTextBoxInteractionModes.ArrowKeys | NumericTextBoxInteractionModes.ScrollWheel | NumericTextBoxInteractionModes.ButtonClicks | NumericTextBoxInteractionModes.TextInput), (PropertyChangedCallback)InteractionModeChangedShim));
		CoercionModeProperty = DependencyProperty.Register("CoercionMode", typeof(NumericCoercionMode), typeof(NumericTextBase<TValue, TOffset>), new PropertyMetadata((object)NumericCoercionMode.None, (PropertyChangedCallback)CoercionModeChangedShim));
	}

	protected NumericTextBase()
	{
		_privateBackingFieldForProperty_Interactor = new NumericTextBaseInteractor(this);
		((Control)this).IsTabStop = false;
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_ = ValueInput;
		DependencyObject templateChild = base.GetTemplateChild("PART_ValueInput");
		_privateBackingFieldForProperty_ValueInput = (TextBox)(object)((templateChild is TextBox) ? templateChild : null);
		ButtonBase incrementButton = IncrementButton;
		DependencyObject templateChild2 = base.GetTemplateChild("PART_IncrementButton");
		_privateBackingFieldForProperty_IncrementButton = (ButtonBase)(object)((templateChild2 is ButtonBase) ? templateChild2 : null);
		InitializeIncrementButton(incrementButton, IncrementButton);
		ButtonBase decrementButton = DecrementButton;
		DependencyObject templateChild3 = base.GetTemplateChild("PART_DecrementButton");
		_privateBackingFieldForProperty_DecrementButton = (ButtonBase)(object)((templateChild3 is ButtonBase) ? templateChild3 : null);
		InitializeDecrementButton(decrementButton, DecrementButton);
		InitializeTemplateParts();
	}

	private static void RangeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericTextBase<TValue, TOffset> numericTextBase = (NumericTextBase<TValue, TOffset>)(object)d;
		numericTextBase.OnRangeChanged((Range<TValue>)e.OldValue, (Range<TValue>)e.NewValue);
	}

	protected virtual void OnRangeChanged(Range<TValue> oldValue, Range<TValue> newValue)
	{
		OnRangeChanged();
	}

	private static void MinimumChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericTextBase<TValue, TOffset> numericTextBase = (NumericTextBase<TValue, TOffset>)(object)d;
		if (!numericTextBase._privateBackingFieldForProperty_Minimum_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!MinimumValidate(newValue))
			{
				numericTextBase._privateBackingFieldForProperty_Minimum_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)numericTextBase).SetValue(MinimumProperty, e.OldValue);
				numericTextBase._privateBackingFieldForProperty_Minimum_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Minimum'.", newValue);
			}
			numericTextBase.OnMinimumChanged();
		}
	}

	private static void MaximumChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericTextBase<TValue, TOffset> numericTextBase = (NumericTextBase<TValue, TOffset>)(object)d;
		if (!numericTextBase._privateBackingFieldForProperty_Maximum_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!MaximumValidate(newValue))
			{
				numericTextBase._privateBackingFieldForProperty_Maximum_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)numericTextBase).SetValue(MaximumProperty, e.OldValue);
				numericTextBase._privateBackingFieldForProperty_Maximum_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Maximum'.", newValue);
			}
			numericTextBase.OnMaximumChanged();
		}
	}

	private static void ButtonsLocationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericTextBase<TValue, TOffset> numericTextBase = (NumericTextBase<TValue, TOffset>)(object)d;
		if (!numericTextBase._privateBackingFieldForProperty_ButtonsLocation_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<HorizontalLocation>(newValue))
			{
				numericTextBase._privateBackingFieldForProperty_ButtonsLocation_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)numericTextBase).SetValue(ButtonsLocationProperty, e.OldValue);
				numericTextBase._privateBackingFieldForProperty_ButtonsLocation_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'ButtonsLocation'.", newValue);
			}
		}
	}

	private static void InteractionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericTextBase<TValue, TOffset> numericTextBase = (NumericTextBase<TValue, TOffset>)(object)d;
		numericTextBase.OnInteractionModeChanged();
	}

	private static void CoercionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericTextBase<TValue, TOffset> numericTextBase = (NumericTextBase<TValue, TOffset>)(object)d;
		numericTextBase.OnCoercionModeChanged();
	}

	private void InitializeInstance()
	{
		_minMaxHelper = new Lazy<NumericRangeHelper<TValue>>(() => new NumericRangeHelper<TValue>(this));
	}

	protected void InvalidateFormattedValue()
	{
		FormattedValue = FormatValue(CoercedValue);
		Interactor.Text = FormattedValue;
	}

	protected abstract string FormatValue(TValue value);

	protected abstract TValue ParseFormattedValue(string input);

	protected virtual bool ShouldCharacterCauseRoundingAwayFromZero(char firstFractionalCharacter)
	{
		switch (firstFractionalCharacter)
		{
		case '5':
		case '6':
		case '7':
		case '8':
		case '9':
			return true;
		default:
			return false;
		}
	}

	protected override TValue GetMultipleIncrementValue(TValue value, int multiple)
	{
		return CoercionMode.GetMultipleIncrementValue(this, value, multiple);
	}

	protected override TValue CoerceValueCore(TValue value)
	{
		return CoercionMode.CoerceValue(this, value);
	}

	protected override void CommitValueChange()
	{
		base.CommitValueChange();
		if (Interactor.CommitRequired)
		{
			CommitTextChange(Interactor.Text);
		}
	}

	protected override void CancelValueChange()
	{
		base.CancelValueChange();
		InvalidateFormattedValue();
	}

	protected override void OnCoercedValueChanged(TValue oldValue, TValue newValue)
	{
		base.OnCoercedValueChanged(oldValue, newValue);
		InvalidateFormattedValue();
	}

	protected override void OnIntervalChanged(TOffset oldValue, TOffset newValue)
	{
		base.OnIntervalChanged(oldValue, newValue);
		InvalidateCoercedValue();
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		if (SelectOnFocus && ValueInput != null)
		{
			ValueInput.SelectionStart = 0;
			ValueInput.SelectionLength = ((ValueInput.Text != null) ? ValueInput.Text.Length : 0);
		}
		base.OnGotFocus(e);
	}

	private static INumericTextBaseOperations<TValue> GetNumericTextBaseOperations()
	{
		IGenericMaker<Func<INumericTextBaseOperations<TValue>>> genericMaker = GenericMemberUtility.CreateTypeMaker<INumericTextBaseOperations<TValue>>(new Type[1] { typeof(NumericTextBaseOperations<, >) });
		Func<INumericTextBaseOperations<TValue>> func = genericMaker.Make(typeof(TValue));
		func.GuardValue("TData").Satisfies(func != null, "Data type {0} does not support required numeric operations for {1}.", typeof(TValue), typeof(NumericTextBase<TValue, TOffset>).Name);
		return func();
	}

	private void IncrementOnClick(object sender, RoutedEventArgs args)
	{
		IncrementByMultiple(1, PropertyChangeSource.Interactive);
	}

	private void DecrementOnClick(object sender, RoutedEventArgs args)
	{
		IncrementByMultiple(-1, PropertyChangeSource.Interactive);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	private void InitializeIncrementButton(ButtonBase oldIncrementButton, ButtonBase newIncrementButton)
	{
		oldIncrementButton.IfNotNull((ButtonBase e) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			e.Click -= IncrementOnClick;
		});
		newIncrementButton.IfNotNull((ButtonBase e) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			e.Click += IncrementOnClick;
		});
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	private void InitializeDecrementButton(ButtonBase oldDecrementButton, ButtonBase newDecrementButton)
	{
		oldDecrementButton.IfNotNull((ButtonBase e) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			e.Click -= DecrementOnClick;
		});
		newDecrementButton.IfNotNull((ButtonBase e) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			e.Click += DecrementOnClick;
		});
	}

	private void InitializeTemplateParts()
	{
		Interactor.ValueInput = ValueInput;
		InvalidateFormattedValue();
	}

	private static bool MinimumValidate(object value)
	{
		return NumericRangeHelper<TValue>.ValidateMinimumOrMaximum(value, allowInfinity: true);
	}

	private static bool MaximumValidate(object value)
	{
		return NumericRangeHelper<TValue>.ValidateMinimumOrMaximum(value, allowInfinity: true);
	}

	private void OnRangeChanged()
	{
		InvalidateCoercedValue();
		_minMaxHelper.Value.OnRangeChanged();
	}

	private void OnMinimumChanged()
	{
		_minMaxHelper.Value.OnMinOrMaxChanged();
	}

	private void OnMaximumChanged()
	{
		_minMaxHelper.Value.OnMinOrMaxChanged();
	}

	private void OnCoercionModeChanged()
	{
		InvalidateCoercedValue();
	}

	private void OnInteractionModeChanged()
	{
		NumericTextBoxInteractionModes interactionMode = InteractionMode;
		IsKeyboardIncrementDecrementEnabled = interactionMode.HasFlag(NumericTextBoxInteractionModes.ArrowKeys);
		IsScrollWheelIncrementDecrementEnabled = interactionMode.HasFlag(NumericTextBoxInteractionModes.ScrollWheel);
		IsReadOnly = interactionMode == NumericTextBoxInteractionModes.ReadOnly;
	}

	internal void CommitTextChange(string formattedValue)
	{
		if (TryParseFormattedValue(formattedValue, out var result))
		{
			ChangeValue(result, PropertyChangeSource.Interactive);
		}
		InvalidateFormattedValue();
	}

	private static bool TryGetExponent(string input, out string remainingInput, out int exponent)
	{
		ConversionUtility.Separate(input, "e", out remainingInput, out var afterSeparator);
		return int.TryParse(afterSeparator, out exponent);
	}

	private static string ProcessExponentialFormattedValue(string input, NumberFormatInfo numberInfo, int exponent)
	{
		string numberDecimalSeparator = numberInfo.NumberDecimalSeparator;
		ConversionUtility.Separate(input, numberDecimalSeparator, out var beforeSeparator, out var afterSeparator);
		if (exponent >= 0)
		{
			if (exponent >= afterSeparator.Length)
			{
				string text = new string('0', exponent - afterSeparator.Length);
				return beforeSeparator + afterSeparator + text;
			}
			string text2 = afterSeparator.Substring(0, exponent);
			string text3 = afterSeparator.Substring(exponent);
			return beforeSeparator + text2 + numberDecimalSeparator + text3;
		}
		exponent = -exponent;
		int num = beforeSeparator.IndexOf(char.IsDigit);
		string text4 = beforeSeparator.Substring(0, num);
		string text5 = beforeSeparator.Substring(num);
		if (exponent >= text5.Length)
		{
			string text6 = new string('0', exponent - text5.Length);
			return text4 + numberDecimalSeparator + text6 + text5 + afterSeparator;
		}
		int num2 = text5.Length - exponent;
		string text7 = text5.Substring(num2);
		string text8 = text4 + text5.Substring(0, num2);
		return text8 + numberDecimalSeparator + text7 + afterSeparator;
	}

	private bool TryParseFormattedValueDirect(string input, out TValue result)
	{
		bool overflow;
		return TryParseFormattedValueDirect(input, out result, out overflow);
	}

	private bool TryParseFormattedValueDirect(string input, out TValue result, out bool overflow)
	{
		bool result2;
		try
		{
			result = ParseFormattedValue(input);
			result2 = true;
			overflow = false;
		}
		catch (FormatException)
		{
			result = default;
			result2 = false;
			overflow = false;
		}
		catch (OverflowException)
		{
			result = default;
			result2 = false;
			overflow = true;
		}
		return result2;
	}

	private bool TryParseExponentialFormattedValue(string input, NumberFormatInfo numberInfo, out TValue result, out string updatedInput, out bool overflow)
	{
		int exponent = 0;
		string remainingInput = null;
		bool flag = !_ops.IsContinuousDataType && HandleExponentialInput && TryGetExponent(input, out remainingInput, out exponent);
		updatedInput = (flag ? ProcessExponentialFormattedValue(remainingInput, numberInfo, exponent) : input);
		return TryParseFormattedValueDirect(updatedInput, out result, out overflow);
	}

	private bool TryParseDecimalFormattedValue(string input, NumberFormatInfo numberInfo, out TValue result)
	{
		ConversionUtility.Separate(input, numberInfo.NumberDecimalSeparator, out var beforeSeparator, out var afterSeparator);
		if (beforeSeparator.Length == 0 || beforeSeparator.OrdinalEqual(numberInfo.PositiveSign) || beforeSeparator.OrdinalEqual(numberInfo.NegativeSign))
		{
			beforeSeparator = "0";
		}
		result = default;
		if (!_ops.IsContinuousDataType && afterSeparator.Length > 0 && TryParseFormattedValueDirect(beforeSeparator, out result))
		{
			if (ShouldCharacterCauseRoundingAwayFromZero(afterSeparator[0]))
			{
				bool flag = input.OrdinalStartsWith(numberInfo.NegativeSign);
				TValue val = _ops.OffsetByOneIfSupported(result, !flag);
				result = val;
			}
			return true;
		}
		result = default;
		return false;
	}

	internal bool TryParseFormattedValue(string formattedValue, out TValue result)
	{
		string text = ConversionUtility.RemoveWhitespace(formattedValue ?? string.Empty);
		if (text.Length == 0)
		{
			result = default;
			return false;
		}
		if (TryParseFormattedValueDirect(text, out result))
		{
			return true;
		}
		NumberFormatInfo numberFormat = CultureInfo.CurrentCulture.NumberFormat;
		if (TryParseExponentialFormattedValue(text, numberFormat, out result, out var updatedInput, out var overflow))
		{
			return true;
		}
		if (TryParseDecimalFormattedValue(updatedInput, numberFormat, out result))
		{
			return true;
		}
		if (overflow)
		{
			bool flag = text.OrdinalStartsWith(numberFormat.NegativeSign);
			result = (flag ? Range.Minimum : Range.Maximum);
			return true;
		}
		result = default;
		return false;
	}

	void INumericTextBaseInteractorTarget.CommitValueChange()
	{
		CommitValueChange();
	}
}
