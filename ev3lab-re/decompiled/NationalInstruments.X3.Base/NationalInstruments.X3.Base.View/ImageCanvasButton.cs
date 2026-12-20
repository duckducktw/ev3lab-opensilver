using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.X3.Base.View;

public class ImageCanvasButton : CanvasButton
{
	public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(ImageCanvasButton), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourcePressedProperty = DependencyProperty.Register("ImageSourcePressed", typeof(ImageSource), typeof(ImageCanvasButton), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceMouseOverProperty = DependencyProperty.Register("ImageSourceMouseOver", typeof(ImageSource), typeof(ImageCanvasButton), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceDisabledProperty = DependencyProperty.Register("ImageSourceDisabled", typeof(ImageSource), typeof(ImageCanvasButton), (PropertyMetadata)null);

	public ImageSource ImageSource
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceProperty, (object)value);
		}
	}

	public ImageSource ImageSourcePressed
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourcePressedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourcePressedProperty, (object)value);
		}
	}

	public ImageSource ImageSourceMouseOver
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceMouseOverProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceMouseOverProperty, (object)value);
		}
	}

	public ImageSource ImageSourceDisabled
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceDisabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceDisabledProperty, (object)value);
		}
	}

	public ImageCanvasButton()
	{
		base.DefaultStyleKey = typeof(ImageCanvasButton);
	}
}
