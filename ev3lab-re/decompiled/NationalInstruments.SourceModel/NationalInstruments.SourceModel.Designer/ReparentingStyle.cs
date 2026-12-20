using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparenting", Justification = "TODO")]
public enum ReparentingStyle
{
	Programmatic,
	OnDrop,
	Interactive
}
