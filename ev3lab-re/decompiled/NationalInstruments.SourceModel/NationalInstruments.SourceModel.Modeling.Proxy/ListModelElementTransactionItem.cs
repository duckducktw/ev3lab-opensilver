using System;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ListModelElementTransactionItem : TransactionItem
{
	private ListModelElement _listProxy;

	private XamlElement _oldValue;

	private XamlElement _newValue;

	private int _index;

	private ListChangeTypes _changeType;

	public ListModelElementTransactionItem(ListModelElement listProxy, ListChangeTypes changeType, XamlElement oldValue, XamlElement newValue, int index)
		: base(listProxy)
	{
		_listProxy = listProxy;
		_changeType = changeType;
		_oldValue = oldValue;
		_newValue = newValue;
		_index = index;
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
		case ListChangeTypes.Add:
			_listProxy.InsertWithoutTransaction(_index, _newValue);
			break;
		case ListChangeTypes.Remove:
			_listProxy.RemoveWithoutTransaction(_index);
			break;
		case ListChangeTypes.Replace:
			_listProxy.ReplaceWithoutTransaction(_index, _newValue);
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
			_listProxy.RemoveWithoutTransaction(_index);
			break;
		case ListChangeTypes.Remove:
			_listProxy.InsertWithoutTransaction(_index, _oldValue);
			break;
		case ListChangeTypes.Replace:
			_listProxy.ReplaceWithoutTransaction(_index, _oldValue);
			break;
		case ListChangeTypes.Insert:
		case ListChangeTypes.Move:
			break;
		}
	}

	public override void EnqueueEvents(TransactedEventManager eventManager, NotificationOrder order)
	{
		if (State != TransactionState.Cancelled)
		{
			NotifyCollectionChangedEventArgs e;
			switch (order)
			{
			case NotificationOrder.CommitOrder:
			case NotificationOrder.AnyOrder:
				e = _changeType switch
				{
					ListChangeTypes.Add => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, _newValue, _index), 
					ListChangeTypes.Clear => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset), 
					ListChangeTypes.Move => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset), 
					ListChangeTypes.Remove => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, _oldValue, _index), 
					ListChangeTypes.Replace => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, _newValue, _oldValue, _index), 
					_ => throw new NotSupportedException("unknown change type"), 
				};
				break;
			case NotificationOrder.RollbackOrder:
				e = _changeType switch
				{
					ListChangeTypes.Add => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, _newValue, _index), 
					ListChangeTypes.Clear => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset), 
					ListChangeTypes.Move => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset), 
					ListChangeTypes.Remove => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, _oldValue, _index), 
					ListChangeTypes.Replace => new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, _oldValue, _newValue, _index), 
					_ => throw new NotSupportedException("unknown change type"), 
				};
				break;
			default:
				throw new NotSupportedException("unknown order");
			}
			_listProxy.EnqueueCollectionChanged(eventManager, this, e);
		}
	}
}
