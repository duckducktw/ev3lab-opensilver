using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Modeling;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(TransactionManager))]
[SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "Who cares")]
public class TransactionManager : ITransactionManager, ITransactionRecruiter, INotifyPropertyChanged
{
	private ITransactionEvaluator _transactionEvaluator;

	private IRuleRegistrar _ruleRegistrar;

	private ITransactionHelper _transactionHelper;

	private Stack<Transaction> _activeTransactions;

	private List<Transaction> _undoList;

	private List<Transaction> _redoList;

	private EventHandler<TransactionEventArgs> _transactionStarted;

	private EventHandler<TransactionEventArgs> _transactionEnded;

	private EventHandler<TransactionEventArgs> _transactionCommitted;

	private EventHandler<EventArgs> _bindModelElements;

	private EventHandler<TransactionEventArgs> _transactionStateChanged;

	private EventHandler<TransactionEventArgs> _outermostTransactionEnding;

	private bool _rollingBackOrRecommitting;

	private bool _notifying;

	private TransactionContext _transactionContext;

	private object _lock = new object();

	private Stack<ActiveAsyncTransaction> _asyncTransactions;

	private Stack<Transaction> _clientTransactions;

	private bool _clearRedoStackOnNextCommit;

	private List<IQueuedTransactedWork> _queuedWork = new List<IQueuedTransactedWork>();

	private bool _inDiscardCommitted;

	private bool _inDiscardRolledback;

	private bool _defaultDirtyState;

	private bool _emptyCommittedTransactionSaveMarker;

	private int _atomicActionCount;

	private bool _atomicActionCompleting;

	private static int _transactionStackBounds = 100;

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public AsyncTransactionAvoider AsyncTransactionAvoider { get; set; }

	internal List<Transaction> UndoList => _undoList;

	internal List<Transaction> RedoList => _redoList;

	public bool HasUndoableTransactions
	{
		get
		{
			Transaction transaction = _undoList.Where((Transaction t) => t.Purpose == TransactionPurpose.User).FirstOrDefault();
			if (transaction != null)
			{
				return true;
			}
			return false;
		}
	}

	public int UndoStackBounds => _transactionStackBounds;

