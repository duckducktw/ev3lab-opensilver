namespace NationalInstruments.SourceModel.Modeling;

public class OutermostTransactionEndingEventManager : WeakEventManagerBase<ITransactionManager, OutermostTransactionEndingEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.OutermostTransactionEnding += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.OutermostTransactionEnding -= DeliverEvent;
		}
	}
}
