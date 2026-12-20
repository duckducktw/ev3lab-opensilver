using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class ObservableCollectionView : ICollectionView, IEnumerable, INotifyCollectionChanged
{
	private readonly ObservableCollection<object> _source;

	private readonly ObservableCollection<object> _items = new ObservableCollection<object>();

	public event NotifyCollectionChangedEventHandler CollectionChanged;

	public ObservableCollectionView(ObservableCollection<object> source)
	{
		ObservableCollection<object> items = _items;
		NotifyCollectionChangedEventHandler value = (object s, NotifyCollectionChangedEventArgs e) =>
		{
			OnCollectionChanged(e);
		};
		items.CollectionChanged += value;
		_source = source;
		_source.CollectionChanged += UpdateItems_On_SourceCollectionChanged;
		AddItems(0, _source, insert: true);
	}

	private void UpdateItems_On_SourceCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		UpdateItems(CalculateItemsIndex, e);
	}

	private void UpdateItems_On_ChildCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		int num = _source.Select((object item) => (item as CollectionContainer).GetValueOrDefault((CollectionContainer c) => c.Collection)).IndexOf(sender);
		int baseIndex = CalculateItemsIndex(num);
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			object nextSourceItem = null;
			bool flag = false;
			int num2 = num + 1;
			while (!flag && num2 < _source.Count)
			{
				nextSourceItem = _source[num2];
				if (!(nextSourceItem is CollectionContainer collectionContainer))
				{
					flag = true;
				}
				else if (!collectionContainer.Collection.IsEmpty())
				{
					nextSourceItem = collectionContainer.Collection.Cast<object>().First();
					flag = true;
				}
				num2++;
			}
			RemoveItems(items: (!flag) ? _items.Skip(baseIndex) : _items.Skip(baseIndex).TakeWhile((object item) => !object.ReferenceEquals(nextSourceItem, item)), itemsIndex: baseIndex);
		}
		else
		{
			UpdateItems((int index) => baseIndex + index, e);
		}
	}

	private void UpdateItems(Func<int, int> calculateIndex, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			_items.Clear();
			return;
		}
		if (e.Action == NotifyCollectionChangedAction.Replace)
		{
			int itemsIndex = calculateIndex(e.NewStartingIndex);
			DisconnectItems(itemsIndex, e.OldItems);
			AddItems(itemsIndex, e.NewItems, insert: false);
			return;
		}
		if (e.OldItems != null)
		{
			RemoveItems(calculateIndex(e.OldStartingIndex), e.OldItems);
		}
		if (e.NewItems != null)
		{
			AddItems(calculateIndex(e.NewStartingIndex), e.NewItems, insert: true);
		}
	}

	private int CalculateItemsIndex(int newIndex)
	{
		IEnumerable<object> items = _source.Take(newIndex);
		return CalculateItemsCount(items);
	}

	private static int CalculateItemsCount(IEnumerable items)
	{
		return TraverseItems(0, items, (int param0, object param1) =>
		{
		});
	}

	private void AddItems(int itemsIndex, IEnumerable items, bool insert)
	{
		TraverseItems(itemsIndex, items, (int index, object item) =>
		{
			if (insert)
			{
				_items.Insert(index, item);
			}
			else
			{
				_items[index] = item;
			}
		}, ConnectContainer);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Child collection is owned by view.")]
	private void ConnectContainer(CollectionContainer container)
	{
		INotifyCollectionChanged item = container.Collection as INotifyCollectionChanged;
		item.IfNotNull((INotifyCollectionChanged c) =>
		{
			c.CollectionChanged += UpdateItems_On_ChildCollectionChanged;
		});
	}

	private Stack<int> DisconnectItems(int itemsIndex, IEnumerable items)
	{
		Stack<int> removeIndices = new Stack<int>();
		TraverseItems(itemsIndex, items, (int removeIndex, object item) =>
		{
			removeIndices.Push(removeIndex);
		}, DisconnectContainer);
		return removeIndices;
	}

	private void DisconnectContainer(CollectionContainer container)
	{
		INotifyCollectionChanged item = container.Collection as INotifyCollectionChanged;
		item.IfNotNull((INotifyCollectionChanged c) =>
		{
			c.CollectionChanged -= UpdateItems_On_ChildCollectionChanged;
		});
	}

	private void RemoveItems(int itemsIndex, IEnumerable items)
	{
		Stack<int> stack = DisconnectItems(itemsIndex, items);
		while (stack.Count > 0)
		{
			int index = stack.Pop();
			_items.RemoveAt(index);
		}
	}

	private static int TraverseItems(int initialIndex, IEnumerable items, Action<int, object> visitSingleItem)
	{
		return TraverseItems(initialIndex, items, visitSingleItem, null);
	}

	private static int TraverseItems(int initialIndex, IEnumerable items, Action<int, object> visitSingleItem, Action<CollectionContainer> visitContainer)
	{
		int num = initialIndex;
		foreach (object enumerableItem in GetEnumerableItems(items))
		{
			CollectionContainer container = enumerableItem as CollectionContainer;
			int num2;
			if (container != null)
			{
				visitContainer.IfNotNull((Action<CollectionContainer> v) =>
				{
					v(container);
				});
				num2 = 0;
				foreach (object enumerableItem2 in GetEnumerableItems(container.Collection))
				{
					int arg = num + num2;
					visitSingleItem(arg, enumerableItem2);
					num2++;
				}
			}
			else
			{
				visitSingleItem(num, enumerableItem);
				num2 = 1;
			}
			num += num2;
		}
		return num;
	}

	private static IEnumerable<object> GetEnumerableItems(IEnumerable items)
	{
		return items.GetValueOrDefault((IEnumerable c) => c.Cast<object>()) ?? Enumerable.Empty<object>();
	}

	public IEnumerator GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	private void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		CollectionChanged?.Invoke(this, e);
	}
}