	public bool HasRedoableTransactions
	{
		get
		{
			Transaction transaction = _redoList.Where((Transaction t) => t.Purpose == TransactionPurpose.User || t.Purpose == TransactionPurpose.UserNonDirtying).FirstOrDefault();
			if (transaction != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool DiscardTransactionsOnCommit { get; set; }

	public ContainedItemCategory ActiveTransactionContainedItems
	{
		get
		{
			if (IsTransactionStarted)
			{
				return _activeTransactions.First().ContainedItemCategory;
			}
			return ContainedItemCategory.NoTransaction;
		}
	}

	private Transaction TopClientTransaction
	{
		get
		{
			if (!_clientTransactions.Any())
			{
				return null;
			}
			return _clientTransactions.Peek();
		}
	}

	public Transaction ActiveCompositeTransaction
	{
		get
		{
			if (IsTransactionStarted)
			{
				return _activeTransactions.Peek();
			}
			return null;
		}
	}

	public bool DefaultDirtyState
	{
		get
		{
			return _defaultDirtyState;
		}
		set
		{
			_defaultDirtyState = value;
			if (_defaultDirtyState)
			{
				ClearSaveMarkers();
			}
			NotifyPropertyChanged("IsDirty");
		}
	}

	public bool IsDirty => !IsLastUserTransactionASaveMarker;

	public bool IsLastUserTransactionASaveMarker
	{
		get
		{
			Transaction transaction = GetCommittedDirtyingUserTransactions().LastOrDefault();
			if (transaction != null)
			{
				return transaction.IsSaveMarker;
			}
			if (!DiscardTransactionsOnCommit && _emptyCommittedTransactionSaveMarker)
			{
				return true;
			}
			if (_redoList.Count > 0)
			{
				if (_redoList.Any((Transaction t) => t.Purpose == TransactionPurpose.User && t.IsSaveMarker))
				{
					return false;
				}
				return !DefaultDirtyState;
			}
			return !DefaultDirtyState;
		}
	}

	public bool IsTransactionStarted => _activeTransactions.Count > 0;

	public bool IsTransacting
	{
		get
		{
			if (!IsTransactionStarted)
			{
				return _rollingBackOrRecommitting;
			}
			return true;
		}
	}

	public bool IsOuterTransactionAUser
	{
		get
		{
			if (_activeTransactions.Count <= 0)
			{
				return false;
			}
			return _activeTransactions.Last().Purpose == TransactionPurpose.User;
		}
	}

	internal Transaction OutermostActiveTransaction
	{
		get
		{
			if (_activeTransactions.Count <= 0)
			{
				return null;
			}
			return _activeTransactions.Last();
		}
	}

	[Import(AllowRecomposition = true)]
	public ITransactionLogger TransactionLogger { get; set; }

	public TransactionContext TransactionContext => _transactionContext;

	public RecruiterType RecruiterType { get; private set; }

	public IList<TransactionItem> Items
	{
		get
		{
			throw new InvalidOperationException("cannot release transaction items from a durable transaction manager");
		}
	}

	public bool InAtomicAction => _atomicActionCount != 0;

	public bool InAtomicActionOrNotification
	{
		get
		{
			if (!InAtomicAction)
			{
				return _atomicActionCompleting;
			}
			return true;
		}
	}

	public IAsyncTransactionCreator ActiveTransactionOwner
	{
		get
		{
			if (_asyncTransactions.Any())
			{
				ActiveAsyncTransaction activeAsyncTransaction = _asyncTransactions.Peek();
				return activeAsyncTransaction.Owner;
			}
			return null;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<AtomicActionCompleteEventArgs> AtomicActionComplete;

	public event EventHandler<TransactionEventArgs> TransactionStarted
	{
		add
		{
			_transactionStarted = (EventHandler<TransactionEventArgs>)Delegate.Combine(_transactionStarted, value);
		}
		remove
		{
			_transactionStarted = (EventHandler<TransactionEventArgs>)Delegate.Remove(_transactionStarted, value);
		}
	}

	public event EventHandler<TransactionEventArgs> TransactionEnded
	{
		add
		{
			_transactionEnded = (EventHandler<TransactionEventArgs>)Delegate.Combine(_transactionEnded, value);
		}
		remove
		{
			_transactionEnded = (EventHandler<TransactionEventArgs>)Delegate.Remove(_transactionEnded, value);
		}
	}

	public event EventHandler<EventArgs> BindModelElements
	{
		add
		{
			_bindModelElements = (EventHandler<EventArgs>)Delegate.Combine(_bindModelElements, value);
		}
		remove
		{
			_bindModelElements = (EventHandler<EventArgs>)Delegate.Remove(_bindModelElements, value);
		}
	}

	public event EventHandler<TransactionEventArgs> TransactionStateChanged
	{
		add
		{
			_transactionStateChanged = (EventHandler<TransactionEventArgs>)Delegate.Combine(_transactionStateChanged, value);
		}
		remove
		{
			_transactionStateChanged = (EventHandler<TransactionEventArgs>)Delegate.Remove(_transactionStateChanged, value);
		}
	}

	public event EventHandler<TransactionEventArgs> TransactionCommitted
	{
		add
		{
			_transactionCommitted = (EventHandler<TransactionEventArgs>)Delegate.Combine(_transactionCommitted, value);
		}
		remove
		{
			_transactionCommitted = (EventHandler<TransactionEventArgs>)Delegate.Combine(_transactionCommitted, value);
		}
	}

	public event EventHandler<TransactionEventArgs> OutermostTransactionEnding
	{
		add
		{
			_outermostTransactionEnding = (EventHandler<TransactionEventArgs>)Delegate.Combine(_outermostTransactionEnding, value);
		}
		remove
		{
			_outermostTransactionEnding = (EventHandler<TransactionEventArgs>)Delegate.Remove(_outermostTransactionEnding, value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public TransactionManager()
	{
		RecruiterType = RecruiterType.Rooted;
	}

	internal void SetTransactionEvaluator(ITransactionEvaluator evaluator)
	{
		_transactionEvaluator = evaluator;
	}

	internal void SetRuleRegistrar(IRuleRegistrar registrar)
	{
		_ruleRegistrar = registrar;
	}

	internal void SetTransactionHelper(ITransactionHelper helper)
	{
		_transactionHelper = helper;
		InitializeTransactions();
	}

	public void AttachPostTransactionDelegate(object registeringObject, PostTransactionExecutor transactionDelegate)
	{
		PostTransactionInfo postTransactionInfo = new PostTransactionInfo();
		postTransactionInfo.Delegate = transactionDelegate;
		postTransactionInfo.RegisteringObject = registeringObject;
		PostTransactionInfo info = postTransactionInfo;
		ActiveCompositeTransaction.AddPostTransactionInfo(info);
	}

	public void RemovePostTransactionDelegate(object registeringObject, PostTransactionExecutor transactionDelegate)
	{
		PostTransactionInfo postTransactionInfo = new PostTransactionInfo();
		postTransactionInfo.Delegate = transactionDelegate;
		postTransactionInfo.RegisteringObject = registeringObject;
		PostTransactionInfo delegateInfo = postTransactionInfo;
		foreach (Transaction activeTransaction in _activeTransactions)
		{
			RemoveMatchingDelegatesFromTransaction(activeTransaction, delegateInfo);
		}
		for (int num = _undoList.Count - 1; num >= 0; num--)
		{
			RemoveMatchingDelegatesFromTransaction(_undoList[num], delegateInfo);
		}
		for (int i = 0; i < _redoList.Count; i++)
		{
			RemoveMatchingDelegatesFromTransaction(_redoList[i], delegateInfo);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void RemoveMatchingDelegatesFromTransaction(Transaction transaction, PostTransactionInfo delegateInfo)
	{
		List<PostTransactionInfo> list = new List<PostTransactionInfo>();
		foreach (PostTransactionInfo postTransactionDelegate in transaction.PostTransactionDelegates)
		{
			if (postTransactionDelegate.MatchesOther(delegateInfo))
			{
				list.Add(postTransactionDelegate);
				break;
			}
		}
		foreach (PostTransactionInfo item in list)
		{
			transaction.RemovePostTransactionInfo(item);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "NestedTransactions", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "ActiveTransactionContainedItems", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "TransactionItems", Justification = "TODO")]
	public void SetActiveTransactionContainedItems(ContainedItemCategory category)
	{
		ContainedItemCategory activeTransactionContainedItems = ActiveTransactionContainedItems;
		if (activeTransactionContainedItems != category)
		{
			if (activeTransactionContainedItems != ContainedItemCategory.Unspecified)
			{
				throw new InvalidOperationException("Cannot change ActiveTransactionContainedItems when current value is not Unspecified");
			}
			if (category != ContainedItemCategory.TransactionItems && category != ContainedItemCategory.NestedTransactions)
			{
				throw new InvalidOperationException("Can only change ActiveTransactionContainedItems to TransactionItems or NestedTransactions");
			}
			_activeTransactions.First().ContainedItemCategory = category;
		}
	}

	private void AddTransaction(TransactionItem transaction)
	{
		if (ShouldBeginTransaction() != BeginTransactionState.CannotBeginOne)
		{
			if (ActiveCompositeTransaction != null)
			{
				TransactionLogger.LogTransactionItem(transaction);
				transaction.ParentTransaction = ActiveCompositeTransaction;
				ActiveCompositeTransaction.AddTransactionItem(transaction, flattening: false);
				_transactionEvaluator.TransactionItemAdded(transaction, TransactionContext);
				return;
			}
			throw new InvalidOperationException("You must have an active composite transaction already added to the manager");
		}
		throw new InvalidOperationException("It is an error to try to add new transaction items while rolling back or recommitting a transaction");
	}

	public void RecordTransaction(TransactionItem item)
	{
		AddTransaction(item);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void MergeRecruiter(ITransactionRecruiter nestedRecruiter)
	{
		if (nestedRecruiter == null)
		{
			return;
		}
		List<TransactionItem> list = new List<TransactionItem>(nestedRecruiter.Items);
		CollapseTransactions(list, skipAlreadyRunRules: false);
		foreach (TransactionItem item in list)
		{
			_ruleRegistrar.ProcessMergedTransactionItem(item);
			AddTransaction(item);
		}
		nestedRecruiter.Items.Clear();
	}

	public void DiscardAllTransactions()
	{
		if (!IsTransactionStarted)
		{
			if (_undoList.Any())
			{
				DiscardCommittedTransactionsThroughTransaction(_undoList[_undoList.Count - 1]);
			}
			if (_redoList.Any())
			{
				DiscardRolledbackTransactionsThroughTransaction(_redoList[_redoList.Count - 1]);
			}
		}
	}

	public void DiscardRolledbackTransactionsThroughTransaction(ICompletedTransaction completedTransaction)
	{
		if (_inDiscardRolledback)
		{
			return;
		}
		Transaction item = completedTransaction as Transaction;
		int num = _redoList.IndexOf(item);
		if (num == -1)
		{
			return;
		}
		HashSet<Transaction> hashSet = new HashSet<Transaction>();
		for (int num2 = num; num2 >= 0; num2--)
		{
			List<Transaction> list = new List<Transaction>();
			_redoList[num2].GetLinkedTransactionsIncludingThisOne(list);
			foreach (Transaction item2 in list)
			{
				hashSet.Add(item2);
			}
		}
		_inDiscardRolledback = true;
		foreach (Transaction item3 in hashSet)
		{
			if (item3.TransactionManager != this)
			{
				item3.TransactionManager.DiscardRolledbackTransactionsThroughTransaction(item3);
			}
			else
			{
				item3.TransactionManager.DirectlyDiscardRolledbackTransaction(item3);
			}
		}
		_inDiscardRolledback = false;
	}

	public void DiscardCommittedTransactionsThroughTransaction(ICompletedTransaction completedTransaction)
	{
		if (_inDiscardCommitted || DiscardTransactionsOnCommit)
		{
			return;
		}
		Transaction transaction = completedTransaction as Transaction;
		int num = _undoList.IndexOf(transaction);
		if (num != -1)
		{
			HashSet<Transaction> hashSet = new HashSet<Transaction>();
			for (int num2 = num; num2 >= 0; num2--)
			{
				List<Transaction> list = new List<Transaction>();
				_undoList[num2].GetLinkedTransactionsIncludingThisOne(list);
				foreach (Transaction item in list)
				{
					hashSet.Add(item);
				}
			}
			_inDiscardCommitted = true;
			foreach (Transaction item2 in hashSet)
			{
				if (item2.TransactionManager != this)
				{
					item2.TransactionManager.DiscardCommittedTransactionsThroughTransaction(item2);
				}
				else
				{
					item2.TransactionManager.DirectlyDiscardCommittedTransaction(item2);
				}
			}
			if (hashSet.Any((Transaction t) => t.Purpose == TransactionPurpose.User))
			{
				DefaultDirtyState = true;
			}
			_inDiscardCommitted = false;
		}
		else if (transaction.Transactions.Any())
		{
			throw new InvalidOperationException("Cannot discard transaction that has not been committed");
		}
	}

	public void DiscardUnsafelyLastCommittedUserTransaction()
	{
		if (_clientTransactions.Count != 0)
		{
			throw new InvalidOperationException("Cannot discard transactions in the middle of a transaction");
		}
		if (_inDiscardCommitted || DiscardTransactionsOnCommit || _undoList.Count <= 0)
		{
			return;
		}
		bool isLastUserTransactionASaveMarker = IsLastUserTransactionASaveMarker;
		Transaction transaction = _undoList.Where((Transaction t) => t.Purpose == TransactionPurpose.User).LastOrDefault();
		if (transaction != null)
		{
			HashSet<Transaction> hashSet = new HashSet<Transaction>();
			List<Transaction> list = new List<Transaction>();
			transaction.GetLinkedTransactionsIncludingThisOne(list);
			foreach (Transaction item in list)
			{
				hashSet.Add(item);
			}
			_inDiscardCommitted = true;
			foreach (Transaction item2 in hashSet)
			{
				item2.TransactionManager.DirectlyDiscardCommittedTransaction(item2);
			}
			_inDiscardCommitted = false;
		}
		if (isLastUserTransactionASaveMarker != IsLastUserTransactionASaveMarker)
		{
			NotifyPropertyChanged("IsDirty");
			NotifyPropertyChanged("IsLastUserTransactionASaveMarker");
		}
	}

	internal void DirectlyDiscardRolledbackTransaction(Transaction transaction)
	{
		_redoList.Remove(transaction);
	}

	internal void DirectlyDiscardCommittedTransaction(Transaction transaction)
	{
		_undoList.Remove(transaction);
	}

	public void RecommitThroughTransaction(ICompletedTransaction completedTransaction)
	{
		AcquireWriteLock();
		List<Transaction> list = new List<Transaction>();
		List<Transaction> list2 = new List<Transaction>();
		List<PostTransactionInfo> list3 = new List<PostTransactionInfo>();
		using (BeginAtomicAction())
		{
			_rollingBackOrRecommitting = true;
			Transaction transaction = completedTransaction as Transaction;
			if (_activeTransactions.Count != 0 || transaction == null)
			{
				_rollingBackOrRecommitting = false;
				throw new InvalidOperationException("Cannot re-commit transaction while in the middle of one");
			}
			if (_redoList.Contains(transaction))
			{
				EnsureUndoStackState(list2, list3);
				int num = _redoList.Count - 1;
				while (num >= 0)
				{
					Transaction transaction2 = _redoList[num];
					transaction2.Recommit(true, TransactionItemCallbackReason.Recommit);
					OnBindModelElements(new EventArgs());
					_undoList.Add(transaction2);
					if (transaction.Purpose == TransactionPurpose.User)
					{
						_emptyCommittedTransactionSaveMarker = false;
					}
					_redoList.Remove(transaction2);
					list.Add(transaction2);
					AddUniqueDelegatesToList(transaction2.PostTransactionDelegates, list3);
					RemoveRedundantDelegatesDownCommittedStack(transaction2);
					if (transaction2 != transaction)
					{
						num--;
						continue;
					}
					break;
				}
			}
			else
			{
				_rollingBackOrRecommitting = false;
				if (transaction.State != TransactionState.Recommitted)
				{
					throw new InvalidOperationException("Cannot re-commit transaction that has not been rolled back");
				}
			}
		}
		_rollingBackOrRecommitting = false;
		ExecuteQueuedWork();
		ExecutePostTransactionDelegates(list3);
		foreach (Transaction item in list2)
		{
			OnTransactionStateChanged(new TransactionEventArgs(TransactionScope.Outer, item, GetFlattenedListOfTransactionItems(item), TransactionChangeReason.Undone, item.Messages));
		}
		foreach (Transaction item2 in list)
		{
			_transactionEvaluator.CommitSucceeded(item2);
			OnTransactionStateChanged(new TransactionEventArgs(TransactionScope.Outer, item2, GetFlattenedListOfTransactionItems(item2), TransactionChangeReason.Redone, item2.Messages));
		}
		NotifyPropertyChanged("IsDirty");
		ReleaseWriteLock();
	}

	public void RollbackThroughTransaction(ICompletedTransaction completedTransaction)
	{
		AcquireWriteLock();
		List<Transaction> list = new List<Transaction>();
		List<PostTransactionInfo> list2 = new List<PostTransactionInfo>();
		using (BeginAtomicAction())
		{
			_rollingBackOrRecommitting = true;
			Transaction transaction = completedTransaction as Transaction;
			if (_activeTransactions.Count != 0 || transaction == null)
			{
				_rollingBackOrRecommitting = false;
				throw new InvalidOperationException("Cannot roll back transaction while in the middle of one");
			}
			if (_undoList.Contains(transaction) || transaction == null)
			{
				if (_redoList.Any())
				{
					EnsureUndoStackState(list, list2);
				}
				for (int num = _undoList.Count - 1; num >= 0; num--)
				{
					CopyDelegatesToPreviousTransaction(_undoList, num);
					Transaction transaction2 = _undoList[num];
					AddUniqueDelegatesToList(transaction2.PostTransactionDelegates, list2);
					if (num != 0)
					{
						transaction2.PreviousUndoTransaction = _undoList[num - 1];
					}
					transaction2.Rollback(reportEvents: true, TransactionItemCallbackReason.Rollback);
					OnBindModelElements(new EventArgs());
					_redoList.Add(transaction2);
					_undoList.Remove(transaction2);
					list.Add(transaction2);
					if (transaction != null && transaction2 == transaction)
					{
						break;
					}
				}
				_clearRedoStackOnNextCommit = true;
			}
			_rollingBackOrRecommitting = false;
		}
		ExecuteQueuedWork();
		ExecutePostTransactionDelegates(list2);
		foreach (Transaction item in list)
		{
			OnTransactionStateChanged(new TransactionEventArgs(TransactionScope.Outer, item, GetFlattenedListOfTransactionItems(item), TransactionChangeReason.Undone, item.Messages));
		}
		NotifyPropertyChanged("IsDirty");
		ReleaseWriteLock();
	}

	private void EnsureUndoStackState(List<Transaction> rolledbackTransactions, List<PostTransactionInfo> postTransactionDelegates)
	{
		if (_redoList.All((Transaction r) => r.Purpose == TransactionPurpose.NonUser))
		{
			_redoList.Clear();
			return;
		}
		Transaction previousUndoTransaction = _redoList.Last().PreviousUndoTransaction;
		for (int num = _undoList.Count - 1; num >= 0; num--)
		{
			Transaction transaction = _undoList[num];
			if (transaction == previousUndoTransaction)
			{
				break;
			}
			CopyDelegatesToPreviousTransaction(_undoList, num);
			AddUniqueDelegatesToList(transaction.PostTransactionDelegates, postTransactionDelegates);
			transaction.Rollback(reportEvents: true, TransactionItemCallbackReason.Rollback);
			OnBindModelElements(new EventArgs());
			_undoList.Remove(transaction);
			rolledbackTransactions.Add(transaction);
		}
	}

	private void ExecuteQueuedWork()
	{
		if (!_queuedWork.Any())
		{
			return;
		}
		List<IQueuedTransactedWork> list = _queuedWork.ToList();
		_queuedWork.Clear();
		foreach (IQueuedTransactedWork item in list)
		{
			item.ExecuteWork();
		}
	}

	private void AddUniqueDelegatesToList(IEnumerable<PostTransactionInfo> toAdd, List<PostTransactionInfo> toBeAddedTo)
	{
		foreach (PostTransactionInfo item in toAdd)
		{
			if (!IsDuplicateDelegateInfo(item, toBeAddedTo))
			{
				toBeAddedTo.Add(item);
			}
		}
	}

	private void AddUniqueDelegatesToTransaction(IEnumerable<PostTransactionInfo> toAdd, Transaction transaction)
	{
		foreach (PostTransactionInfo item in toAdd)
		{
			if (!IsDuplicateDelegateInfo(item, transaction.PostTransactionDelegates))
			{
				transaction.AddPostTransactionInfo(item);
			}
		}
	}

	private void CopyDelegatesToPreviousTransaction(List<Transaction> transactions, int index)
	{
		if (index <= 0)
		{
			return;
		}
		Transaction transaction = transactions[index - 1];
		IEnumerable<PostTransactionInfo> postTransactionDelegates = transactions[index].PostTransactionDelegates;
		foreach (PostTransactionInfo item in postTransactionDelegates)
		{
			if (!IsDuplicateDelegateInfo(item, transaction.PostTransactionDelegates))
			{
				transaction.AddPostTransactionInfo(item);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool IsDuplicateDelegateInfo(PostTransactionInfo testDelegate, IEnumerable<PostTransactionInfo> delegates)
	{
		foreach (PostTransactionInfo @delegate in delegates)
		{
			if (@delegate.MatchesOther(testDelegate))
			{
				return true;
			}
		}
		return false;
	}

	private void ExecutePostTransactionDelegates(List<PostTransactionInfo> postTransactionDelegates)
	{
		if (!postTransactionDelegates.Any())
		{
			return;
		}
		using IActiveTransaction activeTransaction = BeginTransaction("PostUndoRedoDelegatesRun", TransactionPurpose.NonUser);
		foreach (PostTransactionInfo postTransactionDelegate in postTransactionDelegates)
		{
			postTransactionDelegate.Delegate();
		}
		ICompletedTransaction completedTransaction = activeTransaction.Commit();
		if (completedTransaction.Status != TransactionResultStatus.FatalError)
		{
			Transaction transaction = completedTransaction as Transaction;
			if (transaction.Transactions.Any())
			{
				AddUniqueDelegatesToTransaction(postTransactionDelegates, transaction);
				RemoveRedundantDelegatesDownCommittedStack(transaction);
			}
			return;
		}
		throw new InvalidOperationException("Post transaction delegate transaction returned fatal error");
	}

	private void RemoveRedundantDelegatesDownCommittedStack(Transaction committedTransaction)
	{
		int num = _undoList.IndexOf(committedTransaction);
		if (num != -1)
		{
			if (num > 0)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					Transaction removeFrom = _undoList[num2];
					RemoveDuplicateDelegatesFromTransaction(removeFrom, committedTransaction);
				}
			}
			return;
		}
		throw new InvalidOperationException("Must pass in transaction that is in committed transactions stack");
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void RemoveDuplicateDelegatesFromTransaction(Transaction removeFrom, Transaction source)
	{
		List<PostTransactionInfo> list = new List<PostTransactionInfo>();
		foreach (PostTransactionInfo postTransactionDelegate in source.PostTransactionDelegates)
		{
			foreach (PostTransactionInfo postTransactionDelegate2 in removeFrom.PostTransactionDelegates)
			{
				if (postTransactionDelegate2.MatchesOther(postTransactionDelegate))
				{
					list.Add(postTransactionDelegate2);
					break;
				}
			}
		}
		foreach (PostTransactionInfo item in list)
		{
			removeFrom.RemovePostTransactionInfo(item);
		}
	}

	public bool WillLastTransactionRollbackForceOtherRollbacks()
	{
		bool result = false;
		if (_undoList.Count > 0)
		{
			Transaction transaction = _undoList[_undoList.Count - 1];
			List<Transaction> visitedTransactions = new List<Transaction>();
			result = transaction.WillReversalForceOtherReversals(visitedTransactions);
		}
		return result;
	}

	public IActiveTransaction BeginTransaction(string description, TransactionPurpose transactionType)
	{
		if (transactionType == TransactionPurpose.User || transactionType == TransactionPurpose.UserNonDirtying)
		{
			EndCurrentAsyncTransactionIfNecessary(cancel: false);
		}
		return BeginTransactionInternal(description, transactionType, setIgnoreMixingFlag: false, null);
	}

	public IActiveTransaction BeginAsyncTransaction(string description, IAsyncTransactionCreator forWho)
	{
		if (forWho == null)
		{
			throw new ArgumentNullException("forWho");
		}
		ActiveAsyncTransaction activeAsyncTransaction = null;
		if (_asyncTransactions.Any())
		{
			activeAsyncTransaction = _asyncTransactions.Peek();
			switch (activeAsyncTransaction.Owner.NewTransactionStarting(forWho))
			{
			case TransactionTransferPolicy.PassOwnership:
				activeAsyncTransaction.Owner = forWho;
				return activeAsyncTransaction.Transaction;
			case TransactionTransferPolicy.CancelCurrent:
				EndCurrentAsyncTransactionIfNecessary(cancel: true);
				break;
			case TransactionTransferPolicy.CommitCurrent:
				EndCurrentAsyncTransactionIfNecessary(cancel: false);
				break;
			}
		}
		AsyncTransactionAvoider.NotifyBeginAsyncTransaction();
		activeAsyncTransaction = new ActiveAsyncTransaction();
		activeAsyncTransaction.Owner = forWho;
		activeAsyncTransaction.Transaction = BeginTransaction(description, TransactionPurpose.User);
		_asyncTransactions.Push(activeAsyncTransaction);
		return activeAsyncTransaction.Transaction;
	}

	public IDisposable BeginAtomicAction()
	{
		_atomicActionCount++;
		return new AtomicActionLock(this);
	}

	private IActiveTransaction BeginTransactionInternal(string description, TransactionPurpose purpose, bool setIgnoreMixingFlag, Transaction explicitOutermostTransaction)
	{
		if (ShouldBeginTransaction() == BeginTransactionState.CannotBeginOne)
		{
			throw new InvalidOperationException("Cannot begin a new transaction while rolling back, recommitting, or notifying");
		}
		if (_transactionEvaluator.AreRulesRunning())
		{
			throw new InvalidOperationException("Cannot begin a new transaction while rules are running");
		}
		Transaction transaction = explicitOutermostTransaction ?? TopClientTransaction;
		Transaction transaction2 = new Transaction(this, transaction, description, purpose);
		try
		{
			transaction2.IgnoreMixingItemsWithTransactions = setIgnoreMixingFlag;
			BeginCompositeTransaction(transaction2);
			_clientTransactions.Push(transaction2);
			TransactionScope transactionScope = ((_clientTransactions.Count != 1) ? TransactionScope.Inner : TransactionScope.Outer);
			if (transaction == null)
			{
				transaction2.CreateTransactionTagsCollection();
				OnTransactionStarted(new TransactionEventArgs(transactionScope, transaction2, GetFlattenedListOfTransactionItems(transaction2), TransactionChangeReason.Started, transaction2.Messages));
				NotifyPropertyChanged("IsTransactionStarted");
			}
			TransactionLogger.LogBeginTransaction(transactionScope, description, purpose);
			AcquireWriteLock();
			Transaction result = transaction2;
			transaction2 = null;
			return result;
		}
		finally
		{
			transaction2?.Dispose();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "rolledback", Justification = "TODO")]
	internal bool IsTransactionAtTopOfCommittedOrRolledbackStack(Transaction transaction)
	{
		if (_undoList.Count > 0 && _undoList.Contains(transaction))
		{
			return _undoList[_undoList.Count - 1] == transaction;
		}
		if (_redoList.Count > 0 && _redoList.Contains(transaction))
		{
			return _redoList[_redoList.Count - 1] == transaction;
		}
		throw new InvalidOperationException("Transaction is not in committed nor rolledback transaction stacks");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "EndAsyncTransaction", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.String.Join(System.String,System.String[])", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "BeginTransaction", Justification = "TODO")]
	internal void EndTransaction(Transaction activeTransaction, bool commit, bool runRules)
	{
		if (_asyncTransactions.Any() && _asyncTransactions.Peek().Transaction == activeTransaction)
		{
			throw new InvalidOperationException("Cannot end async transaction directly through Commit; must call EndAsyncTransaction");
		}
		Transaction transaction = null;
		if (activeTransaction.Process == TransactionProcess.Committing)
		{
			if (_activeTransactions.Peek() != activeTransaction)
			{
				_activeTransactions.Push(activeTransaction);
			}
			transaction = activeTransaction;
			transaction.Process = TransactionProcess.CancellingDueToException;
		}
		else
		{
			if (_clientTransactions.Count == 0)
			{
				throw new InvalidOperationException("Cannot end a transaction without a corresponding BeginTransaction");
			}
			transaction = _clientTransactions.Pop();
			if (!object.ReferenceEquals(transaction, activeTransaction) && (commit || !_clientTransactions.Contains(activeTransaction)))
			{
				throw new InvalidOperationException("mismatched transaction ending");
			}
			transaction.Process = TransactionProcess.Committing;
		}
		TransactionScope scope = ((_clientTransactions.Count != 0) ? TransactionScope.Inner : TransactionScope.Outer);
		TransactionResultStatus transactionResultStatus = EndCompositeTransaction(transaction, commit, runRules);
		if (transactionResultStatus != TransactionResultStatus.FatalError && _activeTransactions.Count == 0)
		{
			List<ValidationContext> list = new List<ValidationContext>();
			if (!commit || _transactionEvaluator.ValidateObjectsInTransaction(list, transaction, ValidationState.PostCommit))
			{
				TransactionChangeReason transactionChangeReason = TransactionChangeReason.Completed;
				if (!commit)
				{
					transaction.State = TransactionState.Cancelled;
					transactionChangeReason = TransactionChangeReason.Cancelled;
				}
				TransactionLogger.LogEndTransaction(transactionChangeReason);
				ExecuteQueuedWork();
				TransactionEventArgs e = new TransactionEventArgs(scope, transaction, GetFlattenedListOfTransactionItems(transaction), transactionChangeReason, transaction.Messages);
				OnTransactionStateChanged(e);
				OnTransactionEnded(e);
			}
			else
			{
				string.Join("\n", (from m in list.SelectMany((ValidationContext c) => c.Messages)
					select m.FormattedText).ToArray());
				transaction.Status = TransactionResultStatus.FatalError;
				RollbackThroughTransaction(transaction);
				_clearRedoStackOnNextCommit = false;
				transaction.State = TransactionState.Cancelled;
				DiscardRolledbackTransactionsThroughTransaction(transaction);
				transaction.Status = TransactionResultStatus.FatalError;
				TransactionLogger.LogEndTransaction(TransactionChangeReason.ValidationFailed);
				TransactionEventArgs e2 = new TransactionEventArgs(scope, transaction, GetFlattenedListOfTransactionItems(transaction), TransactionChangeReason.ValidationFailed, transaction.Messages);
				OnTransactionStateChanged(e2);
				OnTransactionEnded(e2);
			}
		}
		else if (transactionResultStatus == TransactionResultStatus.FatalError)
		{
			transaction.Status = TransactionResultStatus.FatalError;
			TransactionLogger.LogEndTransaction(TransactionChangeReason.RuleFailed);
			OnTransactionEnded(new TransactionEventArgs(scope, transaction, GetFlattenedListOfTransactionItems(transaction), TransactionChangeReason.RuleFailed, transaction.Messages));
		}
		else
		{
			TransactionLogger.LogEndTransaction(TransactionChangeReason.Completed);
		}
		transaction.Process = TransactionProcess.Idle;
		ReleaseWriteLock();
		if (!object.ReferenceEquals(transaction, activeTransaction))
		{
			transaction.State = TransactionState.OuterCancelled;
			EndTransaction(activeTransaction, commit, runRules);
		}
	}

	internal void RecommitCommittedNestedTransaction(Transaction nestedTransaction)
	{
		nestedTransaction.Recommit(true, TransactionItemCallbackReason.Recommit);
		AddTransaction(nestedTransaction);
		OnBindModelElements(new EventArgs());
	}

	internal void RollbackCommittedNestedTransaction(Transaction nestedTransaction)
	{
		Transaction transaction = RecursivelyFindNestedTransactionParent(_activeTransactions.Last(), nestedTransaction);
		if (transaction != null)
		{
			_rollingBackOrRecommitting = true;
			TransactionItem transactionItem;
			do
			{
				transactionItem = transaction.Transactions.Last();
				transactionItem.Rollback(reportEvents: true, TransactionItemCallbackReason.Rollback);
				transaction.RemoveTransactionItem(transactionItem);
			}
			while (transactionItem != nestedTransaction && transaction.Transactions.Any());
			_rollingBackOrRecommitting = false;
			OnBindModelElements(new EventArgs());
		}
	}

	private Transaction RecursivelyFindNestedTransactionParent(Transaction outerTransaction, Transaction nestedTransaction)
	{
		if (outerTransaction.ContainedItemCategory == ContainedItemCategory.NestedTransactions)
		{
			foreach (Transaction item in outerTransaction.Transactions.OfType<Transaction>())
			{
				if (item == nestedTransaction)
				{
					return outerTransaction;
				}
				Transaction transaction = RecursivelyFindNestedTransactionParent(item, nestedTransaction);
				if (transaction != null)
				{
					return transaction;
				}
			}
		}
		return null;
	}

	public ICompletedTransaction RollbackLastCommittedTransaction()
	{
		if (_clientTransactions.Count != 0)
		{
			throw new InvalidOperationException("Cannot rollback in the middle of a transaction");
		}
		if (_undoList.Count > 0)
		{
			ICompletedTransaction completedTransaction = _undoList[_undoList.Count - 1];
			RollbackThroughTransaction(completedTransaction);
			return completedTransaction;
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "rolledback", Justification = "TODO")]
	public ICompletedTransaction RecommitLastRolledBackTransaction()
	{
		if (_clientTransactions.Count != 0)
		{
			throw new InvalidOperationException("Cannot commit a rolledback transaction in the middle of a transaction");
		}
		if (_redoList.Count > 0)
		{
			Transaction transaction = _redoList.Where((Transaction t) => t.Purpose == TransactionPurpose.User || t.Purpose == TransactionPurpose.UserNonDirtying).LastOrDefault();
			if (transaction != null)
			{
				RecommitThroughTransaction(transaction);
				return transaction;
			}
		}
		return null;
	}

	public ICompletedTransaction RollbackLastCommittedUserTransaction()
	{
		if (_clientTransactions.Count != 0)
		{
			throw new InvalidOperationException("Cannot rollback in the middle of a transaction");
		}
		if (_undoList.Count > 0)
		{
			Transaction transaction = _undoList.Where((Transaction t) => t.Purpose == TransactionPurpose.User || t.Purpose == TransactionPurpose.UserNonDirtying).LastOrDefault();
			if (transaction != null)
			{
				RollbackThroughTransaction(transaction);
				return transaction;
			}
		}
		return null;
	}

	internal void CloseTransactionLink(TransactionResultStatus result, TransactionManager nestedManager, Transaction nestedTransaction, Transaction dummyTransaction)
	{
		if (result == TransactionResultStatus.FatalError || nestedTransaction.Transactions.Count == 0)
		{
			nestedManager.EndTransactionLink(nestedTransaction, commit: false);
			ActiveCompositeTransaction.RemoveTransactionItem(dummyTransaction);
		}
		else
		{
			nestedManager.EndTransactionLink(nestedTransaction, commit: true);
		}
	}

	internal void CreateTransactionLink(TransactionManager nestedManager, out Transaction nestedTransaction, out Transaction dummyTransaction)
	{
		nestedTransaction = nestedManager.BeginTransactionLink("SpanningTransaction", _activeTransactions.Last());
		dummyTransaction = new Transaction(this, TopClientTransaction, "SpanningTransaction", TransactionPurpose.User, new DummyElement());
		TransactionLink transactionLink = new TransactionLink();
		transactionLink.NestedTransaction = nestedTransaction;
		transactionLink.OutermostParentTransaction = _activeTransactions.Last();
		transactionLink.LinkDirection = LinkDirection.LinkToANestedTransaction;
		dummyTransaction.TransactionLink = transactionLink;
		ActiveCompositeTransaction.AddTransaction(dummyTransaction);
	}

	public void SetLastUserTransactionAsSaveMarker()
	{
		if (IsLastUserTransactionASaveMarker)
		{
			return;
		}
		List<Transaction> list = GetCommittedDirtyingUserTransactions().ToList();
		if (list != null && list.Count > 0)
		{
			if (list.Count > 1)
			{
				for (int num = list.Count - 2; num >= 0; num--)
				{
					list[num].IsSaveMarker = false;
				}
			}
			list[list.Count - 1].IsSaveMarker = true;
			NotifyPropertyChanged("IsDirty");
			NotifyPropertyChanged("IsLastUserTransactionASaveMarker");
			return;
		}
		_emptyCommittedTransactionSaveMarker = true;
		foreach (Transaction item in _redoList.Where((Transaction t) => t.Purpose == TransactionPurpose.User && t.IsSaveMarker))
		{
			item.IsSaveMarker = false;
		}
		NotifyPropertyChanged("IsDirty");
		NotifyPropertyChanged("IsLastUserTransactionASaveMarker");
	}

	private void ClearSaveMarkers()
	{
		List<Transaction> list = GetCommittedDirtyingUserTransactions().ToList();
		if (list == null)
		{
			return;
		}
		foreach (Transaction item in list)
		{
			item.IsSaveMarker = false;
		}
		_emptyCommittedTransactionSaveMarker = false;
		foreach (Transaction item2 in _redoList.Where((Transaction t) => t.Purpose == TransactionPurpose.User && t.IsSaveMarker))
		{
			item2.IsSaveMarker = false;
		}
		NotifyPropertyChanged("IsDirty");
		NotifyPropertyChanged("IsLastUserTransactionASaveMarker");
	}

	public BeginTransactionState ShouldBeginTransaction()
	{
		if (_rollingBackOrRecommitting || _notifying)
		{
			return BeginTransactionState.CannotBeginOne;
		}
		if (_transactionEvaluator.AreRulesRunning())
		{
			return BeginTransactionState.AddItemsDirectly;
		}
		if (ActiveTransactionContainedItems == ContainedItemCategory.NestedTransactions || ActiveTransactionContainedItems == ContainedItemCategory.NoTransaction)
		{
			return BeginTransactionState.ShouldBeginTransaction;
		}
		return BeginTransactionState.AddItemsDirectly;
	}

	private IEnumerable<Transaction> GetCommittedDirtyingUserTransactions()
	{
		return _undoList.Where((Transaction t) => t.Purpose == TransactionPurpose.User);
	}

	internal Transaction BeginTransactionLink(string description, Transaction outermostParentTransaction)
	{
		Transaction transaction = new Transaction(this, TopClientTransaction, description, TransactionPurpose.User, new DummyElement());
		try
		{
			TransactionLink transactionLink = (transaction.TransactionLink = new TransactionLink());
			BeginCompositeTransaction(transaction);
			_clientTransactions.Push(transaction);
			if (_activeTransactions.Count == 1)
			{
				transaction.CreateTransactionTagsCollection();
			}
			transactionLink.NestedTransaction = transaction;
			transactionLink.OutermostParentTransaction = outermostParentTransaction;
			transactionLink.LinkDirection = LinkDirection.LinkToAnOuterTransaction;
			AcquireWriteLock();
			Transaction result = transaction;
			transaction = null;
			return result;
		}
		finally
		{
			transaction?.Dispose();
		}
	}

	internal void EndTransactionLink(Transaction transaction, bool commit)
	{
		_clientTransactions.Peek();
		if (commit)
		{
			transaction.Commit();
			return;
		}
		_clientTransactions.Pop();
		transaction.TransactionLink = null;
		transaction.Rollback(reportEvents: true, TransactionItemCallbackReason.Cancel);
		_activeTransactions.Pop();
		ReleaseWriteLock();
	}

	private void BeginCompositeTransaction(Transaction transaction)
	{
		if (ActiveCompositeTransaction != null)
		{
			ActiveCompositeTransaction.AddTransaction(transaction);
		}
		_ = _clientTransactions.Count;
		_activeTransactions.Push(transaction);
	}

	private TransactionResultStatus EndCompositeTransaction(Transaction transaction, bool commit, bool runRules)
	{
		TransactionResultStatus transactionResultStatus = TransactionResultStatus.Success;
		if (IsTransactionStarted)
		{
			TransactionScope transactionScope = TransactionScope.Inner;
			if (_activeTransactions.Peek() == transaction)
			{
				if (_activeTransactions.Count > 1)
				{
					transactionResultStatus = EndNestedTransaction(transaction, commit, runRules);
				}
				else
				{
					transactionResultStatus = EndOutermostTransaction(transaction, commit, runRules);
					transactionScope = TransactionScope.Outer;
				}
				if (commit && transactionResultStatus != TransactionResultStatus.FatalError)
				{
					_transactionEvaluator.CommitSucceeded(transaction);
				}
				if (transactionScope == TransactionScope.Outer)
				{
					DiscardCommittedTransactionsForBoundedStack();
				}
				OnBindModelElements(new EventArgs());
				OnTransactionCommitted(new TransactionEventArgs(transactionScope, transaction, GetFlattenedListOfTransactionItems(transaction), TransactionChangeReason.Completed, transaction.Messages));
				return transactionResultStatus;
			}
			throw new InvalidOperationException("Call to end composite transaction not matched correctly to the begin calls");
		}
		throw new InvalidOperationException("There are no active composite transactions");
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "runRules", Justification = "TODO")]
	private TransactionResultStatus EndOutermostTransaction(Transaction transaction, bool commit, bool runRules)
	{
		bool isLastUserTransactionASaveMarker = IsLastUserTransactionASaveMarker;
		TransactionResultStatus transactionResultStatus = TransactionResultStatus.Success;
		if (commit)
		{
			transactionResultStatus = DoCommitOuterTransaction(transaction, runRules: true);
			if (transactionResultStatus != TransactionResultStatus.FatalError)
			{
				CollapseTransactions(transaction, skipAlreadyRunRules: false);
			}
		}
		else
		{
			transaction.Rollback(reportEvents: true, TransactionItemCallbackReason.Cancel);
		}
		_activeTransactions.Pop();
		ClearOuterTransactionMembers();
		NotifyPropertyChanged("IsTransactionStarted");
		if (isLastUserTransactionASaveMarker && !IsLastUserTransactionASaveMarker)
		{
			NotifyPropertyChanged("IsDirty");
		}
		return transactionResultStatus;
	}

	private TransactionResultStatus EndNestedTransaction(Transaction transaction, bool commit, bool runRules)
	{
		TransactionResultStatus transactionResultStatus = TransactionResultStatus.Success;
		Transaction transaction2 = _activeTransactions.Peek();
		if (transaction2 != transaction)
		{
			throw new InvalidOperationException("Cannot commit transactions out of order");
		}
		bool flag = true;
		if (commit)
		{
			transactionResultStatus = EvaluateTransaction(transaction2, CommitLevel.Nested, runRules);
			if (transactionResultStatus == TransactionResultStatus.FatalError)
			{
				flag = false;
			}
		}
		else
		{
			flag = false;
		}
		_activeTransactions.Pop();
		Transaction transaction3 = _activeTransactions.Peek();
		transaction3.EndCompositeTransaction(this, transaction2, flag);
		if (!flag)
		{
			transaction.State = TransactionState.Cancelled;
		}
		else
		{
			SendNotifications(transaction2);
			transaction.State = TransactionState.Committed;
		}
		return transactionResultStatus;
	}

	private void ClearOuterTransactionMembers()
	{
		_transactionContext.Clear();
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.String.Join(System.String,System.String[])", Justification = "TODO")]
	private TransactionResultStatus EvaluateTransaction(Transaction transaction, CommitLevel level, bool runRules)
	{
		_transactionContext.CommitLevel = level;
		CollapseTransactions(transaction, skipAlreadyRunRules: false);
		List<ValidationContext> list = new List<ValidationContext>();
		if (_transactionEvaluator.ValidateObjectsInTransaction(list, transaction, ValidationState.PreCommit))
		{
			_transactionEvaluator.EvaluateTransaction(transaction, _transactionContext, runRules);
			return transaction.Status;
		}
		string.Join("\n", (from m in list.SelectMany((ValidationContext c) => c.Messages)
			select m.FormattedText).ToArray());
		return TransactionResultStatus.FatalError;
	}

	public static bool IsSuccessfulReason(TransactionChangeReason reason)
	{
		if (reason != TransactionChangeReason.Cancelled && reason != TransactionChangeReason.RuleFailed && reason != TransactionChangeReason.ValidationFailed)
		{
			return true;
		}
		return false;
	}

	private TransactionResultStatus DoCommitOuterTransaction(Transaction transaction, bool runRules)
	{
		TransactionResultStatus transactionResultStatus = TransactionResultStatus.Success;
		transaction.IgnoreMixingItemsWithTransactions = true;
		transactionResultStatus = EvaluateTransaction(transaction, CommitLevel.Outermost, runRules);
		if (transactionResultStatus != TransactionResultStatus.FatalError)
		{
			transactionResultStatus = ProcessOutermostTransactionEndingActions(transaction);
			if (transactionResultStatus != TransactionResultStatus.FatalError)
			{
				if (transaction.TransactionLink != null || transaction.Transactions.Count > 0)
				{
					transaction.ComputeTrueRemovals();
					SendNotifications(transaction);
					if (!DiscardTransactionsOnCommit)
					{
						_undoList.Add(transaction);
						if (transaction.Purpose == TransactionPurpose.User)
						{
							_emptyCommittedTransactionSaveMarker = false;
						}
					}
					else if (transaction.Purpose == TransactionPurpose.User)
					{
						DefaultDirtyState = true;
					}
					if (_clearRedoStackOnNextCommit && (transaction.Purpose == TransactionPurpose.User || transaction.Purpose == TransactionPurpose.UserNonDirtying))
					{
						List<TransactionManager> visitedManagers = new List<TransactionManager>();
						ClearRolledbackTransactionsRecursively(visitedManagers);
					}
				}
				transaction.State = TransactionState.Committed;
			}
			else
			{
				transaction.Rollback(reportEvents: true, TransactionItemCallbackReason.Cancel);
				transaction.Status = transactionResultStatus;
			}
		}
		else
		{
			transaction.Rollback(reportEvents: true, TransactionItemCallbackReason.Cancel);
		}
		return transactionResultStatus;
	}

	private void DiscardCommittedTransactionsForBoundedStack()
	{
		while (_undoList.Count > _transactionStackBounds)
		{
			Transaction transaction = _undoList.First();
			_transactionEvaluator.TransitionRemovedElementsToEndState(transaction);
			DirectlyDiscardCommittedTransaction(transaction);
		}
	}

	private TransactionResultStatus ProcessOutermostTransactionEndingActions(Transaction transaction)
	{
		TransactionResultStatus transactionResultStatus = TransactionResultStatus.Success;
		Transaction transaction2 = transaction;
		do
		{
			TransactionEventArgs e = new TransactionEventArgs(TransactionScope.Outer, transaction2, GetFlattenedListOfTransactionItems(transaction2), TransactionChangeReason.Completing, transaction.Messages);
			Transaction transaction3 = (Transaction)BeginTransactionInternal("OutermostTransactionEnding", TransactionPurpose.NonUser, setIgnoreMixingFlag: true, transaction);
			OnOutermostTransactionEnding(e);
			if (transaction3.Transactions.Any())
			{
				transaction2 = transaction3.Commit() as Transaction;
				transactionResultStatus = transaction2.Status;
				continue;
			}
			transaction3.Cancel();
			break;
		}
		while (transactionResultStatus != TransactionResultStatus.FatalError);
		return transactionResultStatus;
	}

	private void SendNotifications(Transaction transaction)
	{
		_notifying = true;
		if (transaction.ContainedItemCategory == ContainedItemCategory.TransactionItems)
		{
			TransactedEventManager transactedEventManager = new TransactedEventManager();
			transaction.EnqueueEvents(transactedEventManager, NotificationOrder.CommitOrder);
			List<Message> list = transactedEventManager.FireEvents();
			if (list.Count > 0)
			{
				transaction.Messages.AddRange(list);
			}
		}
		_notifying = false;
	}

	internal void ClearRolledbackTransactionsRecursively(List<TransactionManager> visitedManagers)
	{
		if (visitedManagers.Contains(this))
		{
			return;
		}
		visitedManagers.Add(this);
		foreach (Transaction redo in _redoList)
		{
			if (redo.TransactionLink != null && redo.TransactionLink.LinkDirection == LinkDirection.LinkToAnOuterTransaction)
			{
				redo.TransactionLink.OutermostParentTransaction.TransactionManager.ClearRolledbackTransactionsRecursively(visitedManagers);
			}
			List<Transaction> list = (from t in redo.Transactions
				where t is Transaction
				select t as Transaction).ToList();
			for (int num = list.Count - 1; num >= 0; num--)
			{
				TransactionLink transactionLink = list[num].TransactionLink;
				if (transactionLink != null && transactionLink.LinkDirection == LinkDirection.LinkToANestedTransaction)
				{
					transactionLink.NestedTransaction.TransactionManager.ClearRolledbackTransactionsRecursively(visitedManagers);
				}
			}
		}
		_redoList.Clear();
		_clearRedoStackOnNextCommit = false;
	}

	internal void ReportMessageForTransactionItem(Message message, TransactionItem forItem)
	{
		Transaction transaction = FindParentTransaction(forItem);
		if (transaction != null)
		{
			transaction.Messages.Add(message);
			return;
		}
		throw new InvalidOperationException("Cannot report a message on a transaction item which is not a part of an active transaction");
	}

	private Transaction FindParentTransaction(TransactionItem forItem)
	{
		foreach (Transaction activeTransaction in _activeTransactions)
		{
			if (activeTransaction.Transactions.Contains(forItem))
			{
				return activeTransaction;
			}
		}
		return null;
	}

	private void InitializeTransactions()
	{
		_clientTransactions = new Stack<Transaction>();
		_undoList = new List<Transaction>();
		_redoList = new List<Transaction>();
		_activeTransactions = new Stack<Transaction>();
		_asyncTransactions = new Stack<ActiveAsyncTransaction>();
		if (_transactionContext == null)
		{
			_transactionContext = new TransactionContext(this, _transactionHelper);
		}
		_transactionContext.Initialize();
	}

	internal static void CollapseTransactions(Transaction compositeTransaction, bool skipAlreadyRunRules)
	{
		CollapseTransactions(compositeTransaction.Transactions, skipAlreadyRunRules);
	}

	private static void CollapseTransactions(IList<TransactionItem> transactions, bool skipAlreadyRunRules)
	{
		Dictionary<object, List<TransactionItem>> dictionary = new Dictionary<object, List<TransactionItem>>();
		for (int num = transactions.Count - 1; num >= 0; num--)
		{
			TransactionItem transactionItem = transactions[num];
			if (!transactionItem.RulesHaveRun || !skipAlreadyRunRules)
			{
				object targetElement = transactionItem.TargetElement;
				if (targetElement != null)
				{
					if (dictionary.ContainsKey(targetElement))
					{
						bool flag = false;
						foreach (TransactionItem item in dictionary[targetElement])
						{
							if (item.CanMerge(transactionItem) && item.Merge(transactionItem) == CollapseCommand.Collapse)
							{
								transactions.RemoveAt(num);
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							dictionary[targetElement].Add(transactionItem);
						}
					}
					else
					{
						List<TransactionItem> list = new List<TransactionItem>();
						list.Add(transactionItem);
						dictionary.Add(targetElement, list);
					}
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void FlattenTransactions(Transaction compositeTransaction)
	{
		List<TransactionItem> list = new List<TransactionItem>();
		FlattenTransactionsRecursive(compositeTransaction, list);
		compositeTransaction.RemoveAllTransactions();
		foreach (TransactionItem item in list)
		{
			compositeTransaction.AddTransactionItem(item, flattening: true);
		}
	}

	internal static List<TransactionItem> GetFlattenedListOfTransactionItems(Transaction transaction)
	{
		List<TransactionItem> list = new List<TransactionItem>();
		FlattenTransactionsRecursive(transaction, list);
		return list;
	}

	internal static void FlattenTransactionsRecursive(Transaction compositeTransaction, List<TransactionItem> flattenedItems)
	{
		foreach (TransactionItem transaction2 in compositeTransaction.Transactions)
		{
			if (transaction2 is Transaction transaction)
			{
				if (transaction.TransactionLink == null)
				{
					FlattenTransactionsRecursive(transaction, flattenedItems);
				}
				else
				{
					flattenedItems.Add(transaction);
				}
			}
			else
			{
				flattenedItems.Add(transaction2);
			}
		}
	}

	protected virtual void OnTransactionCommitted(TransactionEventArgs e)
	{
		_transactionCommitted?.Invoke(this, e);
	}

	protected virtual void OnTransactionStarted(TransactionEventArgs e)
	{
		_transactionStarted?.Invoke(this, e);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "We need to both catch any exception thrown by notification handlers here and access the exception object to get its message")]
	protected virtual void OnTransactionEnded(TransactionEventArgs e)
	{
		EventHandler<TransactionEventArgs> transactionEnded = _transactionEnded;
		if (transactionEnded != null)
		{
			try
			{
				transactionEnded(this, e);
			}
			catch (Exception ex)
			{
				e.Messages.Add(new Message(null, MessageSeverity.Error, "Message_InternalException", 0, ex.Message));
			}
		}
	}

	protected virtual void OnBindModelElements(EventArgs e)
	{
		_bindModelElements?.Invoke(this, e);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "We need to both catch any exception thrown by notification handlers here and access the exception object to get its message")]
	protected virtual void OnTransactionStateChanged(TransactionEventArgs e)
	{
		EventHandler<TransactionEventArgs> transactionStateChanged = _transactionStateChanged;
		if (transactionStateChanged != null)
		{
			try
			{
				transactionStateChanged(this, e);
			}
			catch (Exception ex)
			{
				e.Messages.Add(new Message(null, MessageSeverity.Error, "Message_InternalException", 0, ex.Message));
			}
		}
	}

	protected virtual void OnOutermostTransactionEnding(TransactionEventArgs e)
	{
		_outermostTransactionEnding?.Invoke(this, e);
	}

	private static TransactionItem ContainsTransactionType(List<TransactionItem> transactions, TransactionItem transaction)
	{
		foreach (TransactionItem transaction2 in transactions)
		{
			if (transaction.CanMerge(transaction2))
			{
				return transaction2;
			}
		}
		return null;
	}

	internal void EndAtomicAction()
	{
		if (--_atomicActionCount != 0)
		{
			return;
		}
		_atomicActionCompleting = true;
		if (AtomicActionComplete != null)
		{
			int num = 0;
			AtomicActionCompleteEventArgs e = null;
			do
			{
				e = new AtomicActionCompleteEventArgs(num++);
				AtomicActionComplete(this, e);
			}
			while (e.NeedsAnotherPass);
		}
		_atomicActionCompleting = false;
	}

	private void NotifyPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	private void AcquireWriteLock()
	{
		Monitor.Enter(_lock);
	}

	private void ReleaseWriteLock()
	{
		Monitor.Exit(_lock);
	}

	public void AcquireBackgroundReadLock()
	{
		Monitor.Enter(_lock);
	}

	public void ReleaseBackgroundReadLock()
	{
		Monitor.Exit(_lock);
	}

	public void QueueWork(IQueuedTransactedWork work)
	{
		_queuedWork.Add(work);
	}

	private void EndCurrentAsyncTransactionIfNecessary(bool cancel)
	{
		while (_asyncTransactions.Any())
		{
			ActiveAsyncTransaction activeAsyncTransaction = _asyncTransactions.Peek();
			activeAsyncTransaction.Owner.CompleteTransaction(cancel);
			if (_asyncTransactions.Any() && _asyncTransactions.Peek() == activeAsyncTransaction)
			{
				EndAsyncTransaction(activeAsyncTransaction.Owner, cancel);
			}
		}
	}

	public void CancelAsyncTransactions()
	{
		EndCurrentAsyncTransactionIfNecessary(cancel: true);
	}

	public void CommitAsyncTransactions()
	{
		EndCurrentAsyncTransactionIfNecessary(cancel: false);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public ICompletedTransaction EndAsyncTransaction(IAsyncTransactionCreator forWho, bool cancel)
	{
		try
		{
			ICompletedTransaction result = null;
			if (!_asyncTransactions.Any())
			{
				throw new InvalidOperationException("Ending a transaction that has already been cleaned up.");
			}
			ActiveAsyncTransaction activeAsyncTransaction = _asyncTransactions.Pop();
			if (activeAsyncTransaction.Owner != forWho)
			{
				throw new InvalidOperationException("Attempt to end user transaction by someone other than the owner.");
			}
			if (cancel)
			{
				activeAsyncTransaction.Transaction.Cancel();
			}
			else
			{
				result = activeAsyncTransaction.Transaction.Commit();
			}
			return result;
		}
		finally
		{
			AsyncTransactionAvoider.NotifyEndAsyncTransaction();
		}
	}

	public void NotifySourceFileLeaving()
	{
		if (!_asyncTransactions.Any())
		{
			return;
		}
		foreach (ActiveAsyncTransaction asyncTransaction in _asyncTransactions)
		{
			_ = asyncTransaction;
			AsyncTransactionAvoider.NotifyEndAsyncTransaction();
		}
		_asyncTransactions.Clear();
	}
}
