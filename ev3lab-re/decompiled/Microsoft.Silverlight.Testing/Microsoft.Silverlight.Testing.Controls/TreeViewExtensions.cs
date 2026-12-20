using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Microsoft.Silverlight.Testing.Controls;

public static class TreeViewExtensions
{
	public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.RegisterAttached("IsChecked", typeof(bool?), typeof(TreeViewExtensions), new PropertyMetadata((object)false, (PropertyChangedCallback)OnIsCheckedPropertyChanged));

	internal static readonly DependencyProperty AssociatedCheckBoxProperty = DependencyProperty.RegisterAttached("AssociatedCheckBox", typeof(TreeViewItemCheckBox), typeof(TreeViewExtensions), new PropertyMetadata((object)null, (PropertyChangedCallback)OnAssociatedCheckBoxPropertyChanged));

	private static bool CancelIsCheckedChangedBubbling { get; set; }

	private static bool CancelIsCheckedChangedChildNotifications { get; set; }

	internal static ItemsControl GetParentItemsControl(DependencyObject element)
	{
		ItemsControl itemsOwner = ItemsControl.GetItemsOwner(element);
		if (itemsOwner != null)
		{
			return itemsOwner;
		}
		return element.GetVisualAncestors().OfType<ItemsControl>().FirstOrDefault();
	}

	internal static IEnumerable<ItemsControl> GetAncestorItemsControls(DependencyObject element)
	{
		for (ItemsControl control = GetParentItemsControl(element); control != null; control = GetParentItemsControl((DependencyObject)(object)control))
		{
			yield return control;
		}
	}

	public static TreeViewItem GetParentTreeViewItem(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return GetAncestorItemsControls((DependencyObject)(object)item).OfType<TreeViewItem>().FirstOrDefault();
	}

	public static TreeView GetParentTreeView(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return GetAncestorItemsControls((DependencyObject)(object)item).OfType<TreeView>().FirstOrDefault();
	}

	public static IEnumerable<TreeViewItem> GetContainers(this TreeView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		return ((ItemsControl)(object)view).GetContainers<TreeViewItem>();
	}

	public static IEnumerable<TreeViewItem> GetContainers(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return ((ItemsControl)(object)item).GetContainers<TreeViewItem>();
	}

	public static IEnumerable<KeyValuePair<object, TreeViewItem>> GetItemsAndContainers(this TreeView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		return ((ItemsControl)(object)view).GetItemsAndContainers<TreeViewItem>();
	}

	public static IEnumerable<KeyValuePair<object, TreeViewItem>> GetItemsAndContainers(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return ((ItemsControl)(object)item).GetItemsAndContainers<TreeViewItem>();
	}

	public static IEnumerable<TreeViewItem> GetDescendantContainers(this TreeView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		return from p in GetDescendantItemsAndContainersIterator((ItemsControl)(object)view)
			select p.Value;
	}

	public static IEnumerable<TreeViewItem> GetDescendantContainers(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return from p in GetDescendantItemsAndContainersIterator((ItemsControl)(object)item)
			select p.Value;
	}

	public static IEnumerable<KeyValuePair<object, TreeViewItem>> GetDescendantItemsAndContainers(this TreeView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		return GetDescendantItemsAndContainersIterator((ItemsControl)(object)view);
	}

	public static IEnumerable<KeyValuePair<object, TreeViewItem>> GetDescendantItemsAndContainers(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return GetDescendantItemsAndContainersIterator((ItemsControl)(object)item);
	}

	private static IEnumerable<KeyValuePair<object, TreeViewItem>> GetDescendantItemsAndContainersIterator(ItemsControl control)
	{
		Queue<KeyValuePair<object, TreeViewItem>> remaining = new Queue<KeyValuePair<object, TreeViewItem>>(control.GetItemsAndContainers<TreeViewItem>());
		while (remaining.Count > 0)
		{
			KeyValuePair<object, TreeViewItem> current = remaining.Dequeue();
			yield return current;
			foreach (KeyValuePair<object, TreeViewItem> itemsAndContainer in current.Value.GetItemsAndContainers())
			{
				remaining.Enqueue(itemsAndContainer);
			}
		}
	}

