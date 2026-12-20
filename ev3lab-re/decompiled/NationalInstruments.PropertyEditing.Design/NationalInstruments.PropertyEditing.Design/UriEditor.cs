using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace NationalInstruments.PropertyEditing.Design;

public partial class UriEditor : UserControl
{
	private readonly DataModel<string> _displayText;

	public static readonly DependencyProperty UriValueProperty = DependencyProperty.Register("UriValue", typeof(Uri), typeof(UriEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is UriEditor uriEditor)
		{
			uriEditor.HandleValueChanged();
		}
	})));

	public static readonly DependencyProperty MixedTextProperty = DependencyProperty.Register("MixedText", typeof(string), typeof(UriEditor), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is UriEditor uriEditor)
		{
			uriEditor.HandleMixedTextChanged();
		}
	})));



	public Uri UriValue
	{
		get
		{
			return (Uri)((DependencyObject)this).GetValue(UriValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UriValueProperty, (object)value);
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

	public UriEditor()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		InitializeComponent();
		_displayText = new DataModel<string>();
		_displayText.PropertyChanged += OnDisplayTextChanged;
		Binding val = new Binding("Value");
		val.Source = _displayText;
		val.Mode = (BindingMode)3;
		((FrameworkElement)_UriValue).SetBinding(MixedTextBox.StringValueProperty, val);
	}

	private void OnDisplayTextChanged(object sender, PropertyChangedEventArgs e)
	{
		if (_displayText.Value != UriValueToString())
		{
			Uri result;
			if (string.IsNullOrEmpty(_displayText.Value))
			{
				UriValue = null;
			}
			else if (Uri.TryCreate(_displayText.Value, UriKind.Absolute, out result))
			{
				UriValue = result;
			}
			else
			{
				UpdateStringDisplayFromValue();
			}
		}
	}

	public void HandleValueChanged()
	{
		UpdateStringDisplayFromValue();
	}

	private void UpdateStringDisplayFromValue()
	{
		_UriValue.StringValue = UriValueToString();
	}

	private string UriValueToString()
	{
		if (UriValue == null)
		{
			return string.Empty;
		}
		return UriValue.AbsoluteUri;
	}

	private void HandleMixedTextChanged()
	{
		_UriValue.MixedText = MixedText;
	}

	[DebuggerNonUserCode]
	static UriEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
	}
}
