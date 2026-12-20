using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

public enum TextEntryEditResult
{
	Complete,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Cancelled", Justification = "TODO")]
	Cancelled,
	EditAnother
}
