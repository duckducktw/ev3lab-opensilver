namespace NationalInstruments.SourceModel.Modeling;

public class AtomicActionCompleteEventManager : WeakEventManagerBase<ITransactionManager, AtomicActionCompleteEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.AtomicActionComplete += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.AtomicActionComplete -= DeliverEvent;
		}
	}
}
