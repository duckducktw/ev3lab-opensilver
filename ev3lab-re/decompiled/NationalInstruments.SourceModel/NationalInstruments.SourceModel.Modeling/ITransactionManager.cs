using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public interface ITransactionManager
{
	bool DefaultDirtyState { get; set; }

	bool IsDirty { get; }

	bool IsLastUserTransactionASaveMarker { get; }

	bool IsTransactionStarted { get; }

	bool IsTransacting { get; }

	bool IsOuterTransactionAUser { get; }

	bool HasUndoableTransactions { get; }

	int UndoStackBounds { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Redoable", Justification = "TODO")]
	bool HasRedoableTransactions { get; }

	bool DiscardTransactionsOnCommit { get; set; }

	ContainedItemCategory ActiveTransactionContainedItems { get; }

	Transaction ActiveCompositeTransaction { get; }

	IAsyncTransactionCreator ActiveTransactionOwner { get; }

	bool InAtomicAction { get; }

	bool InAtomicActionOrNotification { get; }

	event EventHandler<TransactionEventArgs> TransactionStarted;

	event EventHandler<TransactionEventArgs> TransactionCommitted;

	event EventHandler<TransactionEventArgs> TransactionStateChanged;

	event EventHandler<TransactionEventArgs> TransactionEnded;

	event EventHandler<TransactionEventArgs> OutermostTransactionEnding;

	event EventHandler<EventArgs> BindModelElements;

	event EventHandler<AtomicActionCompleteEventArgs> AtomicActionComplete;

	void SetActiveTransactionContainedItems(ContainedItemCategory category);

	BeginTransactionState ShouldBeginTransaction();

	IActiveTransaction BeginTransaction(string description, TransactionPurpose transactionType);

	IDisposable BeginAtomicAction();

	IActiveTransaction BeginAsyncTransaction(string description, IAsyncTransactionCreator forWho);

	void CancelAsyncTransactions();

	void CommitAsyncTransactions();

	ICompletedTransaction EndAsyncTransaction(IAsyncTransactionCreator owner, bool cancel);

	ICompletedTransaction RollbackLastCommittedTransaction();

	ICompletedTransaction RecommitLastRolledBackTransaction();

	ICompletedTransaction RollbackLastCommittedUserTransaction();

	void DiscardAllTransactions();

	void DiscardCommittedTransactionsThroughTransaction(ICompletedTransaction completedTransaction);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rolledback", Justification = "TODO")]
	void DiscardRolledbackTransactionsThroughTransaction(ICompletedTransaction completedTransaction);

	void DiscardUnsafelyLastCommittedUserTransaction();

	void RecommitThroughTransaction(ICompletedTransaction completedTransaction);

	void RollbackThroughTransaction(ICompletedTransaction completedTransaction);

	bool WillLastTransactionRollbackForceOtherRollbacks();

	void SetLastUserTransactionAsSaveMarker();

	void AcquireBackgroundReadLock();

	void ReleaseBackgroundReadLock();

	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "object", Justification = "API")]
	void AttachPostTransactionDelegate(object registeringObject, PostTransactionExecutor transactionDelegate);

	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "object", Justification = "API")]
	void RemovePostTransactionDelegate(object registeringObject, PostTransactionExecutor transactionDelegate);

	void QueueWork(IQueuedTransactedWork work);

	void NotifySourceFileLeaving();
}
