namespace NationalInstruments.SourceModel.Modeling;

public abstract class TransactionItem
{
	public string StringSummaryForLogging => ComputeStringSummaryForLogging(string.Empty);

	public object TargetElement { get; private set; }

	public TransactionHints Hints { get; set; }

	public virtual TransactionState State { get; set; }

	public ModelBatchRule InitiatingRule { get; set; }

	public virtual ITransactionInfo ParentTransaction { get; internal set; }

	internal bool RulesHaveRun { get; set; }

	internal bool NotificationsSent { get; set; }

	protected TransactionItem(object targetElement)
	{
		TargetElement = targetElement;
	}

	internal virtual string ComputeStringSummaryForLogging(string prefix)
	{
		return prefix + ToString();
	}

	public abstract bool CanMerge(TransactionItem olderTransaction);

	public abstract CollapseCommand Merge(TransactionItem olderTransaction);

	public abstract void Recommit(bool reportEvents, TransactionItemCallbackReason reason);

	public abstract void Rollback(bool reportEvents, TransactionItemCallbackReason reason);

	public abstract void EnqueueEvents(TransactedEventManager eventManager, NotificationOrder order);
}
