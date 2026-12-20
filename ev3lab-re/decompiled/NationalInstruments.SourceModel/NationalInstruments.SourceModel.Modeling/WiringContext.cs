using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public class WiringContext
{
	private enum State
	{
		Start,
		Wiring,
		PreviewEnd,
		End
	}

	private State _state;

	private IWiringBehavior _wiringBehavior;

	private Stack<WireJoint> _joints;

	private WiringScope _wiringScope;

	private WireOverlapHandling _overlapProcessing = WireOverlapHandling.Collapse;

	private WireDanglingEndHandling _danglingEndHandling = WireDanglingEndHandling.Clip;

	private Stack<Tunnel> _tunnels = new Stack<Tunnel>();

	private bool IsBranchingOperation { get; set; }

	public IWiringBehavior Behavior => _wiringBehavior;

	public Wire CurrentWire
	{
		get
		{
			if (_joints.Count == 0)
			{
				return null;
			}
			return _joints.Peek().Wire;
		}
	}

	public IEnumerable<Wire> Wires => (from j in _joints
		where j.Wire != null
		select j.Wire).Distinct();

	public WireJoint StartJoint => _joints.Reverse().FirstOrDefault((WireJoint j) => j.Wire != null);

	public WiringContext(IWiringBehavior wiringBehavior, WiringScope scope, WireDanglingEndHandling danglingEndHandling)
	{
		if (wiringBehavior == null)
		{
			throw new ArgumentNullException("wiringBehavior");
		}
		_wiringBehavior = wiringBehavior;
		_joints = new Stack<WireJoint>();
		_wiringScope = scope;
		_danglingEndHandling = danglingEndHandling;
	}

	public WireJoint StartFromTerminal(WireableTerminal terminal)
	{
		if (terminal == null)
		{
			throw new ArgumentNullException("terminal");
		}
		if (_state != State.Start)
		{
			throw new InvalidOperationException("Cannot start a wire while already wiring or done wiring");
		}
		IsBranchingOperation = false;
		Behavior.BeginWiring();
		_state = State.Wiring;
		_joints.Push(StartFromTerminalCore(terminal));
		return _joints.Peek();
	}

	public WireJoint StartFromJoint(WireJoint joint)
	{
		if (joint == null)
		{
			throw new ArgumentNullException("joint");
		}
		if (_state != State.Start)
		{
			throw new InvalidOperationException("Cannot start a wire while already wiring or done wiring");
		}
		IsBranchingOperation = true;
		Behavior.BeginWiring();
		_state = State.Wiring;
		_joints.Push(joint);
		return joint;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WireJoint StartFromSegment(WireSegment segment, DiagramPoint p)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (segment == null)
		{
			throw new ArgumentNullException("segment");
		}
		IEnumerable<NearWireChild> nearWireChildren = _wiringBehavior.GetNearWireChildren(segment.Wire, p, 0.0);
		if (!nearWireChildren.Any((NearWireChild c) => c.Child == segment))
		{
			throw new ArgumentException("cannot start a wire using the segment and the point", "p");
		}
		if (_state != State.Start)
		{
			throw new InvalidOperationException("Cannot start a wire while already wiring or done wiring");
		}
		IsBranchingOperation = true;
		Behavior.BeginWiring();
		_state = State.Wiring;
		Point point = _wiringBehavior.GetNearestPointOnSegment(segment, p).TransformTo(segment.Wire.Diagram).Point;
		_joints.Push(segment.Wire.Joints.AddNewSplit(point, segment.FirstJoint, segment.SecondJoint));
		return _joints.Peek();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WireJoint TackCurrentWire(WireRouteHint userHint, DiagramPoint p, WiringTackBehavior behavior)
	{
		if (_state != State.Wiring && _state != State.PreviewEnd)
		{
			throw new InvalidOperationException("Cannot tack a wire unless wiring has started");
		}
		Diagram diagram = SelectTackDiagram(p, behavior);
		WireJoint wireJoint = _joints.Peek();
		WireJoint wireJoint2 = null;
		if (wireJoint.Wire.Diagram == diagram)
		{
			IEnumerable<WireJoint> range = _wiringBehavior.RouteWireToPoint(wireJoint, userHint, p, IsBranchingOperation, retainPreviousRoute: true);
			_joints.PushRange(range);
			wireJoint2 = ShortWire(_joints);
		}
		else
		{
			IList<DiagramPoint> points = EnsurePoints(_wiringBehavior.PreviewRouteWireToPoint(wireJoint, userHint, p.TransformTo(diagram), IsBranchingOperation, retainPreviousRoute: true), wireJoint.DiagramPoint, p);
			WireToPointInDiagram(diagram, userHint, points, WireRouteHint.AnyDirection, truncateStubs: false, _joints, _tunnels, new List<Mapping<WireJoint>>());
			wireJoint2 = ShortWire(_joints);
			ConfigureTunnels(_tunnels);
		}
		Behavior.BeginWiring();
		return wireJoint2;
	}

	private bool TryForceEndOnModifiedWireEndTarget(WireRouteHint userHint, Diagram endDiagram, DiagramPoint endPoint, IWiringEnd wireEndTarget, out WiringResult wiringResult)
	{
		wiringResult = WiringResult.Empty;
		IWiringEnd modifiedWireEndTarget = _wiringBehavior.GetModifiedWireEndTarget(StartJoint, endDiagram, ref endPoint, wireEndTarget);
		if (modifiedWireEndTarget == wireEndTarget)
		{
			return false;
		}
		if (modifiedWireEndTarget != null)
		{
			wiringResult = modifiedWireEndTarget.EndWiring(this, userHint, endPoint);
		}
		return true;
	}

	private bool TryForcePreviewEndOnModifiedWireEndTarget(WireRouteHint userHint, Diagram endDiagram, DiagramPoint endPoint, IWiringEnd wireEndTarget, out WireJoint wireJoint)
	{
		wireJoint = null;
		IWiringEnd modifiedWireEndTarget = _wiringBehavior.GetModifiedWireEndTarget(StartJoint, endDiagram, ref endPoint, wireEndTarget);
		if (modifiedWireEndTarget == wireEndTarget)
		{
			return false;
		}
		if (modifiedWireEndTarget != null)
		{
			wireJoint = modifiedWireEndTarget.PreviewEndWiring(this, userHint, endPoint);
		}
		return true;
	}

	public WireJoint PreviewEndOnTerminal(WireRouteHint userHint, WireableTerminal terminal)
	{
		if (TryForcePreviewEndOnModifiedWireEndTarget(userHint, terminal.Diagram, terminal.HotspotDiagramPoint, terminal, out var wireJoint))
		{
			return wireJoint;
		}
		Stack<WireJoint> joints = CreatePreviewJointStack();
		Stack<Tunnel> tunnels = CreatePreviewTunnelStack();
		WireJoint result = EndOnTerminalCore(userHint, terminal, joints, tunnels, new List<Mapping<WireJoint>>());
		ConfigureTunnels(tunnels);
		ConfigureWires(joints);
		return result;
	}

	public WiringResult EndOnTerminal(WireRouteHint userHint, WireableTerminal terminal)
	{
		if (TryForceEndOnModifiedWireEndTarget(userHint, terminal.Diagram, terminal.HotspotDiagramPoint, terminal, out var wiringResult))
		{
			return wiringResult;
		}
		List<Mapping<WireJoint>> mappings = new List<Mapping<WireJoint>>();
		_state = State.PreviewEnd;
		EndOnTerminalCore(userHint, terminal, _joints, _tunnels, mappings);
		ConfigureTunnels(_tunnels);
		_state = State.End;
		return EndWiring(mappings);
	}

	private WireJoint EndOnTerminalCore(WireRouteHint userHint, WireableTerminal terminal, Stack<WireJoint> joints, Stack<Tunnel> tunnels, List<Mapping<WireJoint>> mappings)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (_state != State.Wiring && _state != State.PreviewEnd)
		{
			throw new InvalidOperationException("Cannot end a wire wire unless wiring has started");
		}
		WireJoint wireJoint = joints.Peek();
		Wire wire = wireJoint.Wire;
		Wire wire2 = ((terminal.ConnectedWireTerminal != null) ? terminal.ConnectedWireTerminal.Wire : null);
		if (wire == wire2)
		{
			WireJoint wireJoint2 = wire2.MakeJoint(terminal.ConnectedWireTerminal.Joint.Point);
			wireJoint2.Replace(terminal.ConnectedWireTerminal.Joint);
			wireJoint2.Connect(terminal.ConnectedWireTerminal.Joint);
			RouteToShortingJoint(joints, wireJoint2, userHint, isBranchingOperation: false);
		}
		else if (wireJoint.Wire.Diagram == terminal.Diagram)
		{
			EndOnTerminalInSameDiagram(userHint, terminal, joints, mappings, -1, null);
		}
		else
		{
			if (_wiringScope == WiringScope.IntraDiagram)
			{
				throw new InvalidOperationException("cannot end a wire on a terminal on a different diagram than the one started from");
			}
			WireRouteHint wireRouteHintFromTerminal = _wiringBehavior.GetWireRouteHintFromTerminal(terminal);
			IList<DiagramPoint> list = EnsurePoints(_wiringBehavior.PreviewRouteWireToTerminal(wireJoint, userHint, terminal, IsBranchingOperation, _state == State.PreviewEnd), wireJoint.DiagramPoint, terminal.HotspotDiagramPoint);
			WireToPointInDiagram(terminal.Diagram, userHint, list, wireRouteHintFromTerminal, truncateStubs: false, joints, tunnels, mappings);
			EndOnTerminalInSameDiagram(userHint, terminal, joints, mappings, _wiringBehavior.AutoRoutingEnabled ? (list.Count - 1) : (-1), list);
		}
		return ShortWire(joints);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WireJoint PreviewEndOnDiagram(WireRouteHint userHint, DiagramPoint p)
	{
		if (_state != State.Wiring && _state != State.PreviewEnd)
		{
			throw new InvalidOperationException("Cannot extend a wire unless wiring has started");
		}
		Diagram diagram = SelectTackDiagram(p, WiringTackBehavior.HitVisibleDiagram);
		if (TryForcePreviewEndOnModifiedWireEndTarget(userHint, diagram, p, diagram, out var wireJoint))
		{
			return wireJoint;
		}
		WireJoint wireJoint2 = _joints.Peek();
		Stack<WireJoint> stack = CreatePreviewJointStack();
		Stack<Tunnel> tunnels = CreatePreviewTunnelStack();
		if (wireJoint2.Wire.Diagram == diagram)
		{
			IEnumerable<WireJoint> range = _wiringBehavior.RouteWireToPoint(wireJoint2, userHint, p, IsBranchingOperation, retainPreviousRoute: false);
			stack.PushRange(range);
			ConfigureWires(stack);
			return stack.Peek();
		}
		if (_wiringScope == WiringScope.IntraDiagram)
		{
			throw new InvalidOperationException("Cannot wire across diagrams with this builder");
		}
		IList<DiagramPoint> points = EnsurePoints(_wiringBehavior.PreviewRouteWireToPoint(wireJoint2, userHint, p.TransformTo(diagram), IsBranchingOperation, retainPreviousRoute: false), wireJoint2.DiagramPoint, p);
		List<Mapping<WireJoint>> mappings = new List<Mapping<WireJoint>>();
		WireJoint result = WireToPointInDiagram(diagram, userHint, points, WireRouteHint.AnyDirection, truncateStubs: true, stack, tunnels, mappings);
		ConfigureTunnels(tunnels);
		ConfigureWires(stack);
		return result;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WiringResult EndOnDiagram(WireRouteHint userHint, DiagramPoint p)
	{
		if (TryForceEndOnModifiedWireEndTarget(userHint, p.Diagram, p, p.Diagram, out var wiringResult))
		{
			return wiringResult;
		}
		if (_state != State.Wiring && _state != State.PreviewEnd)
		{
			throw new InvalidOperationException("Cannot end a wire unless wiring has started");
		}
		_state = State.PreviewEnd;
		TackCurrentWire(userHint, p, WiringTackBehavior.HitVisibleDiagram);
		_state = State.End;
		_danglingEndHandling = WireDanglingEndHandling.None;
		return EndWiring(new List<Mapping<WireJoint>>());
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WireJoint PreviewEndWiringOnSegment(WireRouteHint userHint, WireSegment segment, DiagramPoint p)
	{
		Stack<WireJoint> joints = CreatePreviewJointStack();
		Stack<Tunnel> tunnels = CreatePreviewTunnelStack();
		WireJoint result = EndOnSegmentCore(userHint, segment, p, joints, tunnels, new List<Mapping<WireJoint>>());
		ConfigureTunnels(tunnels);
		ConfigureWires(joints);
		return result;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WiringResult EndOnSegment(WireRouteHint userHint, WireSegment segment, DiagramPoint p)
	{
		List<Mapping<WireJoint>> mappings = new List<Mapping<WireJoint>>();
		_state = State.PreviewEnd;
		EndOnSegmentCore(userHint, segment, p, _joints, _tunnels, mappings);
		ConfigureTunnels(_tunnels);
		_state = State.End;
		return EndWiring(mappings);
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WireBuilder", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WireJoint EndOnSegmentCore(WireRouteHint userHint, WireSegment segment, DiagramPoint p, Stack<WireJoint> joints, Stack<Tunnel> tunnels, List<Mapping<WireJoint>> mappings)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (_state != State.Wiring && _state != State.PreviewEnd)
		{
			throw new InvalidOperationException("Cannot end a wire wire unless wiring has started");
		}
		if ((object)segment.WiringBehavior.GetType() != _wiringBehavior.GetType() && !segment.WiringBehavior.GetType().IsSubclassOf(_wiringBehavior.GetType()))
		{
			return null;
		}
		IEnumerable<NearWireChild> nearWireChildren = _wiringBehavior.GetNearWireChildren(segment.Wire, p, 0.0);
		if (!nearWireChildren.Any((NearWireChild c) => c.Child == segment))
		{
			throw new InvalidOperationException("cannot start a wire using the segment and the point");
		}
		WireJoint wireJoint = joints.Peek();
		Wire wire = wireJoint.Wire;
		Wire wire2 = segment.Wire;
		if (wire == wire2)
		{
			DiagramPoint nearestPointOnSegment = _wiringBehavior.GetNearestPointOnSegment(segment, p);
			WireJoint shortJoint = wire2.Joints.AddNewSplit(nearestPointOnSegment.TransformTo(segment.Wire.Diagram).Point, segment.FirstJoint, segment.SecondJoint);
			RouteToShortingJoint(joints, shortJoint, userHint, isBranchingOperation: false);
		}
		else
		{
			DiagramPoint nearestPointOnSegment2 = _wiringBehavior.GetNearestPointOnSegment(segment, p);
			if (wireJoint.Wire.Diagram != segment.Wire.Diagram)
			{
				if (_wiringScope == WiringScope.IntraDiagram)
				{
					throw new InvalidOperationException("WireBuilder doesn't allow wire's across diagrams");
				}
				WireRouteHint wireRouteHintFromSegment = _wiringBehavior.GetWireRouteHintFromSegment(segment);
				IList<DiagramPoint> points = EnsurePoints(_wiringBehavior.PreviewRouteWireToSegment(wireJoint, userHint, segment, nearestPointOnSegment2, IsBranchingOperation, _state == State.PreviewEnd), wireJoint.DiagramPoint, p);
				WireToPointInDiagram(wire2.Diagram, userHint, points, wireRouteHintFromSegment, truncateStubs: false, joints, tunnels, mappings);
				wire = joints.Peek().Wire;
			}
			else
			{
				IEnumerable<WireJoint> range = _wiringBehavior.RouteWireToSegment(joints.Peek(), userHint, segment, nearestPointOnSegment2, IsBranchingOperation, _state == State.PreviewEnd);
				joints.PushRange(range);
			}
			CopyPreviousWireJoints(joints, wire2, mappings);
			wire2.CopyPropertiesFrom(wire);
			wire.Delete();
			joints.Peek().Split(segment.FirstJoint, segment.SecondJoint);
		}
		return ShortWire(joints);
	}

	public WireJoint PreviewEndOnJoint(WireRouteHint userHint, WireJoint joint)
	{
		Stack<WireJoint> joints = CreatePreviewJointStack();
		Stack<Tunnel> tunnels = CreatePreviewTunnelStack();
		WireJoint result = EndOnJointCore(userHint, joint, joints, tunnels, new List<Mapping<WireJoint>>());
		ConfigureTunnels(tunnels);
		ConfigureWires(joints);
		return result;
	}

	public WiringResult EndOnJoint(WireRouteHint userHint, WireJoint joint)
	{
		List<Mapping<WireJoint>> mappings = new List<Mapping<WireJoint>>();
		_state = State.PreviewEnd;
		EndOnJointCore(userHint, joint, _joints, _tunnels, mappings);
		ConfigureTunnels(_tunnels);
		_state = State.End;
		return EndWiring(mappings);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WireBuilder", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public WireJoint EndOnJointCore(WireRouteHint userHint, WireJoint joint, Stack<WireJoint> joints, Stack<Tunnel> tunnels, List<Mapping<WireJoint>> mappings)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (_state != State.Wiring && _state != State.PreviewEnd)
		{
			throw new InvalidOperationException("Cannot end a wire wire unless wiring has started");
		}
		WireJoint wireJoint = joints.Peek();
		Wire wire = wireJoint.Wire;
		Wire wire2 = joint.Wire;
		if (wire == wire2)
		{
			RouteToShortingJoint(joints, joint, userHint, isBranchingOperation: false);
		}
		else
		{
			if (wireJoint.Wire.Diagram != joint.Wire.Diagram)
			{
				if (_wiringScope == WiringScope.IntraDiagram)
				{
					throw new InvalidOperationException("WireBuilder doesn't allow wire's across diagrams");
				}
				WireRouteHint wireRouteHintFromJoint = _wiringBehavior.GetWireRouteHintFromJoint(joint);
				IList<DiagramPoint> points = EnsurePoints(_wiringBehavior.PreviewRouteWireToJoint(wireJoint, userHint, joint, IsBranchingOperation, _state == State.PreviewEnd), wireJoint.DiagramPoint, joint.DiagramPoint);
				WireToPointInDiagram(wire2.Diagram, userHint, points, wireRouteHintFromJoint, truncateStubs: false, joints, tunnels, mappings);
				wire = joints.Peek().Wire;
			}
			if (joint.Terminating && joint.Terminal.Connected)
			{
				EndOnTerminalInSameDiagram(userHint, joint.Terminal.ConnectedWireableTerminal, joints, mappings, -1, null);
			}
			else
			{
				IEnumerable<WireJoint> range = ((joints.Peek().Point != joint.Point) ? _wiringBehavior.RouteWireToJoint(joints.Peek(), userHint, joint, IsBranchingOperation, _state == State.PreviewEnd) : new List<WireJoint>());
				joints.PushRange(range);
				CopyPreviousWireJoints(joints, wire2, mappings);
				wire.Delete();
				joints.Peek().Replace(joint);
				joint.Delete();
			}
		}
		return ShortWire(joints);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public WireJoint PreviewEndOnStructure(WireRouteHint userHint, Structure structure, DiagramPoint p)
	{
		if (TryForcePreviewEndOnModifiedWireEndTarget(userHint, p.Diagram, p, structure, out var wireJoint))
		{
			return wireJoint;
		}
		Stack<WireJoint> joints = CreatePreviewJointStack();
		Stack<Tunnel> tunnels = CreatePreviewTunnelStack();
		DiagramPoint adjustedTunnelPosition = _wiringBehavior.GetAdjustedTunnelPosition(StartJoint, structure, p);
		WireJoint result = EndOnStructureCore(userHint, structure, adjustedTunnelPosition, joints, tunnels, new List<Mapping<WireJoint>>());
		ConfigureTunnels(tunnels);
		ConfigureWires(joints);
		return result;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WiringResult EndOnStructure(WireRouteHint userHint, Structure structure, DiagramPoint p)
	{
		if (TryForceEndOnModifiedWireEndTarget(userHint, p.Diagram, p, structure, out var wiringResult))
		{
			return wiringResult;
		}
		if (_state != State.Wiring && _state != State.PreviewEnd)
		{
			throw new InvalidOperationException("Cannot end a wire wire unless wiring has started");
		}
		List<Mapping<WireJoint>> mappings = new List<Mapping<WireJoint>>();
		_state = State.PreviewEnd;
		DiagramPoint adjustedTunnelPosition = _wiringBehavior.GetAdjustedTunnelPosition(StartJoint, structure, p);
		EndOnStructureCore(userHint, structure, adjustedTunnelPosition, _joints, _tunnels, mappings);
		ConfigureTunnels(_tunnels);
		_state = State.End;
		return EndWiring(mappings);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private WireJoint EndOnStructureCore(WireRouteHint userHint, Structure structure, DiagramPoint p, Stack<WireJoint> joints, Stack<Tunnel> tunnels, List<Mapping<WireJoint>> mappings)
	{
		if (_state != State.Wiring && _state != State.PreviewEnd)
		{
			throw new InvalidOperationException("Cannot end a wire wire unless wiring has started");
		}
		Diagram startDiagram = null;
		Diagram diagram = null;
		Diagram diagram2 = (from j in joints
			where j.Wire != null && j.Wire.Diagram != null
			select j.Wire.Diagram).First();
		if (diagram2.IsDescendantOf(structure))
		{
			startDiagram = diagram2.GetSelfAndAncestors().OfType<NestedDiagram>().First((NestedDiagram d) => d.Structure == structure);
		}
		else
		{
			startDiagram = structure.Diagram;
		}
		var source = from d in structure.VisibleNestedDiagrams
			select new
			{
				Diagram = d,
				Orthogonal = d.GetNearestOrthogonalDistance(p)
			} into d
			where d.Orthogonal.Distance < double.PositiveInfinity
			orderby d.Orthogonal
			select d;
		var anon = source.Where(d => d.Diagram != startDiagram).FirstOrDefault();
		bool flag = true;
		if (startDiagram == structure.Diagram)
		{
			diagram = anon.Diagram;
			if (structure.VisibleNestedDiagrams.Count() > 1 && ((anon.Orthogonal.Position == RelativePositionOfPointToRectangle.Left && anon.Diagram.Index != 0) || (anon.Orthogonal.Position == RelativePositionOfPointToRectangle.Right && anon.Diagram.Index != structure.VisibleNestedDiagrams.Count() - 1)))
			{
				flag = false;
			}
		}
		else if (structure.NestedDiagrams.Contains(startDiagram as NestedDiagram))
		{
			diagram = ((anon != null) ? anon.Diagram : structure.Diagram);
		}
		Diagram diagram3 = startDiagram;
		Diagram otherDiagram = diagram;
		if (startDiagram.IsDiagramSiblingOf(diagram))
		{
			var anon2 = source.First();
			var anon3 = source.Skip(1).First();
			if (anon2.Diagram == startDiagram)
			{
				RectOrthogonalDistance nearestOrthogonalDistance = structure.GetNearestOrthogonalDistance(p, includeBoundary: false);
				RectOrthogonalDistance nearestOrthogonalDistance2 = structure.GetNearestOrthogonalDistance(p, includeBoundary: true);
				otherDiagram = ((!(nearestOrthogonalDistance < anon3.Orthogonal) && !(nearestOrthogonalDistance2 < anon3.Orthogonal)) ? anon3.Diagram : structure.Diagram);
			}
			else
			{
				int num = ((NestedDiagram)startDiagram).Index - anon2.Diagram.Index;
				diagram3 = anon2.Diagram;
				if (num > 0)
				{
					if (anon2.Orthogonal.Position == RelativePositionOfPointToRectangle.Left)
					{
						otherDiagram = ((anon.Diagram.Index == 0) ? structure.Diagram : anon3.Diagram);
					}
					else if (anon2.Orthogonal.Position == RelativePositionOfPointToRectangle.Top || anon2.Orthogonal.Position == RelativePositionOfPointToRectangle.Bottom)
					{
						otherDiagram = structure.Diagram;
					}
					else
					{
						diagram3 = ((NestedDiagram)diagram).NextNestedDiagram;
						otherDiagram = anon2.Diagram;
					}
				}
				else if (num < 0)
				{
					if (anon2.Orthogonal.Position == RelativePositionOfPointToRectangle.Right)
					{
						otherDiagram = ((anon2.Diagram.Index != structure.VisibleNestedDiagrams.Count() - 1) ? anon3.Diagram : structure.Diagram);
					}
					else if (anon2.Orthogonal.Position == RelativePositionOfPointToRectangle.Top || anon2.Orthogonal.Position == RelativePositionOfPointToRectangle.Bottom)
					{
						otherDiagram = structure.Diagram;
					}
					else
					{
						diagram3 = ((NestedDiagram)diagram).PreviousNestedDiagram;
						otherDiagram = anon2.Diagram;
					}
				}
			}
		}
		if (flag)
		{
			Tunnel tunnel = CreateTunnelBetweenDiagrams(p.TransformTo(diagram3), p.TransformTo(otherDiagram), new List<DiagramPoint>(), out var _);
			tunnels.Push(tunnel);
			BorderNodeTerminal primaryTerminal = tunnel.GetPrimaryTerminal(diagram3);
			return EndOnTerminalCore(userHint, primaryTerminal, joints, tunnels, mappings);
		}
		Stack<Tunnel> tunnels2 = CreatePreviewTunnelStack();
		Stack<WireJoint> stack = CreatePreviewJointStack();
		WireJoint wireJoint = stack.Peek();
		if (wireJoint.Wire.Diagram == diagram)
		{
			IEnumerable<WireJoint> range = _wiringBehavior.RouteWireToPoint(wireJoint, userHint, p, IsBranchingOperation, retainPreviousRoute: false);
			stack.PushRange(range);
			return stack.Peek();
		}
		if (_wiringScope == WiringScope.IntraDiagram)
		{
			throw new InvalidOperationException("Cannot wire across diagrams with this builder");
		}
		IList<DiagramPoint> points = EnsurePoints(_wiringBehavior.PreviewRouteWireToPoint(wireJoint, userHint, p.TransformTo(diagram), IsBranchingOperation, retainPreviousRoute: false), wireJoint.DiagramPoint, p);
		List<Mapping<WireJoint>> mappings2 = new List<Mapping<WireJoint>>();
		return WireToPointInDiagram(diagram, userHint, points, WireRouteHint.AnyDirection, truncateStubs: true, stack, tunnels2, mappings2);
	}

	private WiringResult EndWiring(List<Mapping<WireJoint>> mappings)
	{
		Stack<WireJoint> stack = new Stack<WireJoint>();
		List<Wire> list = _joints.Select((WireJoint j) => j.Wire).Distinct().ToList();
		foreach (Wire item in list)
		{
			List<SimplifyJointChange> source = _wiringBehavior.SimplifyWire(item, null, _overlapProcessing, _danglingEndHandling);
			if (source.Any())
			{
				while (_joints.Count > 0)
				{
					WireJoint peekJoint = _joints.Peek();
					if (peekJoint.Wire != item && !source.Any((SimplifyJointChange c) => c.OriginalJoint == peekJoint))
					{
						break;
					}
					while (true)
					{
						SimplifyJointChange simplifyJointChange = source.FirstOrDefault((SimplifyJointChange c) => c.OriginalJoint == peekJoint);
						if (simplifyJointChange == null)
						{
							break;
						}
						peekJoint = simplifyJointChange.ReplacementJoint;
					}
					if (!stack.Contains(peekJoint))
					{
						stack.Push(peekJoint);
					}
					_joints.Pop();
				}
			}
			else
			{
				while (_joints.Count > 0 && _joints.Peek().Wire == item)
				{
					stack.Push(_joints.Pop());
				}
			}
		}
		_wiringBehavior.ConfigureWires(list);
		return new WiringResult(stack, mappings);
	}

	private Diagram SelectTackDiagram(DiagramPoint p, WiringTackBehavior behavior)
	{
		if (_wiringScope == WiringScope.InterDiagram)
		{
			if (behavior == WiringTackBehavior.HitVisibleDiagram)
			{
				return p.InBoundsVisibleDiagram;
			}
			return p.Diagram;
		}
		return _joints.Peek().Wire.Diagram;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private Structure SelectStructure(Diagram diagram1, Diagram diagram2)
	{
		if (diagram1.IsDiagramAncestorOf(diagram2))
		{
			return ((NestedDiagram)diagram2).Structure;
		}
		if (diagram1.IsDiagramDescendantOf(diagram2))
		{
			return ((NestedDiagram)diagram1).Structure;
		}
		if (diagram1.IsDiagramSiblingOf(diagram2))
		{
			return ((NestedDiagram)diagram1).Structure;
		}
		throw new ArgumentException("Trying to wire between sibling diagrams.  This is impossible.");
	}

	private WireJoint WireToPointInDiagram(Diagram diagram, WireRouteHint userHint, IList<DiagramPoint> points, WireRouteHint endHint, bool truncateStubs, Stack<WireJoint> joints, Stack<Tunnel> tunnels, List<Mapping<WireJoint>> mappings)
	{
		WireJoint wireJoint = joints.Peek();
		Queue<Diagram> diagrams = new Queue<Diagram>(wireJoint.Wire.Diagram.GetPathToDiagram(diagram));
		return WireBetweenDiagrams(diagrams, userHint, points, endHint, truncateStubs, joints, tunnels, mappings, _wiringBehavior.AutoRoutingEnabled);
	}

	private WireJoint WireBetweenDiagrams(Queue<Diagram> diagrams, WireRouteHint userHint, IList<DiagramPoint> points, WireRouteHint endHint, bool truncateStubs, Stack<WireJoint> joints, Stack<Tunnel> tunnels, List<Mapping<WireJoint>> mappings, bool pathFound)
	{
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		if (diagrams.Count == 1)
		{
			WireJoint wireJoint = joints.Peek();
			IEnumerable<WireJoint> enumerable = null;
			enumerable = (pathFound ? _wiringBehavior.AddThisDiagramPoints(wireJoint, points, points.Count - 1) : _wiringBehavior.RouteWireToPoint(wireJoint, userHint, points.Last(), IsBranchingOperation, retainPreviousRoute: false));
			joints.PushRange(enumerable);
			if (pathFound)
			{
				UpdateRoutePoints(points, points.Count - 1, null, null);
			}
			points.Add(joints.Peek().DiagramPoint);
			return joints.Peek();
		}
		DiagramPoint diagramPoint = points.Last();
		Diagram diagram = diagrams.Dequeue();
		Diagram diagram2 = diagrams.Peek();
		Tunnel tunnel = CreateTunnelBetweenDiagrams(joints.Peek().DiagramPoint.TransformTo(diagram), points.Last().TransformTo(diagram2), points, out var lastJointInFirstDiagram);
		tunnels.Push(tunnel);
		BorderNodeTerminal primaryTerminal = tunnel.GetPrimaryTerminal(diagram);
		EndOnTerminalInSameDiagram(userHint, primaryTerminal, joints, mappings, pathFound ? lastJointInFirstDiagram : (-1), points);
		if (pathFound)
		{
			UpdateRoutePoints(points, lastJointInFirstDiagram, diagram, diagram2);
		}
		if (_wiringBehavior.RequireMinimumWireLengthToContinueInNextDiagram && truncateStubs && diagrams.Count == 1 && points.Count > 0)
		{
			DiagramPoint diagramPoint2 = points.Last().TransformTo(diagram2);
			Point val = tunnel.GetPrimaryTerminal(diagram2).TransformActualHotspot(diagram2);
			Point point = diagramPoint2.Point;
			double num = Math.Pow(point.X - val.X, 2.0);
			Point point2 = diagramPoint2.Point;
			double num2 = Math.Sqrt(num + Math.Pow(point2.Y - val.Y, 2.0));
			double num3 = (tunnel.Width + tunnel.Height) / 2.0;
			switch (tunnel.Docking)
			{
			case BorderNodeDocking.Left:
			case BorderNodeDocking.Right:
				num3 = tunnel.Width;
				break;
			case BorderNodeDocking.Top:
			case BorderNodeDocking.Bottom:
				num3 = tunnel.Height;
				break;
			}
			if (num2 < num3)
			{
				return joints.Peek();
			}
		}
		WireJoint wireJoint2 = StartFromTerminalCore(tunnel.GetPrimaryTerminal(diagram2));
		joints.Push(wireJoint2);
		UpdateRoutePoints(points, 0, wireJoint2.DiagramPoint);
		if (points.Count == 1)
		{
			points.Add(diagramPoint.TransformTo(diagram2));
		}
		return WireBetweenDiagrams(diagrams, userHint, points, endHint, truncateStubs, joints, tunnels, mappings, pathFound);
	}

	private void UpdateRoutePoints(IList<DiagramPoint> points, int index, DiagramPoint newDiagramPoint)
	{
		if (points.Count <= 1 || !_wiringBehavior.IsKeyDiagramPointInBetween(newDiagramPoint, points[0], points[1]))
		{
			points.Insert(index, newDiagramPoint);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "firstDiagram", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void UpdateRoutePoints(IList<DiagramPoint> points, int lastJointInFirstDiagramIndex, Diagram firstDiagram, Diagram secondDiagram)
	{
		for (int i = 0; i <= lastJointInFirstDiagramIndex; i++)
		{
			points.RemoveAt(0);
		}
		for (int j = 0; j < points.Count; j++)
		{
			points[j] = points[j].TransformTo(secondDiagram);
		}
	}

	private Tunnel CreateTunnelBetweenDiagrams(DiagramPoint start, DiagramPoint end, IList<DiagramPoint> points, out int lastJointInFirstDiagram)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		Structure structure = SelectStructure(start.Diagram, end.Diagram);
		StructureIntersection structureIntersection = GetStructureIntersection(structure, start, end, points, out lastJointInFirstDiagram);
		Point tunnelPoint = structureIntersection.Point.Diagram.TransformPoint(structureIntersection.Point.Point, structure);
		Tunnel tunnel = structure.MakeDefaultTunnel(start.Diagram, end.Diagram, CurrentWire);
		BorderNodeTerminal primaryTerminal = tunnel.GetPrimaryTerminal(start.Diagram);
		EvaluateTunnelPosition(tunnel, structureIntersection.Docking, tunnelPoint, primaryTerminal);
		tunnel.Docking = structureIntersection.Docking;
		tunnel.EnsureView();
		if (structureIntersection.Docking != tunnel.Docking)
		{
			EvaluateTunnelPosition(tunnel, tunnel.Docking, tunnelPoint, primaryTerminal);
		}
		IBorderNodeGuide guide = structure.GetGuide(tunnel);
		BorderNodeGeometry borderNodeGeometry = guide.ConstrainBounds(new BorderNodeGeometry(tunnel.Bounds, tunnel.Docking));
		tunnel.Docking = borderNodeGeometry.Docking;
		tunnel.Bounds = borderNodeGeometry.Bounds;
		tunnel.EnsureView();
		return tunnel;
	}

	private static void EvaluateTunnelPosition(Tunnel tunnel, BorderNodeDocking docking, Point tunnelPoint, BorderNodeTerminal startDiagramTerminal)
	{
		switch (docking)
		{
		case BorderNodeDocking.Left:
			tunnel.Left = tunnelPoint.X;
			tunnel.Top = tunnelPoint.Y - tunnel.Height * startDiagramTerminal.RelativeHotspotY;
			break;
		case BorderNodeDocking.Top:
			tunnel.Left = tunnelPoint.X - tunnel.Width * startDiagramTerminal.RelativeHotspotX;
			tunnel.Top = tunnelPoint.Y;
			break;
		case BorderNodeDocking.Right:
			tunnel.Left = tunnelPoint.X - tunnel.Width;
			tunnel.Top = tunnelPoint.Y - tunnel.Height * startDiagramTerminal.RelativeHotspotY;
			break;
		case BorderNodeDocking.Bottom:
			tunnel.Left = tunnelPoint.X - tunnel.Width * startDiagramTerminal.RelativeHotspotX;
			tunnel.Top = tunnelPoint.Y - tunnel.Height;
			break;
		case BorderNodeDocking.VerticalSplitter:
			tunnel.Left = tunnelPoint.X - tunnel.Width / 2.0;
			tunnel.Top = tunnelPoint.Y - tunnel.Height * startDiagramTerminal.RelativeHotspotY;
			break;
		case BorderNodeDocking.HorizontalSplitter:
			tunnel.Left = tunnelPoint.X - tunnel.Width * startDiagramTerminal.RelativeHotspotX;
			tunnel.Top = tunnelPoint.Y - tunnel.Height / 2.0;
			break;
		default:
			throw new InvalidOperationException("Invalid docking");
		}
	}

	private StructureIntersection GetStructureIntersection(Structure structure, DiagramPoint start, DiagramPoint end, IList<DiagramPoint> points, out int lastJointInFirstDiagramIndex)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		lastJointInFirstDiagramIndex = -1;
		if (points.Any())
		{
			DiagramPoint diagramPoint = points.First();
			lastJointInFirstDiagramIndex++;
			foreach (DiagramPoint item in points.Skip(1))
			{
				StructureIntersection structureIntersection = _wiringBehavior.GetStructureIntersection(structure, diagramPoint.TransformTo(start.Diagram), item.TransformTo(end.Diagram));
				if (structureIntersection.Crossing && !structureIntersection.OriginalPointSubstituted)
				{
					return structureIntersection;
				}
				diagramPoint = item;
				lastJointInFirstDiagramIndex++;
			}
			if (_wiringBehavior.AutoRoutingEnabled)
			{
				if (Enumerable.Count(points) > 1)
				{
					DiagramPoint diagramPoint2 = points.First();
					Point point = diagramPoint2.Point;
					Point point2 = points[1].Point;
					int num = 2;
					while (point == point2 && num < points.Count)
					{
						point2 = points[num++].Point;
					}
					Rect bounds = structure.Bounds;
					bool flag = start.Diagram.IsAncestorOf(end.Diagram) && bounds.Contains(diagramPoint2.TransformTo(structure.Diagram).Point);
					bool flag2 = !flag && start.Diagram.IsAncestorOf(end.Diagram) && bounds.Contains(diagramPoint2.TransformTo(structure.Diagram).Point);
					if (flag || flag2)
					{
						Diagram diagram = start.Diagram;
						if (flag)
						{
							point = diagramPoint2.TransformTo(end.Diagram).Point;
							point2 = points[num - 1].TransformTo(end.Diagram).Point;
							diagram = end.Diagram;
						}
						double num2 = point.X - point2.X;
						double num3 = point.Y - point2.Y;
						Rect val = structure.Diagram.TransformRect(structure.Bounds, diagram);
						if (Math.Abs(num3) > Math.Abs(num2))
						{
							double y;
							if (flag)
							{
								y = ((num3 < 0.0) ? (-1.0) : (val.Height + 1.0));
							}
							else
							{
								y = ((num3 < 0.0) ? 1.0 : (val.Height - 1.0));
							}
							point.Y = y;
						}
						else if (Math.Abs(num2) > Math.Abs(num3))
						{
							double y;
							if (flag)
							{
								y = ((num2 < 0.0) ? (-1.0) : (val.Width + 1.0));
							}
							else
							{
								y = ((num2 < 0.0) ? 1.0 : (val.Width - 1.0));
							}
							point.X = y;
						}
						lastJointInFirstDiagramIndex = points.Count - 1;
						DiagramPoint diagramPoint3 = (flag ? new DiagramPoint(end.Diagram, point).TransformTo(start.Diagram) : new DiagramPoint(start.Diagram, point));
						points.Insert(0, diagramPoint3);
						return _wiringBehavior.GetStructureIntersection(structure, diagramPoint3, diagramPoint2.TransformTo(end.Diagram));
					}
				}
				start = points.Last();
			}
		}
		return _wiringBehavior.GetStructureIntersection(structure, start, end);
	}

	private WireJoint StartFromTerminalCore(WireableTerminal terminal)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (terminal.Connected)
		{
			return terminal.ConnectedWireTerminal.Joint;
		}
		Wire wire = _wiringBehavior.CreateWire();
		terminal.Diagram.Wires.Add(wire);
		WireTerminal wireTerminal = wire.WireTerminals.AddNew();
		WireJoint wireJoint = wire.Joints.AddNew(terminal.TransformActualHotspot(terminal.Diagram));
		wireTerminal.ConnectedWireableTerminal = terminal;
		wireTerminal.Joint = wireJoint;
		return wireJoint;
	}

	private void EndOnTerminalInSameDiagram(WireRouteHint userHint, WireableTerminal terminal, Stack<WireJoint> joints, List<Mapping<WireJoint>> mapping, int lastJointIndex, IList<DiagramPoint> points)
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		if (terminal.Connected)
		{
			Wire wire = joints.Peek().Wire;
			Wire wire2 = terminal.ConnectedWireTerminal.Wire;
			WireJoint wireJoint = joints.Peek();
			IEnumerable<WireJoint> range = ((_wiringBehavior.AutoRoutingEnabled && lastJointIndex != -1) ? _wiringBehavior.AddThisDiagramPoints(wireJoint, points, lastJointIndex, terminal.HotspotDiagramPoint) : _wiringBehavior.RouteWireToTerminal(wireJoint, userHint, terminal, IsBranchingOperation, _state == State.PreviewEnd));
			joints.PushRange(range);
			CopyPreviousWireJoints(joints, wire2, mapping);
			wire2.CopyPropertiesFrom(wire);
			wire.Delete();
			WireJoint joint = terminal.ConnectedWireTerminal.Joint;
			joint.Connect(joints.Peek());
			return;
		}
		WireJoint wireJoint2 = joints.Peek();
		WireTerminal wireTerminal = wireJoint2.Wire.WireTerminals.AddNew();
		wireTerminal.ConnectedWireableTerminal = terminal;
		IEnumerable<WireJoint> enumerable = ((_wiringBehavior.AutoRoutingEnabled && lastJointIndex != -1) ? _wiringBehavior.AddThisDiagramPoints(wireJoint2, points, lastJointIndex, terminal.HotspotDiagramPoint) : _wiringBehavior.RouteWireToTerminal(wireJoint2, userHint, terminal, IsBranchingOperation, _state == State.PreviewEnd));
		if (enumerable.Any())
		{
			wireTerminal.Joint = enumerable.Last();
			joints.PushRange(enumerable);
		}
		else if (wireJoint2.Terminating && wireJoint2.Terminal.Connected)
		{
			wireTerminal.Joint = wireJoint2.Wire.Joints.AddNew(wireJoint2.DiagramPoint.Point);
			wireTerminal.Joint.Connect(wireJoint2);
			joints.Push(wireTerminal.Joint);
		}
		else
		{
			wireTerminal.Joint = wireJoint2;
		}
	}

	private void RouteToShortingJoint(Stack<WireJoint> joints, WireJoint shortJoint, WireRouteHint userHint, bool isBranchingOperation)
	{
		IEnumerable<WireJoint> enumerable = _wiringBehavior.RouteWireToJoint(joints.Peek(), userHint, shortJoint, isBranchingOperation, _state == State.PreviewEnd);
		if (enumerable.Any())
		{
			joints.PushRange(enumerable);
			joints.Peek().Connect(shortJoint);
			joints.Push(shortJoint);
		}
	}

	private WireJoint ShortWire(Stack<WireJoint> joints)
	{
		if (!joints.Any())
		{
			throw new ArgumentException("'joints' cannot be empty. ");
		}
		if (joints.Count == 1)
		{
			return joints.Peek();
		}
		var enumerable = from j in joints
			where j.Wire != null
			group j by j.Wire into g
			select new
			{
				Joints = g
			};
		List<WireJoint> list = new List<WireJoint>();
		foreach (var item in enumerable)
		{
			Stack<WireJoint> stack = new Stack<WireJoint>(item.Joints.Reverse());
			_wiringBehavior.RemoveCyclesForNewJoints(stack.Peek().Wire, stack, _danglingEndHandling);
			list.AddRange(stack);
		}
		joints.Clear();
		list.Reverse();
		joints.PushRange(list);
		return joints.Peek();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[Conditional("DEBUG")]
	private void CheckJoints(IEnumerable<WireJoint> joints)
	{
		foreach (WireJoint joint in joints)
		{
			_ = joint;
		}
	}

	private static void CopyPreviousWireJoints(Stack<WireJoint> previousJoints, Wire destinationWire, List<Mapping<WireJoint>> mapping)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		Wire wire = previousJoints.Peek().Wire;
		List<WireJoint> list = new List<WireJoint>();
		while (previousJoints.Count > 0 && previousJoints.Peek().Wire == wire)
		{
			list.Add(previousJoints.Pop());
		}
		list.Reverse();
		WireJoint firstCopyJoint = list[0];
		if (list.Count == wire.Joints.Count)
		{
			WireJoint wireJoint = destinationWire.Joints.AddNew(firstCopyJoint.Point);
			previousJoints.Push(wireJoint);
			WireTerminal wireTerminal = destinationWire.WireTerminals.AddNew();
			wireTerminal.Joint = wireJoint;
			wireTerminal.ConnectedWireableTerminal = firstCopyJoint.Terminal.ConnectedWireableTerminal;
		}
		else
		{
			IEnumerable<AdjacentOrderedPair<WireJoint>> joints = ((list.Count <= 1) ? wire.WalkJoints(firstCopyJoint) : wire.WalkJoints(firstCopyJoint, list[1]));
			List<Mapping<WireJoint>> list2 = destinationWire.CopyJoints(joints);
			mapping.AddRange(list2);
			foreach (Mapping<WireJoint> item2 in list2)
			{
				if (item2.To.Terminal != null)
				{
					item2.To.Terminal.ConnectedTerminal = item2.From.Terminal.ConnectedTerminal;
				}
			}
			WireJoint to = list2.First((Mapping<WireJoint> m) => m.From == firstCopyJoint).To;
			previousJoints.Push(to);
		}
		for (int num = 1; num <= list.Count - 1; num++)
		{
			WireJoint item = destinationWire.Joints.AddNew(list[num].Point, previousJoints.Peek());
			previousJoints.Push(item);
		}
	}

	private Stack<WireJoint> CreatePreviewJointStack()
	{
		WireJoint item = _joints.Peek();
		Stack<WireJoint> stack = new Stack<WireJoint>();
		stack.Push(item);
		return stack;
	}

	private Stack<Tunnel> CreatePreviewTunnelStack()
	{
		Stack<Tunnel> stack = new Stack<Tunnel>();
		if (_tunnels.Count > 0)
		{
			Tunnel item = _tunnels.Peek();
			stack.Push(item);
		}
		return stack;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private IList<DiagramPoint> EnsurePoints(IList<DiagramPoint> previewPoints, DiagramPoint start, DiagramPoint end)
	{
		previewPoints.Insert(0, start);
		if (previewPoints.Count == 1)
		{
			previewPoints.Add(end);
		}
		return previewPoints;
	}

	private void ConfigureTunnels(IEnumerable<Tunnel> tunnels)
	{
		_wiringBehavior.ConfigureTunnels(tunnels);
	}

	private void ConfigureWires(IEnumerable<WireJoint> joints)
	{
		IEnumerable<Wire> wires = (from j in joints
			where j.Wire != null
			select j.Wire).Distinct();
		_wiringBehavior.ConfigureWires(wires);
	}

	internal DiagramPoint GetStartDiagramPoint()
	{
		return _joints.Peek().DiagramPoint;
	}
}
