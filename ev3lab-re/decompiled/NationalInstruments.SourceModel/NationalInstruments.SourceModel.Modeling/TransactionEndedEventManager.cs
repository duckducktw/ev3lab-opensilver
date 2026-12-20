namespace NationalInstruments.SourceModel.Modeling;

public class TransactionEndedEventManager : WeakEventManagerBase<ITransactionManager, TransactionEndedEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.TransactionEnded += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.TransactionEnded -= DeliverEvent;
		}
	}
}
