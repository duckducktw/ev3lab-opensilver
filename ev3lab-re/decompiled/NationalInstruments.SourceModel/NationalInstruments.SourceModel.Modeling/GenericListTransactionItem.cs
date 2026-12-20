using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("GenericList {ChangeType} on {TargetElement.GetType().Name}'s collection, old value {OldValue} new value {NewValue}")]
public class GenericListTransactionItem<T> : TransactionItem
{
	private ListChangeTypes _changeType;

	private IList<T> _collection;

	private T _oldValue;

	private T _newValue;

	private int _index;

	public T NewValue
	{
		get
		{
			return _newValue;
		}
		set
		{
			_newValue = value;
		}
	}

	public T OldValue
	{
		get
		{
			return _oldValue;
		}
		set
		{
			_oldValue = value;
		}
	}

	protected IList<T> Collection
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

	protected ListChangeTypes ChangeType
	{
		get
		{
			return _changeType;
		}
		set
		{
			_changeType = value;
		}
	}

	public GenericListTransactionItem(Element owner, IList<T> transactedList, ListChangeTypes changeType, T oldValue, T newValue, int index)
		: base(owner)
	{
		_changeType = changeType;
		_collection = transactedList;
		_oldValue = oldValue;
		_newValue = newValue;
		_index = index;
	}

	public override void Recommit(bool reportEvents, TransactionItemCallbackReason reason)
	{
		switch (_changeType)
		{
		case ListChangeTypes.Replace:
			_collection[_index] = _newValue;
			break;
		case ListChangeTypes.Add:
			_collection.Add(_newValue);
			break;
		case ListChangeTypes.Remove:
			_collection.Remove(_oldValue);
			break;
		case ListChangeTypes.Insert:
			_collection.Insert(_index, _newValue);
			break;
		case ListChangeTypes.Move:
			break;
		}
	}

	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		switch (_changeType)
		{
		case ListChangeTypes.Replace:
			_collection[_index] = _oldValue;
			break;
		case ListChangeTypes.Add:
			_collection.Remove(_newValue);
			break;
		case ListChangeTypes.Remove:
			_collection.Insert(_index, _oldValue);
			break;
		case ListChangeTypes.Insert:
			_collection.RemoveAt(_index);
			break;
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
		if (_collection is ITransactedCollection<T> transactedCollection && State != TransactionState.Cancelled)
		{
			if (false)
			{
				transactedCollection.EnqueueCollectionChanged(eventManager, this, CreateEventArgs(ConvertListActiontoNotifyAction(_changeType)));
			}
			else
			{
				transactedCollection.EnqueueCollectionChanged(eventManager, this, CreateEventArgs(ConvertListActiontoNotifyAction(_changeType)));
			}
		}
	}

	private NotifyCollectionChangedEventArgs CreateEventArgs(NotifyCollectionChangedAction listChangeType)
	{
		return listChangeType switch
		{
			NotifyCollectionChangedAction.Add => new NotifyCollectionChangedEventArgs(listChangeType, _newValue, _index), 
			NotifyCollectionChangedAction.Remove => new NotifyCollectionChangedEventArgs(listChangeType, _oldValue, _index), 
			NotifyCollectionChangedAction.Reset => new NotifyCollectionChangedEventArgs(listChangeType), 
			NotifyCollectionChangedAction.Replace => new NotifyCollectionChangedEventArgs(listChangeType, _newValue, _oldValue, _index), 
			_ => new NotifyCollectionChangedEventArgs(listChangeType, _newValue, _oldValue, _index), 
		};
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TOOD")]
	private NotifyCollectionChangedAction ConvertListActiontoNotifyAction(ListChangeTypes listChangeType)
	{
		return listChangeType switch
		{
			ListChangeTypes.Add => NotifyCollectionChangedAction.Add, 
			ListChangeTypes.Remove => NotifyCollectionChangedAction.Remove, 
			ListChangeTypes.Clear => NotifyCollectionChangedAction.Reset, 
			ListChangeTypes.Replace => NotifyCollectionChangedAction.Replace, 
			_ => NotifyCollectionChangedAction.Add, 
		};
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TOOD")]
	private NotifyCollectionChangedAction ConvertListActiontoReverseNotifyAction(ListChangeTypes listChangeType)
	{
		return listChangeType switch
		{
			ListChangeTypes.Add => NotifyCollectionChangedAction.Remove, 
			ListChangeTypes.Remove => NotifyCollectionChangedAction.Add, 
			ListChangeTypes.Clear => NotifyCollectionChangedAction.Reset, 
			ListChangeTypes.Replace => NotifyCollectionChangedAction.Replace, 
			_ => NotifyCollectionChangedAction.Add, 
		};
	}
}
