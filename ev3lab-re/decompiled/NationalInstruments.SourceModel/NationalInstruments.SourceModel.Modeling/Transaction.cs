using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.SourceModel.Modeling;

public class Transaction : TransactionItem, IActiveTransaction, IDisposable, ICompletedTransaction, ITransactionInfo
{
	private TransactionManager _manager;

	private List<ITag> _transactionTags;

	private readonly List<TransactionItem> _transactionList;

	private readonly Transaction _parentTransaction;

	private TransactionLink _transactionLink;

	private bool _isSaveMarker;

	private ContainedItemCategory _containedItemCategory;

	private MessageCollection _messages = new MessageCollection();

	private List<PostTransactionInfo> _postTransactionDelegates = new List<PostTransactionInfo>();

	private TransactionPurpose _purpose;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private string _description;

	private List<Element> _trueRemovals = new List<Element>();

	private Transaction _previousUndoTransaction;

	internal Transaction PreviousUndoTransaction
	{
		get
		{
			return _previousUndoTransaction;
		}
		set
		{
			_previousUndoTransaction = value;
		}
	}

	internal List<Element> TrueRemovals => _trueRemovals;

	public TransactionPurpose Purpose => _purpose;

	public string Description => _description;

	public virtual TransactionResultStatus Status { get; set; }

	public TransactionProcess Process { get; set; }

	internal IEnumerable<PostTransactionInfo> PostTransactionDelegates => _postTransactionDelegates.Concat(_transactionList.OfType<Transaction>().SelectMany((Transaction t) => t.PostTransactionDelegates));

	internal bool IgnoreMixingItemsWithTransactions { get; set; }

	public MessageCollection Messages => _messages;

	internal bool IsSaveMarker
	{
		get
		{
			return _isSaveMarker;
		}
		set
		{
			_isSaveMarker = value;
		}
	}

	internal TransactionManager TransactionManager => _manager;

	internal TransactionLink TransactionLink
	{
		get
		{
			return _transactionLink;
		}
		set
		{
			_transactionLink = value;
		}
	}

	public ContainedItemCategory ContainedItemCategory
	{
		get
		{
			return _containedItemCategory;
		}
		set
		{
			_containedItemCategory = value;
		}
	}

	public IList<TransactionItem> Transactions => _transactionList;

	public override TransactionState State
	{
		get
		{
			return base.State;
		}
		set
		{
			base.State = value;
			foreach (TransactionItem transaction in _transactionList)
			{
				transaction.State = value;
			}
		}
	}

	public IEnumerable<ITag> Tags
	{
		get
		{
			if (_parentTransaction == null)
			{
				return _transactionTags;
			}
			Transaction outermostTransaction = GetOutermostTransaction();
			return outermostTransaction.Tags;
		}
	}

