using System;
using System.Collections.Specialized;
using System.Diagnostics;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("ParentChild {ChangeType} on {TargetElement.GetType().Name} {(TargetElement is Connectable) ? ((Connectable)TargetElement).Identifier : \"\"}, old parent {(ChangeType==ParentChildChangeType.Remove || ChangeType==ParentChildChangeType.Move) ? OldParent.GetType().Name : null} i={OldChildIndex} to new parent {(ChangeType==ParentChildChangeType.Insert || ChangeType==ParentChildChangeType.Move) ? NewParent.GetType().Name : null} i={NewChildIndex}")]
public class ParentChildTransactionItem : TransactionItem
{
	private readonly InsertChild _newInserter;

	private readonly Element _newParent;

	private readonly int _newParentIndex;

	private readonly RemoveChild _newRemover;

	private readonly InsertChild _oldInserter;

	private readonly Element _oldParent;

	private readonly int _oldParentIndex;

	private readonly RemoveChild _oldRemover;

	public ParentChildChangeType ChangeType
	{
		get
		{
			if (_newParent != null && _oldParent != null)
			{
				return ParentChildChangeType.Move;
			}
			if (_newParent != null && _oldParent == null)
			{
				return ParentChildChangeType.Insert;
			}
			if (_newParent == null && _oldParent != null)
			{
				return ParentChildChangeType.Remove;
			}
			throw new InvalidOperationException("This transaction item is bogus");
		}
	}

	public Element AnyParent => _newParent ?? _oldParent;

	public Element NewParent => _newParent;

	public Element OldParent => _oldParent;

	public int OldChildIndex => _oldParentIndex;

	public int NewChildIndex => _newParentIndex;

	public ParentChildTransactionItem(Element targetElement, Element oldParent, int oldParentIndex, Element newParent, int newParentIndex, InsertChild oldInserter, InsertChild newInserter, RemoveChild oldRemover, RemoveChild newRemover)
		: base(targetElement)
	{
		_oldParent = oldParent;
		_oldParentIndex = oldParentIndex;
		_newParent = newParent;
		_newParentIndex = newParentIndex;
		_oldInserter = oldInserter;
		_newInserter = newInserter;
		_oldRemover = oldRemover;
		_newRemover = newRemover;
	}

	public override void Recommit(bool reportEvents, TransactionItemCallbackReason reason)
	{
		if (_oldRemover != null)
		{
			_oldRemover(TargetElement as Element, reason);
		}
		if (_newInserter != null)
		{
			_newInserter(_newParentIndex, TargetElement as Element, reason);
		}
		State = TransactionState.Committed;
	}

	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		if (_newRemover != null)
		{
			_newRemover(TargetElement as Element, reason);
		}
		if (_oldInserter != null)
		{
			_oldInserter(_oldParentIndex, TargetElement as Element, reason);
		}
		if (State == TransactionState.Committed)
		{
			State = TransactionState.RolledBack;
		}
		else if (State == TransactionState.Active)
		{
			State = TransactionState.Cancelled;
		}
	}

	public override bool CanMerge(TransactionItem olderTransaction)
	{
		if (olderTransaction is ParentChildTransactionItem parentChildTransactionItem && parentChildTransactionItem.TargetElement == TargetElement)
		{
			return true;
		}
		return false;
	}

	public override CollapseCommand Merge(TransactionItem olderTransaction)
	{
		if (!(olderTransaction is ParentChildTransactionItem))
		{
			throw new InvalidOperationException("Older transaction is incompatible with this parent child transaction");
		}
		return CollapseCommand.DontCollapse;
	}

	public override void EnqueueEvents(TransactedEventManager eventManager, NotificationOrder order)
	{
		if (State == TransactionState.Cancelled)
		{
			return;
		}
		if (order == NotificationOrder.CommitOrder || order == NotificationOrder.AnyOrder)
		{
			if (_oldParent != null)
			{
				NotifyCollectionChangedEventArgs e = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, TargetElement, _oldParentIndex);
				((ITransactedCollection<Element>)_oldParent.Children).EnqueueCollectionChanged(eventManager, this, e);
			}
			if (_newParent != null)
			{
				NotifyCollectionChangedEventArgs e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, TargetElement, _newParentIndex);
				((ITransactedCollection<Element>)_newParent.Children).EnqueueCollectionChanged(eventManager, this, e2);
			}
		}
		else
		{
			if (_newParent != null)
			{
				NotifyCollectionChangedEventArgs e3 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, TargetElement, _newParentIndex);
				((ITransactedCollection<Element>)_newParent.Children).EnqueueCollectionChanged(eventManager, this, e3);
			}
			if (_oldParent != null)
			{
				NotifyCollectionChangedEventArgs e4 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, TargetElement, _oldParentIndex);
				((ITransactedCollection<Element>)_oldParent.Children).EnqueueCollectionChanged(eventManager, this, e4);
			}
		}
	}
}
