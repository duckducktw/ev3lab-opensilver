using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

[TemplatePart(Name = "TextEditor", Type = typeof(TextBox))]
public class NumericEditor : Control
{
	private TextBox _textBox;

	private string _oldTextValue;

	public static readonly DependencyProperty MixedTextProperty = DependencyProperty.Register("MixedText", typeof(string), typeof(NumericEditor), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is NumericEditor numericEditor)
		{
			numericEditor.HandleMixedTextChanged();
		}
	})));

	public static readonly DependencyProperty NumericTypeProperty = DependencyProperty.Register("NumericType", typeof(Type), typeof(NumericEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is NumericEditor numericEditor)
		{
			numericEditor.OnNumericTypeChanged();
		}
	})));

	public static readonly DependencyProperty NumericValueProperty = DependencyProperty.Register("NumericValue", typeof(object), typeof(NumericEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is NumericEditor numericEditor)
		{
			numericEditor.OnNumericValueChanged();
		}
	})));

	private Type _internalType;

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

	[TypeConverter(typeof(NumericTypeConverter))]
	public Type NumericType
	{
		get
		{
			return (Type)((DependencyObject)this).GetValue(NumericTypeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(NumericTypeProperty, (object)value);
		}
	}

	public object NumericValue
	{
		get
		{
			return ((DependencyObject)this).GetValue(NumericValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(NumericValueProperty, value);
		}
	}

	private Type InternalType
	{
		get
		{
			return _internalType;
		}
		set
		{
			if ((object)_internalType == null || (object)_internalType == value)
			{
				if (!SupportsType(value))
				{
					throw new ArgumentException("Unsupported datatype");
				}
				if ((object)_internalType != value)
				{
					_internalType = value;
					InitTextBox();
				}
			}
		}
	}

	public NumericEditor()
	{
		base.DefaultStyleKey = typeof(NumericEditor);
	}

	private void HandleMixedTextChanged()
	{
		if (MixedText == null)
		{
			throw new ArgumentException("MixedText cannot be null");
		}
		if (NumericValue == null)
		{
			UpdateTextBoxFromValue();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public static bool SupportsType(Type t)
	{
		if (!t.Equals(typeof(char)) && !t.Equals(typeof(byte)) && !t.Equals(typeof(short)) && !t.Equals(typeof(ushort)) && !t.Equals(typeof(int)) && !t.Equals(typeof(uint)) && !t.Equals(typeof(float)) && !t.Equals(typeof(double)) && !t.Equals(typeof(decimal)) && !t.Equals(typeof(ulong)))
		{
			return t.Equals(typeof(long));
		}
		return true;
	}

	private void OnNumericTypeChanged()
	{
		if ((object)NumericType == null)
		{
			throw new ArgumentException("NumericType cannot be null");
		}
		InternalType = NumericType;
	}

	private void OnNumericValueChanged()
	{
		if (NumericValue == null)
		{
			UpdateTextBoxFromValue();
			return;
		}
		InternalType = NumericValue.GetType();
		UpdateTextBoxFromValue();
	}

	[Todo("steveno, chamons", "Determine if we should be using 'current culture' or invariant for convVal.ToType() call.")]
	private void UpdateTextBoxFromValue()
	{
		if (_textBox != null)
		{
			if (NumericValue == null)
			{
				_textBox.Text = MixedText;
			}
			else if (NumericValue is IConvertible)
			{
				_textBox.Text = ((IConvertible)NumericValue).ToString(null);
			}
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("TextEditor");
		_textBox = (TextBox)(object)((templateChild is TextBox) ? templateChild : null);
		InitTextBox();
		UpdateTextBoxFromValue();
	}

	private void InitTextBox()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		if (_textBox != null)
		{
			if ((object)InternalType != null)
			{
				((Control)_textBox).IsEnabled = true;
				((UIElement)_textBox).LostFocus += OnEditorLostFocus;
				((UIElement)_textBox).GotFocus += OnEditorGotFocus;
			}
			else
			{
				((Control)_textBox).IsEnabled = false;
			}
		}
	}

	private void OnEditorGotFocus(object sender, RoutedEventArgs e)
	{
		_oldTextValue = _textBox.Text;
		if (NumericValue == null)
		{
			_textBox.Select(0, _textBox.Text.Length);
		}
	}

	[Todo("steveno, chamons", "Determine if we should be using 'current culture' or invariant for convVal.ToType() call.")]
	private void OnEditorLostFocus(object sender, RoutedEventArgs e)
	{
		if (!(_oldTextValue != _textBox.Text))
		{
			return;
		}
		try
		{
			IConvertible text = _textBox.Text;
			object obj = text.ToType(InternalType, null);
			if (!object.Equals(NumericValue, obj))
			{
				NumericValue = obj;
			}
		}
		catch (Exception ex)
		{
			_textBox.Text = _oldTextValue;
			if (!(ex is FormatException) && !(ex is OverflowException))
			{
				throw;
			}
		}
	}

	static NumericEditor()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
	}
}
