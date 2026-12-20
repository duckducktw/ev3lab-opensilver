using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("ParentChildAlias {AliasTransactionType} on {AliasedObject.GetType().Name} at {AliasIndex}")]
public class ParentChildAliasTransactionItem<T> : TransactionItem where T : Element
{
	private readonly T _aliasedObject;

	private readonly int _aliasIndex;

	private readonly ITransactedCollection<T> _aliasedCollection;

	private readonly InsertChildAlias<T> _insertAlias;

	private readonly RemoveChildAlias<T> _removeAlias;

	public T AliasedObject => _aliasedObject;

	public int AliasIndex => _aliasIndex;

	private AliasTransactionType AliasTransactionType { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "unalias", Justification = "TODO")]
	public ParentChildAliasTransactionItem(T childObject, int aliasIndex, ITransactedCollection<T> aliasedCollection, InsertChildAlias<T> aliasDelegate, RemoveChildAlias<T> unaliasDelegate, AliasTransactionType aliasTransactionType)
		: base(childObject)
	{
		_aliasedObject = childObject;
		_aliasIndex = aliasIndex;
		_aliasedCollection = aliasedCollection;
		_insertAlias = aliasDelegate;
		_removeAlias = unaliasDelegate;
		AliasTransactionType = aliasTransactionType;
	}

	public override void Recommit(bool reportEvents, TransactionItemCallbackReason reason)
	{
		if (AliasTransactionType == AliasTransactionType.AddAlias)
		{
			_insertAlias(_aliasIndex, _aliasedObject);
		}
		else if (AliasTransactionType == AliasTransactionType.RemoveAlias)
		{
			_removeAlias(_aliasedObject);
		}
	}

	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		if (AliasTransactionType == AliasTransactionType.AddAlias)
		{
			_removeAlias(_aliasedObject);
		}
		else if (AliasTransactionType == AliasTransactionType.RemoveAlias)
		{
			_insertAlias(_aliasIndex, _aliasedObject);
		}
	}

	public override bool CanMerge(TransactionItem olderTransaction)
	{
		return false;
	}

	public override CollapseCommand Merge(TransactionItem olderTransaction)
	{
		throw new NotImplementedException();
	}

	public override void EnqueueEvents(TransactedEventManager eventManager, NotificationOrder order)
	{
		if (State == TransactionState.Cancelled)
		{
			return;
		}
		if (order == NotificationOrder.CommitOrder || order == NotificationOrder.AnyOrder)
		{
			if (AliasTransactionType == AliasTransactionType.AddAlias)
			{
				NotifyCollectionChangedEventArgs e = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, TargetElement, _aliasIndex);
				_aliasedCollection.EnqueueCollectionChanged(eventManager, this, e);
			}
			else if (AliasTransactionType == AliasTransactionType.RemoveAlias)
			{
				NotifyCollectionChangedEventArgs e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, TargetElement, _aliasIndex);
				_aliasedCollection.EnqueueCollectionChanged(eventManager, this, e2);
			}
		}
		else if (AliasTransactionType == AliasTransactionType.AddAlias)
		{
			NotifyCollectionChangedEventArgs e3 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, TargetElement, _aliasIndex);
			_aliasedCollection.EnqueueCollectionChanged(eventManager, this, e3);
		}
		else if (AliasTransactionType == AliasTransactionType.RemoveAlias)
		{
			NotifyCollectionChangedEventArgs e4 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, TargetElement, _aliasIndex);
			_aliasedCollection.EnqueueCollectionChanged(eventManager, this, e4);
		}
	}
}
