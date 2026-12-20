using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ParentChildCollection : ObservableCollection<Element>, IParentChildCollection<Element>, IList<Element>, INotifyCollectionChanged, ITransactedCollection<Element>, ICollection<Element>, IEnumerable<Element>, IEnumerable, INotifyTransactedCollectionChanged
{
	private readonly Element _owner;

	public Element Parent => _owner;

	public event EventHandler<TransactedCollectionChangedEventArgs> TransactedCollectionChanged;

	public ParentChildCollection(Element owner)
	{
		_owner = owner;
	}

	public bool IsAlias(Element item)
	{
		if (Contains(item) && !object.ReferenceEquals(item.Parent, _owner))
		{
			return true;
		}
		return false;
	}

	public bool IsChild(Element item)
	{
		if (Contains(item) && object.ReferenceEquals(item.Parent, _owner))
		{
			return true;
		}
		return false;
	}

	public void AddAlias(Element item)
	{
		if (Contains(item))
		{
			throw new ArgumentException("cannot add the same alias twice", "item");
		}
		if (item.Parent == null)
		{
			throw new ArgumentException("cannot add alias that doesn't have a parent", "item");
		}
		InsertItemWithoutParent(0, item);
		_owner.OnAliasInserted(item);
		Parent.TransactionRecruiter.EnlistParentChildAliasItem(item, 0, this, InsertItemWithoutParent, RemoveItemWithoutParent, AliasTransactionType.AddAlias, TransactionHints.Semantic);
	}

	public void RemoveAlias(Element item)
	{
		if (!Contains(item))
		{
			throw new ArgumentException("cannot remove an an alias not in the collection", "item");
		}
		int aliasIndex = IndexOf(item);
		RemoveItemWithoutParent(item);
		_owner.OnAliasRemoved(item);
		Parent.TransactionRecruiter.EnlistParentChildAliasItem(item, aliasIndex, this, InsertItemWithoutParent, RemoveItemWithoutParent, AliasTransactionType.RemoveAlias, TransactionHints.Semantic);
	}

	protected override void OnPropertyChanged(PropertyChangedEventArgs e)
	{
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
	}

	protected override void ClearItems()
	{
		for (int num = Items.Count - 1; num >= 0; num--)
		{
			_ = base[num];
			RemoveItem(num);
		}
		base.ClearItems();
	}

	protected override void InsertItem(int index, Element item)
	{
		ThrowIfLocked();
		if (Contains(item))
		{
			throw new ArgumentException("cannot insert an item twice", "item");
		}
		int num = -1;
		InsertChild oldInserter = null;
		InsertChild newInserter = InsertItemFromTransaction;
		RemoveChild oldRemover = null;
		RemoveChild newRemover = RemoveItemFromTransaction;
		Element parent = item.Parent;
		if (parent != null)
		{
			ParentChildCollection parentChildCollection = (ParentChildCollection)parent.Children;
			num = parentChildCollection.IndexOf(item);
			oldInserter = parentChildCollection.InsertItemFromTransaction;
			oldRemover = parentChildCollection.MoveItemFromTransaction;
			newRemover = MoveItemFromTransaction;
			parentChildCollection.MoveItemFromTransaction(item, TransactionItemCallbackReason.Unknown);
		}
		InsertItemSilently(index, item);
		OnItemInserted(index, item, parent, num);
		_owner.TransactionRecruiter.EnlistParentChildItem(item, parent, num, _owner, index, oldInserter, newInserter, oldRemover, newRemover, TransactionHints.Semantic);
	}

	protected override void RemoveItem(int index)
	{
		ThrowIfLocked();
		Element element = base[index];
		InsertChild oldInserter = InsertItemFromTransaction;
		RemoveChild oldRemover = RemoveItemFromTransaction;
		Element parent = element.Parent;
		RemoveItemSilently(element);
		OnItemRemoved(element, index);
		_owner.TransactionRecruiter.EnlistParentChildItem(element, parent, index, null, -1, oldInserter, null, oldRemover, null, TransactionHints.Semantic);
	}

	protected override void SetItem(int index, Element item)
	{
		ThrowIfLocked();
		Element element = base[index];
		if (element != null)
		{
			SetItemHelper(index, null);
			_owner.TransactionRecruiter.EnlistParentChildItem(element, _owner, index, null, -1, SetItemWithoutTransaction, null, ClearItemWithoutTransaction, null, TransactionHints.Semantic);
		}
		if (item == null)
		{
			return;
		}
		if (item.Parent != _owner)
		{
			Element parent = item.Parent;
			InsertChild oldInserter = null;
			RemoveChild oldRemover = null;
			if (item.Parent != null)
			{
				ParentChildCollection parentChildCollection = (ParentChildCollection)item.Parent.Children;
				parentChildCollection.IndexOf(item);
				oldInserter = parentChildCollection.InsertItemFromTransaction;
				oldRemover = parentChildCollection.RemoveItemFromTransaction;
			}
			SetItemHelper(index, item);
			_owner.TransactionRecruiter.EnlistParentChildItem(item, parent, index, _owner, index, oldInserter, SetItemWithoutTransaction, oldRemover, ClearItemWithoutTransaction, TransactionHints.Semantic);
		}
		else
		{
			int num = IndexOf(item);
			SetItemHelper(num, null);
			SetItemHelper(index, item);
			_owner.TransactionRecruiter.EnlistParentChildItem(item, _owner, num, _owner, index, SetItemWithoutTransaction, SetItemWithoutTransaction, ClearItemWithoutTransaction, ClearItemWithoutTransaction, TransactionHints.Semantic);
		}
	}

	private void InsertItemSilently(int index, Element item)
	{
		base.InsertItem(index, item);
		item.Parent = _owner;
		_owner.TransactionRecruiter.MergeRecruiter(item.ReleaseUnattachedRecruiter());
	}

	internal void InsertItemFromTransaction(int index, Element item, TransactionItemCallbackReason reason)
	{
		base.InsertItem(index, item);
		Element oldParent = item.Parent;
		item.Parent = _owner;
		item.OnEveryParentChanged(oldParent, TranslateReason(reason));
		item.ForSelfAndEachDescendantOfType((Element d) => d.RequiresAncestorChanged, (Element d) =>
		{
			if (d.RequiresAncestorChanged)
			{
				d.OnEveryAncestorChanged(_owner, oldParent, TranslateReason(reason));
			}
		});
	}

	protected void InsertItemWithoutParent(int index, Element item)
	{
		base.InsertItem(index, item);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	private void OnItemInserted(int index, Element item, Element oldParent, int oldIndex)
	{
		item.OnEveryParentChanged(oldParent, ParentChangeReason.User);
		_owner.OnChildInserted(item);
		if (oldParent != null)
		{
			oldParent.OnChildRemoved(item, oldIndex);
		}
		item.OnParentChanged(oldParent);
		if (oldParent != null && oldParent.RequiresDescendantChanged)
		{
			for (Element element = oldParent; element != null; element = element.Parent)
			{
				element.OnDescendantMoved(item, oldParent, oldIndex);
			}
		}
		else if (_owner.RequiresDescendantChanged)
		{
			for (Element element2 = _owner; element2 != null; element2 = element2.Parent)
			{
				element2.OnDescendantInserted(item);
			}
		}
		item.ForSelfAndEachDescendantOfType((Element d) => d.RequiresAncestorChanged, (Element d) =>
		{
			if (d.RequiresAncestorChanged)
			{
				d.OnEveryAncestorChanged(_owner, oldParent, ParentChangeReason.User);
				d.OnAncestorChanged(_owner, oldParent);
			}
		});
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void MoveItemSilently(Element item)
	{
		base.RemoveItem(IndexOf(item));
	}

	internal void MoveItemFromTransaction(Element element, TransactionItemCallbackReason reason)
	{
		base.RemoveItem(IndexOf(element));
	}

	private void RemoveItemSilently(Element item)
	{
		base.RemoveItem(IndexOf(item));
		item.Parent = null;
	}

	internal void RemoveItemFromTransaction(Element element, TransactionItemCallbackReason reason)
	{
		Element parent = element.Parent;
		base.RemoveItem(IndexOf(element));
		element.Parent = null;
		element.OnEveryParentChanged(parent, TranslateReason(reason));
		element.ForSelfAndEachDescendantOfTypeBottomUp((Element d) => d.RequiresAncestorChanged, (Element d) =>
		{
			if (d.RequiresAncestorChanged)
			{
				d.OnEveryAncestorChanged(null, _owner, TranslateReason(reason));
			}
		});
	}

	private void OnItemRemoved(Element element, int oldIndex)
	{
		element.OnEveryParentChanged(_owner, ParentChangeReason.User);
		_owner.OnChildRemoved(element, oldIndex);
		element.OnParentChanged(_owner);
		if (_owner.RequiresDescendantChanged)
		{
			for (Element element2 = _owner; element2 != null; element2 = element2.Parent)
			{
				element2.OnDescendantRemoved(element, _owner, oldIndex);
			}
		}
		element.ForSelfAndEachDescendantOfType((Element d) => d.RequiresAncestorChanged, (Element d) =>
		{
			if (d.RequiresAncestorChanged)
			{
				d.OnEveryAncestorChanged(null, _owner, ParentChangeReason.User);
				d.OnAncestorChanged(null, _owner);
			}
		});
	}

	private void SetItemHelper(int index, Element item)
	{
		Element element = base[index];
		base.SetItem(index, item);
		if (element != null)
		{
			Element parent = element.Parent;
			element.Parent = null;
			parent?.OnChildRemoved(element, index);
			element.OnParentChanged(null);
		}
		if (item != null && item.Parent != _owner)
		{
			item.Parent = _owner;
			_owner.TransactionRecruiter.MergeRecruiter(item.ReleaseUnattachedRecruiter());
			item.OnParentChanged(_owner);
		}
	}

	protected void RemoveItemWithoutParent(Element item)
	{
		base.RemoveItem(IndexOf(item));
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ThrowIfLocked()
	{
	}

	internal void SetItemWithoutTransaction(int index, Element item, TransactionItemCallbackReason reason)
	{
		Element element = base[index];
		base.SetItem(index, item);
		if (element != null)
		{
			element.Parent = null;
			element.OnEveryParentChanged(null, TranslateReason(reason));
		}
		if (item != null)
		{
			item.Parent = _owner;
			item.OnEveryParentChanged(_owner, TranslateReason(reason));
		}
	}

	internal void ClearItemWithoutTransaction(Element item, TransactionItemCallbackReason reason)
	{
		int index = IndexOf(item);
		base.SetItem(index, null);
		if (item != null)
		{
			item.Parent = null;
			item.OnEveryParentChanged(null, TranslateReason(reason));
		}
	}

	public void EnqueueCollectionChanged(TransactedEventManager eventManager, TransactionItem item, NotifyCollectionChangedEventArgs e)
	{
		eventManager.EnqueueEvent(item, e, (EventArgs args) =>
		{
			OnCollectionChangedBase(args);
		});
		if (TransactedCollectionChanged != null)
		{
			TransactedCollectionChanged(this, new TransactedCollectionChangedEventArgs(eventManager, item, e));
		}
	}

	private void OnCollectionChangedBase(EventArgs args)
	{
		base.OnCollectionChanged((NotifyCollectionChangedEventArgs)args);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private ParentChangeReason TranslateReason(TransactionItemCallbackReason reason)
	{
		return reason switch
		{
			TransactionItemCallbackReason.Recommit => ParentChangeReason.Recommit, 
			TransactionItemCallbackReason.Rollback => ParentChangeReason.Rollback, 
			TransactionItemCallbackReason.Cancel => ParentChangeReason.Discard, 
			_ => ParentChangeReason.User, 
		};
	}
}
