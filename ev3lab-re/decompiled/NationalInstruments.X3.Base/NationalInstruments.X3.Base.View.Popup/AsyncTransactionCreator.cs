using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Base.View.Popup;

public class AsyncTransactionCreator<T> : IAsyncTransactionCreator
{
	private ITransactionManager _transactionManager;

	private ConfiguratorHelper<T> _configuratorHelper;

	public ITransactionManager TransactionManager => _transactionManager;

	public AsyncTransactionCreator(ITransactionManager transactionManager, ConfiguratorHelper<T> configuratorHelper)
	{
		_transactionManager = transactionManager;
		_configuratorHelper = configuratorHelper;
	}

	public void CompleteTransaction(bool cancel)
	{
		_configuratorHelper.ClosePopup(cancel);
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CommitCurrent;
	}
}
