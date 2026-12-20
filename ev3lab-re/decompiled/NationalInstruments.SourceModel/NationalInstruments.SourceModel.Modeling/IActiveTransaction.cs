using System;

namespace NationalInstruments.SourceModel.Modeling;

public interface IActiveTransaction : IDisposable, ITransactionInfo
{
	TransactionResultStatus Status { get; }

	ICompletedTransaction Commit();

	ICompletedTransaction Commit(bool runRules);

	void Cancel();
}
