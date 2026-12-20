namespace NationalInstruments.SourceModel.Modeling;

public interface ICompletedTransaction : ITransactionInfo
{
	TransactionResultStatus Status { get; }

	void RevertCommittedNestedTransaction();

	void RecommitCommittedNestedTransaction();
}
