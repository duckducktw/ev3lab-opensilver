using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Divelements.SandRibbon;

[TemplateVisualState(GroupName = "ImageState", Name = "Image")]
[TemplateVisualState(GroupName = "ImageState", Name = "NoImage")]
public class ComboBoxItem : System.Windows.Controls.ComboBoxItem
{
	public static readonly DependencyProperty ImageProperty;

	public ImageSource Image
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageProperty, (object)value);
		}
	}

	static ComboBoxItem()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		ImageProperty = DependencyProperty.Register("Image", typeof(ImageSource), typeof(ComboBoxItem), new PropertyMetadata((object)null, (PropertyChangedCallback)xa339a7c089e7917d));
	}

	public ComboBoxItem()
	{
		base.DefaultStyleKey = typeof(ComboBoxItem);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		x3f9b2b3ce85e6742();
	}

	private void x3f9b2b3ce85e6742()
	{
		if (Image != null)
		{
			VisualStateManager.GoToState((Control)(object)this, "Image", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "NoImage", false);
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		xcfcafcd1e90e85ff.x9834ddb0e0bd5996.xc41542615cddb5dc();
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		base.OnMouseEnter(e);
		if (((FrameworkElement)this).Parent is ComboBox x4bbc2c453c)
		{
			xcfcafcd1e90e85ff.x9834ddb0e0bd5996.xf69dc13caec6ec0f((UIElement)(object)x4bbc2c453c, this);
		}
	}

	private static void xa339a7c089e7917d(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ComboBoxItem comboBoxItem = (ComboBoxItem)(object)x4bbc2c453c470189;
		comboBoxItem.x3f9b2b3ce85e6742();
	}
}
