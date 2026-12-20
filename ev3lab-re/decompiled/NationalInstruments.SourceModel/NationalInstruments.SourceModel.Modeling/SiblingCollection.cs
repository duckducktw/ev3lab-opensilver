using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace NationalInstruments.SourceModel.Modeling;

public class SiblingCollection<T> : ObservableCollection<T>, ITransactedCollection<T>, ICollection<T>, IEnumerable<T>, IEnumerable where T : Element
{
	private readonly T _collectionOwner;

	public SiblingCollection(T collectionOwner)
	{
		_collectionOwner = collectionOwner;
	}

	protected override void InsertItem(int index, T item)
	{
		if (Contains(item))
		{
			throw new InvalidOperationException("cannot have duplicates");
		}
		base.InsertItem(index, item);
		T collectionOwner = _collectionOwner;
		collectionOwner.TransactionRecruiter.EnlistParentChildAliasItem(item, index, this, InsertItemWithoutTransactions, RemoveItemWithoutTransactions, AliasTransactionType.AddAlias, TransactionHints.None);
	}

	protected override void RemoveItem(int index)
	{
		T aliasedChild = base[index];
		base.RemoveItem(index);
		T collectionOwner = _collectionOwner;
		collectionOwner.TransactionRecruiter.EnlistParentChildAliasItem(aliasedChild, index, this, InsertItemWithoutTransactions, RemoveItemWithoutTransactions, AliasTransactionType.RemoveAlias, TransactionHints.None);
	}

	protected override void ClearItems()
	{
		for (int num = Items.Count - 1; num >= 0; num--)
		{
			RemoveItem(num);
		}
		base.ClearItems();
	}

	protected override void OnPropertyChanged(PropertyChangedEventArgs e)
	{
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
	}

	internal void InsertItemWithoutTransactions(int childIndex, T item)
	{
		base.InsertItem(childIndex, item);
	}

	internal void RemoveItemWithoutTransactions(T item)
	{
		int index = IndexOf(item);
		base.RemoveItem(index);
	}

	public void EnqueueCollectionChanged(TransactedEventManager eventManager, TransactionItem item, NotifyCollectionChangedEventArgs e)
	{
		eventManager.EnqueueEvent(item, e, (EventArgs args) =>
		{
			OnCollectionChangedBase(args);
		});
	}

	private void OnCollectionChangedBase(EventArgs args)
	{
		base.OnCollectionChanged((NotifyCollectionChangedEventArgs)args);
	}
}
