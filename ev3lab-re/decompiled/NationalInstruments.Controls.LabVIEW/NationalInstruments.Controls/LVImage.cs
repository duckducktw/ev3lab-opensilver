using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.Controls;

[DefaultProperty("Source")]
public class LVImage : Control
{
	private Image _image;

	public static readonly DependencyProperty SourceProperty = DependencyProperty.Register("Source", typeof(string), typeof(LVImage), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is LVImage lVImage)
		{
			lVImage.OnSourceChanged();
		}
	})));

	public static readonly DependencyProperty StretchProperty = DependencyProperty.Register("Stretch", typeof(Stretch), typeof(LVImage), new PropertyMetadata((object)(Stretch)2, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is LVImage lVImage)
		{
			lVImage.OnStretchChanged();
		}
	})));

	[Category("Value")]
	public string Source
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(SourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Stretch Stretch
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Stretch)((DependencyObject)this).GetValue(StretchProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StretchProperty, (object)value);
		}
	}

	public LVImage()
	{
		base.DefaultStyleKey = typeof(LVImage);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("_image");
		_image = (Image)(object)((templateChild is Image) ? templateChild : null);
		UpdateImage();
	}

	private void OnSourceChanged()
	{
		UpdateImage();
	}

	private void UpdateImage()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		if (_image != null)
		{
			BitmapImage source = null;
			if (!string.IsNullOrEmpty(Source) && Uri.TryCreate(Source, UriKind.RelativeOrAbsolute, out Uri result))
			{
				source = new BitmapImage(result);
			}
			_image.Source = (ImageSource)(object)source;
			_image.Stretch = Stretch;
		}
	}

	private void OnStretchChanged()
	{
		UpdateImage();
	}

	static LVImage()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
	}
}
