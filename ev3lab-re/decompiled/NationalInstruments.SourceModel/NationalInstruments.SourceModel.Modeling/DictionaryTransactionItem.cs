using System;
using System.Collections;

namespace NationalInstruments.SourceModel.Modeling;

public class DictionaryTransactionItem : TransactionItem
{
	private object _oldValue;

	private object _newValue;

	private object _key;

	private DictionaryChangeTypes _changeType;

	private IDictionary _transactedDictionary;

	public DictionaryTransactionItem(Element ownerElement, IDictionary transactedDictionary, object oldValue, object newValue, object key, DictionaryChangeTypes changeType)
		: base(ownerElement)
	{
		_oldValue = oldValue;
		_newValue = newValue;
		_key = key;
		_changeType = changeType;
		_transactedDictionary = transactedDictionary;
	}

	public override bool CanMerge(TransactionItem olderTransaction)
	{
		return false;
	}

	public override CollapseCommand Merge(TransactionItem olderTransaction)
	{
		throw new NotImplementedException();
	}

	public override void Recommit(bool reportEvents, TransactionItemCallbackReason reason)
	{
		switch (_changeType)
		{
		case DictionaryChangeTypes.Add:
		case DictionaryChangeTypes.Replace:
			_transactedDictionary[_key] = _newValue;
			break;
		case DictionaryChangeTypes.Clear:
			_transactedDictionary.Remove(_key);
			break;
		}
	}

	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		switch (_changeType)
		{
		case DictionaryChangeTypes.Add:
			_transactedDictionary.Remove(_key);
			break;
		case DictionaryChangeTypes.Replace:
		case DictionaryChangeTypes.Clear:
			_transactedDictionary[_key] = _oldValue;
			break;
		}
	}

	public override void EnqueueEvents(TransactedEventManager eventManager, NotificationOrder order)
	{
	}
}
