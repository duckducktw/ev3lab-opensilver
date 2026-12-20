using System.Windows;
using System.Windows.Media;

namespace Expression.Samples.Interactivity;

public static class Helpers
{
	public static bool IsLoaded(this FrameworkElement element)
	{
		UIElement rootVisual = Application.Current.RootVisual;
		DependencyObject parent = element.Parent;
		if (parent == null)
		{
			parent = VisualTreeHelper.GetParent((DependencyObject)(object)element);
		}
		if (parent == null)
		{
			if (rootVisual != null)
			{
				return (object)element == rootVisual;
			}
			return false;
		}
		return true;
	}
}
