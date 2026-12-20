using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public interface ITransactionRecruiter
{
	RecruiterType RecruiterType { get; }

	IList<TransactionItem> Items { get; }

	void RecordTransaction(TransactionItem item);

	void MergeRecruiter(ITransactionRecruiter otherRecruiter);
}
