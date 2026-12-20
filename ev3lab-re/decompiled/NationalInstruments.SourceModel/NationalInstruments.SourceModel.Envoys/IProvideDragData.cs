using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

public interface IProvideDragData
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Souce", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Fragrment", Justification = "TODO")]
	string SouceFragrmentString { get; }
}
