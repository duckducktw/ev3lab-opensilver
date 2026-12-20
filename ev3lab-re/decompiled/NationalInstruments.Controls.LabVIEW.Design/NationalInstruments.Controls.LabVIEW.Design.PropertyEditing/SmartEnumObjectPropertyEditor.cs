using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class SmartEnumObjectPropertyEditor : UserControl
{
	private TextBox _textBox;

	private class SmartEnumItem
	{
		private string _name;

		private ParameterInfo[] _parameters;

		public string Name => _name;

		public ParameterInfo[] Parameters => _parameters;

		public SmartEnumItem(string name, ParameterInfo[] parameters)
		{
			_name = name;
			_parameters = parameters;
		}

		public override string ToString()
		{
			return _name;
		}
	}

	private static readonly SmartEnumItem _otherItem = new SmartEnumItem("Other...", null);

	private Collection<SmartEnumItem> _enumItems;

	private ComboBox _oldComboBox;

	private TextBox _oldTextBox;


	private bool _otherTextGotFocus;

	private bool _enumValueChanging;

	private bool _loaded;

	public static readonly DependencyProperty EnumValueProperty = DependencyProperty.Register("EnumValue", typeof(object), typeof(SmartEnumObjectPropertyEditor), new PropertyMetadata((object)null, (PropertyChangedCallback)EnumValueNameChanged));

	public static readonly DependencyProperty EnumTypeProperty = DependencyProperty.Register("EnumType", typeof(Type), typeof(SmartEnumObjectPropertyEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is SmartEnumObjectPropertyEditor smartEnumObjectPropertyEditor)
		{
			smartEnumObjectPropertyEditor.OnEnumTypeChanged((Type)e.NewValue);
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

	public SmartEnumObjectPropertyEditor()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += SmartEnumObjectPropertyEditorLoaded;
		InitializeComponent();
	}

	private static void EnumValueNameChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		SmartEnumObjectPropertyEditor smartEnumObjectPropertyEditor = (SmartEnumObjectPropertyEditor)sender;
		smartEnumObjectPropertyEditor.OnEnumValueNameChanged();
	}

	private void OnEnumValueNameChanged()
	{
		if (_loaded)
		{
			_enumValueChanging = true;
			string text = ((EnumValue != null) ? EnumValue.ToString() : string.Empty);
			string itemName = text.Split(new char[1] { ' ' })[0];
			int num = _enumItems.FindIndex((SmartEnumItem p) => p.Name == itemName);
			bool flag = num == -1;
			if (_comboBox != null)
			{
				((Selector)_comboBox).SelectedIndex = (flag ? (_enumItems.Count - 1) : num);
			}
			if (_textBox != null)
			{
				_textBox.Text = text;
				((UIElement)_textBox).Visibility = (!flag ? Visibility.Collapsed : Visibility.Visible);
			}
			_enumValueChanging = false;
		}
	}

	private void OnEnumTypeChanged(Type newValue)
	{
		_enumItems = InitializeEnumItems(newValue);
	}

	private void SmartEnumObjectPropertyEditorLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		_enumItems.GuardParam("EnumType").NotNull();
		_loaded = true;
		if (_oldComboBox != null)
		{
			((Selector)_oldComboBox).SelectionChanged -= ComboBoxSelectionChanged;
		}
		if (_oldTextBox != null)
		{
			((UIElement)_oldTextBox).GotFocus -= OtherTextGotFocus;
			((UIElement)_oldTextBox).LostFocus -= OtherTextLostFocus;
		}
		if (_comboBox != null)
		{
			((ItemsControl)_comboBox).ItemsSource = _enumItems;
		}
		OnEnumValueNameChanged();
		if (_comboBox != null)
		{
			((Selector)_comboBox).SelectionChanged += ComboBoxSelectionChanged;
		}
		if (_textBox != null)
		{
			((UIElement)_textBox).LostFocus += OtherTextLostFocus;
			((UIElement)_textBox).GotFocus += OtherTextGotFocus;
		}
		_oldTextBox = _textBox;
		_oldComboBox = _comboBox;
	}

	private void OtherTextGotFocus(object sender, RoutedEventArgs e)
	{
		_otherTextGotFocus = true;
	}

	private void OtherTextLostFocus(object sender, RoutedEventArgs e)
	{
		if (_otherTextGotFocus)
		{
			_otherTextGotFocus = false;
			if (TryConvertThisStringToValue(EnumType, _textBox.Text, out var smartEnumValue))
			{
				EnumValue = smartEnumValue;
			}
			else
			{
				_textBox.Text = EnumValue.ToString();
			}
		}
	}

	private static bool TryConvertThisStringToValue(Type type, string value, out object smartEnumValue)
	{
		object[] customAttributes = type.GetCustomAttributes(typeof(TypeConverterAttribute), inherit: true);
		object[] array = customAttributes;
		foreach (object obj in array)
		{
			TypeConverterAttribute typeConverterAttribute = obj as TypeConverterAttribute;
			if (Activator.CreateInstance(Type.GetType(typeConverterAttribute.ConverterTypeName)) is TypeConverter typeConverter && typeConverter.CanConvertFrom(typeof(string)))
			{
				object obj2 = null;
				try
				{
					obj2 = typeConverter.ConvertFrom(value);
				}
				catch (ArgumentException)
				{
					continue;
				}
				catch (NotImplementedException)
				{
					continue;
				}
				catch (FormatException)
				{
					continue;
				}
				if (obj2 != null && type.IsAssignableFrom(obj2.GetType()))
				{
					smartEnumValue = obj2;
					return true;
				}
			}
		}
		smartEnumValue = null;
		return false;
	}

	private void ComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_enumValueChanging)
		{
			return;
		}
		if (object.ReferenceEquals(((Selector)_comboBox).SelectedItem, _otherItem))
		{
			if (_textBox != null)
			{
				_textBox.Text = EnumValue.ToString();
				((UIElement)_textBox).Visibility = (Visibility)0;
				((Control)_textBox).Focus();
			}
			return;
		}
		_otherTextGotFocus = false;
		if (_textBox != null)
		{
			((UIElement)_textBox).Visibility = (Visibility)1;
		}
		if (TryConvertThisStringToValue(EnumType, ((Selector)_comboBox).SelectedItem.ToString(), out var smartEnumValue))
		{
			EnumValue = smartEnumValue;
			return;
		}
		throw new FormatException("The TypeConverter and ToString function of SmartEnum type " + EnumType.ToString() + " are not reciprocals of each other for string \"" + ((Selector)_comboBox).SelectedItem.ToString() + "\"");
	}

	private static void InitializeEnumItemsForOneClass(Type smartie, Type smartieOrDerived, Collection<SmartEnumItem> list)
	{
		PropertyInfo[] properties = smartieOrDerived.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.PropertyType.IsAssignableFrom(smartie))
			{
				SmartEnumItem item = new SmartEnumItem(propertyInfo.Name, null);
				list.Add(item);
			}
		}
	}

	private static Collection<SmartEnumItem> InitializeEnumItems(Type smartie)
	{
		Collection<SmartEnumItem> collection = new Collection<SmartEnumItem>();
		InitializeEnumItemsForOneClass(smartie, smartie, collection);
		return collection;
	}

	[DebuggerNonUserCode]
	static SmartEnumObjectPropertyEditor()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
	}
}
