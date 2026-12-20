using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class DictionaryModelElementTransactionItem : TransactionItem
{
	private DictionaryModelElement _dictionaryProxy;

	private DictionaryChangeTypes _changeType;

	private XamlElement _oldValue;

	private XamlElement _newValue;

	private object _key;

	public DictionaryModelElementTransactionItem(DictionaryModelElement dictionaryProxy, DictionaryChangeTypes changeType, XamlElement oldValue, XamlElement newValue, object key)
		: base(dictionaryProxy)
	{
		_dictionaryProxy = dictionaryProxy;
		_changeType = changeType;
		_oldValue = oldValue;
		_newValue = newValue;
		_key = key;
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
			_dictionaryProxy.AddWithoutTransaction(_key, _newValue);
			break;
		case DictionaryChangeTypes.Clear:
			_dictionaryProxy.RemoveWithoutTransaction(_key);
			break;
		case DictionaryChangeTypes.Replace:
			_dictionaryProxy.ReplaceWithoutTransaction(_key, _newValue);
			break;
		}
	}

	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		switch (_changeType)
		{
		case DictionaryChangeTypes.Add:
			_dictionaryProxy.RemoveWithoutTransaction(_key);
			break;
		case DictionaryChangeTypes.Clear:
			_dictionaryProxy.AddWithoutTransaction(_key, _oldValue);
			break;
		case DictionaryChangeTypes.Replace:
			_dictionaryProxy.ReplaceWithoutTransaction(_key, _oldValue);
			break;
		}
	}

	public override void EnqueueEvents(TransactedEventManager eventManager, NotificationOrder order)
	{
	}
}
