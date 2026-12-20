using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.Controls;

namespace NationalInstruments.PropertyEditing.Design;

[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flags", Justification = "TODO")]
public partial class FlagsEnumEditor : UserControl
{
	private int _maxValue;

	private bool _updatingFromEnum;

	private bool _updatingFromNoneCheckbox;

	public static readonly DependencyProperty EnumValueProperty = DependencyProperty.Register("EnumValue", typeof(object), typeof(FlagsEnumEditor), new PropertyMetadata((PropertyChangedCallback)OnEnumValueChanged));

	public static readonly DependencyProperty EnumTypeProperty = DependencyProperty.Register("EnumType", typeof(Type), typeof(FlagsEnumEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is FlagsEnumEditor flagsEnumEditor)
		{
			flagsEnumEditor.OnEnumTypeChanged();
		}
	})));







	public object EnumValue
	{
		get
		{
			return ((DependencyObject)this).GetValue(EnumValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EnumValueProperty, value);
		}
	}

	public Type EnumType
	{
		get
		{
			return (Type)((DependencyObject)this).GetValue(EnumTypeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EnumTypeProperty, (object)value);
		}
	}

	public FlagsEnumEditor()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		InitializeComponent();
		Bits.ValueChanged += BitsValueChanged;
		((ToggleButton)NoneCheckBox).Checked += NoneCheckBoxChecked;
		((ToggleButton)NoneCheckBox).Unchecked += NoneCheckBoxUnchecked;
	}

	private void UpdateEnumValueFromBits()
	{
		object enumValue = Enum.ToObject(EnumType, (object)Bits.Value);
		EnumValue = enumValue;
	}

	private static void OnEnumValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		FlagsEnumEditor flagsEnumEditor = (FlagsEnumEditor)(object)sender;
		flagsEnumEditor.UpdateBitsValueFromEnum();
	}

	private void OnEnumTypeChanged()
	{
		InitBitSwitch();
		UpdateBitsValueFromEnum();
	}

	private void InitBitSwitch()
	{
		FieldInfo[] fields = EnumType.GetFields(BindingFlags.Static | BindingFlags.Public);
		_maxValue = 0;
		int num = 32;
		Collection<string> collection = new Collection<string>();
		object content = "None";
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			object value = Enum.Parse(EnumType, fieldInfo.Name, ignoreCase: false);
			object obj = Enum.ToObject(EnumType, value);
			int num2 = (int)obj;
			_maxValue |= num2;
			if (num2 != 0)
			{
				collection.Add(fieldInfo.Name);
				num--;
			}
			else
			{
				content = fieldInfo.Name;
			}
		}
		((ContentControl)NoneCheckBox).Content = content;
		Bits.HiddenBitsMask = ~_maxValue;
		Bits.Range = new Range<int>(0, Math.Max(1, _maxValue));
		((Control)Bits).IsEnabled = _maxValue != 0;
		((Control)NoneCheckBox).IsEnabled = ((Control)Bits).IsEnabled;
		Bits.CustomBitLabels = collection;
		BitsNull.HiddenBitsMask = Bits.HiddenBitsMask;
		BitsNull.Range = Bits.Range;
		((Control)BitsNull).IsEnabled = ((Control)Bits).IsEnabled;
		BitsNull.BitLabelMode = BitLabelModeOption.None;
	}

	private void UpdateBitsValueFromEnum()
	{
		if (_updatingFromNoneCheckbox || (object)EnumType == null)
		{
			return;
		}
		_updatingFromEnum = true;
		UpdateNullDisplayVisibility();
		if (EnumValue != null)
		{
			int num = 0;
			try
			{
				num = (int)EnumValue;
				num &= _maxValue;
			}
			catch (InvalidCastException)
			{
			}
			Bits.Value = num;
			((ToggleButton)NoneCheckBox).IsChecked = num == 0;
		}
		_updatingFromEnum = false;
	}

	private void UpdateNullDisplayVisibility()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Visibility visibility = (EnumValue != null ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)BitsNull).Visibility = visibility;
		((UIElement)NoneCheckBoxNull).Visibility = visibility;
	}

	private void BitsValueChanged(object sender, ValueChangedEventArgs<int> e)
	{
		if (!_updatingFromEnum)
		{
			UpdateEnumValueFromBits();
			((ToggleButton)NoneCheckBox).IsChecked = Bits.Value == 0;
			UpdateNullDisplayVisibility();
		}
	}

	private void NoneCheckBoxChecked(object sender, RoutedEventArgs e)
	{
		if (!_updatingFromEnum)
		{
			Bits.Value = 0;
			UpdateEnumValueDirectlyIfNull();
			UpdateNullDisplayVisibility();
		}
	}

	private void NoneCheckBoxUnchecked(object sender, RoutedEventArgs e)
	{
		if (!_updatingFromEnum)
		{
			Bits.Value = _maxValue;
			UpdateEnumValueDirectlyIfNull();
			UpdateNullDisplayVisibility();
		}
	}

	private void UpdateEnumValueDirectlyIfNull()
	{
		if (EnumValue == null)
		{
			_updatingFromNoneCheckbox = true;
			UpdateEnumValueFromBits();
			_updatingFromNoneCheckbox = false;
		}
	}

	[DebuggerNonUserCode]
	static FlagsEnumEditor()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
	}
}
