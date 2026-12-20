using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class GenericDictionaryTransactionItem<TKey, TValue> : TransactionItem
{
	private TValue _oldValue;

	private TValue _newValue;

	private TKey _key;

	private DictionaryChangeTypes _changeType;

	private IDictionary<TKey, TValue> _transactedDictionary;

	public TKey Key => _key;

	public TValue OldValue => _oldValue;

	public TValue NewValue => _newValue;

	public DictionaryChangeTypes ChangeType => _changeType;

	public GenericDictionaryTransactionItem(Element ownerElement, IDictionary<TKey, TValue> transactedDictionary, TValue oldValue, TValue newValue, TKey key, DictionaryChangeTypes changeType)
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
		return CollapseCommand.DontCollapse;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override void Recommit(bool fireEvents, TransactionItemCallbackReason reason)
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

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override void Rollback(bool fireEvents, TransactionItemCallbackReason reason)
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