	public static IEnumerable<KeyValuePair<object, TreeViewItem>> GetSiblingItemsAndContainers(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		ItemsControl parentItemsControl = GetParentItemsControl((DependencyObject)(object)item);
		if (parentItemsControl == null)
		{
			return Enumerable.Empty<KeyValuePair<object, TreeViewItem>>();
		}
		return from p in parentItemsControl.GetItemsAndContainers<TreeViewItem>()
			where p.Value != item
			select p;
	}

	public static IEnumerable<TreeViewItem> GetContainersFromItem(this TreeView view, object item)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		return from p in view.GetDescendantItemsAndContainers()
			where object.Equals(p.Key, item)
			select p.Value;
	}

	public static TreeViewItem GetContainerFromItem(this TreeView view, object item)
	{
		return view.GetContainersFromItem(item).FirstOrDefault();
	}

	public static IEnumerable<KeyValuePair<object, TreeViewItem>> GetPath(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return GetPathIterator(item).Reverse();
	}

	private static IEnumerable<KeyValuePair<object, TreeViewItem>> GetPathIterator(TreeViewItem item)
	{
		TreeViewItem container = item;
		ItemsControl parent = GetParentItemsControl((DependencyObject)(object)container);
		while (parent != null && container != null)
		{
			object value = parent.ItemContainerGenerator.ItemFromContainer((DependencyObject)(object)container);
			yield return new KeyValuePair<object, TreeViewItem>(value, container);
			container = parent as TreeViewItem;
			parent = GetParentItemsControl((DependencyObject)(object)parent);
		}
	}

	public static object GetItem(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		ItemsControl parentItemsControl = GetParentItemsControl((DependencyObject)(object)item);
		if (parentItemsControl == null)
		{
			return null;
		}
		return parentItemsControl.ItemContainerGenerator.ItemFromContainer((DependencyObject)(object)item);
	}

	public static object GetParentItem(this TreeView view, object item)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		return view.GetContainerFromItem(item)?.GetParentTreeViewItem()?.GetItem();
	}

	public static bool GetIsRoot(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return GetParentItemsControl((DependencyObject)(object)item) is TreeView;
	}

	public static bool GetIsLeaf(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return !item.HasItems;
	}

	public static int GetDepth(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		int num = 0;
		ItemsControl parentItemsControl = GetParentItemsControl((DependencyObject)(object)item);
		while (parentItemsControl != null)
		{
			if (parentItemsControl is TreeView)
			{
				return num;
			}
			parentItemsControl = GetParentItemsControl((DependencyObject)(object)parentItemsControl);
			num++;
		}
		throw new ArgumentException("Not in TreeView", "item");
	}

	public static TreeViewItem GetSelectedContainer(this TreeView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		return (from t in view.GetDescendantContainers()
			where t.IsSelected
			select t).FirstOrDefault();
	}

	public static void SetSelectedContainer(this TreeView view, TreeViewItem item)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		if (item != null)
		{
			item.IsSelected = true;
		}
		else
		{
			view.ClearSelection();
		}
	}

	public static void ClearSelection(this TreeView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		TreeViewItem selectedContainer = view.GetSelectedContainer();
		if (selectedContainer != null)
		{
			selectedContainer.IsSelected = false;
		}
	}

	public static bool SelectItem(this TreeView view, object item)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		TreeViewItem containerFromItem = view.GetContainerFromItem(item);
		bool flag = containerFromItem != null;
		if (flag)
		{
			containerFromItem.IsSelected = true;
		}
		return flag;
	}

	public static IEnumerable<KeyValuePair<object, TreeViewItem>> GetSelectedPath(this TreeView view)
	{
		TreeViewItem selectedContainer = view.GetSelectedContainer();
		if (selectedContainer == null)
		{
			return Enumerable.Empty<KeyValuePair<object, TreeViewItem>>();
		}
		return selectedContainer.GetPath();
	}

	private static void ExpandOrCollapseAll(TreeViewItem item, bool expand, int depth, int? maximumDepth)
	{
		if (maximumDepth.HasValue && depth >= maximumDepth.Value)
		{
			return;
		}
		if (expand)
		{
			bool flag = !item.IsExpanded;
			item.IsExpanded = true;
			if (flag && item.HasItems)
			{
				int capturedDepth = depth;
				((FrameworkElement)(object)item).InvokeOnLayoutUpdated(() =>
				{
					ExpandOrCollapseAll(item, expand, capturedDepth, maximumDepth);
				});
				return;
			}
		}
		foreach (TreeViewItem container in item.GetContainers())
		{
			ExpandOrCollapseAll(container, expand, depth + 1, maximumDepth);
		}
		if (!expand)
		{
			item.IsExpanded = false;
		}
	}

	private static void ExpandOrCollapseAll(TreeView view, bool expand, int? maximumDepth)
	{
		foreach (TreeViewItem container in view.GetContainers())
		{
			ExpandOrCollapseAll(container, expand, 0, maximumDepth);
		}
	}

	public static void ExpandAll(this TreeView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		ExpandOrCollapseAll(view, expand: true, null);
	}

	public static void CollapseAll(this TreeView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		ExpandOrCollapseAll(view, expand: false, null);
	}

	public static void ExpandToDepth(this TreeView view, int depth)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		if (depth > 0)
		{
			ExpandOrCollapseAll(view, expand: true, depth);
		}
	}

	private static void ExpandPathToRoot(TreeViewItem item, bool collapseSiblings)
	{
		TreeViewItem treeViewItem = item;
		ItemsControl parentItemsControl = GetParentItemsControl((DependencyObject)(object)treeViewItem);
		while (parentItemsControl != null && treeViewItem != null)
		{
			if (collapseSiblings)
			{
				foreach (TreeViewItem container in parentItemsControl.GetContainers())
				{
					if (container != treeViewItem)
					{
						ExpandOrCollapseAll(container, expand: false, 0, null);
						container.IsExpanded = false;
					}
				}
			}
			if (treeViewItem != item)
			{
				treeViewItem.IsExpanded = true;
			}
			treeViewItem = parentItemsControl as TreeViewItem;
			parentItemsControl = GetParentItemsControl((DependencyObject)(object)parentItemsControl);
		}
	}

	public static void ExpandPath(this TreeViewItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		ExpandPathToRoot(item, collapseSiblings: false);
	}

	public static void ExpandSelectedPath(this TreeView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		TreeViewItem selectedContainer = view.GetSelectedContainer();
		if (selectedContainer != null)
		{
			ExpandPathToRoot(selectedContainer, collapseSiblings: false);
		}
	}

	public static void CollapseAllButSelectedPath(this TreeView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		TreeViewItem selectedContainer = view.GetSelectedContainer();
		if (selectedContainer == null)
		{
			view.CollapseAll();
		}
		else
		{
			ExpandPathToRoot(selectedContainer, collapseSiblings: true);
		}
	}

	public static void ExpandPath(this TreeView view, params object[] items)
	{
		view.ExpandPath((Func<object, object>)null, items);
	}

	public static void ExpandPath<T>(this TreeView view, IEnumerable<T> items)
	{
		view.ExpandPath((Func<object, T>)null, items);
	}

	public static void ExpandPath<T>(this TreeView view, Func<object, T> comparisonSelector, params T[] items)
	{
		view.ExpandPath(comparisonSelector, (IEnumerable<T>)items);
	}

	public static void ExpandPath<T>(this TreeView view, Func<object, T> comparisonSelector, IEnumerable<T> items)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (comparisonSelector == null)
		{
			comparisonSelector = (object o) => (T)o;
		}
		ItemsControl parent = (ItemsControl)(object)view;
		IEnumerator<T> enumerator = items.GetEnumerator();
		Action resume = null;
		resume = () =>
		{
			while (enumerator.MoveNext())
			{
				T item = enumerator.Current;
				TreeViewItem treeViewItem = (from p in parent.GetItemsAndContainers<TreeViewItem>()
					where object.Equals(item, comparisonSelector(p.Key))
					select p.Value).FirstOrDefault();
				if (treeViewItem != null)
				{
					parent = (ItemsControl)(object)treeViewItem;
					if (!treeViewItem.IsExpanded)
					{
						if (treeViewItem.HasItems)
						{
							((FrameworkElement)(object)treeViewItem).InvokeOnLayoutUpdated(resume);
						}
						treeViewItem.IsExpanded = true;
						break;
					}
				}
			}
		};
		resume();
	}

	public static bool? GetIsChecked(this TreeViewItem element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return ((DependencyObject)element).GetValue(IsCheckedProperty) as bool?;
	}

	public static void SetIsChecked(this TreeViewItem element, bool? value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(IsCheckedProperty, (object)value);
	}

	private static void OnIsCheckedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (CancelIsCheckedChangedBubbling)
		{
			return;
		}
		bool? flag = e.NewValue as bool?;
		if (!(d is TreeViewItem treeViewItem))
		{
			return;
		}
		CheckBox associatedCheckBox = (CheckBox)(object)GetAssociatedCheckBox(treeViewItem);
		if (associatedCheckBox != null)
		{
			((ToggleButton)associatedCheckBox).IsChecked = flag;
		}
		if (!CancelIsCheckedChangedChildNotifications)
		{
			try
			{
				CancelIsCheckedChangedBubbling = true;
				foreach (TreeViewItem descendantContainer in treeViewItem.GetDescendantContainers())
				{
					descendantContainer.SetIsChecked(flag);
					TreeViewItemCheckBox associatedCheckBox2 = GetAssociatedCheckBox(descendantContainer);
					if (associatedCheckBox2 != null)
					{
						bool? isChecked = ((ToggleButton)associatedCheckBox2).IsChecked;
						if (isChecked != true || !isChecked.HasValue || flag.HasValue)
						{
							((ToggleButton)associatedCheckBox2).IsChecked = flag;
						}
					}
				}
			}
			finally
			{
				CancelIsCheckedChangedBubbling = false;
			}
		}
		TreeViewItem parentTreeViewItem = treeViewItem.GetParentTreeViewItem();
		if (parentTreeViewItem == null)
		{
			return;
		}
		bool flag2 = true;
		bool flag3 = false;
		foreach (TreeViewItem container in parentTreeViewItem.GetContainers())
		{
			bool? isChecked2 = container.GetIsChecked();
			flag2 &= isChecked2 == true;
			flag3 |= isChecked2 != false;
			if (!flag2 && flag3)
			{
				break;
			}
		}
		bool? flag4 = false;
		if (flag2)
		{
			flag4 = true;
		}
		else if (flag3)
		{
			flag4 = null;
		}
		try
		{
			CancelIsCheckedChangedChildNotifications = true;
			parentTreeViewItem.SetIsChecked(flag4);
			TreeViewItemCheckBox associatedCheckBox3 = GetAssociatedCheckBox(parentTreeViewItem);
			if (associatedCheckBox3 != null)
			{
				((ToggleButton)associatedCheckBox3).IsChecked = flag4;
			}
		}
		finally
		{
			CancelIsCheckedChangedChildNotifications = false;
		}
	}

	internal static TreeViewItemCheckBox GetAssociatedCheckBox(TreeViewItem element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return ((DependencyObject)element).GetValue(AssociatedCheckBoxProperty) as TreeViewItemCheckBox;
	}

	internal static void SetAssociatedCheckBox(TreeViewItem element, TreeViewItemCheckBox value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(AssociatedCheckBoxProperty, (object)value);
	}

	private static void OnAssociatedCheckBoxPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TreeViewItem treeViewItem = d as TreeViewItem;
		if (e.NewValue is TreeViewItemCheckBox treeViewItemCheckBox)
		{
			bool? isChecked = treeViewItem.GetIsChecked();
			TreeViewItem parentTreeViewItem = treeViewItem.GetParentTreeViewItem();
			if (parentTreeViewItem != null && parentTreeViewItem.GetIsChecked() == true)
			{
				isChecked = true;
			}
			try
			{
				CancelIsCheckedChangedBubbling = true;
				((ToggleButton)treeViewItemCheckBox).IsChecked = isChecked;
			}
			finally
			{
				CancelIsCheckedChangedBubbling = false;
			}
		}
	}

	public static IEnumerable<KeyValuePair<object, TreeViewItem>> GetCheckedItemsAndContainers(this TreeView view)
	{
		return view.GetCheckedItemsAndContainers(includeIndeterminate: false);
	}

	public static IEnumerable<KeyValuePair<object, TreeViewItem>> GetCheckedItemsAndContainers(this TreeView view, bool includeIndeterminate)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		Func<KeyValuePair<object, TreeViewItem>, bool> func = null;
		return Enumerable.Where(predicate: (!includeIndeterminate) ? ((Func<KeyValuePair<object, TreeViewItem>, bool>)((KeyValuePair<object, TreeViewItem> p) => p.Value.GetIsChecked() == true)) : ((Func<KeyValuePair<object, TreeViewItem>, bool>)((KeyValuePair<object, TreeViewItem> p) => p.Value.GetIsChecked() != false)), source: view.GetDescendantItemsAndContainers());
	}

	static TreeViewExtensions()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
	}
}
