namespace NationalInstruments.SourceModel.Modeling;

public class TransactionStateChangedEventManager : WeakEventManagerBase<ITransactionManager, TransactionStateChangedEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.TransactionStateChanged += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.TransactionStateChanged -= DeliverEvent;
		}
	}
}
