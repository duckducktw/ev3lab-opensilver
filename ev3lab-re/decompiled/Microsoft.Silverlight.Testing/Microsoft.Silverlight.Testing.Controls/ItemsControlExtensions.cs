using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Microsoft.Silverlight.Testing.Controls;

public static class ItemsControlExtensions
{
	public static Panel GetItemsHost(this ItemsControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		DependencyObject val = control.ItemContainerGenerator.ContainerFromIndex(0);
		if (val != null)
		{
			DependencyObject parent = VisualTreeHelper.GetParent(val);
			return (Panel)(object)((parent is Panel) ? parent : null);
		}
		DependencyObject? val2 = ((DependencyObject)(object)control).GetVisualChildren().FirstOrDefault();
		FrameworkElement val3 = (FrameworkElement)(object)((val2 is FrameworkElement) ? val2 : null);
		if (val3 != null)
		{
			ItemsPresenter val4 = val3.GetLogicalDescendents().OfType<ItemsPresenter>().FirstOrDefault();
			if (val4 != null && VisualTreeHelper.GetChildrenCount((DependencyObject)(object)val4) > 0)
			{
				DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)val4, 0);
				return (Panel)(object)((child is Panel) ? child : null);
			}
		}
		return null;
	}

	public static ScrollViewer GetScrollHost(this ItemsControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		Panel itemsHost = control.GetItemsHost();
		if (itemsHost == null)
		{
			return null;
		}
		return (from c in ((DependencyObject)(object)itemsHost).GetVisualAncestors()
			where (object)c != control
			select c).OfType<ScrollViewer>().FirstOrDefault();
	}

	public static IEnumerable<DependencyObject> GetContainers(this ItemsControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		return GetContainersIterator<DependencyObject>(control);
	}

	public static IEnumerable<TContainer> GetContainers<TContainer>(this ItemsControl control) where TContainer : DependencyObject
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		return GetContainersIterator<TContainer>(control);
	}

	private static IEnumerable<TContainer> GetContainersIterator<TContainer>(ItemsControl control) where TContainer : DependencyObject
	{
		return from p in control.GetItemsAndContainers<TContainer>()
			select p.Value;
	}

	public static IEnumerable<KeyValuePair<object, DependencyObject>> GetItemsAndContainers(this ItemsControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		return GetItemsAndContainersIterator<DependencyObject>(control);
	}

	public static IEnumerable<KeyValuePair<object, TContainer>> GetItemsAndContainers<TContainer>(this ItemsControl control) where TContainer : DependencyObject
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		return GetItemsAndContainersIterator<TContainer>(control);
	}

	private static IEnumerable<KeyValuePair<object, TContainer>> GetItemsAndContainersIterator<TContainer>(ItemsControl control) where TContainer : DependencyObject
	{
		int count = ((PresentationFrameworkCollection<object>)(object)control.Items).Count;
		for (int i = 0; i < count; i++)
		{
			DependencyObject container = control.ItemContainerGenerator.ContainerFromIndex(i);
			if (container != null)
			{
				yield return new KeyValuePair<object, TContainer>(((PresentationFrameworkCollection<object>)(object)control.Items)[i], (TContainer)(object)((container is TContainer) ? container : null));
			}
		}
	}

	internal static bool CanAddItem(this ItemsControl that, object item)
	{
		if (that.ItemsSource == null)
		{
			return true;
		}
		return that.ItemsSource.CanInsert(item);
	}

	internal static bool CanRemoveItem(this ItemsControl that)
	{
		if (that.ItemsSource != null)
		{
			if (!that.ItemsSource.IsReadOnly())
			{
				return that.ItemsSource is INotifyCollectionChanged;
			}
			return false;
		}
		return true;
	}

	internal static void InsertItem(this ItemsControl that, int index, object item)
	{
		if (that.ItemsSource == null)
		{
			((PresentationFrameworkCollection<object>)(object)that.Items).Insert(index, item);
		}
		else
		{
			that.ItemsSource.Insert(index, item);
		}
	}

	internal static void AddItem(this ItemsControl that, object item)
	{
		if (that.ItemsSource == null)
		{
			that.InsertItem(((PresentationFrameworkCollection<object>)(object)that.Items).Count, item);
		}
		else
		{
			that.ItemsSource.Add(item);
		}
	}

	internal static void RemoveItem(this ItemsControl that, object item)
	{
		if (that.ItemsSource == null)
		{
			((PresentationFrameworkCollection<object>)(object)that.Items).Remove(item);
		}
		else
		{
			that.ItemsSource.Remove(item);
		}
	}

	internal static void RemoveItemAtIndex(this ItemsControl that, int index)
	{
		if (that.ItemsSource == null)
		{
			((PresentationFrameworkCollection<object>)(object)that.Items).RemoveAt(index);
		}
		else
		{
			that.ItemsSource.RemoveAt(index);
		}
	}

	internal static int GetItemCount(this ItemsControl that)
	{
		if (that.ItemsSource == null)
		{
			return ((PresentationFrameworkCollection<object>)(object)that.Items).Count;
		}
		return that.ItemsSource.Count();
	}
}
