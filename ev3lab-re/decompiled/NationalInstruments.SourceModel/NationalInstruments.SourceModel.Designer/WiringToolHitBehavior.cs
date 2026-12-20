using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

public enum WiringToolHitBehavior
{
	IgnoreRecentJoints,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Dont", Justification = "TODO")]
	DontIgnoreRecentJoints
}
