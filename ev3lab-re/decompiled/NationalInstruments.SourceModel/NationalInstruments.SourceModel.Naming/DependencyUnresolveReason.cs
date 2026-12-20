using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Naming;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unresolve", Justification = "TODO")]
public enum DependencyUnresolveReason
{
	Unknown,
	Closed,
	Deleted,
	Renamed
}
