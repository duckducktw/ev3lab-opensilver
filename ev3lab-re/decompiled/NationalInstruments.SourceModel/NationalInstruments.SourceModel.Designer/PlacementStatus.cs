using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

public enum PlacementStatus
{
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Cancelled", Justification = "TODO")]
	Cancelled,
	Placed,
	PlacedContinue,
	HelperToolFinished
}