	public Transaction(TransactionManager manager, Transaction parentTransaction, string description, TransactionPurpose purpose)
		: this(manager, parentTransaction, description, purpose, null)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "Hack from cifra so they don't have to fix it in R1.")]
	public Transaction(TransactionManager manager, Transaction parentTransaction, string description, TransactionPurpose purpose, Element targetElement)
		: base(targetElement)
	{
		_purpose = purpose;
		_description = description;
		_manager = manager;
		_transactionList = new List<TransactionItem>();
		_parentTransaction = parentTransaction;
		ParentTransaction = _parentTransaction;
	}

	internal override string ComputeStringSummaryForLogging(string prefix)
	{
		string text = base.ComputeStringSummaryForLogging(prefix) + Environment.NewLine + prefix + "Description: " + Description + Environment.NewLine + prefix + "Transaction List: ";
		if (_transactionList != null)
		{
			prefix = (prefix += "    ");
			foreach (TransactionItem transaction in _transactionList)
			{
				text = text + Environment.NewLine + transaction.ComputeStringSummaryForLogging(prefix);
			}
		}
		return text;
	}

	internal void AddPostTransactionInfo(PostTransactionInfo info)
	{
		_postTransactionDelegates.Add(info);
	}

	internal bool RemovePostTransactionInfo(PostTransactionInfo info)
	{
		if (_postTransactionDelegates.Contains(info))
		{
			_postTransactionDelegates.Remove(info);
			return true;
		}
		foreach (Transaction item in _transactionList.OfType<Transaction>())
		{
			if (item.RemovePostTransactionInfo(info))
			{
				return true;
			}
		}
		return false;
	}

	internal void ComputeTrueRemovals()
	{
		if (_trueRemovals.Any())
		{
			throw new InvalidOperationException("Should not call Compute removals more than once on a transaction");
		}
		foreach (Transaction item in _transactionList.OfType<Transaction>())
		{
			item.ComputeTrueRemovals();
			if (item.TrueRemovals.Any())
			{
				_trueRemovals.AddRange(item.TrueRemovals);
			}
		}
		foreach (Element item2 in _transactionList.ChildRemoveChanges<Element, Element>())
		{
			if (item2.Parent == null)
			{
				_trueRemovals.Add(item2);
			}
		}
	}

	public void AddTransactionItem(TransactionItem transactionItem, bool flattening)
	{
		if (!flattening)
		{
			SetAndValidateContainedItemCategory(transactionItem);
		}
		Hints |= transactionItem.Hints;
		_transactionList.Add(transactionItem);
	}

	public void RemoveTransactionItem(TransactionItem transactionItem)
	{
		if (!_transactionList.Remove(transactionItem))
		{
			throw new InvalidOperationException("Transaction cannot be removed because it is not in the transaction list");
		}
	}

	public void AddTransaction(Transaction transaction)
	{
		SetAndValidateContainedItemCategory(transaction);
		_transactionList.Add(transaction);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "transactionManager", Justification = "TODO")]
	public void EndCompositeTransaction(ITransactionManager transactionManager, Transaction transaction, bool commit)
	{
		if (commit)
		{
			if (transaction.Transactions.Count == 0)
			{
				_transactionList.Remove(transaction);
			}
		}
		else
		{
			transaction.Rollback(reportEvents: true, TransactionItemCallbackReason.Cancel);
			_transactionList.Remove(transaction);
		}
		if (!_transactionList.Any())
		{
			_containedItemCategory = ContainedItemCategory.Unspecified;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "LinkDirection", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "TransactionLink", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override void Recommit(bool reportChanges, TransactionItemCallbackReason reason)
	{
		if (State != TransactionState.RolledBack)
		{
			return;
		}
		if (TransactionLink == null)
		{
			for (int i = 0; i < _transactionList.Count; i++)
			{
				_transactionList[i].Recommit(reportEvents: false, reason);
			}
		}
		else if (TransactionLink.LinkDirection == LinkDirection.LinkToANestedTransaction)
		{
			TransactionLink.NestedTransaction.TransactionLink.ShouldExecuteActionFromParent = true;
			TransactionLink.NestedTransaction.TransactionManager.RecommitThroughTransaction(TransactionLink.NestedTransaction);
		}
		else
		{
			if (TransactionLink.LinkDirection != LinkDirection.LinkToAnOuterTransaction)
			{
				throw new InvalidOperationException("TransactionLink.LinkDirection has new enumeration entry we are not handling");
			}
			if (TransactionLink.ShouldExecuteActionFromParent)
			{
				for (int j = 0; j < _transactionList.Count; j++)
				{
					_transactionList[j].Recommit(reportEvents: false, reason);
				}
				TransactionLink.ShouldExecuteActionFromParent = false;
			}
			else
			{
				TransactionLink.ShouldExecuteActionFromParent = true;
				TransactionLink.OutermostParentTransaction.TransactionManager.RecommitThroughTransaction(TransactionLink.OutermostParentTransaction);
			}
		}
		State = TransactionState.Recommitted;
		if (reportChanges)
		{
			TransactedEventManager transactedEventManager = new TransactedEventManager();
			EnqueueEvents(transactedEventManager, NotificationOrder.CommitOrder);
			transactedEventManager.FireEvents();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "TransactionLink", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "LinkDirection", Justification = "TODO")]
	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		if (State == TransactionState.Committed || State == TransactionState.Active || State == TransactionState.Recommitted)
		{
			if (TransactionLink == null)
			{
				for (int num = _transactionList.Count - 1; num >= 0; num--)
				{
					_transactionList[num].Rollback(reportEvents: false, reason);
				}
			}
			else if (TransactionLink.LinkDirection == LinkDirection.LinkToANestedTransaction)
			{
				TransactionLink.NestedTransaction.TransactionLink.ShouldExecuteActionFromParent = true;
				TransactionLink.NestedTransaction.TransactionManager.RollbackThroughTransaction(TransactionLink.NestedTransaction);
			}
			else
			{
				if (TransactionLink.LinkDirection != LinkDirection.LinkToAnOuterTransaction)
				{
					throw new InvalidOperationException("TransactionLink.LinkDirection has new enumeration entry we are not handling");
				}
				if (TransactionLink.ShouldExecuteActionFromParent)
				{
					for (int num2 = _transactionList.Count - 1; num2 >= 0; num2--)
					{
						_transactionList[num2].Rollback(reportEvents: false, reason);
					}
					TransactionLink.ShouldExecuteActionFromParent = false;
				}
				else
				{
					TransactionLink.OutermostParentTransaction.TransactionManager.RollbackThroughTransaction(TransactionLink.OutermostParentTransaction);
				}
			}
			if (State == TransactionState.Committed || State == TransactionState.Recommitted)
			{
				State = TransactionState.RolledBack;
				if (reportEvents)
				{
					TransactedEventManager transactedEventManager = new TransactedEventManager();
					EnqueueEvents(transactedEventManager, NotificationOrder.RollbackOrder);
					transactedEventManager.FireEvents();
				}
			}
			else if (State == TransactionState.Active && ContainedItemCategory == ContainedItemCategory.NestedTransactions)
			{
				if (reportEvents)
				{
					TransactedEventManager transactedEventManager2 = new TransactedEventManager();
					EnqueueEvents(transactedEventManager2, NotificationOrder.RollbackOrder);
					transactedEventManager2.FireEvents();
				}
				State = TransactionState.Cancelled;
			}
			else if (State == TransactionState.Active && ContainedItemCategory == ContainedItemCategory.TransactionItems)
			{
				if (Process == TransactionProcess.CancellingDueToException && reportEvents)
				{
					TransactedEventManager transactedEventManager3 = new TransactedEventManager();
					EnqueueEvents(transactedEventManager3, NotificationOrder.RollbackOrder);
					transactedEventManager3.FireEvents();
				}
				State = TransactionState.Cancelled;
			}
			return;
		}
		throw new InvalidOperationException("Cannot rollback uncommitted transaction");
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
		if (order == NotificationOrder.CommitOrder || order == NotificationOrder.AnyOrder)
		{
			foreach (TransactionItem transaction in _transactionList)
			{
				transaction.EnqueueEvents(eventManager, NotificationOrder.CommitOrder);
				if (Process == TransactionProcess.Committing)
				{
					transaction.NotificationsSent = true;
				}
			}
			return;
		}
		for (int num = _transactionList.Count - 1; num >= 0; num--)
		{
			TransactionItem transactionItem = _transactionList[num];
			if (Process != TransactionProcess.CancellingDueToException || transactionItem.NotificationsSent)
			{
				transactionItem.EnqueueEvents(eventManager, NotificationOrder.RollbackOrder);
			}
		}
	}

	public ICompletedTransaction Commit()
	{
		return Commit(runRules: true);
	}

	public ICompletedTransaction Commit(bool runRules)
	{
		if (State != TransactionState.Active)
		{
			if (State == TransactionState.OuterCancelled)
			{
				throw new InvalidOperationException("this nested transaction was cancelled before it was committed due to its parent transaction being cancelled");
			}
			throw new InvalidOperationException("invalid state for transaction");
		}
		_manager.EndTransaction(this, commit: true, runRules);
		return this;
	}

	public void RecommitCommittedNestedTransaction()
	{
		if (State == TransactionState.RolledBack)
		{
			_manager.RecommitCommittedNestedTransaction(this);
			State = TransactionState.Recommitted;
			return;
		}
		throw new InvalidOperationException("Cannot recommit nested transaction which has not been rolled back");
	}

	public void RevertCommittedNestedTransaction()
	{
		if (State == TransactionState.Committed || State == TransactionState.Recommitted)
		{
			_manager.RollbackCommittedNestedTransaction(this);
			State = TransactionState.RolledBack;
			return;
		}
		throw new InvalidOperationException("Cannot revert nested transaction which has not been committed");
	}

	public void Cancel()
	{
		if (State != TransactionState.Active)
		{
			throw new InvalidOperationException("invalid state for transaction");
		}
		_manager.EndTransaction(this, commit: false, runRules: true);
	}

	public void RemoveAllTransactions()
	{
		_transactionList.Clear();
	}

	internal void CreateTransactionTagsCollection()
	{
		if (_parentTransaction != null)
		{
			throw new InvalidOperationException("only an outermost transaction can have a transaction dictionary");
		}
		_transactionTags = new List<ITag>();
	}

	internal void GetLinkedTransactionsIncludingThisOne(List<Transaction> linkedTransactions)
	{
		if (linkedTransactions.Contains(this))
		{
			return;
		}
		linkedTransactions.Add(this);
		if (_transactionLink != null)
		{
			if (_transactionLink.LinkDirection == LinkDirection.LinkToANestedTransaction)
			{
				_transactionLink.NestedTransaction.GetLinkedTransactionsIncludingThisOne(linkedTransactions);
			}
			else
			{
				_transactionLink.OutermostParentTransaction.GetLinkedTransactionsIncludingThisOne(linkedTransactions);
			}
		}
		foreach (Transaction item in _transactionList.OfType<Transaction>())
		{
			item.GetLinkedTransactionsIncludingThisOne(linkedTransactions);
		}
	}

	internal bool WillReversalForceOtherReversals(List<Transaction> visitedTransactions)
	{
		bool flag = false;
		if (visitedTransactions.Contains(this))
		{
			return false;
		}
		visitedTransactions.Add(this);
		if (!_manager.IsTransactionAtTopOfCommittedOrRolledbackStack(this))
		{
			flag = true;
		}
		else
		{
			if (TransactionLink != null && TransactionLink.LinkDirection == LinkDirection.LinkToAnOuterTransaction)
			{
				flag = TransactionLink.OutermostParentTransaction.WillReversalForceOtherReversals(visitedTransactions);
			}
			if (!flag)
			{
				List<Transaction> list = (from t in _transactionList
					where t is Transaction
					select t as Transaction).ToList();
				for (int num = list.Count - 1; num >= 0; num--)
				{
					TransactionLink transactionLink = list[num].TransactionLink;
					if (transactionLink != null && transactionLink.LinkDirection == LinkDirection.LinkToANestedTransaction && transactionLink.NestedTransaction.WillReversalForceOtherReversals(visitedTransactions))
					{
						flag = true;
						break;
					}
				}
			}
		}
		return flag;
	}

	private void SetAndValidateContainedItemCategory(TransactionItem transactionItem)
	{
		Transaction transaction = transactionItem as Transaction;
		if (transaction != null && transaction.TransactionLink != null)
		{
			return;
		}
		if (_containedItemCategory == ContainedItemCategory.Unspecified || _containedItemCategory == ContainedItemCategory.NoTransaction)
		{
			if (transaction != null)
			{
				_containedItemCategory = ContainedItemCategory.NestedTransactions;
			}
			else
			{
				_containedItemCategory = ContainedItemCategory.TransactionItems;
			}
		}
		else if ((transaction == null || !transaction.IgnoreMixingItemsWithTransactions) && !IgnoreMixingItemsWithTransactions)
		{
			if (_containedItemCategory == ContainedItemCategory.NestedTransactions && transaction == null)
			{
				throw new InvalidOperationException("Cannot mix transaction items with nested Transactions in one Transaction." + Environment.NewLine + "Current state:" + Environment.NewLine + StringSummaryForLogging + Environment.NewLine + "Trying to add:" + Environment.NewLine + transactionItem.StringSummaryForLogging);
			}
			if (_containedItemCategory == ContainedItemCategory.TransactionItems && transaction != null)
			{
				throw new InvalidOperationException("Cannot mix nested Transactions with transaction items in one Transaction" + Environment.NewLine + "Current state:" + Environment.NewLine + StringSummaryForLogging + Environment.NewLine + "Trying to add:" + Environment.NewLine + transactionItem.StringSummaryForLogging);
			}
		}
	}

	public ITag GetTag(string tagName)
	{
		return Tags.Where((ITag t) => t.TagName == tagName).FirstOrDefault();
	}

	public void AddTag(ITag tag)
	{
		if (GetTag(tag.TagName) != null)
		{
			throw new InvalidOperationException("A tag by that name has already been added to this transaction hierarchy");
		}
		if (_parentTransaction == null)
		{
			_transactionTags.Add(tag);
		}
		else
		{
			GetOutermostTransaction().AddTag(tag);
		}
	}

	public bool RemoveTag(string tagName)
	{
		ITag tag = GetTag(tagName);
		if (tag != null)
		{
			if (_parentTransaction == null)
			{
				_transactionTags.Remove(tag);
			}
			else
			{
				GetOutermostTransaction().RemoveTag(tagName);
			}
			return true;
		}
		return false;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Intentional")]
	private void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		try
		{
			if (State == TransactionState.Active || Process == TransactionProcess.Committing)
			{
				_manager.EndTransaction(this, commit: false, runRules: true);
			}
		}
		catch (Exception exception)
		{
			X3Log.DebugLog.ReportError(exception, "Exception in Transaction.Dispose(). Swallowing because there should already be an exception unwinding...");
		}
	}

	private Transaction GetOutermostTransaction()
	{
		if (_parentTransaction == null)
		{
			return this;
		}
		Transaction parentTransaction = _parentTransaction;
		while (parentTransaction._parentTransaction != null)
		{
			parentTransaction = parentTransaction._parentTransaction;
		}
		return parentTransaction;
	}
}
