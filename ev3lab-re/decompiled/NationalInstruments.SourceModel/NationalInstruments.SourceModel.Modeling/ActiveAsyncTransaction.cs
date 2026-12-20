namespace NationalInstruments.SourceModel.Modeling;

public class ActiveAsyncTransaction
{
	public IAsyncTransactionCreator Owner { get; set; }

	public IActiveTransaction Transaction { get; set; }
}
