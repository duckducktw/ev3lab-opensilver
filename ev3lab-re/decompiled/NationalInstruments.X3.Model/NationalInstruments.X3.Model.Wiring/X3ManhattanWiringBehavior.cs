using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Wiring;

[BindsToModelDefinitionType("X3VIDocument")]
[Export("X3ManhattanWiringBehavior", typeof(IWiringBehavior))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportProjectService("NationalInstruments.SourceModel.Modeling.IWiringBehavior")]
public class X3ManhattanWiringBehavior : VirtualInstrumentWiringBehavior
{
	private X3HighTowerRoutingAlgorithm _x3HighTowerRoutingAlgorithm = new X3HighTowerRoutingAlgorithm();

	private X3HighTowerRouter _x3HighTowerRouter = new X3HighTowerRouter();

	private List<WiringTransaction> _additionalWiringTransactionTagsForBehavior;

	public override bool SupportsTacking
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool NoTunnelsToBeCreated => true;

	public override bool AllowsInterDiagramWiring => true;

	public override bool RequireMinimumWireLengthToContinueInNextDiagram => false;

	public override bool AllowsCollapseOfOverlappingSegments => false;

	protected override bool SupportsSegmentMovementPastTerminal => true;

	public override bool SupportsSegmentBranching => false;

	public override IEnumerable<WiringTransaction> AdditionalWiringTransactionTagsForBehavior
	{
		get
		{
			if (_additionalWiringTransactionTagsForBehavior == null)
			{
				_additionalWiringTransactionTagsForBehavior = new List<WiringTransaction>();
				_additionalWiringTransactionTagsForBehavior.Add(WiringTransaction.ForceShapingAlways);
			}
			return _additionalWiringTransactionTagsForBehavior;
		}
	}

	public override bool SnapToGridLine
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public X3ManhattanWiringBehavior()
	{
		ManhattanWiringBehavior.AllowSegmentSplitDuringTerminalSheer = false;
	}

	public override IWireRoutingAlgorithm GetRoutingAlgorithm(IWireAutoRouter router)
	{
		return _x3HighTowerRoutingAlgorithm;
	}

	public override IWireAutoRouter GetDefaultRouter()
	{
		return _x3HighTowerRouter;
	}

	public override void RemoveCycles(Wire wire, WireDanglingEndHandling danglingEndHandling)
	{
		X3Log.DebugLog.Assert(!SupportsSegmentBranching, "Warning: Branching from wire segments enabled. This is not the default X3 behavior. Cannot remove visual cycles in wires.");
	}

	public override void CleanUpWire(Wire wire)
	{
		List<Terminal> list = new List<Terminal>();
		foreach (Terminal outputTerminal in wire.OutputTerminals)
		{
			list.Add(outputTerminal);
		}
		foreach (Terminal item in list)
		{
			if (item is WireTerminal wireTerminal)
			{
				WireSegment segment = wireTerminal.Joint.GetSegments().First();
				CleanUpBranch(segment, wire);
			}
		}
	}

	public override void RemoveCyclesForNewJoints(Wire wire, Stack<WireJoint> newJoints, WireDanglingEndHandling danglingEndHandling)
	{
		X3Log.DebugLog.Assert(!SupportsSegmentBranching, "Warning: Branching from wire segments enabled. This is not the default X3 behavior. Cannot remove visual cycles in wires.");
	}

