using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace NationalInstruments.PropertyEditing.Design;

[TemplatePart(Name = "PART_TextBox", Type = typeof(MixedExtendedTextBox))]
public class MixedTextBox : Control
{
	private const string TextBoxName = "PART_TextBox";

	private readonly DataModel<string> _stringData;

	public static readonly DependencyProperty IsMixedProperty = DependencyProperty.Register("IsMixed", typeof(bool), typeof(MixedTextBox), new PropertyMetadata((object)false));

	public static readonly DependencyProperty MixedTextProperty = DependencyProperty.Register("MixedText", typeof(string), typeof(MixedTextBox), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty StringValueProperty = DependencyProperty.Register("StringValue", typeof(string), typeof(MixedTextBox), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is MixedTextBox mixedTextBox)
		{
			mixedTextBox.OnStringValueChanged();
		}
	})));

	private MixedExtendedTextBox _textBox;

	public bool IsMixed
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsMixedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsMixedProperty, (object)value);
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

	public string StringValue
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(StringValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StringValueProperty, (object)value);
		}
	}

	public MixedTextBox()
	{
		base.DefaultStyleKey = typeof(MixedTextBox);
		_stringData = new DataModel<string>();
		_stringData.PropertyChanged += OnStringDataChanged;
	}

	private void OnStringDataChanged(object sender, PropertyChangedEventArgs e)
	{
		if (_stringData.Value != StringValue)
		{
			StringValue = _stringData.Value;
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_textBox = base.GetTemplateChild("PART_TextBox") as MixedExtendedTextBox;
		if (_textBox != null)
		{
			Binding val = new Binding("Value");
			val.Source = _stringData;
			val.Mode = (BindingMode)3;
			val.Converter = (IValueConverter)(object)new ValueToStringDisplayConverter();
			((FrameworkElement)_textBox).SetBinding(TextBox.TextProperty, val);
		}
	}

	private void OnStringValueChanged()
	{
		_stringData.Value = StringValue;
	}

	static MixedTextBox()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
	}
}
