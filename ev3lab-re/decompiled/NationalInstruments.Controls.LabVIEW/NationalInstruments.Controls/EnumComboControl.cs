using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

public class EnumComboControl : RingComboBase<int>, IEnumType
{
	public static readonly DependencyProperty EnumTypeProperty = DependencyProperty.Register("EnumType", typeof(Type), typeof(RingComboBase<int>), new PropertyMetadata((PropertyChangedCallback)EnumTypeChangedCallback));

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

	public EnumComboControl()
	{
		base.DefaultStyleKey = typeof(EnumComboControl);
	}

	private static void EnumTypeChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		EnumComboControl enumComboControl = (EnumComboControl)(object)d;
		enumComboControl.OnEnumTypeChanged((Type)e.NewValue);
	}

	public void OnEnumTypeChanged(Type newValue)
	{
		FieldInfo[] fields = newValue.GetFields(BindingFlags.Static | BindingFlags.Public);
		RingDict ringDict = new RingDict();
		int num = 0;
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			ringDict.Add(fieldInfo.Name, num);
			num++;
		}
		RingValues = ringDict;
		UpdateMenu(ringDict);
	}

	static EnumComboControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
