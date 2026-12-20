using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_BitItems", Type = typeof(ItemsControl))]
public class BitSwitchNumeric<TData> : FiniteNumericControl<TData, TData>
{
	private const int DefaultRowCount = 4;

	private bool _ignoreChangesFromValue;

	private bool _ignoreChangesFromBits;

	private BitWrapper[] _valueAsArray;

	private DependencyPropertyListener _paddingListener;

	private static IDataTypeDescriptor<TData> _mainDescriptor;

	private ItemsControl _privateBackingFieldForProperty_BitItems;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty BitTemplateProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty RowCountProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty BitLabelModeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty CustomBitLabelsProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty InteractionModeProperty;

	private static readonly DependencyProperty BitCountPropertyKey;

	internal static readonly DependencyProperty BitCountProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty HiddenBitsMaskProperty;

	private bool _privateBackingFieldForProperty_RowCount_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_BitLabelMode_RevertingDependencyPropertyChange_SL;

	private static IDataTypeDescriptor<TData> MainDescriptor
	{
		get
		{
			if (_mainDescriptor == null)
			{
				_mainDescriptor = DataTypeDescriptors.GetDescriptorInstance<TData>();
			}
			return _mainDescriptor;
		}
	}

	protected ItemsControl BitItems => _privateBackingFieldForProperty_BitItems;

	[Category("Appearance")]
	public DataTemplate BitTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(BitTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BitTemplateProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public int RowCount
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(RowCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RowCountProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public int BitCount
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BitCountProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(BitCountPropertyKey, (object)value);
		}
	}

	[Category("Appearance")]
	public BitLabelModeOption BitLabelMode
	{
		get
		{
			return (BitLabelModeOption)((DependencyObject)this).GetValue(BitLabelModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BitLabelModeProperty, (object)value);
		}
	}

