using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public interface IWiringStart
{
	IWiringBehavior WiringBehavior { get; }

	WiringContext StartWiring(WiringScope scope, WireDanglingEndHandling danglingEndHandling);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	WiringContext StartWiring(WiringScope scope, WireDanglingEndHandling danglingEndHandling, DiagramPoint p);
}
