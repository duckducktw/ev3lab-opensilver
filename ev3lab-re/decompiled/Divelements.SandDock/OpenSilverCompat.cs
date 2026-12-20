using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandDock;

// OpenSilver makes ItemsControl items logical children of the ItemsControl
// (ItemCollection.AddOverride -> AddLogicalChild), so a control that also puts those
// items into a Panel's Children throws "Specified element is already the logical child of
// another element". Silverlight never parented items that way.
// Detach the logical parent before adding the element to a Panel.
internal static class OpenSilverCompat
{
	private static readonly MethodInfo RemoveLogicalChildMethod =
		typeof(FrameworkElement).GetMethod("RemoveLogicalChild", BindingFlags.Instance | BindingFlags.NonPublic);

	public static void DetachLogicalParent(UIElement element)
	{
		FrameworkElement fe = element as FrameworkElement;
		if (fe == null || RemoveLogicalChildMethod == null)
		{
			return;
		}
		DependencyObject parent = fe.Parent;
		if (parent != null)
		{
			RemoveLogicalChildMethod.Invoke(parent, new object[1] { element });
		}
	}

	public static void AddChild(Panel panel, UIElement element)
	{
		DetachLogicalParent(element);
		((PresentationFrameworkCollection<UIElement>)(object)panel.Children).Add(element);
	}
}
