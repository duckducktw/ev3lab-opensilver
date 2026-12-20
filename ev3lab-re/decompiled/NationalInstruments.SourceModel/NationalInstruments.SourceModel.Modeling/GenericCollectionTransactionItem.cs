using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class GenericCollectionTransactionItem<T> : TransactionItem
{
	private CollectionChangeTypes _changeType;

	private ICollection<T> _collection;

	private T _item;

	public T Item
	{
		get
		{
			return _item;
		}
		set
		{
			_item = value;
		}
	}

	public ICollection<T> Collection
	{
		get
		{
			return _collection;
		}
		private set
		{
			_collection = value;
		}
	}

	public CollectionChangeTypes ChangeType
	{
		get
		{
			return _changeType;
		}
		private set
		{
			_changeType = value;
		}
	}

	public GenericCollectionTransactionItem(Element owner, ICollection<T> transactedCollection, CollectionChangeTypes changeType, T item)
		: base(owner)
	{
		_changeType = changeType;
		_collection = transactedCollection;
		_item = item;
	}

	public override void Recommit(bool reportEvents, TransactionItemCallbackReason reason)
	{
		switch (_changeType)
		{
		case CollectionChangeTypes.Add:
			_collection.Add(_item);
			break;
		case CollectionChangeTypes.Remove:
			_collection.Remove(_item);
			break;
		}
	}

	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		switch (_changeType)
		{
		case CollectionChangeTypes.Add:
			_collection.Remove(_item);
			break;
		case CollectionChangeTypes.Remove:
			_collection.Add(_item);
			break;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override bool CanMerge(TransactionItem oldTransaction)
	{
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "non-CollectionTransaction", Justification = "TODO")]
	public override CollapseCommand Merge(TransactionItem olderTransaction)
	{
		throw new InvalidOperationException("Cannot update the old value from a non-CollectionTransaction type.");
	}

	public override void EnqueueEvents(TransactedEventManager eventManager, NotificationOrder order)
	{
	}
}
