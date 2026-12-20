using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public interface IWiringEnd
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	WireJoint PreviewEndWiring(WiringContext wiringContext, WireRouteHint userHint, DiagramPoint p);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	WiringResult EndWiring(WiringContext context, WireRouteHint userHint, DiagramPoint p);

	WiringResult EndWiring(WiringContext context, WireRouteHint userHint);
}
