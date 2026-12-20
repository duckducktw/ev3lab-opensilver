using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandRibbon.Primitives;

public abstract class TypedItemsControl<T> : ItemsControl where T : UIElement
{
	public class TypedCollectionForItemsControl<T> : Collection<T> where T : UIElement
	{
		private TypedItemsControl<T> xb6a159a84cb992d6;

		internal TypedCollectionForItemsControl(TypedItemsControl<T> parent)
		{
			xb6a159a84cb992d6 = parent;
		}

		protected override void InsertItem(int index, T item)
		{
			base.InsertItem(index, item);
			if (!((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb6a159a84cb992d6).Items).Contains((object)item))
			{
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb6a159a84cb992d6).Items).Insert(index, (object)item);
			}
			xb6a159a84cb992d6.InsertItem(index, item);
		}

		protected override void RemoveItem(int index)
		{
			T val = base[index];
			base.RemoveItem(index);
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb6a159a84cb992d6).Items).Contains((object)val))
			{
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb6a159a84cb992d6).Items).Remove((object)val);
			}
			xb6a159a84cb992d6.RemoveItem(index, val);
		}

		protected override void ClearItems()
		{
			for (int num = Count - 1; num >= 0; num--)
			{
				xb6a159a84cb992d6.RemoveItem(num, base[num]);
			}
			base.ClearItems();
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb6a159a84cb992d6).Items).Count != 0)
			{
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)xb6a159a84cb992d6).Items).Clear();
			}
		}
	}

	private TypedCollectionForItemsControl<T> x72a03a41ff923a0b;

	private List<object> x3fa05b11c551145e;

	protected Collection<T> Children => x72a03a41ff923a0b;

	protected TypedItemsControl()
	{
		x72a03a41ff923a0b = new TypedCollectionForItemsControl<T>(this);
		x3fa05b11c551145e = new List<object>();
	}

	protected void InsertAlternativeItem(UIElement element)
	{
		x3fa05b11c551145e.Add(element);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)element);
	}

	protected void RemoveAlternativeItem(UIElement element)
	{
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Remove((object)element);
		x3fa05b11c551145e.Remove(element);
	}

	private int x5bfcfb57f673d1db(object xccb63ca5f63dc470)
	{
		int num = 0;
		for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count; i++)
		{
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[i] == xccb63ca5f63dc470)
			{
				return num;
			}
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[i] is T)
			{
				num++;
			}
		}
		return -1;
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		NotifyCollectionChangedAction action = e.Action;
		do
		{
			switch (action)
			{
			default:
				Children.Clear();
				if (4 == 0)
				{
					return;
				}
				foreach (object item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)
				{
					T val2 = (T)((item is T) ? item : null);
					if (val2 != null)
					{
						Children.Add(val2);
					}
				}
				break;
			case NotifyCollectionChangedAction.Add:
			{
				if (e.NewItems.Count == 0 || e.NewItems.Count > 1)
				{
					throw new InvalidOperationException();
				}
				if (x3fa05b11c551145e.Contains(e.NewItems[0]))
				{
					return;
				}
				object? obj2 = e.NewItems[0];
				T val3 = (T)((obj2 is T) ? obj2 : null);
				if (val3 == null)
				{
					throw new InvalidOperationException();
				}
				if (!Children.Contains(val3))
				{
					Children.Insert(x5bfcfb57f673d1db(val3), val3);
				}
				break;
			}
			case NotifyCollectionChangedAction.Remove:
			{
				if (e.OldItems.Count == 0 || e.OldItems.Count > 1)
				{
					throw new InvalidOperationException();
				}
				if (x3fa05b11c551145e.Contains(e.OldItems[0]))
				{
					return;
				}
				object? obj = e.OldItems[0];
				T val = (T)((obj is T) ? obj : null);
				if (val != null)
				{
					if (Children.Contains(val))
					{
						Children.Remove(val);
					}
					break;
				}
				throw new InvalidOperationException();
			}
			}
			base.OnItemsChanged(e);
		}
		while (3 == 0);
	}

	protected virtual void InsertItem(int index, T item)
	{
	}

	protected virtual void RemoveItem(int index, T item)
	{
	}
}
