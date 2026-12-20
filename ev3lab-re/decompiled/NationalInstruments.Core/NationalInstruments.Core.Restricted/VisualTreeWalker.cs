using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace NationalInstruments.Core.Restricted;

public static class VisualTreeWalker
{
	private static int _treeFreezeCount;

	private static Dictionary<DependencyObject, DependencyObject> _parentMap;

	public static IEnumerable<UIElement> GetElementsAtCoordinates(UIPosition position, UIElement belowParent)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (belowParent == null)
		{
			throw new ArgumentNullException("belowParent");
		}
		return VisualTreeHelper.FindElementsInHostCoordinates(position.GetPosition(UIHelpers.RootVisual), belowParent);
	}

	public static DependencyObject GetParent(DependencyObject source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		DependencyObject value = null;
		if (_parentMap != null && _parentMap.TryGetValue(source, out value))
		{
			return value;
		}
		if (source is Hyperlink)
		{
			return null;
		}
		value = VisualTreeHelper.GetParent(source);
		if (_parentMap != null)
		{
			_parentMap.Add(source, value);
		}
		return value;
	}

	public static IEnumerable<DependencyObject> GetVisualAncestors(FrameworkElement frameworkElement)
	{
		if (frameworkElement == null)
		{
			throw new ArgumentNullException("frameworkElement");
		}
		DependencyObject parent = frameworkElement.Parent;
		FrameworkElement val = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		if (val == null)
		{
			return Enumerable.Empty<DependencyObject>();
		}
		return GetVisualAncestorsAndSelf(val);
	}

	public static IEnumerable<DependencyObject> GetVisualAncestorsAndSelf(FrameworkElement frameworkElement)
	{
		if (frameworkElement == null)
		{
			throw new ArgumentNullException("frameworkElement");
		}
		FrameworkElement child = frameworkElement;
		while (child != null)
		{
			yield return (DependencyObject)(object)child;
			DependencyObject parent = GetParent((DependencyObject)(object)child);
			child = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		}
	}

	public static T FindAncestorOfType<T>(DependencyObject source) where T : DependencyObject
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		for (source = GetParent(source); source != null; source = GetParent(source))
		{
			T val = (T)(object)((source is T) ? source : null);
			if (val != null)
			{
				return val;
			}
		}
		return default;
	}

	public static T FindAncestorOrSelfOfType<T>(DependencyObject source) where T : DependencyObject
	{
		if (source is T)
		{
			return (T)(object)source;
		}
		return FindAncestorOfType<T>(source);
	}

	public static object FindUltimateAncestor(DependencyObject source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		object result = source;
		for (source = GetParent(source); source != null; source = GetParent(source))
		{
			result = source;
		}
		return result;
	}

	public static T FindAncestorOrSelfDataContextOfType<T>(FrameworkElement frameworkElement) where T : class
	{
		if (frameworkElement == null)
		{
			throw new ArgumentNullException("frameworkElement");
		}
		while (frameworkElement != null)
		{
			if (frameworkElement.DataContext is T result)
			{
				return result;
			}
			DependencyObject parent = GetParent((DependencyObject)(object)frameworkElement);
			frameworkElement = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		}
		return null;
	}

	public static T FindVisualChild<T>(DependencyObject source) where T : DependencyObject
	{
		return FindVisualChildren<T>(source, null).FirstOrDefault();
	}

	public static T FindVisualChild<T>(DependencyObject source, Func<T, bool> filter) where T : DependencyObject
	{
		return FindVisualChildren(source, filter).FirstOrDefault();
	}

	public static IEnumerable<T> FindVisualChildren<T>(DependencyObject source) where T : DependencyObject
	{
		return FindVisualChildren<T>(source, null);
	}

	public static IEnumerable<T> FindVisualChildren<T>(DependencyObject source, Func<T, bool> filter) where T : DependencyObject
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (VisualTreeHelper.GetChildrenCount(source) == 0)
		{
			Control val = (Control)(object)((source is Control) ? source : null);
			if (val != null)
			{
				val.ApplyTemplate();
			}
		}
		int visualChildCount = VisualTreeHelper.GetChildrenCount(source);
		for (int i = 0; i < visualChildCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(source, i);
			T target = (T)(object)((child is T) ? child : null);
			if (target != null && (filter == null || filter(target)))
			{
				yield return target;
			}
			foreach (T item in FindVisualChildren(child, filter))
			{
				yield return item;
			}
		}
	}

	public static IDisposable VisualTreeIsFrozen()
	{
		if (_treeFreezeCount++ == 0)
		{
			_parentMap = new Dictionary<DependencyObject, DependencyObject>();
		}
		return new VisualTreeFreezeLock();
	}

	internal static void VisualTreeIsNotFrozen()
	{
		if (--_treeFreezeCount == 0)
		{
			_parentMap = null;
		}
	}
}
