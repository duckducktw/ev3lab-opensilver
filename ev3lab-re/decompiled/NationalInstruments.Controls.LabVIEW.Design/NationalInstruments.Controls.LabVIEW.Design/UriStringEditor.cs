using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using NationalInstruments.PropertyEditing.Design;

namespace NationalInstruments.Controls.LabVIEW.Design;

public partial class UriStringEditor : UserControl
{
	private DataModel<string> _textDataModel;

	public static readonly DependencyProperty UriStringProperty = DependencyProperty.Register("UriString", typeof(string), typeof(UriStringEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is UriStringEditor uriStringEditor)
		{
			uriStringEditor.OnUriStringChanged();
		}
	})));

	private string _preEditText;




	public string UriString
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(UriStringProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UriStringProperty, (object)value);
		}
	}

	public UriStringEditor()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		InitializeComponent();
		_textDataModel = new DataModel<string>();
		_textDataModel.PropertyChanged += OnDataModelValueChanged;
		Binding val = new Binding("Value");
		val.Source = _textDataModel;
		val.Mode = (BindingMode)3;
		((FrameworkElement)_editor).SetBinding(MixedTextBox.StringValueProperty, val);
	}

	private void OnDataModelValueChanged(object sender, PropertyChangedEventArgs e)
	{
		try
		{
			_textDataModel.PropertyChanged -= OnDataModelValueChanged;
			if (_textDataModel.Value != UriString)
			{
				if (!TryGetUriString(_textDataModel.Value, out var uriString))
				{
					_textDataModel.Value = UriString;
					return;
				}
				_textDataModel.Value = uriString;
				UriString = uriString;
			}
		}
		finally
		{
			_textDataModel.PropertyChanged += OnDataModelValueChanged;
		}
	}

	private static bool IsSafeScheme(string scheme)
	{
		switch (scheme)
		{
		case "http":
		case "https":
		case "mailto":
		case "mms":
			return true;
		default:
			return false;
		}
	}

	public static bool TryGetUriString(string url, out string uriString)
	{
		if (NavigationUriHelpers.TryBuildNavigationUri(url, out var uri))
		{
			uriString = uri.ToString();
			return true;
		}
		uriString = string.Empty;
		return false;
	}

	private void OnUriStringChanged()
	{
		_textDataModel.PropertyChanged -= OnDataModelValueChanged;
		_textDataModel.Value = UriString;
		_textDataModel.PropertyChanged += OnDataModelValueChanged;
	}

	private void OnEditorGotFocus(object sender, RoutedEventArgs e)
	{
		_preEditText = UriString;
	}

	private void OnEditorKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if ((int)e.Key == 8)
		{
			_editor.StringValue = _preEditText;
		}
		else if ((int)e.Key == 3)
		{
			UriString = _editor.StringValue;
			_preEditText = UriString;
		}
	}

	[DebuggerNonUserCode]
	static UriStringEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
