using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public enum TransactionChangeReason
{
	Started,
	Completing,
	Completed,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Cancelled", Justification = "TODO")]
	Cancelled,
	RuleFailed,
	ValidationFailed,
	Undone,
	Redone
}
