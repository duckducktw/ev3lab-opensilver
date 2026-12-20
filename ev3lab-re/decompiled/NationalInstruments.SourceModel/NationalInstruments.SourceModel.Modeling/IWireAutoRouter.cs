using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public interface IWireAutoRouter
{
	IList<Point> RouteWire();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Behaviour", Justification = "TODO")]
	void InitializeRouter(Wire wire, WireSegment endingWireSegment, Point startPoint, Terminal startTerminal, Diagram startDiagram, WireRouteDirections startDirection, Point endPoint, Terminal endTerminal, Diagram endDiagram, WireRouteDirections wireOrientation, IWiringBehavior wiringBehaviour, bool forceRoute, WireRoutingPurpose purpose, WireRouteDirections userDirections, bool isBranchingOperation);

	void BeginWiring();
}
