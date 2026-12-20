namespace NationalInstruments.SourceModel.Modeling;

public interface ITransactionManagerOwner
{
	ITransactionManager TransactionManager { get; }
}
