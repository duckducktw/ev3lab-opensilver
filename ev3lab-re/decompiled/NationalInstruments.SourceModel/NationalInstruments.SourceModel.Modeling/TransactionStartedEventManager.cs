namespace NationalInstruments.SourceModel.Modeling;

public class TransactionStartedEventManager : WeakEventManagerBase<ITransactionManager, TransactionStartedEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.TransactionStarted += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.TransactionStarted -= DeliverEvent;
		}
	}
}
