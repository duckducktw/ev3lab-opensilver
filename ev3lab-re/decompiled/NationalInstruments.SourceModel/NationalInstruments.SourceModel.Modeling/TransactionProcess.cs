using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public enum TransactionProcess
{
	Idle,
	Committing,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Cancelling", Justification = "TODO")]
	CancellingDueToException
}
