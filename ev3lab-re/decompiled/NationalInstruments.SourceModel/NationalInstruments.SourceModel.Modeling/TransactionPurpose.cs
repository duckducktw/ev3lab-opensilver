using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public enum TransactionPurpose
{
	User,
	UserNonDirtying,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "NonUser", Justification = "TODO")]
	NonUser
}
