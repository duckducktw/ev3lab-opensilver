using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Microsoft.Silverlight.Testing.Controls;

public static class VisualTreeExtensions
{
	public static IEnumerable<DependencyObject> GetVisualAncestors(this DependencyObject element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return GetVisualAncestorsAndSelfIterator(element).Skip(1);
	}

	public static IEnumerable<DependencyObject> GetVisualAncestorsAndSelf(this DependencyObject element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return GetVisualAncestorsAndSelfIterator(element);
	}

	private static IEnumerable<DependencyObject> GetVisualAncestorsAndSelfIterator(DependencyObject element)
	{
		for (DependencyObject obj = element; obj != null; obj = VisualTreeHelper.GetParent(obj))
		{
			yield return obj;
		}
	}

	public static IEnumerable<DependencyObject> GetVisualChildren(this DependencyObject element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return element.GetVisualChildrenAndSelfIterator().Skip(1);
	}

	public static IEnumerable<DependencyObject> GetVisualChildrenAndSelf(this DependencyObject element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return element.GetVisualChildrenAndSelfIterator();
	}

	private static IEnumerable<DependencyObject> GetVisualChildrenAndSelfIterator(this DependencyObject element)
	{
		yield return element;
		int count = VisualTreeHelper.GetChildrenCount(element);
		for (int i = 0; i < count; i++)
		{
			yield return VisualTreeHelper.GetChild(element, i);
		}
	}

	public static IEnumerable<DependencyObject> GetVisualDescendants(this DependencyObject element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return GetVisualDescendantsAndSelfIterator(element).Skip(1);
	}

	public static IEnumerable<DependencyObject> GetVisualDescendantsAndSelf(this DependencyObject element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return GetVisualDescendantsAndSelfIterator(element);
	}

	private static IEnumerable<DependencyObject> GetVisualDescendantsAndSelfIterator(DependencyObject element)
	{
		Queue<DependencyObject> remaining = new Queue<DependencyObject>();
		remaining.Enqueue(element);
		while (remaining.Count > 0)
		{
			DependencyObject obj = remaining.Dequeue();
			yield return obj;
			foreach (DependencyObject visualChild in obj.GetVisualChildren())
			{
				remaining.Enqueue(visualChild);
			}
		}
	}

	public static IEnumerable<DependencyObject> GetVisualSiblings(this DependencyObject element)
	{
		return from p in element.GetVisualSiblingsAndSelf()
			where p != element
			select p;
	}

	public static IEnumerable<DependencyObject> GetVisualSiblingsAndSelf(this DependencyObject element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		DependencyObject parent = VisualTreeHelper.GetParent(element);
		if (parent != null)
		{
			return parent.GetVisualChildren();
		}
		return Enumerable.Empty<DependencyObject>();
	}

	public static Rect? GetBoundsRelativeTo(this FrameworkElement element, UIElement otherElement)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		if (otherElement == null)
		{
			throw new ArgumentNullException("otherElement");
		}
		try
		{
			GeneralTransform val = ((UIElement)element).TransformToVisual(otherElement);
			Point val2 = default;
			Point val3 = default;
			if (val != null && val.TryTransform(default(Point), out val2) && val.TryTransform(new Point(element.ActualWidth, element.ActualHeight), out val3))
			{
				return new Rect(val2, val3);
			}
		}
		catch (ArgumentException)
		{
		}
		return null;
	}

	public static void InvokeOnLayoutUpdated(this FrameworkElement element, Action action)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		EventHandler handler = null;
		handler = (object s, EventArgs e) =>
		{
			element.LayoutUpdated -= handler;
			action();
		};
		element.LayoutUpdated += handler;
	}

	internal static IEnumerable<FrameworkElement> GetLogicalChildren(this FrameworkElement parent)
	{
		Popup popup = (Popup)(object)((parent is Popup) ? parent : null);
		if (popup != null)
		{
			UIElement child = popup.Child;
			FrameworkElement popupChild = (FrameworkElement)(object)((child is FrameworkElement) ? child : null);
			if (popupChild != null)
			{
				yield return popupChild;
			}
		}
		ItemsControl itemsControl = (ItemsControl)(object)((parent is ItemsControl) ? parent : null);
		if (itemsControl != null)
		{
			foreach (FrameworkElement item in (from index in Enumerable.Range(0, ((PresentationFrameworkCollection<object>)(object)itemsControl.Items).Count)
				select itemsControl.ItemContainerGenerator.ContainerFromIndex(index)).OfType<FrameworkElement>())
			{
				yield return item;
			}
		}
		_ = parent.Name;
		Queue<FrameworkElement> queue = new Queue<FrameworkElement>(((DependencyObject)(object)parent).GetVisualChildren().OfType<FrameworkElement>());
		while (queue.Count > 0)
		{
			FrameworkElement element = queue.Dequeue();
			if ((object)element.Parent == parent || element is UserControl)
			{
				yield return element;
				continue;
			}
			foreach (FrameworkElement item2 in ((DependencyObject)(object)element).GetVisualChildren().OfType<FrameworkElement>())
			{
				queue.Enqueue(item2);
			}
		}
	}

	internal static IEnumerable<FrameworkElement> GetLogicalDescendents(this FrameworkElement parent)
	{
		return FunctionalProgramming.TraverseBreadthFirst(parent, (FrameworkElement node) => node.GetLogicalChildren(), (FrameworkElement node) => true);
	}
}
