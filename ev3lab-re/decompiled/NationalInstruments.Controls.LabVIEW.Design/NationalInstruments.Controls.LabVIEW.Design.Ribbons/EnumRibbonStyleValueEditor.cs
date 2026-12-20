using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class EnumRibbonStyleValueEditor : IRibbonStyleValueEditor
{
	private const string MixedValue = "---";

	private Type _type;

	private StyleRibbonGroup _owner;

	private ComboBox _valueComboBox;

	public string DataTemplateName => "EnumValueTemplate";

	public object Value
	{
		get
		{
			int num = 0;
			string text = (string)((Selector)_valueComboBox).SelectedItem;
			FieldInfo[] fields = _type.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (text == AddSpaces(fieldInfo.Name))
				{
					num = (int)fieldInfo.GetValue(_type);
					break;
				}
			}
			return num;
		}
		set
		{
			string name = Enum.GetName(_type, value);
			for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_valueComboBox).Items).Count; i++)
			{
				if (string.CompareOrdinal((string)((PresentationFrameworkCollection<object>)(object)((ItemsControl)_valueComboBox).Items)[i], AddSpaces(name)) == 0)
				{
					((Selector)_valueComboBox).SelectedIndex = i;
					break;
				}
			}
		}
	}

	public EnumRibbonStyleValueEditor(StyleRibbonGroup owner, Type t)
	{
		_owner = owner;
		_type = t;
	}

	private string AddSpaces(string name)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int length = name.Length;
		for (int i = 0; i < length; i++)
		{
			if (i != 0 && i < length - 1 && char.IsUpper(name[i]) && !char.IsUpper(name[i + 1]))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(name[i]);
		}
		return stringBuilder.ToString();
	}

	public void Initialize(FrameworkElement f)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		_valueComboBox = (ComboBox)f.FindName("_valueDropDown");
		((Selector)_valueComboBox).SelectionChanged += DropDownSelectionChanged;
		foreach (string fieldName in GetFieldNames())
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_valueComboBox).Items).Add((object)AddSpaces(fieldName));
		}
	}

	protected virtual IEnumerable<string> GetFieldNames()
	{
		return from field in _type.GetFields(BindingFlags.Static | BindingFlags.Public)
			select field.Name;
	}

	public void Cleanup()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		((Selector)_valueComboBox).SelectionChanged -= DropDownSelectionChanged;
	}

	private void DropDownSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count <= 0)
		{
			return;
		}
		string text = (string)e.AddedItems[0];
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)_valueComboBox).Items).Contains((object)"---") && text != "---")
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_valueComboBox).Items).Remove((object)"---");
		}
		FieldInfo[] fields = _type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (string.CompareOrdinal(text, AddSpaces(fieldInfo.Name)) == 0)
			{
				object value = fieldInfo.GetValue(_type);
				_owner.SetValue(this, value);
				break;
			}
		}
	}

	public void SetMixed()
	{
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_valueComboBox).Items).Add((object)"---");
		((Selector)_valueComboBox).SelectedIndex = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_valueComboBox).Items).Count - 1;
	}
}
