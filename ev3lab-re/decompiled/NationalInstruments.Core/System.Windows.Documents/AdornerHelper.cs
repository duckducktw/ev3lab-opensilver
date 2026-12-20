using NationalInstruments.Core.Restricted;

namespace System.Windows.Documents;

public static class AdornerHelper
{
	public static AdornerDecorator GetAdornerDecorator(UIElement visual)
	{
		DependencyObject val = (DependencyObject)(object)visual;
		AdornerDecorator adornerDecorator = val as AdornerDecorator;
		while (adornerDecorator == null && val != null)
		{
			val = VisualTreeWalker.GetParent(val);
			adornerDecorator = val as AdornerDecorator;
		}
		return adornerDecorator;
	}

	public static AdornerDecorator GetDecorator(this Adorner adorner)
	{
		return GetAdornerDecorator((UIElement)(object)adorner);
	}
}
