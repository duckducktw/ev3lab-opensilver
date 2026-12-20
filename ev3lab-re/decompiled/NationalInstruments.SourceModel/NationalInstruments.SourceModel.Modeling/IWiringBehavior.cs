using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public interface IWiringBehavior
{
	bool AutoRoutingEnabled { get; set; }

	Size SnapToGridSize { get; set; }

	bool SnapToGridLine { get; set; }

	bool SupportsTacking { get; set; }

	bool NoTunnelsToBeCreated { get; }

	bool AllowsInterDiagramWiring { get; }

	bool RequireMinimumWireLengthToContinueInNextDiagram { get; }

	IEnumerable<WiringTransaction> AdditionalWiringTransactionTagsForBehavior { get; }

	bool SupportsSegmentBranching { get; }

	Wire CreateWire();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	IEnumerable<NearWireChild> GetNearWireChildren(Wire wire, DiagramPoint p, double threshold);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	DiagramPoint GetNearestPointOnSegment(WireSegment segment, DiagramPoint p);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "End", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Structure", Justification = "TODO")]
	StructureIntersection GetStructureIntersection(Structure structure, DiagramPoint start, DiagramPoint end);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	bool TryGetWireSegmentIntersection(WireSegment segment, DiagramPoint p1, DiagramPoint p2, out DiagramPoint intersection);

	WireRouteHint GetWireRouteHintFromPoints(DiagramPoint startPoint, DiagramPoint endPoint);

	WireRouteHint GetWireRouteHintFromTerminal(WireableTerminal terminal);

	WireRouteHint GetWireRouteHintFromJoint(WireJoint joint);

	WireRouteHint GetWireRouteHintFromSegment(WireSegment segment);

	IList<DiagramPoint> PreviewRouteWireToPoint(WireJoint joint, WireRouteHint userHint, DiagramPoint point, bool isBranchingOperation, bool retainPreviousRoute);

	IList<DiagramPoint> PreviewRouteWireToTerminal(WireJoint joint, WireRouteHint userHint, WireableTerminal terminal, bool isBranchingOperation, bool retainPreviousRoute);

	IList<DiagramPoint> PreviewRouteWireToJoint(WireJoint joint, WireRouteHint userHint, WireJoint existingJoint, bool isBranchingOperation, bool retainPreviousRoute);

	IList<DiagramPoint> PreviewRouteWireToSegment(WireJoint joint, WireRouteHint userHint, WireSegment segment, DiagramPoint point, bool isBranchingOperation, bool retainPreviousRoute);

	WireRouteHint GetInitialUserHint(DiagramPoint startPoint, DiagramPoint endPoint, WireRouteHint previousHint);

	WireRouteHint ToggleUserRouteHint(WireRouteHint currentUserHint);

	IList<DiagramPoint> PreviewRouteWire(Wire wire, DiagramPoint startDiagramPoint, DiagramPoint endDiagramPoint, WireRouteDirections startDirections, WireRouteDirections endDirections, Terminal startTerminal, Terminal endTerminal, WireRoutingPurpose purpose, WireRouteDirections userHint, WireSegment endingWireSegment, bool isBranchingOperation);

	void ShapeWire(Wire wire, IEnumerable<IWireShapingElement> changedShapingElements, bool simplifyResult);

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	List<SimplifyJointChange> SimplifyWire(Wire wire, HashSet<WireJoint> jointsToPreserve, WireOverlapHandling overlapHandling, WireDanglingEndHandling danglingEndHandling);

	bool ValidateSegmentPoints(DiagramPoint point1, DiagramPoint point2);

	void RemoveCycles(Wire wire, WireDanglingEndHandling danglingEndHandling);

	void RemoveCyclesForNewJoints(Wire wire, Stack<WireJoint> newJoints, WireDanglingEndHandling danglingEndHandling);

	bool PassesThroughDiagram(Diagram diagram, DiagramPoint sibling1, DiagramPoint sibling2);

	void CleanUpWire(Wire wire);

	void CleanUpBranch(WireTerminal terminal, Wire wire);

	void CleanUpBranch(WireSegment segment, Wire wire);

	bool IsKeyDiagramPointInBetween(DiagramPoint keyDiagramPoint, DiagramPoint diagramPoint1, DiagramPoint diagramPoint2);

	void BeginWiring();

	void ConfigureTunnels(IEnumerable<Tunnel> tunnels);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Structure", Justification = "TODO")]
	DiagramPoint GetAdjustedTunnelPosition(WireJoint startJoint, Structure structure, DiagramPoint originalPoint);

	[SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "2#", Justification = "TODO")]
	IWiringEnd GetModifiedWireEndTarget(WireJoint startJoint, Diagram endDiagram, ref DiagramPoint endPoint, IWiringEnd originalWireEndTarget);

	void ConfigureWires(IEnumerable<Wire> wires);
}
