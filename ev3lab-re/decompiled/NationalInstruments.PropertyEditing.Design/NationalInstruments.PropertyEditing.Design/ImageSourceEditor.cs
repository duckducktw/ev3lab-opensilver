using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Browser;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace NationalInstruments.PropertyEditing.Design;

public partial class ImageSourceEditor : UserControl
{
	private readonly DataModel<string> _stringValue;

	public static readonly DependencyProperty ImageSourceValueProperty = DependencyProperty.Register("ImageSourceValue", typeof(BitmapImage), typeof(ImageSourceEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is ImageSourceEditor imageSourceEditor)
		{
			imageSourceEditor.HandleValueChanged();
		}
	})));

	public static readonly DependencyProperty MixedTextProperty = DependencyProperty.Register("MixedText", typeof(string), typeof(ImageSourceEditor), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is ImageSourceEditor imageSourceEditor)
		{
			imageSourceEditor.HandleMixedTextChanged();
		}
	})));



	public BitmapImage ImageSourceValue
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (BitmapImage)((DependencyObject)this).GetValue(ImageSourceValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceValueProperty, (object)value);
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

	public ImageSourceEditor()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		InitializeComponent();
		_stringValue = new DataModel<string>();
		_stringValue.PropertyChanged += OnStringValueChanged;
		Binding val = new Binding("Value");
		val.Source = _stringValue;
		val.Mode = (BindingMode)3;
		((FrameworkElement)_ImageSourceValue).SetBinding(MixedTextBox.StringValueProperty, val);
	}

	private void OnStringValueChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		if (!(_stringValue.Value != ImageSourceAsString()))
		{
			return;
		}
		Uri result;
		if (string.IsNullOrEmpty(_stringValue.Value))
		{
			ImageSourceValue = new BitmapImage(new Uri((string)((FrameworkElement)this).Resources[(object)"defaultImage"], UriKind.RelativeOrAbsolute));
		}
		else if (Uri.TryCreate(_stringValue.Value, UriKind.Absolute, out result))
		{
			if (result.Scheme == "file")
			{
				UpdateTextEditorFromImageSourceValue();
			}
			else
			{
				ImageSourceValue = new BitmapImage(result);
			}
		}
		else
		{
			UpdateTextEditorFromImageSourceValue();
		}
	}

	private void UpdateTextEditorFromImageSourceValue()
	{
		_stringValue.Value = ImageSourceAsString();
	}

	private void HandleValueChanged()
	{
		UpdateTextEditorFromImageSourceValue();
	}

	private string ImageSourceAsString()
	{
		if (ImageSourceValue == null)
		{
			return string.Empty;
		}
		if (ImageSourceValue.UriSource.OriginalString == (string)((FrameworkElement)this).Resources[(object)"defaultImage"])
		{
			return string.Empty;
		}
		return ImageSourceValue.UriSource.OriginalString;
	}

	private void HandleMixedTextChanged()
	{
		_ImageSourceValue.MixedText = MixedText;
	}

	private void OnFileBrowse(object sender, RoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		OpenFileDialog val = new OpenFileDialog();
		val.Filter = (string)((FrameworkElement)this).Resources[(object)"fileType"] + "(*.BMP;*.JPG;*.GIF;*.PNG)|*.BMP;*.JPG;*.GIF;*.PNG";
		if (val.ShowDialog() != false)
		{
			Stream stream = val.File.OpenRead();
			BitmapImage val2 = new BitmapImage();
			((BitmapSource)val2).SetSource(stream);
			val2.UriSource = new Uri(val.File.Name, UriKind.RelativeOrAbsolute);
			ImageSourceValue = val2;
			stream.Close();
		}
	}

	private void OnWebBrowse(object sender, RoutedEventArgs e)
	{
		Uri result = null;
		if (Uri.TryCreate("about:blank", UriKind.Absolute, out result))
		{
			HtmlPage.Window.Navigate(result, "_blank");
		}
	}

	[DebuggerNonUserCode]
	static ImageSourceEditor()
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