	public override DiagramPoint GetAdjustedTunnelPosition(WireJoint startJoint, Structure structure, DiagramPoint originalPoint)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (startJoint != null && startJoint.Wire.DataType == X3SequenceWireDataType.DataType)
		{
			WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(structure, Direction.Input);
			if (nodeSequenceTerminal != null && !nodeSequenceTerminal.Connected)
			{
				return nodeSequenceTerminal.HotspotDiagramPoint;
			}
		}
		Point point = originalPoint.Point;
		double num = point.X;
		Point point2 = originalPoint.Point;
		double x = point2.X;
		Rect bounds = structure.Bounds;
		if (x > bounds.Right)
		{
			Rect bounds2 = structure.Bounds;
			num = bounds2.Right - 1.0;
		}
		Point point3 = originalPoint.Point;
		double x2 = point3.X;
		Rect bounds3 = structure.Bounds;
		if (x2 < bounds3.Left)
		{
			Rect bounds4 = structure.Bounds;
			num = bounds4.Left + 1.0;
		}
		Diagram diagram = originalPoint.Diagram;
		double x3 = num;
		Rect bounds5 = structure.Bounds;
		DiagramPoint result = new DiagramPoint(diagram, x3, bounds5.Bottom);
		return result;
	}

	private static bool DoesWireToThisFromThatCauseProblemPreCheckAndDirectionFix(ref IWiringEnd thisWiringEnd, ref IWiringStart thatWiringStart, bool checkThisWiringEndNotConnected)
	{
		WireableTerminal wireableTerminal = thisWiringEnd as WireableTerminal;
		WireableTerminal wireableTerminal2 = thatWiringStart as WireableTerminal;
		X3Log.DebugLog.Assert(thatWiringStart is WireableTerminal, "Warning: Didn't realize we could start wiring on something besides WireableTerminal");
		bool flag = wireableTerminal != null && wireableTerminal.Direction == Direction.Output;
		bool flag2 = wireableTerminal != null && wireableTerminal.Direction == Direction.Input;
		bool flag3 = wireableTerminal2 != null && wireableTerminal2.Direction == Direction.Input;
		if ((wireableTerminal2 != null && wireableTerminal2.Direction == Direction.Output && flag) || (flag3 && flag2))
		{
			return true;
		}
		if (checkThisWiringEndNotConnected && flag2 && wireableTerminal.Connected)
		{
			return true;
		}
		if (flag || flag3)
		{
			if (thatWiringStart is IWiringEnd && thisWiringEnd is IWiringStart)
			{
				IWiringEnd wiringEnd = thisWiringEnd;
				thisWiringEnd = (IWiringEnd)thatWiringStart;
				thatWiringStart = (IWiringStart)wiringEnd;
			}
			else
			{
				X3Log.DebugLog.Assert(condition: false, " Direction flipped but unable to flip back?");
			}
			X3Log.DebugLog.Assert(flag && flag3, "Warning: Expected endIsWireableTerminalStart iff. startIsWireableTerminalEnd at this point");
		}
		return false;
	}

	public static bool DoesWireToThisFromThatCauseProblem(IWiringEnd thisWiringEnd, IWiringStart thatWiringStart)
	{
		return DoesWireToThisFromThatCauseProblemCore(thisWiringEnd, thatWiringStart, checkThisWiringEndNotConnected: true);
	}

	public static bool DoesWireToThisFromThatCauseProblemIgnoringWiringEndConnected(IWiringEnd thisWiringEnd, IWiringStart thatWiringStart)
	{
		return DoesWireToThisFromThatCauseProblemCore(thisWiringEnd, thatWiringStart, checkThisWiringEndNotConnected: false);
	}

	private static bool DoesWireToThisFromThatCauseProblemCore(IWiringEnd thisWiringEnd, IWiringStart thatWiringStart, bool checkThisWiringEndNotConnected)
	{
		if (DoesWireToThisFromThatCauseProblemPreCheckAndDirectionFix(ref thisWiringEnd, ref thatWiringStart, checkThisWiringEndNotConnected))
		{
			return true;
		}
		if (thisWiringEnd is WireableTerminal && thatWiringStart is WireableTerminal && !X3DataTypeHelper.IsDataTypeCompatable(((WireableTerminal)thatWiringStart).DataType, ((WireableTerminal)thisWiringEnd).DataType))
		{
			return true;
		}
		WireableTerminal thatTerminal = thatWiringStart as WireableTerminal;
		if (thatTerminal == null)
		{
			X3Log.DebugLog.Assert(condition: false, " thatTerminal == null");
			return true;
		}
		Content content = thisWiringEnd as Content;
		Content content2 = thatWiringStart as Content;
		if (content == null || content2 == null)
		{
			X3Log.DebugLog.Assert(condition: false, " Non-content wiring?");
			return true;
		}
		IEnumerable<Content> source = (from t in content.SingleItemAsEnumerable().Concat(content.GetAncestors())
			where t is Node || t is Diagram
			select t).Cast<Content>();
		IEnumerable<Content> source2 = (from t in content2.SingleItemAsEnumerable().Concat(content2.GetAncestors())
			where t is Node || t is Diagram
			select t).Cast<Content>();
		IEnumerable<KeyValuePair<Content, Content>> source3 = source.Reverse().Zip(source2.Reverse());
		int count = source3.Where((KeyValuePair<Content, Content> t) => t.Key == t.Value).Count();
		IEnumerable<Content> source4 = source.Reverse().Skip(count).Concat(source2.Reverse().Skip(count));
		if (source4.Any((Content t) => t is ConfigurableFlatCaseStructure && ((ConfigurableFlatCaseStructure)t).SequenceOutTerminal != thatTerminal))
		{
			return true;
		}
		Content content3 = source2.First();
		X3Log.DebugLog.Assert(content3 is Node, "Warning: thatNodeDiagram should be a node.");
		if (source.Contains(content3) && content2 is Terminal && content3 is Node && ((Terminal)content2).Diagram == ((Node)content3).Diagram)
		{
			return true;
		}
		IEnumerable<KeyValuePair<Content, Content>> source5 = source3.Skip(count);
		if (source5.Any())
		{
			KeyValuePair<Content, Content> keyValuePair = source5.First();
			Node firstSelfAndAncestorOfType = keyValuePair.Key.GetFirstSelfAndAncestorOfType<Node>();
			Node firstSelfAndAncestorOfType2 = keyValuePair.Value.GetFirstSelfAndAncestorOfType<Node>();
			HashSet<Node> nodesChecked = new HashSet<Node>();
			return RecursiveIsThereAPathFromThisToThat(firstSelfAndAncestorOfType, firstSelfAndAncestorOfType2, nodesChecked);
		}
		return false;
	}

	private static bool RecursiveIsThereAPathFromThisToThat(Node thisNode, Node thatNode, HashSet<Node> nodesChecked)
	{
		if (thisNode == null || thatNode == null)
		{
			return false;
		}
		if (!nodesChecked.Contains(thisNode))
		{
			nodesChecked.Add(thisNode);
			if (thisNode == thatNode)
			{
				return true;
			}
			IEnumerable<WireableTerminal> nodeTerminalsWithoutDirection = X3WireHelper.GetNodeTerminalsWithoutDirection(thisNode, Direction.Input);
			foreach (WireableTerminal item in nodeTerminalsWithoutDirection)
			{
				if (!item.Connected)
				{
					continue;
				}
				Wire wire = (Wire)item.ConnectedTerminal.Parent;
				IEnumerable<WireTerminal> wireTerminalsWithoutDirection = X3WireHelper.GetWireTerminalsWithoutDirection(wire, Direction.Input);
				foreach (WireTerminal item2 in wireTerminalsWithoutDirection)
				{
					if (item2.Connected && RecursiveIsThereAPathFromThisToThat(item2.ConnectedWireableTerminal.GetFirstSelfAndAncestorOfType<Node>(), thatNode, nodesChecked))
					{
						return true;
					}
				}
			}
			if (RecursiveIsThereAPathFromThisToThat(X3WireHelper.GetNextNode(thisNode, upstream: false), thatNode, nodesChecked))
			{
				return true;
			}
		}
		return false;
	}

	public override IWiringEnd GetModifiedWireEndTarget(WireJoint startJoint, Diagram endDiagram, ref DiagramPoint endPoint, IWiringEnd originalWireEndTarget)
	{
		Diagram startDiagram = startJoint.Wire.Diagram;
		WireableTerminal wireableTerminal = ((startJoint.Terminal != null) ? startJoint.Terminal.ConnectedWireableTerminal : null);
		if (startJoint.Wire.DataType == X3SequenceWireDataType.DataType && originalWireEndTarget != startDiagram)
		{
			Node node = ((originalWireEndTarget is Element element) ? (from t in element.GetSelfAndAncestors()
				where t is Node && ((Node)t).Diagram == startDiagram
				select t).Cast<Node>().FirstOrDefault() : null);
			WireableTerminal wireableTerminal2 = null;
			if (node != null)
			{
				Direction direction = Direction.Input;
				if (startJoint.Terminal != null && startJoint.Terminal.Direction == Direction.Output)
				{
					direction = Direction.Output;
				}
				wireableTerminal2 = ((direction != Direction.Input || !(node is ConfigurableCaseStructure)) ? X3WireHelper.GetNodeSequenceTerminal(node, direction) : ((ConfigurableCaseStructure)node).PairedConfigurableMethodCall.SequenceInTerminal);
			}
			if (wireableTerminal2 != null && wireableTerminal2.Diagram == startJoint.DiagramPoint.Diagram && wireableTerminal != null && !DoesWireToThisFromThatCauseProblem(wireableTerminal2, wireableTerminal))
			{
				return wireableTerminal2;
			}
			return null;
		}
		if (DoesWireToThisFromThatCauseProblem(originalWireEndTarget, wireableTerminal))
		{
			return null;
		}
		return originalWireEndTarget;
	}

	private DiagramPoint GetFirstStructureAndTunnelPositionInPath(Diagram startDiagram, Diagram endDiagram, DiagramPoint endPoint, out Structure structToEndOn)
	{
		if (startDiagram != endDiagram)
		{
			List<Diagram> pathToDiagram = startDiagram.GetPathToDiagram(endDiagram);
			Diagram diagram = pathToDiagram[1];
			structToEndOn = diagram.Parent as Structure;
			if (diagram.IsAncestorOf(startDiagram))
			{
				structToEndOn = startDiagram.Parent as Structure;
			}
			endPoint = GetAdjustedTunnelPosition(null, structToEndOn, endPoint.TransformTo(structToEndOn.Parent as Diagram));
		}
		else
		{
			structToEndOn = null;
		}
		return endPoint;
	}

	public override void ShapeWire(Wire wire, IEnumerable<IWireShapingElement> shapingElements, bool simplifyResult)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<IWireShapingElement> source = shapingElements.Where((IWireShapingElement c) => c.EffectedJoints.Any((WireJoint t) => t.Wire == wire));
		bool flag = true;
		Point jointOffset = source.First().GetJointOffset(source.First().EffectedJoints.First((WireJoint t) => t.Wire == wire));
		foreach (WireTerminal terminal in wire.Terminals)
		{
			WireableTerminal connectedWireableTerminal = terminal.ConnectedWireableTerminal;
			IWireShapingElement wireShapingElement = ((!(connectedWireableTerminal.Parent is BorderNode)) ? (connectedWireableTerminal.Parent as IWireShapingElement) : (connectedWireableTerminal.Parent.Parent as IWireShapingElement));
			if (!source.Contains(wireShapingElement) || wireShapingElement == wire)
			{
				flag = false;
				break;
			}
			wireShapingElement.GetJointOffset(terminal.Joint);
			Point jointOffset2 = wireShapingElement.GetJointOffset(terminal.Joint);
			if (jointOffset2 != jointOffset)
			{
				flag = false;
				break;
			}
		}
		if (flag && wire.Terminals.Count > 1)
		{
			foreach (WireJoint joint in wire.Joints)
			{
				joint.X += jointOffset.X;
				joint.Y += jointOffset.Y;
			}
			return;
		}
		base.ShapeWire(wire, shapingElements, simplifyResult);
	}

	public override List<SimplifyJointChange> SimplifyWire(Wire wire, HashSet<WireJoint> jointsToPreserve, WireOverlapHandling overlapProcessing, WireDanglingEndHandling danglingEndClipping)
	{
		return base.SimplifyWire(wire, jointsToPreserve, WireOverlapHandling.None, danglingEndClipping);
	}

	public override StructureIntersection GetStructureIntersection(Structure structure, DiagramPoint start, DiagramPoint end)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		StructureIntersection structureIntersection = base.GetStructureIntersection(structure, start, end);
		Point point = structureIntersection.Point.Point;
		double y = point.Y;
		Rect bounds = structure.Bounds;
		if (y != bounds.Bottom)
		{
			if (start.Diagram == structure.Parent as Diagram)
			{
				Diagram diagram = start.Diagram;
				Point point2 = end.TransformTo(start.Diagram).Point;
				double x = point2.X;
				Rect bounds2 = structure.Bounds;
				DiagramPoint start2 = new DiagramPoint(diagram, x, bounds2.Bottom + 1.0);
				return structure.GetIntersection(start2, end, this);
			}
			Diagram diagram2 = end.Diagram;
			Point point3 = start.TransformTo(end.Diagram).Point;
			double x2 = point3.X;
			Rect bounds3 = structure.Bounds;
			DiagramPoint end2 = new DiagramPoint(diagram2, x2, bounds3.Bottom - 1.0);
			return structure.GetIntersection(start, end2, this);
		}
		return structureIntersection;
	}
}
