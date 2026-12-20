using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Microsoft.Silverlight.Testing.Client;

internal static class VisualStates
{
	public static FrameworkElement GetImplementationRoot(DependencyObject dependencyObject)
	{
		if (1 != VisualTreeHelper.GetChildrenCount(dependencyObject))
		{
			return null;
		}
		DependencyObject child = VisualTreeHelper.GetChild(dependencyObject, 0);
		return (FrameworkElement)(object)((child is FrameworkElement) ? child : null);
	}

	public static VisualStateGroup TryGetVisualStateGroup(DependencyObject dependencyObject, string groupName)
	{
		FrameworkElement implementationRoot = GetImplementationRoot(dependencyObject);
		if (implementationRoot == null)
		{
			return null;
		}
		return (from @group in VisualStateManager.GetVisualStateGroups(implementationRoot).OfType<VisualStateGroup>()
			where string.CompareOrdinal(groupName, @group.Name) == 0
			select @group).FirstOrDefault();
	}
}
