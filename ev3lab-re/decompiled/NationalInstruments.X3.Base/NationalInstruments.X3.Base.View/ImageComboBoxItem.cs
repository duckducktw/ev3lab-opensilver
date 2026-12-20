using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.X3.Base.View;

public class ImageComboBoxItem : ComboBoxItem
{
	public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(ImageComboBoxItem), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceMouseOverProperty = DependencyProperty.Register("ImageSourceMouseOver", typeof(ImageSource), typeof(ImageComboBoxItem), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceSelectedProperty = DependencyProperty.Register("ImageSourceSelected", typeof(ImageSource), typeof(ImageComboBoxItem), (PropertyMetadata)null);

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

	public ImageSource ImageSourceSelected
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceSelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceSelectedProperty, (object)value);
		}
	}

	public ImageComboBoxItem()
	{
		base.DefaultStyleKey = typeof(ImageComboBoxItem);
	}
}
