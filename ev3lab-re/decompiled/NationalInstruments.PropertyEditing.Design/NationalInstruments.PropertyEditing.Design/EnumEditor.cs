using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace NationalInstruments.PropertyEditing.Design;

public partial class EnumEditor : UserControl
{
	private EnumInfo _tempInfo;

	private ObservableCollection<EnumInfo> _infos;

	public static readonly DependencyProperty EnumValueProperty = DependencyProperty.Register("EnumValue", typeof(object), typeof(EnumEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is EnumEditor enumEditor)
		{
			enumEditor.HandleEnumValueChanged();
		}
	})));

	public static readonly DependencyProperty EnumTypeProperty = DependencyProperty.Register("EnumType", typeof(Type), typeof(EnumEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is EnumEditor enumEditor)
		{
			enumEditor.OnEnumTypeChanged();
		}
	})));

	public static readonly DependencyProperty MixedTextProperty = DependencyProperty.Register("MixedText", typeof(string), typeof(EnumEditor), new PropertyMetadata((object)"Mixed", (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is EnumEditor enumEditor)
		{
			enumEditor.OnMixedTextChanged();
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

	public string MixedText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(MixedTextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MixedTextProperty, (object)value);
		}
	}

	public EnumEditor()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		InitializeComponent();
		((ItemsControl)Combo).DisplayMemberPath = "Name";
		((Selector)Combo).SelectionChanged += OnSelectionChanged;
		_infos = new ObservableCollection<EnumInfo>();
		((ItemsControl)Combo).ItemsSource = _infos;
	}

	private void SetAsUndefinedItem(object value)
	{
		RemoveTempItem();
		string name = ((value == null) ? MixedText : value.ToString());
		EnumInfo enumInfo = new EnumInfo(name, value);
		_infos.Add(enumInfo);
		_tempInfo = enumInfo;
		((Selector)Combo).SelectedItem = enumInfo;
	}

	private void HandleEnumValueChanged()
	{
		RemoveTempItem();
		UpdateComboBoxValue();
	}

	private void UpdateComboBoxValue()
	{
		if (EnumValue == null || (object)EnumType == null || !Enum.IsDefined(EnumType, EnumValue))
		{
			SetAsUndefinedItem(EnumValue);
			return;
		}
		foreach (EnumInfo item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)Combo).Items)
		{
			if (item.Value != null && item.Value.Equals(EnumValue))
			{
				((Selector)Combo).SelectedItem = item;
				break;
			}
		}
	}

	private void OnEnumTypeChanged()
	{
		InitComboBox();
		UpdateComboBoxValue();
	}

	private void OnMixedTextChanged()
	{
		if (MixedText == null)
		{
			throw new ArgumentException("Mixed text cannot be null");
		}
		if (EnumValue == null)
		{
			SetAsUndefinedItem(null);
		}
	}

	private void InitComboBox()
	{
		RemoveTempItem();
		FieldInfo[] fields = EnumType.GetFields(BindingFlags.Static | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			object value = Enum.Parse(EnumType, fieldInfo.Name, ignoreCase: false);
			_infos.Add(new EnumInfo(fieldInfo.Name, Enum.ToObject(EnumType, value)));
		}
	}

	private void RemoveTempItem()
	{
		if (_tempInfo != null)
		{
			_infos.Remove(_tempInfo);
			_tempInfo = null;
		}
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)Combo).SelectedItem is EnumInfo enumInfo && !object.Equals(enumInfo.Value, EnumValue))
		{
			EnumValue = enumInfo.Value;
		}
	}

	[DebuggerNonUserCode]
	static EnumEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
	}
}
