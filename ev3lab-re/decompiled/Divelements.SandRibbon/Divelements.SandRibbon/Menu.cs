using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandRibbon;

public class Menu : ItemsControl
{
	public static readonly DependencyProperty SeparatorStyleProperty;

	public Style SeparatorStyle
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Style)((DependencyObject)this).GetValue(SeparatorStyleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SeparatorStyleProperty, (object)value);
		}
	}

	static Menu()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		SeparatorStyleProperty = DependencyProperty.Register("SeparatorStyle", typeof(Style), typeof(Menu), new PropertyMetadata((PropertyChangedCallback)null));
	}

	public Menu()
	{
		base.DefaultStyleKey = typeof(Menu);
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		if (!(item is MenuItem))
		{
			return item is Separator;
		}
		return true;
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return (DependencyObject)(object)new MenuItem();
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		base.PrepareContainerForItemOverride(element, item);
		if (element is Separator separator && ((FrameworkElement)separator).Style == null)
		{
			((FrameworkElement)separator).Style = SeparatorStyle;
		}
	}
}
