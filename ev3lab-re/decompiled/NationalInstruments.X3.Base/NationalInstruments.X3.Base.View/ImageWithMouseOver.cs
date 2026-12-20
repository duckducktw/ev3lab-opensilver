using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace NationalInstruments.X3.Base.View;

public class ImageWithMouseOver : Control
{
	public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(ImageWithMouseOver), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceMouseOverProperty = DependencyProperty.Register("ImageSourceMouseOver", typeof(ImageSource), typeof(ImageWithMouseOver), (PropertyMetadata)null);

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

	public ImageWithMouseOver()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(ImageWithMouseOver);
		((UIElement)this).MouseEnter += ImageWithMouseOver_MouseEnter;
		((UIElement)this).MouseLeave += ImageWithMouseOver_MouseLeave;
	}

	private void ImageWithMouseOver_MouseEnter(object sender, MouseEventArgs e)
	{
		VisualStateManager.GoToState((Control)(object)this, "MouseOver", true);
	}

	private void ImageWithMouseOver_MouseLeave(object sender, MouseEventArgs e)
	{
		VisualStateManager.GoToState((Control)(object)this, "Normal", true);
	}
}
