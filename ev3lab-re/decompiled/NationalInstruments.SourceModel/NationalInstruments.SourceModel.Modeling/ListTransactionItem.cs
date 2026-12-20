using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class ListTransactionItem : TransactionItem
{
	private ListChangeTypes _changeType;

	private IList _collection;

	private IList _collectionCache;

	private object _oldValue;

	private object _newValue;

	private int _index;

	public ListTransactionItem(Element owner, IList transactedList, ListChangeTypes changeType, object oldValue, object newValue, int index)
		: base(owner)
	{
		_changeType = changeType;
		_collection = transactedList;
		_oldValue = oldValue;
		_newValue = newValue;
		_index = index;
		if (_changeType == ListChangeTypes.Clear)
		{
			_collectionCache = new List<object>();
			{
				foreach (object item in _collection)
				{
					_collectionCache.Add(item);
				}
				return;
			}
		}
		_collectionCache = null;
	}

	public override void Recommit(bool reportEvents, TransactionItemCallbackReason reason)
	{
		switch (_changeType)
		{
		case ListChangeTypes.Replace:
			_collection[_index] = _newValue;
			break;
		case ListChangeTypes.Clear:
			_collection.Clear();
			break;
		case ListChangeTypes.Add:
			_collection.Add(_newValue);
			break;
		case ListChangeTypes.Remove:
			_collection.Remove(_oldValue);
			break;
		case ListChangeTypes.Insert:
		case ListChangeTypes.Move:
			break;
		}
	}

	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		switch (_changeType)
		{
		case ListChangeTypes.Add:
			_collection.Remove(_newValue);
			break;
		case ListChangeTypes.Remove:
			_collection.Insert(_index, _oldValue);
			break;
		case ListChangeTypes.Replace:
			_collection[_index] = _oldValue;
			break;
		case ListChangeTypes.Clear:
			_collection.Clear();
			{
				foreach (object item in _collectionCache)
				{
					_collection.Add(item);
				}
				break;
			}
		case ListChangeTypes.Insert:
		case ListChangeTypes.Move:
			break;
		}
	}

	public override bool CanMerge(TransactionItem olderTransaction)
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
