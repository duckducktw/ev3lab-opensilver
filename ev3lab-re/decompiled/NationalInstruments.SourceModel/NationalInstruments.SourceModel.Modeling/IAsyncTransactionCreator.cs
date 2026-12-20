namespace NationalInstruments.SourceModel.Modeling;

public interface IAsyncTransactionCreator
{
	ITransactionManager TransactionManager { get; }

	void CompleteTransaction(bool cancel);

	TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction);
}
