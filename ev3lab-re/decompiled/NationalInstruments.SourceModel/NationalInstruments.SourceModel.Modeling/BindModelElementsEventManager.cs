namespace NationalInstruments.SourceModel.Modeling;

public class BindModelElementsEventManager : WeakEventManagerBase<ITransactionManager, BindModelElementsEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.BindModelElements += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is ITransactionManager transactionManager)
		{
			transactionManager.BindModelElements -= DeliverEvent;
		}
	}
}