	[Category("Appearance")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "This property only reads the collection, but it cannot be made IEnumerable because we need direct indexing of the collection. To make it assignable from XAML, it gets to be readonly.")]
	public Collection<string> CustomBitLabels
	{
		get
		{
			return (Collection<string>)((DependencyObject)this).GetValue(CustomBitLabelsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CustomBitLabelsProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public BitSwitchInteractionModes InteractionMode
	{
		get
		{
			return (BitSwitchInteractionModes)((DependencyObject)this).GetValue(InteractionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InteractionModeProperty, (object)value);
		}
	}

	[Category("Appearance")]
	[SuppressMessage("Microsoft.Security", "CA2119:SealMethodsThatSatisfyPrivateInterfaces", Justification = "Required to add Silverlight type converters to generic fields")]
	public virtual TData HiddenBitsMask
	{
		get
		{
			return (TData)((DependencyObject)this).GetValue(HiddenBitsMaskProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HiddenBitsMaskProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO (acederq): Caused by temporary change to make TData properties virtual.")]
	public BitSwitchNumeric()
	{
		_ignoreChangesFromValue = false;
		_ignoreChangesFromBits = false;
		IOpBitwise<TData> opBitwise = MainDescriptor as IOpBitwise<TData>;
		BitCount = opBitwise.BitCount;
		AllocateValueAsArray();
	}

	private void PaddingChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
	{
		OnPaddingChanged();
	}

	private void OnPaddingChanged()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int num = ((_valueAsArray != null) ? _valueAsArray.GetLength(0) : 0);
		for (int i = 0; i < num; i++)
		{
			_valueAsArray[i].Margin = ((Control)this).Padding;
		}
	}

	private static bool RowCountValidate(object value)
	{
		try
		{
			int num = (int)value;
			if (num < 1)
			{
				return false;
			}
		}
		catch (InvalidCastException)
		{
			return false;
		}
		return true;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO: remove in SL4")]
	private void OnRowCountChanged()
	{
		((UIElement)this).UpdateLayout();
	}

	private void OnInteractionModeChanged()
	{
		BitSwitchInteractionModes interactionMode = InteractionMode;
		IsKeyboardIncrementDecrementEnabled = interactionMode.HasFlag(BitSwitchInteractionModes.ArrowKeys);
		IsScrollWheelIncrementDecrementEnabled = interactionMode.HasFlag(BitSwitchInteractionModes.ScrollWheel);
		IsReadOnly = interactionMode == BitSwitchInteractionModes.ReadOnly;
		bool mouseClicksAllowed = interactionMode.HasFlag(BitSwitchInteractionModes.MouseClicks);
		OnMouseClickInteractionModeChanged(mouseClicksAllowed);
	}

	private void OnBitLabelModeChanged()
	{
		OnBitLabelModeOrStringsChanged();
	}

	private void OnCustomBitLabelsChanged()
	{
		if (BitLabelMode == BitLabelModeOption.Custom)
		{
			OnBitLabelModeOrStringsChanged();
		}
	}

	private void OnBitLabelModeOrStringsChanged()
	{
		BitLabelModeOption bitLabelMode = BitLabelMode;
		int num = ((_valueAsArray != null) ? _valueAsArray.GetLength(0) : 0);
		for (int i = 0; i < num; i++)
		{
			_valueAsArray[i].PositionLabel = BitPositionAsText(i, bitLabelMode);
		}
	}

	private static bool IsSignedIntType()
	{
		IOpSigned<TData> opSigned = MainDescriptor as IOpSigned<TData>;
		return opSigned != null;
	}

	private string BitPositionAsText(int origPosition, BitLabelModeOption mode)
	{
		if (origPosition == 0 && IsSignedIntType() && mode != BitLabelModeOption.Custom && mode != BitLabelModeOption.None)
		{
			return "+/-";
		}
		int num = BitCount - 1 - origPosition;
		switch (mode)
		{
		case BitLabelModeOption.Custom:
			if (CustomBitLabels != null && num < CustomBitLabels.Count)
			{
				return CustomBitLabels[num];
			}
			return BitPositionAsText(origPosition, BitLabelModeOption.BitPosition);
		case BitLabelModeOption.BitValueHex:
		case BitLabelModeOption.BitValueDecimal:
		{
			ulong num2 = 1uL;
			for (int i = 0; i < num; i++)
			{
				num2 *= 2;
			}
			if (mode == BitLabelModeOption.BitValueHex)
			{
				string text = "X" + (BitCount / 4).ToString(CultureInfo.InvariantCulture);
				return "0x" + num2.ToString(text, CultureInfo.CurrentCulture);
			}
			return num2.ToString(CultureInfo.CurrentCulture);
		}
		case BitLabelModeOption.BitPosition:
			return num.ToString(CultureInfo.CurrentCulture);
		default:
			return string.Empty;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Wrappers are owned by the control.")]
	private void AllocateValueAsArray()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int bitCount = BitCount;
		_valueAsArray = new BitWrapper[bitCount];
		try
		{
			_ignoreChangesFromBits = true;
			for (int i = 0; i < bitCount; i++)
			{
				BitWrapper bitWrapper = new BitWrapper();
				bitWrapper.PositionLabel = BitPositionAsText(i, BitLabelMode);
				bitWrapper.Margin = ((Control)this).Padding;
				_valueAsArray[i] = bitWrapper;
			}
			SendValueToBits();
			for (int j = 0; j < bitCount; j++)
			{
				_valueAsArray[j].PropertyChanged += AnyBooleanWrapper_BitValuePropertyChanged;
			}
			UpdateItemsSource(BitItems, HiddenBitsMask);
		}
		finally
		{
			_ignoreChangesFromBits = false;
		}
	}

	private void SendBitsToValue()
	{
		ulong num = 0uL;
		ulong num2 = 1uL;
		bool flag = IsSignedIntType();
		bool flag2 = flag && _valueAsArray[0].BitValue;
		for (int num3 = BitCount - 1; num3 >= (flag ? 1 : 0); num3--)
		{
			if (flag2 ? (!_valueAsArray[num3].BitValue) : _valueAsArray[num3].BitValue)
			{
				num += num2;
			}
			num2 *= 2;
		}
		if (flag)
		{
			IOpConversion<long, TData> converter = DataTypeDescriptors.GetConverter<long, TData>();
			long value = (long)((!flag2) ? num : (0L - num - 1));
			converter.TryConvert(value, out var result);
			Value = result;
		}
		else
		{
			IOpConversion<ulong, TData> converter2 = DataTypeDescriptors.GetConverter<ulong, TData>();
			converter2.TryConvert(num, out var result2);
			Value = result2;
		}
	}

	private void AnyBooleanWrapper_BitValuePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_ignoreChangesFromBits && string.Compare(e.PropertyName, "BitValue", StringComparison.Ordinal) == 0)
		{
			try
			{
				_ignoreChangesFromValue = true;
				SendBitsToValue();
			}
			finally
			{
				_ignoreChangesFromValue = false;
			}
		}
	}

	private static ulong SplitSignBitAndReturnRemainingBitsAsNumber(TData value, out bool signBitWasOn)
	{
		if (IsSignedIntType())
		{
			IOpComparison<TData> opComparison = MainDescriptor as IOpComparison<TData>;
			IOpNumeric<TData> opNumeric = MainDescriptor as IOpNumeric<TData>;
			IOpConversion<TData, long> converter = DataTypeDescriptors.GetConverter<TData, long>();
			signBitWasOn = opComparison.Compare(value, opNumeric.Zero) < 0;
			converter.TryConvert(value, out var result);
			if (signBitWasOn)
			{
				ulong num = (ulong)result;
				return num & 0x7FFFFFFFFFFFFFFFL;
			}
			return (ulong)result;
		}
		signBitWasOn = false;
		IOpConversion<TData, ulong> converter2 = DataTypeDescriptors.GetConverter<TData, ulong>();
		converter2.TryConvert(value, out var result2);
		return result2;
	}

	private void SendValueToBits()
	{
		if (!_ignoreChangesFromValue && _valueAsArray != null && _valueAsArray.GetLength(0) > 0)
		{
			bool flag = IsSignedIntType();
			ulong num = SplitSignBitAndReturnRemainingBitsAsNumber(CoercedValue, out var signBitWasOn);
			if (flag)
			{
				_valueAsArray[0].BitValue = signBitWasOn;
			}
			int length = _valueAsArray.GetLength(0);
			int num2 = (flag ? 1 : 0);
			for (int num3 = length - 1; num3 >= num2; num3--)
			{
				_valueAsArray[num3].BitValue = 0 != (num & 1);
				num /= 2;
			}
		}
	}

	protected override void OnCoercedValueChanged(TData oldValue, TData newValue)
	{
		base.OnCoercedValueChanged(oldValue, newValue);
		try
		{
			_ignoreChangesFromBits = true;
			SendValueToBits();
		}
		finally
		{
			_ignoreChangesFromBits = false;
		}
	}

	private void OnMouseClickInteractionModeChanged(bool mouseClicksAllowed)
	{
		if (_valueAsArray != null)
		{
			int length = _valueAsArray.GetLength(0);
			for (int i = 0; i < length; i++)
			{
				_valueAsArray[i].ReadOnly = !mouseClicksAllowed;
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeBitItems(ItemsControl oldBitItems, ItemsControl newBitItems)
	{
		UpdateItemsSource(newBitItems, HiddenBitsMask);
	}

	private void OnHiddenBitsMaskChanged()
	{
		UpdateItemsSource(BitItems, HiddenBitsMask);
	}

	private void UpdateItemsSource(ItemsControl bitItems, TData hiddenBitsMask)
	{
		if (bitItems == null)
		{
			return;
		}
		IOpComparison<TData> opComparison = MainDescriptor as IOpComparison<TData>;
		IOpNumeric<TData> opNumeric = MainDescriptor as IOpNumeric<TData>;
		if (opComparison.Compare(opNumeric.Zero, hiddenBitsMask) != 0)
		{
			bool flag = false;
			ulong num = SplitSignBitAndReturnRemainingBitsAsNumber(hiddenBitsMask, out var signBitWasOn);
			if (IsSignedIntType())
			{
				flag = !signBitWasOn;
			}
			ulong num2 = num;
			int num3 = (flag ? 1 : 0);
			for (int i = 0; i < BitCount; i++)
			{
				if ((num2 & 1) == 0)
				{
					num3++;
				}
				num2 /= 2;
			}
			BitWrapper[] array = new BitWrapper[num3];
			if (flag)
			{
				array[0] = _valueAsArray[0];
			}
			int length = _valueAsArray.GetLength(0);
			int num4 = (IsSignedIntType() ? 1 : 0);
			int num5 = num3 - 1;
			for (int num6 = length - 1; num6 >= num4; num6--)
			{
				if (0 == (num & 1))
				{
					array[num5--] = _valueAsArray[num6];
				}
				num /= 2;
			}
			bitItems.ItemsSource = array;
		}
		else
		{
			bitItems.ItemsSource = _valueAsArray;
		}
	}

	private void InitializeTemplateParts()
	{
		InvalidateCoercedValue();
		OnInteractionModeChanged();
		OnPaddingChanged();
		if (_paddingListener == null)
		{
			_paddingListener = new DependencyPropertyListener((DependencyObject)(object)this, "Padding");
			_paddingListener.Changed += PaddingChanged;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static BitSwitchNumeric()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected Obj, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected Obj, but got Unknown
		BitTemplateProperty = DependencyProperty.Register("BitTemplate", typeof(DataTemplate), typeof(BitSwitchNumeric<TData>), new PropertyMetadata((object)null));
		RowCountProperty = DependencyProperty.Register("RowCount", typeof(int), typeof(BitSwitchNumeric<TData>), new PropertyMetadata((object)4, (PropertyChangedCallback)RowCountChangedShim));
		BitCountPropertyKey = DependencyProperty.Register("BitCount", typeof(int), typeof(BitSwitchNumeric<TData>), new PropertyMetadata((object)0));
		BitCountProperty = BitCountPropertyKey;
		BitLabelModeProperty = DependencyProperty.Register("BitLabelMode", typeof(BitLabelModeOption), typeof(BitSwitchNumeric<TData>), new PropertyMetadata((object)BitLabelModeOption.BitPosition, (PropertyChangedCallback)BitLabelModeChangedShim));
		CustomBitLabelsProperty = DependencyProperty.Register("CustomBitLabels", typeof(Collection<string>), typeof(BitSwitchNumeric<TData>), new PropertyMetadata((object)null, (PropertyChangedCallback)CustomBitLabelsChangedShim));
		InteractionModeProperty = DependencyProperty.Register("InteractionMode", typeof(BitSwitchInteractionModes), typeof(BitSwitchNumeric<TData>), new PropertyMetadata((object)(BitSwitchInteractionModes.ArrowKeys | BitSwitchInteractionModes.ScrollWheel | BitSwitchInteractionModes.MouseClicks), (PropertyChangedCallback)InteractionModeChangedShim));
		HiddenBitsMaskProperty = DependencyProperty.Register("HiddenBitsMask", typeof(TData), typeof(BitSwitchNumeric<TData>), new PropertyMetadata((object)default(TData), (PropertyChangedCallback)HiddenBitsMaskChangedShim));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ItemsControl bitItems = BitItems;
		DependencyObject templateChild = base.GetTemplateChild("PART_BitItems");
		_privateBackingFieldForProperty_BitItems = (ItemsControl)(object)((templateChild is ItemsControl) ? templateChild : null);
		InitializeBitItems(bitItems, BitItems);
		InitializeTemplateParts();
	}

	private static void RowCountChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BitSwitchNumeric<TData> bitSwitchNumeric = (BitSwitchNumeric<TData>)(object)d;
		if (!bitSwitchNumeric._privateBackingFieldForProperty_RowCount_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!RowCountValidate(newValue))
			{
				bitSwitchNumeric._privateBackingFieldForProperty_RowCount_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)bitSwitchNumeric).SetValue(RowCountProperty, e.OldValue);
				bitSwitchNumeric._privateBackingFieldForProperty_RowCount_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'RowCount'.", newValue);
			}
			bitSwitchNumeric.OnRowCountChanged();
		}
	}

	private static void BitLabelModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BitSwitchNumeric<TData> bitSwitchNumeric = (BitSwitchNumeric<TData>)(object)d;
		if (!bitSwitchNumeric._privateBackingFieldForProperty_BitLabelMode_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<BitLabelModeOption>(newValue))
			{
				bitSwitchNumeric._privateBackingFieldForProperty_BitLabelMode_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)bitSwitchNumeric).SetValue(BitLabelModeProperty, e.OldValue);
				bitSwitchNumeric._privateBackingFieldForProperty_BitLabelMode_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'BitLabelMode'.", newValue);
			}
			bitSwitchNumeric.OnBitLabelModeChanged();
		}
	}

	private static void CustomBitLabelsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BitSwitchNumeric<TData> bitSwitchNumeric = (BitSwitchNumeric<TData>)(object)d;
		bitSwitchNumeric.OnCustomBitLabelsChanged();
	}

	private static void InteractionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BitSwitchNumeric<TData> bitSwitchNumeric = (BitSwitchNumeric<TData>)(object)d;
		bitSwitchNumeric.OnInteractionModeChanged();
	}

	private static void HiddenBitsMaskChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BitSwitchNumeric<TData> bitSwitchNumeric = (BitSwitchNumeric<TData>)(object)d;
		bitSwitchNumeric.OnHiddenBitsMaskChanged();
	}
}
