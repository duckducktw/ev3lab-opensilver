using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandRibbon;

public class ApplicationPopup : RibbonPopup
{
	public static readonly DependencyProperty ContentProperty;

	private ContentPresenter xdb486b191df25082;

	public object Content
	{
		get
		{
			return ((DependencyObject)this).GetValue(ContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ContentProperty, value);
		}
	}

	static ApplicationPopup()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		ContentProperty = DependencyProperty.Register("Content", typeof(object), typeof(ApplicationPopup), new PropertyMetadata((object)null, (PropertyChangedCallback)x6e19dd8e70d119ff));
	}

	public ApplicationPopup()
	{
		base.DefaultStyleKey = typeof(ApplicationPopup);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (xdb486b191df25082 != null)
		{
			xdb486b191df25082.Content = null;
		}
		DependencyObject templateChild = base.GetTemplateChild("ContentPresenter");
		xdb486b191df25082 = (ContentPresenter)(object)((templateChild is ContentPresenter) ? templateChild : null);
		if (xdb486b191df25082 != null)
		{
			xdb486b191df25082.Content = Content;
		}
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		base.PrepareContainerForItemOverride(element, item);
		if (element is MenuItem menuItem)
		{
			((Control)menuItem).Padding = new Thickness(5.0);
		}
	}

	internal UIElement xce2b5066893d7744()
	{
		return (UIElement)(object)xdb486b191df25082;
	}

	private static void x6e19dd8e70d119ff(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ApplicationPopup applicationPopup = (ApplicationPopup)(object)x4bbc2c453c470189;
		if (applicationPopup.xdb486b191df25082 != null)
		{
			applicationPopup.xdb486b191df25082.Content = applicationPopup.Content;
		}
	}
}
