using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tunnelable", Justification = "TODO")]
public enum TunnelableWeight
{
	Transparent,
	Translucent,
	TunnelEntryOnly,
	Opaque
}
