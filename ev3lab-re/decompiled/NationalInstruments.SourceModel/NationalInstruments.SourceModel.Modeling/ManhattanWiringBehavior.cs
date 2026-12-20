using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Modeling;

[ExportProjectService("NationalInstruments.SourceModel.Modeling.IWiringBehavior")]
[Export("ManhattanWiringBehavior", typeof(IWiringBehavior))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class ManhattanWiringBehavior : ProjectService, IWiringBehavior, IPartImportsSatisfiedNotification
{
	private struct SpanningTreeEdge : IComparable<SpanningTreeEdge>
	{
		private WireJoint _firstJoint;

		private WireJoint _secondJoint;

		private IList<WireJoint> _jointPath;

		private bool _isNewRoute;

		internal WireJoint FirstJoint => _firstJoint;

		internal WireJoint SecondJoint => _secondJoint;

		internal IList<WireJoint> JointPath => _jointPath;

		internal bool IsNewRoute => _isNewRoute;

		internal SpanningTreeEdge(WireJoint firstJoint, WireJoint secondJoint, IList<WireJoint> jointPath, bool isNewRoute)
		{
			_firstJoint = firstJoint;
			_secondJoint = secondJoint;
			_jointPath = jointPath;
			_isNewRoute = isNewRoute;
		}

		public int CompareTo(SpanningTreeEdge otherEdge)
		{
			if (IsNewRoute && !otherEdge.IsNewRoute)
			{
				return -1;
			}
			if (!IsNewRoute && otherEdge.IsNewRoute)
			{
				return 1;
			}
			return JointPath.Count.CompareTo(otherEdge.JointPath.Count);
		}
	}

	private WireJoint _lastTackedJoint;

	private WireRouteDirections _lastTackedDirection;

	private bool _autoRoutingEnabled;

	private bool _snapToGridLine;

	private IWireAutoRouter _defaultRouter;

	public virtual IEnumerable<WiringTransaction> AdditionalWiringTransactionTagsForBehavior => Enumerable.Empty<WiringTransaction>();

	protected virtual bool SupportsSegmentMovementPastTerminal => false;

	public virtual bool NoTunnelsToBeCreated => false;

	public virtual bool AllowsInterDiagramWiring => true;

	public virtual bool RequireMinimumWireLengthToContinueInNextDiagram => true;

	public virtual bool AllowsCollapseOfOverlappingSegments => true;

	protected static bool AllowSegmentSplitDuringTerminalSheer { get; set; }

	public double InferredJointScaling { get; set; }

	public Size SnapToGridSize
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public virtual bool SnapToGridLine
	{
		get
		{
			return _snapToGridLine;
		}
		set
		{
			_snapToGridLine = value;
		}
	}

	public virtual bool SupportsTacking { get; set; }

	public virtual bool SupportsSegmentBranching => true;

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[ImportMany]
	public List<Lazy<IWireAutoRouter, IWiringMetadata>> Routers { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Lazy<IWireRoutingAlgorithm, IWiringMetadata>> RoutingAlgorithms { get; set; }

	public bool AutoRoutingEnabled
	{
		get
		{
			if (_autoRoutingEnabled)
			{
				return HasRouters;
			}
			return false;
		}
		set
		{
			_autoRoutingEnabled = value;
		}
	}

	private bool HasRouters
	{
		get
		{
			if (Routers != null)
			{
				return Enumerable.Count(Routers) > 0;
			}
			return false;
		}
	}

	public ManhattanWiringBehavior()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		_autoRoutingEnabled = true;
		InferredJointScaling = 2.0;
		SnapToGridSize = new Size(7.0, 7.0);
		AllowSegmentSplitDuringTerminalSheer = true;
	}

	public virtual Wire CreateWire()
	{
		return new Wire();
	}

	public IEnumerable<NearWireChild> GetNearWireChildren(Wire wire, DiagramPoint p, double threshold)
	{
		if (wire == null)
		{
			throw new ArgumentNullException("wire");
		}
		if (wire.Parent == null || !(wire.Parent is Diagram))
		{
			throw new ArgumentException("Wire must be a child of a Diagram", "wire");
		}
		Point position = p.TransformTo(wire.Diagram).Point;
		foreach (WireJoint joint in wire.Joints)
		{
			double distance = joint.GetDistance(position);
			if (distance <= Math.Max(threshold, WireJoint.JointDoubleEpsilon))
			{
				yield return new NearWireChild(joint, p, distance);
			}
		}
		foreach (WireSegment segment in wire.Segments)
		{
			double distance2 = 0.0;
			if (GetDistanceBetweenSegmentAndPoint(segment, p, out distance2) && distance2 <= Math.Max(threshold, WireJoint.JointDoubleEpsilon))
			{
				yield return new NearWireChild(segment, p, distance2);
			}
		}
	}

	public DiagramPoint GetNearestPointOnSegment(WireSegment segment, DiagramPoint p)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (segment == null)
		{
			throw new ArgumentNullException("segment");
		}
		if (segment.Parent == null || !(segment.Parent is Wire))
		{
			throw new ArgumentException("The segment must be a child of a wire", "segment");
		}
		if (segment.Wire.Parent == null || !(segment.Wire.Parent is Diagram))
		{
			throw new ArgumentException("The segment's wire must be a child of a diagram", "segment");
		}
		DiagramPoint diagramPoint = p.TransformTo(segment.Wire.Diagram);
		if (segment.Orientation == SpatialOrientation.Horizontal)
		{
			Diagram diagram = segment.Wire.Diagram;
			Point point = diagramPoint.Point;
			return new DiagramPoint(diagram, new Point(point.X, segment.SecondJoint.Y));
		}
		if (segment.Orientation == SpatialOrientation.Vertical)
		{
			Diagram diagram2 = segment.Wire.Diagram;
			double x = segment.SecondJoint.X;
			Point point2 = diagramPoint.Point;
			return new DiagramPoint(diagram2, new Point(x, point2.Y));
		}
		return p;
	}

	public virtual StructureIntersection GetStructureIntersection(Structure structure, DiagramPoint start, DiagramPoint end)
	{
		if (structure == null)
		{
			throw new ArgumentNullException("structure");
		}
		if (structure.Parent == null || !(structure.Parent is Diagram))
		{
			throw new ArgumentException("The structure must be a child of a diagram", "structure");
		}
		return structure.GetIntersection(start, end, this);
	}

	public bool TryGetWireSegmentIntersection(WireSegment segment, DiagramPoint p1, DiagramPoint p2, out DiagramPoint intersection)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		if (segment == null)
		{
			throw new ArgumentNullException("segment");
		}
		if (segment.Parent == null || !(segment.Parent is Wire))
		{
			throw new ArgumentException("The segment must be a child of a wire", "segment");
		}
		DiagramPoint diagramPoint = p1.TransformTo(segment.Wire.Diagram);
		p2.TransformTo(segment.Wire.Diagram);
		if (segment.Orientation == SpatialOrientation.Horizontal)
		{
			Point point = diagramPoint.Point;
			if (point.X >= segment.LeftJoint.X)
			{
				Point point2 = diagramPoint.Point;
				if (point2.X <= segment.RightJoint.X)
				{
					Diagram diagram = segment.Wire.Diagram;
					Point point3 = diagramPoint.Point;
					intersection = new DiagramPoint(diagram, new Point(point3.X, segment.FirstJoint.Y));
					return true;
				}
			}
		}
		else if (segment.Orientation == SpatialOrientation.Vertical)
		{
			Point point4 = diagramPoint.Point;
			if (point4.Y >= segment.TopJoint.Y)
			{
				Point point5 = diagramPoint.Point;
				if (point5.Y <= segment.BottomJoint.Y)
				{
					Diagram diagram2 = segment.Wire.Diagram;
					double x = segment.FirstJoint.X;
					Point point6 = diagramPoint.Point;
					intersection = new DiagramPoint(diagram2, new Point(x, point6.Y));
					return true;
				}
			}
		}
		intersection = default;
		return false;
	}

	public IList<DiagramPoint> PreviewRouteWireToPoint(WireJoint joint, WireRouteHint userHint, DiagramPoint point, bool isBranchingOperation, bool retainPreviousRoute)
	{
		if (userHint.Custom)
		{
			throw new ArgumentException("The routing hint cannot be custom", "userHint");
		}
		return PreviewRouteWireToCore(joint, userHint.Directions, point, WireRouteDirections.Any, null, null, isBranchingOperation, retainPreviousRoute);
	}

	public IList<DiagramPoint> PreviewRouteWireToTerminal(WireJoint joint, WireRouteHint userHint, WireableTerminal terminal, bool isBranchingOperation, bool retainPreviousRoute)
	{
		DiagramPoint hotspotDiagramPoint = terminal.HotspotDiagramPoint;
		return PreviewRouteWireToCore(joint, userHint.Directions, hotspotDiagramPoint.TransformTo(terminal.Diagram), GetTerminalWireDirections(terminal), null, terminal, isBranchingOperation, retainPreviousRoute);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "4#", Justification = "TODO")]
	public IList<DiagramPoint> PreviewRouteWireToJoint(WireJoint joint, WireRouteHint userHint, WireJoint existingJoint, bool isBranchingOperation, bool retianPreviousRoute)
	{
		joint.VerifyArgumentIsNotNull("joint");
		existingJoint.VerifyArgumentIsNotNull("existingJoint");
		DiagramPoint diagramPoint = existingJoint.DiagramPoint;
		IEnumerable<WireSegment> segments = existingJoint.GetSegments();
		WireSegment endingWireSegment = (segments.Any() ? segments.First() : null);
		WireTerminal endTerminal = (existingJoint.Terminating ? existingJoint.Terminal : null);
		return PreviewRouteWireToCore(joint, userHint.Directions, diagramPoint.TransformTo(joint.Wire.Diagram), GetJointWireDirections(existingJoint), endingWireSegment, endTerminal, isBranchingOperation, retianPreviousRoute);
	}

	public IList<DiagramPoint> PreviewRouteWireToSegment(WireJoint joint, WireRouteHint userHint, WireSegment segment, DiagramPoint point, bool isBranchingOperation, bool retainPreviousRoute)
	{
		joint.VerifyArgumentIsNotNull("joint");
		segment.VerifyArgumentIsNotNull("segment");
		WireRouteDirections endDirections = ((segment.Orientation == SpatialOrientation.Horizontal) ? WireRouteDirections.Vertical : WireRouteDirections.Horizontal);
		return PreviewRouteWireToCore(joint, userHint.Directions, point.TransformTo(segment.Wire.Diagram), endDirections, segment, null, isBranchingOperation, retainPreviousRoute);
	}

	public WireRouteHint GetWireRouteHintFromPoints(DiagramPoint startPoint, DiagramPoint endPoint)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		endPoint.TransformTo(startPoint.Diagram);
		Point point = endPoint.Point;
		double x = point.X;
		Point point2 = startPoint.Point;
		double num = x - point2.X;
		Point point3 = endPoint.Point;
		double y = point3.Y;
		Point point4 = startPoint.Point;
		double num2 = y - point4.Y;
		return new WireRouteHint(GetPointDirections(0.0 - num, 0.0 - num2));
	}

	public WireRouteHint GetWireRouteHintFromTerminal(WireableTerminal terminal)
	{
		return new WireRouteHint(GetTerminalWireDirections(terminal));
	}

	public WireRouteHint GetWireRouteHintFromJoint(WireJoint joint)
	{
		return new WireRouteHint(GetJointWireDirections(joint));
	}

	public WireRouteHint GetWireRouteHintFromSegment(WireSegment segment)
	{
		segment.VerifyArgumentIsNotNull("segment");
		return new WireRouteHint((segment.Orientation == SpatialOrientation.Horizontal) ? WireRouteDirections.Vertical : WireRouteDirections.Horizontal);
	}

	public WireRouteHint GetInitialUserHint(DiagramPoint startPoint, DiagramPoint endPoint, WireRouteHint previousHint)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		DiagramPoint diagramPoint = endPoint.TransformTo(startPoint.Diagram);
		Point point = diagramPoint.Point;
		double x = point.X;
		Point point2 = startPoint.Point;
		double value = x - point2.X;
		Point point3 = diagramPoint.Point;
		double y = point3.Y;
		Point point4 = startPoint.Point;
		double value2 = y - point4.Y;
		double num = Math.Abs(value);
		Size snapToGridSize = SnapToGridSize;
		if (num < snapToGridSize.Width)
		{
			double num2 = Math.Abs(value2);
			Size snapToGridSize2 = SnapToGridSize;
			if (num2 < snapToGridSize2.Height)
			{
				return WireRouteHint.AnyDirection;
			}
		}
		if (previousHint.Directions == WireRouteHint.AnyDirection.Directions)
		{
			if (Math.Abs(value) > Math.Abs(value2))
			{
				return new WireRouteHint(WireRouteDirections.Horizontal);
			}
			if (Math.Abs(value) < Math.Abs(value2))
			{
				return new WireRouteHint(WireRouteDirections.Vertical);
			}
		}
		return previousHint;
	}

	public WireRouteHint ToggleUserRouteHint(WireRouteHint currentUserHint)
	{
		if (currentUserHint.Directions == WireRouteDirections.Horizontal)
		{
			return new WireRouteHint(WireRouteDirections.Vertical);
		}
		if (currentUserHint.Directions == WireRouteDirections.Vertical)
		{
			return new WireRouteHint(WireRouteDirections.Horizontal);
		}
		return WireRouteHint.AnyDirection;
	}

	public IList<DiagramPoint> PreviewRouteWire(Wire wire, DiagramPoint startDiagramPoint, DiagramPoint endDiagramPoint, WireRouteDirections startDirections, WireRouteDirections endDirections, Terminal startTerminal, Terminal endTerminal, WireRoutingPurpose purpose, WireRouteDirections userHint, WireSegment endingWireSegment, bool isBranchingOperation)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (HasRouters && (purpose == WireRoutingPurpose.CleanUp || ((purpose == WireRoutingPurpose.Preview || purpose == WireRoutingPurpose.PreviewTryRetainPreviousRoute) && AutoRoutingEnabled)))
		{
			Point startPoint = startDiagramPoint.Diagram.TransformPoint(startDiagramPoint.Point, startDiagramPoint.Diagram.RootDiagram);
			Point endPoint = endDiagramPoint.Diagram.TransformPoint(endDiagramPoint.Point, endDiagramPoint.Diagram.RootDiagram);
			Diagram diagram = endDiagramPoint.Diagram;
			bool forceLayout = purpose == WireRoutingPurpose.CleanUp;
			return PreviewRouteWireSmart(wire, startTerminal, startPoint, startDiagramPoint.Diagram, startDirections, endTerminal, endPoint, diagram, endDirections, endingWireSegment, forceLayout, purpose, userHint, isBranchingOperation);
		}
		WireJoint joint = wire.Joints.FirstOrDefault((WireJoint j) => j.DiagramPoint == startDiagramPoint);
		return PreviewRouteWireDumb(joint, userHint, endDiagramPoint, endDirections);
	}

	public void BeginWiring()
	{
		if (AutoRoutingEnabled && HasRouters)
		{
			GetDefaultRouter().BeginWiring();
		}
	}

	public virtual void CleanUpWire(Wire wire)
	{
		wire.VerifyArgumentIsNotNull("wire");
		List<WireJoint> list = new List<WireJoint>(wire.Joints.Where((WireJoint joint) => joint.Terminal == null));
		foreach (WireJoint item in list)
		{
			item.Delete();
		}
		IParentChildCollection<Terminal> terminals = wire.Terminals;
		if (terminals.Count <= 1)
		{
			wire.Joints.Clear();
			wire.Delete();
			return;
		}
		WireTerminal dummyInputTerminal = terminals.First() as WireTerminal;
		LayoutBranches(wire, dummyInputTerminal, new List<WireTerminal>(terminals.Where((Terminal terminal) => terminal != dummyInputTerminal).Cast<WireTerminal>()));
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<NationalInstruments.SourceModel.Modeling.WireableTerminal>", Justification = "TODO")]
	public void CleanUpBranch(WireSegment segment, Wire wire)
	{
		wire.VerifyArgumentIsNotNull("wire");
		new List<WireableTerminal>();
		List<WireTerminal> list = new List<WireTerminal>();
		if (segment != null)
		{
			IList<WireSegment> branchWithSegment = wire.GetBranchWithSegment(segment);
			foreach (WireSegment item in branchWithSegment)
			{
				if (item.FirstJoint.Terminating)
				{
					list.Add(item.FirstJoint.Terminal);
				}
				if (item.SecondJoint.Terminating)
				{
					list.Add(item.SecondJoint.Terminal);
				}
			}
			list.Distinct();
			list.Remove(wire.SourceTerminal);
		}
		if (list.Count != 1)
		{
			return;
		}
		WireTerminal wireTerminal = list.First();
		wireTerminal.VerifyArgumentIsNotNull("terminal");
		WireJoint joint = wireTerminal.Joint;
		if (joint.Purpose != WireJointPurpose.TerminalBranch)
		{
			WireJoint wireJoint = joint;
			joint = joint.AdjacentJoints.First();
			wireJoint.Disconnect();
			while (joint.Purpose == WireJointPurpose.End)
			{
				wireJoint = joint;
				joint = joint.AdjacentJoints.First();
				wireJoint.Disconnect();
				wireJoint.Delete();
			}
		}
		WireTerminal wireTerminal2 = wire.InputTerminals.First() as WireTerminal;
		if (wireTerminal2 == null)
		{
			wireTerminal2 = wire.Terminals.First() as WireTerminal;
		}
		LayoutBranches(wire, wireTerminal2, new List<WireTerminal> { wireTerminal });
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void CleanUpBranch(WireTerminal outputTerminal, Wire wire)
	{
		outputTerminal.VerifyArgumentIsNotNull("terminal");
		WireJoint joint = outputTerminal.Joint;
		if (joint.Purpose != WireJointPurpose.TerminalBranch)
		{
			WireJoint wireJoint = joint;
			joint = joint.AdjacentJoints.First();
			wireJoint.Disconnect();
			while (joint.Purpose == WireJointPurpose.End)
			{
				wireJoint = joint;
				joint = joint.AdjacentJoints.First();
				wireJoint.Disconnect();
				wireJoint.Delete();
			}
		}
		WireTerminal wireTerminal = wire.InputTerminals.First() as WireTerminal;
		if (wireTerminal == null)
		{
			wireTerminal = wire.Terminals.First() as WireTerminal;
		}
		LayoutBranches(wire, wireTerminal, new List<WireTerminal> { outputTerminal });
	}

	public virtual IWireRoutingAlgorithm GetRoutingAlgorithm(IWireAutoRouter router)
	{
		if (RoutingAlgorithms == null || RoutingAlgorithms.Count == 0)
		{
			return null;
		}
		RoutingAlgorithms.Sort((Lazy<IWireRoutingAlgorithm, IWiringMetadata> first, Lazy<IWireRoutingAlgorithm, IWiringMetadata> second) => first.Metadata.ComponentOrder - second.Metadata.ComponentOrder);
		return RoutingAlgorithms.Last().Value;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public bool PassesThroughDiagram(Diagram diagram, DiagramPoint point1, DiagramPoint point2)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		DiagramPoint diagramPoint = point1.TransformTo(diagram);
		DiagramPoint diagramPoint2 = point2.TransformTo(diagram);
		if (!PassesThroughHorizontally(diagram, diagramPoint.Point, diagramPoint2.Point))
		{
			return PassesThroughVertically(diagram, diagramPoint.Point, diagramPoint2.Point);
		}
		return true;
	}

	public bool IsKeyDiagramPointInBetween(DiagramPoint keyDiagramPoint, DiagramPoint diagramPoint1, DiagramPoint diagramPoint2)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		Point point = diagramPoint1.TransformTo(keyDiagramPoint.Diagram).Point;
		Point point2 = diagramPoint2.TransformTo(keyDiagramPoint.Diagram).Point;
		if (WireJoint.JointEqual(point.X, point2.X))
		{
			double num = point.X;
			double x = point2.X;
			Point point3 = keyDiagramPoint.Point;
			double x2 = point3.X;
			if (num > x)
			{
				num = x;
				x = point.X;
			}
			if (x2 >= num)
			{
				return x2 <= x;
			}
			return false;
		}
		if (WireJoint.JointEqual(point.Y, point2.Y))
		{
			double num2 = point.Y;
			double y = point2.Y;
			Point point4 = keyDiagramPoint.Point;
			double y2 = point4.Y;
			if (num2 > y)
			{
				num2 = y;
				y = point.Y;
			}
			if (y2 >= num2)
			{
				return y2 <= y;
			}
			return false;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public virtual void ShapeWire(Wire wire, IEnumerable<IWireShapingElement> shapingElements, bool simplifyResult)
	{
		if (!HasValidShape(wire))
		{
			throw new ArgumentException("Wire must have orthogonal joints", "wire");
		}
		HashSet<WireJoint> jointsToPreserve = new HashSet<WireJoint>(shapingElements.OfType<WireSegment>().SelectMany((WireSegment s) => s.Joints));
		IEnumerable<ManhattanShaper> collection = MakeShapers(wire, shapingElements);
		List<ManhattanShaper> list = new List<ManhattanShaper>(collection);
		List<ManhattanShaper> list2 = new List<ManhattanShaper>(collection);
		List<WireJoint> forcedAwayJoints = new List<WireJoint>();
		List<WireJoint> insertJoints = new List<WireJoint>();
		bool flag = true;
		int num = 0;
		while (list2.Count > 0)
		{
			ReduceShaperOffsets(list2);
			if (IsWireOffset(wire, list2))
			{
				ShapeJoints(list2);
				simplifyResult = false;
				break;
			}
			ExtendShapersRays(list2);
			if (AllowsCollapseOfOverlappingSegments)
			{
				AlignOverlappedParallelSegments(list2);
			}
			if (flag)
			{
				ReduceSheering(list2);
			}
			if (list2.Count > 0)
			{
				PreventSheering(list2, insertJoints);
				CheckShape(wire, list2);
				ShapeJoints(list2);
				list.AddRange(list2);
				list2.Clear();
				if (!SupportsSegmentMovementPastTerminal)
				{
					ForceJointsAwayFromTerminals(wire, list2, forcedAwayJoints);
				}
				flag = false;
			}
			num++;
		}
		if (simplifyResult)
		{
			SimplifyWire(wire, jointsToPreserve, WireOverlapHandling.Collapse, WireDanglingEndHandling.None);
			RemoveCycles(wire, WireDanglingEndHandling.None);
		}
		wire.UpdateSegmentsBounds();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool IsWireOffset(Wire wire, List<ManhattanShaper> currentShapers)
	{
		if (wire.Joints.Count != currentShapers.Count)
		{
			return false;
		}
		IEnumerable<ManhattanShaper> source = currentShapers.Where((ManhattanShaper s) => s.UnifiedOffset.Weight == ManhattanShaperWeight.Heavy && s.Joint.Terminal != null);
		if (source.Count() != wire.WireTerminals.Count)
		{
			return false;
		}
		double value = currentShapers.Min((ManhattanShaper s) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Point point = s.UnifiedOffset.Point;
			return point.X;
		});
		double value2 = currentShapers.Max((ManhattanShaper s) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Point point = s.UnifiedOffset.Point;
			return point.X;
		});
		if (!WireJoint.JointEqual(value, value2))
		{
			return false;
		}
		double value3 = currentShapers.Min((ManhattanShaper s) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Point point = s.UnifiedOffset.Point;
			return point.Y;
		});
		double value4 = currentShapers.Max((ManhattanShaper s) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Point point = s.UnifiedOffset.Point;
			return point.Y;
		});
		if (!WireJoint.JointEqual(value3, value4))
		{
			return false;
		}
		return true;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void CheckShape(Wire wire, List<ManhattanShaper> shapers)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		foreach (WireSegment segment in wire.Segments)
		{
			Func<ManhattanShaper, bool> predicate = (ManhattanShaper s) => s.Joint == segment.FirstJoint;
			ManhattanShaper manhattanShaper = shapers.FirstOrDefault(predicate);
			ManhattanShaper manhattanShaper2 = shapers.FirstOrDefault((ManhattanShaper s) => s.Joint == segment.SecondJoint);
			Point point = manhattanShaper?.NewJointPoint ?? segment.FirstJoint.Point;
			Point point2 = manhattanShaper2?.NewJointPoint ?? segment.SecondJoint.Point;
			if (WireSegment.GetOrientation(point, point2) == SpatialOrientation.Diagonal)
			{
				throw new InvalidOperationException("Created non-orthogonal wire");
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "3#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<NationalInstruments.SourceModel.Modeling.WireSegment>", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public virtual List<SimplifyJointChange> SimplifyWire(Wire wire, HashSet<WireJoint> jointsToPreserve, WireOverlapHandling overlapProcessing, WireDanglingEndHandling danglingEndClipping)
	{
		List<SimplifyJointChange> list = new List<SimplifyJointChange>();
		if (!HasValidShape(wire))
		{
			throw new ArgumentException("Wire has non orthogonal joints", "wire");
		}
		int num = 0;
		List<WireJoint> list2 = new List<WireJoint>();
		if (danglingEndClipping == WireDanglingEndHandling.None)
		{
			list2.AddRange(wire.Joints.Where((WireJoint j) => j.Dangling));
		}
		new List<WireSegment>(wire.Segments);
		WireConnectivity connectivity = wire.Connectivity;
		HashSet<WireJoint> hashSet = new HashSet<WireJoint>(wire.Joints);
		while (hashSet.Count > 0)
		{
			WireJoint wireJoint = hashSet.First();
			WireDanglingEndHandling danglingEndClipping2 = ((!list2.Contains(wireJoint)) ? WireDanglingEndHandling.Clip : WireDanglingEndHandling.None);
			hashSet.Remove(wireJoint);
			IEnumerable<WireJoint> enumerable = SimplifyJoint(wireJoint, jointsToPreserve ?? new HashSet<WireJoint>(), connectivity, overlapProcessing, danglingEndClipping2, list);
			foreach (WireJoint item in enumerable)
			{
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
				}
			}
			num++;
		}
		return list;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public bool ValidateSegmentPoints(DiagramPoint p1, DiagramPoint p2)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Point point = p1.TransformTo(p2.Diagram).Point;
		Point point2 = p2.Point;
		if (!WireJoint.JointEqual(point.X, point2.X))
		{
			return WireJoint.JointEqual(point.Y, point2.Y);
		}
		return true;
	}

	public virtual void ConfigureTunnels(IEnumerable<Tunnel> tunnels)
	{
	}

	public virtual DiagramPoint GetAdjustedTunnelPosition(WireJoint startJoint, Structure structure, DiagramPoint originalPoint)
	{
		return originalPoint;
	}

	public virtual IWiringEnd GetModifiedWireEndTarget(WireJoint startJoint, Diagram endDiagram, ref DiagramPoint endPoint, IWiringEnd originalWireEndTarget)
	{
		return originalWireEndTarget;
	}

	public virtual void ConfigureWires(IEnumerable<Wire> wires)
	{
	}

	public virtual void RemoveCycles(Wire wire, WireDanglingEndHandling danglingEndHandling)
	{
		if (wire == null)
		{
			throw new ArgumentException("'wire' cannot be null.");
		}
		if (wire.Joints.Count >= 5)
		{
			List<WireJoint> originalDanglingJoints = wire.Joints.Where((WireJoint j) => j.Dangling).ToList();
			MakeSegmentIntersections(wire);
			RemoveCycleCausingSegments(wire, new List<WireJoint>(), danglingEndHandling, originalDanglingJoints);
		}
	}

	public virtual void RemoveCyclesForNewJoints(Wire wire, Stack<WireJoint> newJoints, WireDanglingEndHandling danglingEndHandling)
	{
		if (wire == null)
		{
			throw new ArgumentException("'wire' cannot be null.");
		}
		if (newJoints == null)
		{
			throw new ArgumentException("'newJoints' cannot be null.");
		}
		if (newJoints.Count != 1)
		{
			List<WireJoint> list = new List<WireJoint>();
			list.AddRange(newJoints);
			list.Reverse();
			List<WireJoint> originalDanglingJoints = wire.Joints.Where((WireJoint j) => j.Dangling).ToList();
			RemoveCyclesInNewJoints(wire, list);
			MakeIntersectionsWithNewSegments(wire, list);
			RemoveCycleCausingSegments(wire, list, danglingEndHandling, originalDanglingJoints);
			newJoints.Clear();
			newJoints.PushRange(list);
		}
	}

	private void RemoveCyclesInNewJoints(Wire wire, List<WireJoint> joints)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (joints.Count < 5)
		{
			return;
		}
		List<WireSegment> segmentsAlongJointPath = GetSegmentsAlongJointPath(joints);
		WireSegment segment1;
		WireSegment segment2;
		Point intersectionPoint;
		while (GetIntersection(segmentsAlongJointPath, alsoCheckOverlap: false, out segment1, out segment2, out intersectionPoint))
		{
			IEnumerable<WireJoint> source = joints.Where((WireJoint j) => j == segment1.FirstJoint || j == segment1.SecondJoint || j == segment2.FirstJoint || j == segment2.SecondJoint);
			WireJoint wireJoint = source.First();
			WireJoint wireJoint2 = source.Last();
			int num = joints.IndexOf(wireJoint);
			joints.IndexOf(wireJoint2);
			WireJoint wireJoint3 = wire.Joints.AddNew(intersectionPoint, wireJoint);
			wireJoint3.Connect(wireJoint2);
			WireJoint wireJoint4 = wireJoint;
			foreach (WireJoint item in joints.Skip(num + 1).ToList())
			{
				wireJoint4.Disconnect(item);
				if (wireJoint4.AdjacentJoints.Count == 0)
				{
					wireJoint4.Delete();
				}
				if (item != wireJoint2)
				{
					joints.Remove(item);
					wireJoint4 = item;
					continue;
				}
				break;
			}
			joints.Insert(num + 1, wireJoint3);
			segmentsAlongJointPath = GetSegmentsAlongJointPath(joints);
		}
	}

	private void MakeSegmentIntersections(Wire wire)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		WireSegment segment;
		WireSegment segment2;
		Point intersectionPoint;
		while (GetIntersection(wire.Segments, alsoCheckOverlap: true, out segment, out segment2, out intersectionPoint))
		{
			WireJoint firstJoint = segment.FirstJoint;
			WireJoint secondJoint = segment.SecondJoint;
			WireJoint firstJoint2 = segment2.FirstJoint;
			WireJoint secondJoint2 = segment2.SecondJoint;
			WireJoint wireJoint = wire.Joints.AddNewSplit(intersectionPoint, segment.FirstJoint, segment.SecondJoint);
			wireJoint.Connect(firstJoint2);
			wireJoint.Connect(secondJoint2);
			firstJoint2.Disconnect(secondJoint2);
			segment2.Delete();
			if (WireJoint.ArePointsEqual(wireJoint.Point, firstJoint2.Point))
			{
				CollapseOverlapJointWithSplitJoint(wireJoint, firstJoint2, firstJoint, secondJoint);
			}
			else if (WireJoint.ArePointsEqual(wireJoint.Point, secondJoint2.Point))
			{
				CollapseOverlapJointWithSplitJoint(wireJoint, secondJoint2, firstJoint, secondJoint);
			}
			if (WireJoint.ArePointsEqual(wireJoint.Point, firstJoint.Point))
			{
				CollapseOverlapJointWithSplitJoint(wireJoint, firstJoint, firstJoint2, secondJoint2);
			}
			else if (WireJoint.ArePointsEqual(wireJoint.Point, secondJoint.Point))
			{
				CollapseOverlapJointWithSplitJoint(wireJoint, secondJoint, firstJoint2, secondJoint2);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void CollapseOverlapJointWithSplitJoint(WireJoint splitJoint, WireJoint overlapJoint, WireJoint otherSegmentJoint1, WireJoint otherSegmentJoint2)
	{
		if (overlapJoint.AdjacentJoints.Contains(otherSegmentJoint1))
		{
			overlapJoint.Disconnect(otherSegmentJoint1);
		}
		if (overlapJoint.AdjacentJoints.Contains(otherSegmentJoint2))
		{
			overlapJoint.Disconnect(otherSegmentJoint2);
		}
		splitJoint.Collapse(overlapJoint);
		WireTerminal terminal = overlapJoint.Terminal;
		if (terminal != null)
		{
			terminal.Joint = splitJoint;
		}
		overlapJoint.Delete();
	}

	private void MakeIntersectionsWithNewSegments(Wire wire, List<WireJoint> joints)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (joints.Count > 1)
		{
			List<WireSegment> segmentsAlongJointPath = GetSegmentsAlongJointPath(joints);
			WireSegment segment;
			WireSegment segment2;
			Point intersectionPoint;
			while (GetIntersectionBetweenSegmentSets(wire.Segments, segmentsAlongJointPath, alsoCheckOverlap: false, out segment, out segment2, out intersectionPoint))
			{
				WireJoint wireJoint = wire.Joints.AddNewSplit(intersectionPoint, segment.FirstJoint, segment.SecondJoint);
				wireJoint.Connect(segment2.FirstJoint);
				wireJoint.Connect(segment2.SecondJoint);
				int val = joints.IndexOf(segment2.FirstJoint);
				int val2 = joints.IndexOf(segment2.SecondJoint);
				int index = Math.Max(val, val2);
				joints.Insert(index, wireJoint);
				segment2.FirstJoint.Disconnect(segment2.SecondJoint);
				segment2.Delete();
				segmentsAlongJointPath = GetSegmentsAlongJointPath(joints);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void RemoveCycleCausingSegments(Wire wire, IList<WireJoint> joints, WireDanglingEndHandling danglingEndHandling, IList<WireJoint> originalDanglingJoints)
	{
		List<WireJoint> list = new List<WireJoint>();
		List<SpanningTreeEdge> list2 = new List<SpanningTreeEdge>();
		List<SpanningTreeEdge> list3 = new List<SpanningTreeEdge>();
		foreach (WireJoint joint in wire.Joints)
		{
			if (joint.Terminating || joint.IsCompositeBranch || (joints.Any() && (joint == joints.First() || joint == joints.Last())) || joint.Dangling)
			{
				list.Add(joint);
			}
		}
		HashSet<WireJoint> hashSet = new HashSet<WireJoint>();
		foreach (WireJoint item3 in list)
		{
			hashSet.Add(item3);
			bool flag = false;
			foreach (WireJoint adjacentJoint in item3.AdjacentJoints)
			{
				List<WireJoint> list4 = new List<WireJoint>();
				list4.Add(item3);
				WireJoint wireJoint = adjacentJoint;
				while (!list.Contains(wireJoint))
				{
					list4.Add(wireJoint);
					wireJoint = ((!list4.Contains(wireJoint.AdjacentJoints.First())) ? wireJoint.AdjacentJoints.First() : wireJoint.AdjacentJoints.Last());
				}
				list4.Add(wireJoint);
				if (!hashSet.Contains(wireJoint))
				{
					bool isNewRoute = true;
					foreach (WireJoint item4 in list4)
					{
						if (!joints.Contains(item4))
						{
							isNewRoute = false;
						}
					}
					SpanningTreeEdge item = new SpanningTreeEdge(list4.First(), list4.Last(), list4, isNewRoute);
					list2.Add(item);
				}
				else if (!flag && list4.First() == wireJoint)
				{
					flag = true;
					SpanningTreeEdge item2 = new SpanningTreeEdge(list4.First(), list4.Last(), list4, isNewRoute: false);
					list3.Add(item2);
				}
			}
		}
		list2.Sort();
		int num = 0;
		Dictionary<WireJoint, int> jointComponentMap = new Dictionary<WireJoint, int>();
		foreach (WireJoint item5 in list)
		{
			num++;
			jointComponentMap.Add(item5, num);
		}
		foreach (SpanningTreeEdge edge in list2)
		{
			Dictionary<WireJoint, int> dictionary = jointComponentMap;
			SpanningTreeEdge spanningTreeEdge = edge;
			int num2 = dictionary[spanningTreeEdge.FirstJoint];
			Dictionary<WireJoint, int> dictionary2 = jointComponentMap;
			SpanningTreeEdge spanningTreeEdge2 = edge;
			if (num2 != dictionary2[spanningTreeEdge2.SecondJoint])
			{
				List<WireJoint> list5 = jointComponentMap.Keys.Where((WireJoint joint) =>
				{
					int num3 = jointComponentMap[joint];
					Dictionary<WireJoint, int> dictionary5 = jointComponentMap;
					SpanningTreeEdge spanningTreeEdge4 = edge;
					return num3 == dictionary5[spanningTreeEdge4.SecondJoint];
				}).ToList();
				foreach (WireJoint item6 in list5)
				{
					Dictionary<WireJoint, int> dictionary3 = jointComponentMap;
					Dictionary<WireJoint, int> dictionary4 = jointComponentMap;
					SpanningTreeEdge spanningTreeEdge3 = edge;
					dictionary3[item6] = dictionary4[spanningTreeEdge3.FirstJoint];
				}
			}
			else
			{
				list3.Add(edge);
			}
		}
		foreach (SpanningTreeEdge item7 in list3)
		{
			WireJoint wireJoint2 = item7.FirstJoint;
			foreach (WireJoint item8 in item7.JointPath.Skip(1))
			{
				wireJoint2.Disconnect(item8);
				if (!wireJoint2.AdjacentJoints.Any())
				{
					joints.Remove(wireJoint2);
					wireJoint2.Delete();
				}
				wireJoint2 = item8;
			}
		}
		foreach (WireJoint item9 in list)
		{
			if (item9.Dangling && (danglingEndHandling != WireDanglingEndHandling.None || !originalDanglingJoints.Contains(item9)))
			{
				WireJoint wireJoint3 = item9;
				while (wireJoint3.Dangling && !joints.Contains(wireJoint3))
				{
					WireJoint wireJoint4 = wireJoint3.AdjacentJoints.ElementAt(0);
					wireJoint3.Disconnect(wireJoint4);
					joints.Remove(wireJoint3);
					wireJoint3.Delete();
					wireJoint3 = wireJoint4;
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private List<WireSegment> GetSegmentsAlongJointPath(IList<WireJoint> joints)
	{
		List<WireSegment> list = new List<WireSegment>();
		if (joints.Count < 2)
		{
			return list;
		}
		WireJoint wireJoint = joints.First();
		foreach (WireJoint item in joints.Skip(1))
		{
			if (wireJoint.IsAdjacent(item))
			{
				list.Add(wireJoint.GetSegment(item));
			}
			wireJoint = item;
		}
		return list;
	}

	private bool GetIntersection(IList<WireSegment> segments, bool alsoCheckOverlap, out WireSegment segment1, out WireSegment segment2, out Point intersectionPoint)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<WireSegment> enumerable = segments.Where((WireSegment wireSegment) => wireSegment.Orientation == SpatialOrientation.Horizontal);
		foreach (WireSegment item in enumerable)
		{
			IEnumerable<WireSegment> enumerable2 = segments.Where((WireSegment wireSegment) => wireSegment.Orientation == SpatialOrientation.Vertical);
			foreach (WireSegment item2 in enumerable2)
			{
				if (CheckIntersection(item, item2, alsoCheckOverlap, out var splitPoint))
				{
					segment1 = item;
					segment2 = item2;
					intersectionPoint = splitPoint;
					return true;
				}
			}
		}
		segment1 = (segment2 = null);
		intersectionPoint = default;
		return false;
	}

	private bool GetIntersectionBetweenSegmentSets(IList<WireSegment> segments1, IList<WireSegment> segments2, bool alsoCheckOverlap, out WireSegment segment1, out WireSegment segment2, out Point intersectionPoint)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		foreach (WireSegment item in segments1)
		{
			foreach (WireSegment item2 in segments2)
			{
				if (CheckIntersection(item, item2, alsoCheckOverlap, out var splitPoint))
				{
					segment1 = item;
					segment2 = item2;
					intersectionPoint = splitPoint;
					return true;
				}
			}
		}
		segment1 = (segment2 = null);
		intersectionPoint = default;
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool CheckIntersection(WireSegment segment1, WireSegment segment2, bool alsoCheckOverlap, out Point splitPoint)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (segment1.Orientation == segment2.Orientation)
		{
			splitPoint = default;
			return false;
		}
		WireSegment wireSegment = segment1;
		WireSegment wireSegment2 = segment2;
		if (segment1.Orientation == SpatialOrientation.Vertical)
		{
			wireSegment = segment2;
			wireSegment2 = segment1;
		}
		if (alsoCheckOverlap && !wireSegment.IsAdjacent(wireSegment2) && wireSegment.Left <= wireSegment2.Left && wireSegment.Right >= wireSegment2.Right && wireSegment2.Top <= wireSegment.Top && wireSegment2.Bottom >= wireSegment.Bottom)
		{
			splitPoint = new Point(wireSegment2.Left, wireSegment.Top);
			return true;
		}
		if (wireSegment.Left < wireSegment2.Left && wireSegment.Right > wireSegment2.Right && wireSegment2.Top < wireSegment.Top && wireSegment2.Bottom > wireSegment.Bottom)
		{
			splitPoint = new Point(wireSegment2.Left, wireSegment.Top);
			return true;
		}
		splitPoint = default;
		return false;
	}

	private static IEnumerable<WireJoint> SimplifyJoint(WireJoint joint, HashSet<WireJoint> jointsToPreserve, WireConnectivity originalConnectivity, WireOverlapHandling overlapProcessing, WireDanglingEndHandling danglingEndClipping, List<SimplifyJointChange> changes)
	{
		if (HasZeroLengthSegments(joint))
		{
			return CollapseZeroLengthSegments(joint, jointsToPreserve, changes);
		}
		switch (joint.Purpose)
		{
		case WireJointPurpose.TerminalEnd:
		case WireJointPurpose.TerminalBranch:
			return SimplifyTerminalJoint(joint, overlapProcessing);
		case WireJointPurpose.End:
			if (danglingEndClipping == WireDanglingEndHandling.Clip && originalConnectivity != WireConnectivity.None)
			{
				WireJoint wireJoint = joint.AdjacentJoints[0];
				joint.Delete();
				changes.Add(new SimplifyJointChange(SimplifyJointChangeReason.Clip, joint, wireJoint));
				return Enumerable.Repeat(wireJoint, 1);
			}
			break;
		case WireJointPurpose.Branch:
			return SimplifyBranchJoint(joint, overlapProcessing);
		case WireJointPurpose.Bend:
			return SimplifyBendJoint(joint, jointsToPreserve, changes);
		}
		return Enumerable.Empty<WireJoint>();
	}

	private static IEnumerable<WireJoint> SimplifyTerminalJoint(WireJoint joint, WireOverlapHandling overlapProcessing)
	{
		if (joint.AdjacentJoints.Count > 1)
		{
			return SimplifyBranchJoint(joint, overlapProcessing);
		}
		return Enumerable.Empty<WireJoint>();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "overlapProcessing", Justification = "TODO")]
	private static IEnumerable<WireJoint> SimplifyBranchJoint(WireJoint joint, WireOverlapHandling overlapProcessing)
	{
		if (overlapProcessing == WireOverlapHandling.None)
		{
			return Enumerable.Empty<WireJoint>();
		}
		List<WireJoint> list = new List<WireJoint>();
		List<WireJoint> list2 = new List<WireJoint>();
		List<WireJoint> list3 = new List<WireJoint>();
		List<WireJoint> list4 = new List<WireJoint>();
		foreach (WireJoint adjacentJoint in joint.AdjacentJoints)
		{
			if (WireSegment.GetOrientation(joint, adjacentJoint) == SpatialOrientation.Vertical)
			{
				if (!WireJoint.JointEqual(adjacentJoint.Y, joint.Y))
				{
					if (adjacentJoint.Y > joint.Y)
					{
						list.Add(adjacentJoint);
					}
					else
					{
						list4.Add(adjacentJoint);
					}
				}
			}
			else if (!WireJoint.JointEqual(adjacentJoint.X, joint.X))
			{
				if (adjacentJoint.X > joint.X)
				{
					list2.Add(adjacentJoint);
				}
				else
				{
					list3.Add(adjacentJoint);
				}
			}
		}
		IEnumerable<WireJoint> enumerable = Enumerable.Empty<WireJoint>();
		if (list.Count >= 2)
		{
			list.Add(joint);
			list.Sort(WireJoint.CompareJointsByY);
			RemoveIntermediateTerminatingJoints(list);
			if (list[0] != joint)
			{
				list.Reverse();
			}
			enumerable = RedirectOverlappingSegments(joint, list).Concat(enumerable);
		}
		if (list4.Count >= 2)
		{
			list4.Add(joint);
			list4.Sort(WireJoint.CompareJointsByY);
			RemoveIntermediateTerminatingJoints(list4);
			if (list4[0] != joint)
			{
				list4.Reverse();
			}
			enumerable = RedirectOverlappingSegments(joint, list4).Concat(enumerable);
		}
		if (list2.Count >= 2)
		{
			list2.Add(joint);
			list2.Sort(WireJoint.CompareJointsByX);
			RemoveIntermediateTerminatingJoints(list2);
			if (list2[0] != joint)
			{
				list2.Reverse();
			}
			enumerable = RedirectOverlappingSegments(joint, list2).Concat(enumerable);
		}
		if (list3.Count >= 2)
		{
			list3.Add(joint);
			list3.Sort(WireJoint.CompareJointsByX);
			RemoveIntermediateTerminatingJoints(list3);
			if (list3[0] != joint)
			{
				list3.Reverse();
			}
			enumerable = RedirectOverlappingSegments(joint, list3).Concat(enumerable);
		}
		return enumerable;
	}

	private static void RemoveIntermediateTerminatingJoints(IList<WireJoint> joints)
	{
		if (joints.Count < 3)
		{
			return;
		}
		for (int num = joints.Count - 2; num > 0; num--)
		{
			if (joints[num].Terminating)
			{
				joints.RemoveAt(num);
			}
		}
	}

	private static IEnumerable<WireJoint> CollapseZeroLengthSegments(WireJoint joint, HashSet<WireJoint> jointsToPreserve, List<SimplifyJointChange> changes)
	{
		List<WireJoint> list = new List<WireJoint>();
		List<WireJoint> list2 = joint.AdjacentJoints.Where((WireJoint j) => j.HasSamePoint(joint)).ToList();
		if (list2.Any())
		{
			bool flag = list2.Any((WireJoint j) => jointsToPreserve.Contains(j));
			if (!jointsToPreserve.Contains(joint) && flag)
			{
				return list2;
			}
			foreach (WireJoint item in list2)
			{
				if (joint.Terminating && item.Terminating)
				{
					continue;
				}
				if (item.Terminating)
				{
					if (jointsToPreserve.Contains(joint) && !jointsToPreserve.Contains(item))
					{
						item.Terminal.Joint = joint;
						joint.Collapse(item);
						item.Delete();
						list.Add(joint);
						changes.Add(new SimplifyJointChange(SimplifyJointChangeReason.Duplicate, item, joint));
					}
					else
					{
						list.Add(item);
					}
				}
				else
				{
					list.AddRange(item.AdjacentJoints);
					joint.Collapse(item);
					item.Delete();
					changes.Add(new SimplifyJointChange(SimplifyJointChangeReason.Duplicate, item, joint));
				}
			}
		}
		return list.Distinct();
	}

	private static bool HasZeroLengthSegments(WireJoint joint)
	{
		return joint.AdjacentJoints.Any((WireJoint j) => j.HasSamePoint(joint));
	}

	private static IEnumerable<WireJoint> SimplifyBendJoint(WireJoint joint, IEnumerable<WireJoint> jointsToPreserve, List<SimplifyJointChange> changes)
	{
		WireJoint wireJoint = joint.AdjacentJoints[0];
		WireJoint wireJoint2 = joint.AdjacentJoints[1];
		if (joint.GetSegment(wireJoint).Orientation == joint.GetSegment(wireJoint2).Orientation)
		{
			if (jointsToPreserve.Contains(joint))
			{
				if (jointsToPreserve.Contains(wireJoint) && !jointsToPreserve.Contains(wireJoint2))
				{
					joint.X = wireJoint2.X;
					joint.Y = wireJoint2.Y;
					if (wireJoint2.Terminal != null)
					{
						wireJoint2.Terminal.Joint = joint;
					}
					joint.Collapse(wireJoint2);
					wireJoint2.Delete();
					changes.Add(new SimplifyJointChange(SimplifyJointChangeReason.Aligned, wireJoint2, joint));
					return new WireJoint[2] { joint, wireJoint };
				}
				joint.X = wireJoint.X;
				joint.Y = wireJoint.Y;
				if (wireJoint.Terminal != null)
				{
					wireJoint.Terminal.Joint = joint;
				}
				joint.Collapse(wireJoint);
				wireJoint.Delete();
				changes.Add(new SimplifyJointChange(SimplifyJointChangeReason.Aligned, wireJoint, joint));
				return new WireJoint[2] { joint, wireJoint2 };
			}
			if (jointsToPreserve.Contains(wireJoint))
			{
				joint.Join(wireJoint, wireJoint2);
				changes.Add(new SimplifyJointChange(SimplifyJointChangeReason.Aligned, joint, wireJoint));
			}
			else
			{
				joint.Join(wireJoint2, wireJoint);
				changes.Add(new SimplifyJointChange(SimplifyJointChangeReason.Aligned, joint, wireJoint2));
			}
			joint.Delete();
			return new WireJoint[2] { wireJoint, wireJoint2 };
		}
		return Enumerable.Empty<WireJoint>();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool HasValidShape(Wire wire)
	{
		foreach (WireSegment segment in wire.Segments)
		{
			if (segment.Orientation == SpatialOrientation.Diagonal)
			{
				return false;
			}
		}
		return true;
	}

	private static IEnumerable<WireJoint> RedirectOverlappingSegments(WireJoint joint, List<WireJoint> adjacentJoints)
	{
		if (adjacentJoints.Count < 3)
		{
			return Enumerable.Empty<WireJoint>();
		}
		if (adjacentJoints[0] != joint)
		{
			throw new InvalidOperationException("Source joint must be first in adjacent joints list");
		}
		for (int i = 2; i < adjacentJoints.Count; i++)
		{
			adjacentJoints[i].Redirect(joint, adjacentJoints[i - 1]);
		}
		return adjacentJoints.ToList();
	}

	private static IEnumerable<ManhattanShaper> MakeShapers(Wire wire, IEnumerable<IWireShapingElement> shapingElements)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<WireJoint, ManhattanShaper> dictionary = new Dictionary<WireJoint, ManhattanShaper>();
		foreach (IWireShapingElement shapingElement in shapingElements)
		{
			foreach (WireJoint effectedJoint in shapingElement.EffectedJoints)
			{
				if (effectedJoint.Wire == wire)
				{
					ManhattanShaper value = null;
					if (!dictionary.TryGetValue(effectedJoint, out value))
					{
						value = new ManhattanShaper(effectedJoint);
						dictionary.Add(effectedJoint, value);
					}
					value.Offsets.Add(new ManhattanShaperOffset(shapingElement.GetJointOffset(effectedJoint), shapingElement));
				}
			}
		}
		return dictionary.Values;
	}

	private static void ReduceShaperOffsets(List<ManhattanShaper> shapers)
	{
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		for (int num = shapers.Count - 1; num >= 0; num--)
		{
			ManhattanShaper manhattanShaper = shapers[num];
			IEnumerable<ManhattanShaperOffset> source = manhattanShaper.Offsets.Where((ManhattanShaperOffset s) => s.Weight == ManhattanShaperWeight.Heavy);
			if (source.Any())
			{
				ManhattanShaperOffset manhattanShaperOffset = source.Where((ManhattanShaperOffset o) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_001f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0024: Unknown result type (might be due to invalid IL or missing references)
					Point point = o.Point;
					if (WireJoint.JointEqual(point.X, 0.0))
					{
						Point point2 = o.Point;
						return !WireJoint.JointEqual(point2.Y, 0.0);
					}
					return true;
				}).FirstOrDefault();
				if (manhattanShaperOffset != null)
				{
					manhattanShaper.UnifiedOffset = manhattanShaperOffset;
				}
				else
				{
					shapers.RemoveAt(num);
				}
			}
			else
			{
				IEnumerable<double> source2 = manhattanShaper.Offsets.Where((ManhattanShaperOffset s) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					Point point = s.Point;
					return !WireJoint.JointEqual(point.X, 0.0);
				}).Select((ManhattanShaperOffset s) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					Point point = s.Point;
					return point.X;
				});
				double num2 = 0.0;
				if (source2.Any())
				{
					List<double> list = source2.ToList();
					num2 = list.Sum() / (double)list.Count;
				}
				IEnumerable<double> source3 = manhattanShaper.Offsets.Where((ManhattanShaperOffset s) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					Point point = s.Point;
					return !WireJoint.JointEqual(point.Y, 0.0);
				}).Select((ManhattanShaperOffset s) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					Point point = s.Point;
					return point.Y;
				});
				double num3 = 0.0;
				if (source3.Any())
				{
					List<double> list2 = source3.ToList();
					num3 = list2.Sum() / (double)list2.Count;
				}
				if (!WireJoint.JointEqual(num2, 0.0) || !WireJoint.JointEqual(num3, 0.0))
				{
					manhattanShaper.UnifiedOffset = new ManhattanShaperOffset(new Point(num2, num3), ManhattanShaperOrigin.Segment);
				}
				else
				{
					shapers.RemoveAt(num);
				}
			}
			manhattanShaper.Offsets.Clear();
		}
	}

	private static void ExtendShapersRays(List<ManhattanShaper> shapers)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		Queue<ManhattanShaper> queue = new Queue<ManhattanShaper>(shapers);
		while (queue.Count > 0)
		{
			ManhattanShaper manhattanShaper = queue.Dequeue();
			Point point = manhattanShaper.UnifiedOffset.Point;
			double y = point.Y;
			double x = point.X;
			if (!WireJoint.JointEqual(y, 0.0))
			{
				Point rayOffset = new Point(0.0, y);
				IEnumerable<WireJoint> directionAlignedAdjacentJoints = GetDirectionAlignedAdjacentJoints(manhattanShaper.Joint, WireRouteDirections.East);
				foreach (WireJoint item in TakeShapeableJoints(directionAlignedAdjacentJoints, shapers, SpatialOrientation.Horizontal))
				{
					ExtendRayToJoint(item, rayOffset, shapers, queue);
				}
				IEnumerable<WireJoint> directionAlignedAdjacentJoints2 = GetDirectionAlignedAdjacentJoints(manhattanShaper.Joint, WireRouteDirections.West);
				foreach (WireJoint item2 in TakeShapeableJoints(directionAlignedAdjacentJoints2, shapers, SpatialOrientation.Horizontal))
				{
					ExtendRayToJoint(item2, rayOffset, shapers, queue);
				}
			}
			if (WireJoint.JointEqual(x, 0.0))
			{
				continue;
			}
			Point rayOffset2 = new Point(x, 0.0);
			IEnumerable<WireJoint> directionAlignedAdjacentJoints3 = GetDirectionAlignedAdjacentJoints(manhattanShaper.Joint, WireRouteDirections.North);
			foreach (WireJoint item3 in TakeShapeableJoints(directionAlignedAdjacentJoints3, shapers, SpatialOrientation.Vertical))
			{
				ExtendRayToJoint(item3, rayOffset2, shapers, queue);
			}
			IEnumerable<WireJoint> directionAlignedAdjacentJoints4 = GetDirectionAlignedAdjacentJoints(manhattanShaper.Joint, WireRouteDirections.South);
			foreach (WireJoint item4 in TakeShapeableJoints(directionAlignedAdjacentJoints4, shapers, SpatialOrientation.Vertical))
			{
				ExtendRayToJoint(item4, rayOffset2, shapers, queue);
			}
		}
	}

	private static void ExtendRayToJoint(WireJoint joint, Point rayOffset, List<ManhattanShaper> shapers, Queue<ManhattanShaper> unprocessedShapers)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		ManhattanShaper manhattanShaper = shapers.FirstOrDefault((ManhattanShaper s) => s.Joint == joint);
		if (manhattanShaper != null)
		{
			Point point = manhattanShaper.UnifiedOffset.Point;
			if (WireJoint.JointEqual(point.X, 0.0))
			{
				ManhattanShaperOffset unifiedOffset = manhattanShaper.UnifiedOffset;
				double x = rayOffset.X;
				Point point2 = manhattanShaper.UnifiedOffset.Point;
				unifiedOffset.Point = new Point(x, point2.Y);
			}
			Point point3 = manhattanShaper.UnifiedOffset.Point;
			if (WireJoint.JointEqual(point3.Y, 0.0))
			{
				ManhattanShaperOffset unifiedOffset2 = manhattanShaper.UnifiedOffset;
				Point point4 = manhattanShaper.UnifiedOffset.Point;
				unifiedOffset2.Point = new Point(point4.X, rayOffset.Y);
			}
		}
		else
		{
			ManhattanShaper manhattanShaper2 = new ManhattanShaper(joint);
			manhattanShaper2.UnifiedOffset = new ManhattanShaperOffset(rayOffset, ManhattanShaperOrigin.Alignment);
			unprocessedShapers.Enqueue(manhattanShaper2);
			shapers.Add(manhattanShaper2);
		}
	}

	private static IEnumerable<WireJoint> TakeShapeableJoints(IEnumerable<WireJoint> alignedJoints, List<ManhattanShaper> shapers, SpatialOrientation rayOrientation)
	{
		foreach (WireJoint joint in alignedJoints)
		{
			if (joint.Terminating)
			{
				break;
			}
			ManhattanShaper shaper = shapers.FirstOrDefault((ManhattanShaper s) => s.Joint == joint);
			if (shaper == null)
			{
				yield return joint;
				continue;
			}
			if (rayOrientation == SpatialOrientation.Horizontal)
			{
				Point point = shaper.UnifiedOffset.Point;
				if (WireJoint.JointEqual(point.Y, 0.0))
				{
					yield return joint;
				}
			}
			if (rayOrientation == SpatialOrientation.Vertical)
			{
				Point point2 = shaper.UnifiedOffset.Point;
				if (WireJoint.JointEqual(point2.X, 0.0))
				{
					yield return joint;
				}
			}
		}
	}

	internal static List<WireJoint> GetDirectionAlignedAdjacentJoints(WireJoint wireJoint, WireRouteDirections dir)
	{
		List<WireJoint> list = new List<WireJoint>();
		GetDirectionAlignedAdjacentJoints(wireJoint, dir, list);
		return list;
	}

	internal static void GetDirectionAlignedAdjacentJoints(WireJoint joint, WireRouteDirections dir, List<WireJoint> alignedJoints)
	{
		foreach (WireJoint adjacentJoint in joint.AdjacentJoints)
		{
			switch (dir)
			{
			case WireRouteDirections.North:
				if (adjacentJoint.Y < joint.Y && WireJoint.JointEqual(joint.X, adjacentJoint.X))
				{
					alignedJoints.Add(adjacentJoint);
					GetDirectionAlignedAdjacentJoints(adjacentJoint, dir, alignedJoints);
				}
				break;
			case WireRouteDirections.South:
				if (adjacentJoint.Y > joint.Y && WireJoint.JointEqual(joint.X, adjacentJoint.X))
				{
					alignedJoints.Add(adjacentJoint);
					GetDirectionAlignedAdjacentJoints(adjacentJoint, dir, alignedJoints);
				}
				break;
			case WireRouteDirections.East:
				if (adjacentJoint.X > joint.X && WireJoint.JointEqual(joint.Y, adjacentJoint.Y))
				{
					alignedJoints.Add(adjacentJoint);
					GetDirectionAlignedAdjacentJoints(adjacentJoint, dir, alignedJoints);
				}
				break;
			case WireRouteDirections.West:
				if (adjacentJoint.X < joint.X && WireJoint.JointEqual(joint.Y, adjacentJoint.Y))
				{
					alignedJoints.Add(adjacentJoint);
					GetDirectionAlignedAdjacentJoints(adjacentJoint, dir, alignedJoints);
				}
				break;
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void AlignOverlappedParallelSegments(List<ManhattanShaper> shapers)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		foreach (ManhattanShaper item in shapers.ToList())
		{
			ReadOnlyObservableCollection<WireJoint> adjacentJoints = item.Joint.AdjacentJoints;
			foreach (WireJoint adjacentJoint in adjacentJoints)
			{
				Func<ManhattanShaper, bool> predicate = (ManhattanShaper s) => s.Joint == adjacentJoint;
				ManhattanShaper manhattanShaper = shapers.FirstOrDefault(predicate);
				if (manhattanShaper == null)
				{
					continue;
				}
				SpatialOrientation orientation = item.Joint.GetSegment(adjacentJoint).Orientation;
				switch (orientation)
				{
				case SpatialOrientation.Horizontal:
				{
					Point point4 = item.UnifiedOffset.Point;
					double y = point4.Y;
					Point point5 = manhattanShaper.UnifiedOffset.Point;
					if (WireJoint.JointEqual(y, point5.Y))
					{
						double y2 = item.Joint.Y;
						Point point6 = item.UnifiedOffset.Point;
						double y3 = point6.Y;
						double newValue2 = y2 + y3;
						TraverseOrthogonalSegments(shapers, adjacentJoint, item.Joint, orientation, y2, newValue2);
					}
					break;
				}
				case SpatialOrientation.Vertical:
				{
					Point point = item.UnifiedOffset.Point;
					double x = point.X;
					Point point2 = manhattanShaper.UnifiedOffset.Point;
					if (WireJoint.JointEqual(x, point2.X))
					{
						double x2 = item.Joint.X;
						Point point3 = item.UnifiedOffset.Point;
						double x3 = point3.X;
						double newValue = x2 + x3;
						TraverseOrthogonalSegments(shapers, adjacentJoint, item.Joint, orientation, x2, newValue);
					}
					break;
				}
				}
			}
		}
	}

	private static void TraverseOrthogonalSegments(List<ManhattanShaper> shapers, WireJoint joint, WireJoint previousAdjacentJoint, SpatialOrientation orientation, double oldValue, double newValue)
	{
		foreach (WireJoint adjacentJoint in joint.AdjacentJoints)
		{
			if (previousAdjacentJoint != adjacentJoint && !adjacentJoint.Terminating)
			{
				WireSegment segment = joint.GetSegment(adjacentJoint);
				if (orientation != segment.Orientation)
				{
					TraverseParallelSegments(shapers, adjacentJoint, joint, orientation, oldValue, newValue);
				}
				else
				{
					TraverseOrthogonalSegments(shapers, adjacentJoint, joint, orientation, oldValue, newValue);
				}
			}
		}
	}

	private static void TraverseParallelSegments(List<ManhattanShaper> shapers, WireJoint joint, WireJoint previousAdjacentJoint, SpatialOrientation orientation, double oldValue, double newValue)
	{
		double num = Math.Min(oldValue, newValue);
		double num2 = Math.Max(oldValue, newValue);
		foreach (WireJoint nextAdjacentJoint in joint.AdjacentJoints)
		{
			if (nextAdjacentJoint == previousAdjacentJoint || nextAdjacentJoint.Terminating)
			{
				continue;
			}
			WireSegment segment = joint.GetSegment(nextAdjacentJoint);
			if (orientation != segment.Orientation)
			{
				continue;
			}
			ManhattanShaper manhattanShaper = shapers.FirstOrDefault((ManhattanShaper s) => s.Joint == joint);
			ManhattanShaper manhattanShaper2 = shapers.FirstOrDefault((ManhattanShaper s) => s.Joint == nextAdjacentJoint);
			if (manhattanShaper != null && manhattanShaper2 != null)
			{
				continue;
			}
			switch (orientation)
			{
			case SpatialOrientation.Horizontal:
			{
				double segmentVerticalCoordinate = GetSegmentVerticalCoordinate(segment, manhattanShaper, manhattanShaper2);
				if (segmentVerticalCoordinate >= num && segmentVerticalCoordinate <= num2)
				{
					AlignParallelHorizontalSegments(shapers, joint, nextAdjacentJoint, manhattanShaper, manhattanShaper2, newValue);
					TraverseOrthogonalSegments(shapers, nextAdjacentJoint, joint, orientation, oldValue, newValue);
				}
				break;
			}
			case SpatialOrientation.Vertical:
			{
				double segmentHorizontalCoordinate = GetSegmentHorizontalCoordinate(segment, manhattanShaper, manhattanShaper2);
				if (segmentHorizontalCoordinate >= num && segmentHorizontalCoordinate <= num2)
				{
					AlignParallelVerticalSegments(shapers, joint, nextAdjacentJoint, manhattanShaper, manhattanShaper2, newValue);
					TraverseOrthogonalSegments(shapers, nextAdjacentJoint, joint, orientation, oldValue, newValue);
				}
				break;
			}
			}
		}
	}

	private static double GetSegmentVerticalCoordinate(WireSegment segment, ManhattanShaper jointShaper, ManhattanShaper adjacentJointShaper)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (jointShaper != null && adjacentJointShaper != null)
		{
			Point point = jointShaper.UnifiedOffset.Point;
			double y = point.Y;
			Point point2 = adjacentJointShaper.UnifiedOffset.Point;
			if (WireJoint.JointEqual(y, point2.Y))
			{
				double top = segment.Top;
				Point point3 = jointShaper.UnifiedOffset.Point;
				return top + point3.Y;
			}
			double top2 = segment.Top;
			Point point4 = jointShaper.UnifiedOffset.Point;
			double y2 = point4.Y;
			Point point5 = adjacentJointShaper.UnifiedOffset.Point;
			return top2 + (y2 + point5.Y) / 2.0;
		}
		if (jointShaper != null && adjacentJointShaper == null)
		{
			double top3 = segment.Top;
			Point point6 = jointShaper.UnifiedOffset.Point;
			return top3 + point6.Y;
		}
		if (jointShaper == null && adjacentJointShaper != null)
		{
			double top4 = segment.Top;
			Point point7 = adjacentJointShaper.UnifiedOffset.Point;
			return top4 + point7.Y;
		}
		return segment.Top;
	}

	private static double GetSegmentHorizontalCoordinate(WireSegment segment, ManhattanShaper jointShaper, ManhattanShaper adjacentJointShaper)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (jointShaper != null && adjacentJointShaper != null)
		{
			Point point = jointShaper.UnifiedOffset.Point;
			double x = point.X;
			Point point2 = adjacentJointShaper.UnifiedOffset.Point;
			if (WireJoint.JointEqual(x, point2.X))
			{
				double left = segment.Left;
				Point point3 = jointShaper.UnifiedOffset.Point;
				return left + point3.X;
			}
			double left2 = segment.Left;
			Point point4 = jointShaper.UnifiedOffset.Point;
			double x2 = point4.X;
			Point point5 = adjacentJointShaper.UnifiedOffset.Point;
			return left2 + (x2 + point5.X) / 2.0;
		}
		if (jointShaper != null && adjacentJointShaper == null)
		{
			double left3 = segment.Left;
			Point point6 = jointShaper.UnifiedOffset.Point;
			return left3 + point6.X;
		}
		if (jointShaper == null && adjacentJointShaper != null)
		{
			double left4 = segment.Left;
			Point point7 = adjacentJointShaper.UnifiedOffset.Point;
			return left4 + point7.X;
		}
		return segment.Left;
	}

	private static void AlignParallelHorizontalSegments(List<ManhattanShaper> shapers, WireJoint joint, WireJoint adjacentJoint, ManhattanShaper shaper, ManhattanShaper adjacentShaper, double newValue)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (shaper == null)
		{
			shapers.Add(new ManhattanShaper(joint, new ManhattanShaperOffset(new Point(0.0, newValue - joint.Y), ManhattanShaperOrigin.Alignment)));
		}
		else
		{
			Point newJointPoint = shaper.NewJointPoint;
			if (!WireJoint.JointEqual(newValue, newJointPoint.Y))
			{
				ManhattanShaperOffset unifiedOffset = shaper.UnifiedOffset;
				Point point = shaper.UnifiedOffset.Point;
				double x = point.X;
				Point newJointPoint2 = shaper.NewJointPoint;
				unifiedOffset.Point = new Point(x, newValue - newJointPoint2.Y);
			}
		}
		if (adjacentShaper == null)
		{
			shapers.Add(new ManhattanShaper(adjacentJoint, new ManhattanShaperOffset(new Point(0.0, newValue - adjacentJoint.Y), ManhattanShaperOrigin.Alignment)));
			return;
		}
		Point newJointPoint3 = adjacentShaper.NewJointPoint;
		if (!WireJoint.JointEqual(newValue, newJointPoint3.Y))
		{
			ManhattanShaperOffset unifiedOffset2 = adjacentShaper.UnifiedOffset;
			Point point2 = adjacentShaper.UnifiedOffset.Point;
			double x2 = point2.X;
			Point newJointPoint4 = adjacentShaper.NewJointPoint;
			unifiedOffset2.Point = new Point(x2, newValue - newJointPoint4.Y);
		}
	}

	private static void AlignParallelVerticalSegments(List<ManhattanShaper> shapers, WireJoint joint, WireJoint adjacentJoint, ManhattanShaper shaper, ManhattanShaper adjacentShaper, double newValue)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (shaper == null)
		{
			shapers.Add(new ManhattanShaper(joint, new ManhattanShaperOffset(new Point(newValue - joint.X, 0.0), ManhattanShaperOrigin.Alignment)));
		}
		else
		{
			Point newJointPoint = shaper.NewJointPoint;
			if (!WireJoint.JointEqual(newValue, newJointPoint.X))
			{
				ManhattanShaperOffset unifiedOffset = shaper.UnifiedOffset;
				Point newJointPoint2 = shaper.NewJointPoint;
				double num = newValue - newJointPoint2.X;
				Point point = shaper.UnifiedOffset.Point;
				unifiedOffset.Point = new Point(num, point.Y);
			}
		}
		if (adjacentShaper == null)
		{
			shapers.Add(new ManhattanShaper(adjacentJoint, new ManhattanShaperOffset(new Point(newValue - adjacentJoint.X, 0.0), ManhattanShaperOrigin.Alignment)));
			return;
		}
		Point newJointPoint3 = adjacentShaper.NewJointPoint;
		if (!WireJoint.JointEqual(newValue, newJointPoint3.X))
		{
			ManhattanShaperOffset unifiedOffset2 = adjacentShaper.UnifiedOffset;
			Point newJointPoint4 = adjacentShaper.NewJointPoint;
			double num2 = newValue - newJointPoint4.X;
			Point point2 = adjacentShaper.UnifiedOffset.Point;
			unifiedOffset2.Point = new Point(num2, point2.Y);
		}
	}

	private static void ReduceSheering(List<ManhattanShaper> shapers)
	{
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		foreach (ManhattanShaper shaper in shapers)
		{
			if (shaper.Joint.Terminating)
			{
				continue;
			}
			IEnumerable<WireJoint> enumerable = shaper.Joint.AdjacentJoints.Where((WireJoint j) => j.Terminating);
			if (enumerable.Any((WireJoint j) => shapers.Any((ManhattanShaper s) => s.Joint == j)))
			{
				continue;
			}
			foreach (WireJoint item in enumerable)
			{
				WireSegment segment = shaper.Joint.GetSegment(item);
				if (segment.Orientation == SpatialOrientation.Horizontal)
				{
					ManhattanShaperOffset unifiedOffset = shaper.UnifiedOffset;
					Point point = shaper.UnifiedOffset.Point;
					unifiedOffset.Point = new Point(point.X, 0.0);
				}
				else if (segment.Orientation == SpatialOrientation.Vertical)
				{
					ManhattanShaperOffset unifiedOffset2 = shaper.UnifiedOffset;
					Point point2 = shaper.UnifiedOffset.Point;
					unifiedOffset2.Point = new Point(0.0, point2.Y);
				}
			}
		}
		for (int num = shapers.Count - 1; num >= 0; num--)
		{
			if (WireJoint.ArePointsEqual(shapers[num].UnifiedOffset.Point, new Point(0.0, 0.0)))
			{
				shapers.RemoveAt(num);
			}
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private static void PreventSheering(List<ManhattanShaper> allShapers, List<WireJoint> insertJoints)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		Queue<ManhattanShaper> queue = new Queue<ManhattanShaper>(allShapers);
		while (queue.Count > 0)
		{
			ManhattanShaper manhattanShaper = queue.Dequeue();
			if (manhattanShaper.Joint.Terminating && manhattanShaper.UnifiedOffset.Weight == ManhattanShaperWeight.Light)
			{
				List<ManhattanShaper> list = PreventTerminalSheer(manhattanShaper.Joint, manhattanShaper.UnifiedOffset.Point, insertJoints);
				queue.EnqueueRange(list);
				allShapers.AddRange(list);
				allShapers.Remove(manhattanShaper);
				continue;
			}
			foreach (WireJoint adjacentJoint in manhattanShaper.Joint.AdjacentJoints.ToList())
			{
				Func<ManhattanShaper, bool> predicate = (ManhattanShaper s) => s.Joint == adjacentJoint;
				ManhattanShaper manhattanShaper2 = allShapers.FirstOrDefault(predicate);
				manhattanShaper.Joint.GetSegment(adjacentJoint);
				if (manhattanShaper2 != null)
				{
					SpatialOrientation orientation = WireSegment.GetOrientation(manhattanShaper.NewJointPoint, manhattanShaper2.NewJointPoint);
					if (orientation != SpatialOrientation.Diagonal)
					{
						continue;
					}
					SpatialOrientation spatialOrientation = WireSegment.GetOrientation(manhattanShaper.Joint.Point, manhattanShaper2.Joint.Point);
					if (spatialOrientation == SpatialOrientation.None)
					{
						spatialOrientation = SpatialOrientation.Horizontal;
					}
					switch (spatialOrientation)
					{
					case SpatialOrientation.Horizontal:
					{
						Point point9 = manhattanShaper.UnifiedOffset.Point;
						if (WireJoint.JointEqual(point9.Y, 0.0))
						{
							Point point10 = manhattanShaper2.UnifiedOffset.Point;
							if (!WireJoint.JointEqual(point10.Y, 0.0))
							{
								Point point11 = manhattanShaper.UnifiedOffset.Point;
								double x3 = point11.X;
								Point point12 = manhattanShaper2.UnifiedOffset.Point;
								Point forceOffset3 = new Point(x3, point12.Y);
								IEnumerable<ManhattanShaper> range4 = PreventShapingJointSheer(manhattanShaper.Joint, manhattanShaper2.Joint, forceOffset3, allShapers, insertJoints);
								queue.EnqueueRange(range4);
								break;
							}
						}
						Point point13 = manhattanShaper2.UnifiedOffset.Point;
						if (WireJoint.JointEqual(point13.Y, 0.0))
						{
							Point point14 = manhattanShaper.UnifiedOffset.Point;
							if (!WireJoint.JointEqual(point14.Y, 0.0))
							{
								Point point15 = manhattanShaper2.UnifiedOffset.Point;
								double x4 = point15.X;
								Point point16 = manhattanShaper.UnifiedOffset.Point;
								Point forceOffset4 = new Point(x4, point16.Y);
								IEnumerable<ManhattanShaper> range5 = PreventShapingJointSheer(manhattanShaper2.Joint, manhattanShaper.Joint, forceOffset4, allShapers, insertJoints);
								queue.EnqueueRange(range5);
								break;
							}
						}
						if (!AllowSegmentSplitDuringTerminalSheer)
						{
							PreventSegmentSplit(manhattanShaper, manhattanShaper2, spatialOrientation);
							break;
						}
						List<ManhattanShaper> range6 = PreventSegmentSheer(manhattanShaper, manhattanShaper2, spatialOrientation, allShapers, insertJoints);
						queue.EnqueueRange(range6);
						break;
					}
					case SpatialOrientation.Vertical:
					{
						Point point = manhattanShaper.UnifiedOffset.Point;
						if (WireJoint.JointEqual(point.X, 0.0))
						{
							Point point2 = manhattanShaper2.UnifiedOffset.Point;
							if (!WireJoint.JointEqual(point2.X, 0.0))
							{
								Point point3 = manhattanShaper2.UnifiedOffset.Point;
								double x = point3.X;
								Point point4 = manhattanShaper.UnifiedOffset.Point;
								Point forceOffset = new Point(x, point4.Y);
								IEnumerable<ManhattanShaper> range = PreventShapingJointSheer(manhattanShaper.Joint, manhattanShaper2.Joint, forceOffset, allShapers, insertJoints);
								queue.EnqueueRange(range);
								break;
							}
						}
						Point point5 = manhattanShaper2.UnifiedOffset.Point;
						if (WireJoint.JointEqual(point5.X, 0.0))
						{
							Point point6 = manhattanShaper.UnifiedOffset.Point;
							if (!WireJoint.JointEqual(point6.X, 0.0))
							{
								Point point7 = manhattanShaper.UnifiedOffset.Point;
								double x2 = point7.X;
								Point point8 = manhattanShaper2.UnifiedOffset.Point;
								Point forceOffset2 = new Point(x2, point8.Y);
								IEnumerable<ManhattanShaper> range2 = PreventShapingJointSheer(manhattanShaper2.Joint, manhattanShaper.Joint, forceOffset2, allShapers, insertJoints);
								queue.EnqueueRange(range2);
								break;
							}
						}
						if (!AllowSegmentSplitDuringTerminalSheer)
						{
							PreventSegmentSplit(manhattanShaper, manhattanShaper2, spatialOrientation);
							break;
						}
						List<ManhattanShaper> range3 = PreventSegmentSheer(manhattanShaper, manhattanShaper2, spatialOrientation, allShapers, insertJoints);
						queue.EnqueueRange(range3);
						break;
					}
					}
					continue;
				}
				SpatialOrientation orientation2 = WireSegment.GetOrientation(manhattanShaper.NewJointPoint, adjacentJoint.Point);
				if (orientation2 == SpatialOrientation.Diagonal)
				{
					SpatialOrientation spatialOrientation2 = WireSegment.GetOrientation(manhattanShaper.Joint.Point, adjacentJoint.Point);
					if (spatialOrientation2 == SpatialOrientation.None)
					{
						spatialOrientation2 = SpatialOrientation.Horizontal;
					}
					switch (spatialOrientation2)
					{
					case SpatialOrientation.Horizontal:
					{
						Point point18 = manhattanShaper.UnifiedOffset.Point;
						Point offsetPoint2 = new Point(0.0, point18.Y);
						IEnumerable<ManhattanShaper> range8 = PreventNonShapingJointSheer(adjacentJoint, offsetPoint2, allShapers, insertJoints);
						queue.EnqueueRange(range8);
						break;
					}
					case SpatialOrientation.Vertical:
					{
						Point point17 = manhattanShaper.UnifiedOffset.Point;
						Point offsetPoint = new Point(point17.X, 0.0);
						IEnumerable<ManhattanShaper> range7 = PreventNonShapingJointSheer(adjacentJoint, offsetPoint, allShapers, insertJoints);
						queue.EnqueueRange(range7);
						break;
					}
					}
				}
			}
		}
	}

	private static void PreventSegmentSplit(ManhattanShaper shaper, ManhattanShaper adjacentShaper, SpatialOrientation orientation)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		ManhattanShaper manhattanShaper = adjacentShaper;
		ManhattanShaper manhattanShaper2 = shaper;
		switch (orientation)
		{
		case SpatialOrientation.Horizontal:
		{
			Point point4 = shaper.UnifiedOffset.Point;
			double y = point4.Y;
			Point point5 = adjacentShaper.UnifiedOffset.Point;
			double num3 = y + point5.Y;
			if (num3 < 0.0)
			{
				Point newJointPoint6 = shaper.NewJointPoint;
				double y2 = newJointPoint6.Y;
				Point newJointPoint7 = adjacentShaper.NewJointPoint;
				if (y2 < newJointPoint7.Y)
				{
					manhattanShaper = shaper;
					manhattanShaper2 = adjacentShaper;
				}
			}
			else
			{
				Point newJointPoint8 = shaper.NewJointPoint;
				double y3 = newJointPoint8.Y;
				Point newJointPoint9 = adjacentShaper.NewJointPoint;
				if (y3 > newJointPoint9.Y)
				{
					manhattanShaper = shaper;
					manhattanShaper2 = adjacentShaper;
				}
			}
			ManhattanShaperOffset unifiedOffset2 = manhattanShaper2.UnifiedOffset;
			Point point6 = manhattanShaper2.UnifiedOffset.Point;
			double x4 = point6.X;
			Point newJointPoint10 = manhattanShaper.NewJointPoint;
			unifiedOffset2.Point = new Point(x4, newJointPoint10.Y - manhattanShaper2.Joint.Y);
			break;
		}
		case SpatialOrientation.Vertical:
		{
			Point point = shaper.UnifiedOffset.Point;
			double x = point.X;
			Point point2 = adjacentShaper.UnifiedOffset.Point;
			double num = x + point2.X;
			if (num < 0.0)
			{
				Point newJointPoint = shaper.NewJointPoint;
				double x2 = newJointPoint.X;
				Point newJointPoint2 = adjacentShaper.NewJointPoint;
				if (x2 < newJointPoint2.X)
				{
					manhattanShaper = shaper;
					manhattanShaper2 = adjacentShaper;
				}
			}
			else
			{
				Point newJointPoint3 = shaper.NewJointPoint;
				double x3 = newJointPoint3.X;
				Point newJointPoint4 = adjacentShaper.NewJointPoint;
				if (x3 > newJointPoint4.X)
				{
					manhattanShaper = shaper;
					manhattanShaper2 = adjacentShaper;
				}
			}
			ManhattanShaperOffset unifiedOffset = manhattanShaper2.UnifiedOffset;
			Point newJointPoint5 = manhattanShaper.NewJointPoint;
			double num2 = newJointPoint5.X - manhattanShaper2.Joint.X;
			Point point3 = manhattanShaper2.UnifiedOffset.Point;
			unifiedOffset.Point = new Point(num2, point3.Y);
			break;
		}
		}
	}

	private static List<ManhattanShaper> PreventSegmentSheer(ManhattanShaper shaper, ManhattanShaper adjacentShaper, SpatialOrientation orientation, List<ManhattanShaper> shapers, List<WireJoint> insertJoints)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		Point p = new Point(adjacentShaper.Joint.X + (shaper.Joint.X - adjacentShaper.Joint.X) / 2.0, adjacentShaper.Joint.Y + (shaper.Joint.Y - adjacentShaper.Joint.Y) / 2.0);
		WireJoint wireJoint = shaper.Joint.Wire.MakeJoint(p);
		insertJoints.Add(wireJoint);
		WireJoint wireJoint2 = shaper.Joint.Wire.MakeJoint(p);
		insertJoints.Add(wireJoint2);
		wireJoint.Split(shaper.Joint, adjacentShaper.Joint);
		wireJoint2.Split(wireJoint, adjacentShaper.Joint);
		ManhattanShaper item;
		ManhattanShaper item2;
		if (orientation == SpatialOrientation.Horizontal)
		{
			Point point = shaper.UnifiedOffset.Point;
			ManhattanShaperOffset unifiedOffset = new ManhattanShaperOffset(new Point(0.0, point.Y), shaper.UnifiedOffset.Origin);
			item = new ManhattanShaper(wireJoint, unifiedOffset);
			Point point2 = adjacentShaper.UnifiedOffset.Point;
			ManhattanShaperOffset unifiedOffset2 = new ManhattanShaperOffset(new Point(0.0, point2.Y), adjacentShaper.UnifiedOffset.Origin);
			item2 = new ManhattanShaper(wireJoint2, unifiedOffset2);
		}
		else
		{
			Point point3 = shaper.UnifiedOffset.Point;
			ManhattanShaperOffset unifiedOffset3 = new ManhattanShaperOffset(new Point(point3.X, 0.0), shaper.UnifiedOffset.Origin);
			item = new ManhattanShaper(wireJoint, unifiedOffset3);
			Point point4 = adjacentShaper.UnifiedOffset.Point;
			ManhattanShaperOffset unifiedOffset4 = new ManhattanShaperOffset(new Point(point4.X, 0.0), adjacentShaper.UnifiedOffset.Origin);
			item2 = new ManhattanShaper(wireJoint2, unifiedOffset4);
		}
		shapers.Add(item);
		shapers.Add(item2);
		List<ManhattanShaper> list = new List<ManhattanShaper>();
		list.Add(item);
		list.Add(item2);
		return list;
	}

	private static List<ManhattanShaper> PreventTerminalSheer(WireJoint terminalJoint, Point offsetPoint, List<WireJoint> insertedJoints)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		SpatialOrientation spatialOrientation = ConvertSideToSpatialOrientation(terminalJoint.Terminal.ConnectedWireableTerminal.Side);
		if (Is2DForce(offsetPoint))
		{
			if (spatialOrientation == SpatialOrientation.Horizontal)
			{
				WireJoint wireJoint = terminalJoint.Wire.MakeJoint(terminalJoint.Point);
				insertedJoints.Add(wireJoint);
				wireJoint.Replace(terminalJoint);
				wireJoint.Connect(terminalJoint);
				ManhattanShaperOffset unifiedOffset = new ManhattanShaperOffset(offsetPoint, ManhattanShaperOrigin.TerminalSheer);
				ManhattanShaper item = new ManhattanShaper(wireJoint, unifiedOffset);
				WireJoint wireJoint2 = terminalJoint.Wire.MakeJoint(terminalJoint.Point);
				insertedJoints.Add(wireJoint2);
				wireJoint2.Split(terminalJoint, wireJoint);
				ManhattanShaperOffset unifiedOffset2 = new ManhattanShaperOffset(new Point(0.0, offsetPoint.Y), ManhattanShaperOrigin.TerminalSheer);
				ManhattanShaper item2 = new ManhattanShaper(wireJoint2, unifiedOffset2);
				List<ManhattanShaper> list = new List<ManhattanShaper>();
				list.Add(item);
				list.Add(item2);
				return list;
			}
			WireJoint wireJoint3 = terminalJoint.Wire.MakeJoint(terminalJoint.Point);
			insertedJoints.Add(wireJoint3);
			wireJoint3.Replace(terminalJoint);
			wireJoint3.Connect(terminalJoint);
			ManhattanShaperOffset unifiedOffset3 = new ManhattanShaperOffset(offsetPoint, ManhattanShaperOrigin.TerminalSheer);
			ManhattanShaper item3 = new ManhattanShaper(wireJoint3, unifiedOffset3);
			WireJoint wireJoint4 = terminalJoint.Wire.MakeJoint(terminalJoint.Point);
			insertedJoints.Add(wireJoint4);
			wireJoint4.Split(terminalJoint, wireJoint3);
			ManhattanShaperOffset unifiedOffset4 = new ManhattanShaperOffset(new Point(offsetPoint.X, 0.0), ManhattanShaperOrigin.TerminalSheer);
			ManhattanShaper item4 = new ManhattanShaper(wireJoint4, unifiedOffset4);
			List<ManhattanShaper> list2 = new List<ManhattanShaper>();
			list2.Add(item4);
			list2.Add(item3);
			return list2;
		}
		WireJoint wireJoint5 = terminalJoint.Wire.MakeJoint(terminalJoint.Point);
		insertedJoints.Add(wireJoint5);
		wireJoint5.Replace(terminalJoint);
		wireJoint5.Connect(terminalJoint);
		ManhattanShaper item5 = new ManhattanShaper(wireJoint5, new ManhattanShaperOffset(offsetPoint, ManhattanShaperOrigin.TerminalSheer));
		List<ManhattanShaper> list3 = new List<ManhattanShaper>();
		list3.Add(item5);
		return list3;
	}

	private static IEnumerable<ManhattanShaper> PreventNonShapingJointSheer(WireJoint nonShapingJoint, Point offsetPoint, List<ManhattanShaper> shapers, List<WireJoint> insertedJoints)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		WireJoint wireJoint = nonShapingJoint.Wire.MakeJoint(nonShapingJoint.Point);
		insertedJoints.Add(wireJoint);
		List<WireJoint> list = nonShapingJoint.AdjacentJoints.Where((WireJoint j) => shapers.Any((ManhattanShaper s) => s.Joint == j)).ToList();
		foreach (WireJoint item in list)
		{
			item.Redirect(nonShapingJoint, wireJoint);
		}
		wireJoint.Connect(nonShapingJoint);
		ManhattanShaperOffset unifiedOffset = new ManhattanShaperOffset(offsetPoint, ManhattanShaperOrigin.NonShapingSheer);
		ManhattanShaper manhattanShaper = new ManhattanShaper(wireJoint, unifiedOffset);
		shapers.Add(manhattanShaper);
		return new ManhattanShaper[1] { manhattanShaper };
	}

	private static IEnumerable<ManhattanShaper> PreventShapingJointSheer(WireJoint nonMovingJoint, WireJoint movingJoint, Point forceOffset, List<ManhattanShaper> shapers, List<WireJoint> insertedJoints)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		WireJoint wireJoint = nonMovingJoint.Wire.MakeJoint(nonMovingJoint.Point);
		insertedJoints.Add(wireJoint);
		wireJoint.Split(nonMovingJoint, movingJoint);
		ManhattanShaperOffset unifiedOffset = new ManhattanShaperOffset(forceOffset, ManhattanShaperOrigin.ShapingSheer);
		ManhattanShaper manhattanShaper = new ManhattanShaper(wireJoint, unifiedOffset);
		shapers.Add(manhattanShaper);
		return new ManhattanShaper[1] { manhattanShaper };
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private static bool Is1DForce(Point forceOffset)
	{
		if (!WireJoint.JointEqual(forceOffset.X, 0.0) || WireJoint.JointEqual(forceOffset.Y, 0.0))
		{
			if (!WireJoint.JointEqual(forceOffset.X, 0.0))
			{
				return WireJoint.JointEqual(forceOffset.Y, 0.0);
			}
			return false;
		}
		return true;
	}

	private static bool Is2DForce(Point forceOffset)
	{
		if (!WireJoint.JointEqual(forceOffset.X, 0.0))
		{
			return !WireJoint.JointEqual(forceOffset.Y, 0.0);
		}
		return false;
	}

	private static SpatialOrientation ConvertSideToSpatialOrientation(TerminalSide terminalSide)
	{
		switch (terminalSide)
		{
		case TerminalSide.Top:
		case TerminalSide.Bottom:
			return SpatialOrientation.Vertical;
		default:
			return SpatialOrientation.Horizontal;
		}
	}

	internal static void ShapeJoints(List<ManhattanShaper> shapers)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		foreach (ManhattanShaper shaper in shapers)
		{
			Point point = shaper.Joint.Point;
			double x = point.X;
			Point point2 = shaper.UnifiedOffset.Point;
			point.X = x + point2.X;
			double y = point.Y;
			Point point3 = shaper.UnifiedOffset.Point;
			point.Y = y + point3.Y;
			shaper.Joint.UpdatePoint(point, updateSegments: false);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ForceJointsAwayFromTerminals(Wire wire, List<ManhattanShaper> shapers, List<WireJoint> forcedAwayJoints)
	{
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		foreach (WireTerminal wireTerminal in wire.WireTerminals)
		{
			WireJoint joint = wireTerminal.Joint;
			WireableTerminal connectedWireableTerminal = wireTerminal.ConnectedWireableTerminal;
			SpatialOrientation spatialOrientation = ConvertSideToSpatialOrientation(connectedWireableTerminal.Side);
			if (joint.AdjacentJoints.Count == 1)
			{
				WireJoint wireJoint = wireTerminal.Joint.AdjacentJoints[0];
				WireSegment segment = joint.GetSegment(wireJoint);
				if (segment.Orientation == spatialOrientation)
				{
					switch (connectedWireableTerminal.Side)
					{
					case TerminalSide.Left:
					{
						double num3 = wireJoint.X - joint.X;
						if (num3 > -7.0 && !forcedAwayJoints.Contains(wireJoint))
						{
							ManhattanShaperOffset manhattanShaperOffset3 = new ManhattanShaperOffset(new Point(-7.0 - num3, 0.0), ManhattanShaperOrigin.Nub);
							ManhattanShaper item3 = new ManhattanShaper(wireJoint, new ManhattanShaperOffset[1] { manhattanShaperOffset3 });
							shapers.Add(item3);
							forcedAwayJoints.Add(wireJoint);
						}
						break;
					}
					case TerminalSide.Top:
					{
						double num2 = wireJoint.Y - joint.Y;
						if (num2 > -7.0 && !forcedAwayJoints.Contains(wireJoint))
						{
							ManhattanShaperOffset manhattanShaperOffset2 = new ManhattanShaperOffset(new Point(0.0, -7.0 - num2), ManhattanShaperOrigin.Nub);
							ManhattanShaper item2 = new ManhattanShaper(wireJoint, new ManhattanShaperOffset[1] { manhattanShaperOffset2 });
							shapers.Add(item2);
							forcedAwayJoints.Add(wireJoint);
						}
						break;
					}
					case TerminalSide.Right:
					{
						double num4 = wireJoint.X - joint.X;
						if (num4 < 7.0 && !forcedAwayJoints.Contains(wireJoint))
						{
							ManhattanShaperOffset manhattanShaperOffset4 = new ManhattanShaperOffset(new Point(7.0 - num4, 0.0), ManhattanShaperOrigin.Nub);
							ManhattanShaper item4 = new ManhattanShaper(wireJoint, new ManhattanShaperOffset[1] { manhattanShaperOffset4 });
							shapers.Add(item4);
							forcedAwayJoints.Add(wireJoint);
						}
						break;
					}
					case TerminalSide.Bottom:
					{
						double num = wireJoint.Y - joint.Y;
						if (num < 7.0 && !forcedAwayJoints.Contains(wireJoint))
						{
							ManhattanShaperOffset manhattanShaperOffset = new ManhattanShaperOffset(new Point(0.0, 7.0 - num), ManhattanShaperOrigin.Nub);
							ManhattanShaper item = new ManhattanShaper(wireJoint, new ManhattanShaperOffset[1] { manhattanShaperOffset });
							shapers.Add(item);
							forcedAwayJoints.Add(wireJoint);
						}
						break;
					}
					}
				}
				else if (segment.Orientation == SpatialOrientation.None && !forcedAwayJoints.Contains(wireJoint))
				{
					ManhattanShaperOffset manhattanShaperOffset5 = new ManhattanShaperOffset(GetOffsetForTerminalSide(connectedWireableTerminal.Side), ManhattanShaperOrigin.Nub);
					ManhattanShaper item5 = new ManhattanShaper(wireJoint, new ManhattanShaperOffset[1] { manhattanShaperOffset5 });
					shapers.Add(item5);
					forcedAwayJoints.Add(wireJoint);
				}
				else if (!forcedAwayJoints.Contains(joint))
				{
					ManhattanShaperOffset manhattanShaperOffset6 = new ManhattanShaperOffset(GetOffsetForTerminalSide(connectedWireableTerminal.Side), ManhattanShaperOrigin.Nub);
					ManhattanShaper item6 = new ManhattanShaper(joint, new ManhattanShaperOffset[1] { manhattanShaperOffset6 });
					shapers.Add(item6);
					forcedAwayJoints.Add(joint);
				}
			}
			else if (!forcedAwayJoints.Contains(joint))
			{
				ManhattanShaperOffset manhattanShaperOffset7 = new ManhattanShaperOffset(GetOffsetForTerminalSide(connectedWireableTerminal.Side), ManhattanShaperOrigin.Nub);
				ManhattanShaper item7 = new ManhattanShaper(joint, new ManhattanShaperOffset[1] { manhattanShaperOffset7 });
				shapers.Add(item7);
				forcedAwayJoints.Add(joint);
			}
		}
	}

	private static Point GetOffsetForTerminalSide(TerminalSide side)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		return side switch
		{
			TerminalSide.Right => new Point(7.0, 0.0), 
			TerminalSide.Left => new Point(-7.0, 0.0), 
			TerminalSide.Top => new Point(0.0, -7.0), 
			TerminalSide.Bottom => new Point(0.0, 7.0), 
			_ => new Point(0.0, 0.0), 
		};
	}

	private IList<DiagramPoint> PreviewRouteWireToCore(WireJoint joint, WireRouteDirections userDirections, DiagramPoint endPoint, WireRouteDirections endDirections, WireSegment endingWireSegment, Terminal endTerminal, bool isBranchingOperation, bool retainPreviousRoute)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		if (joint == null)
		{
			throw new ArgumentNullException("joint");
		}
		if (joint.Parent == null || !(joint.Parent is Wire))
		{
			throw new ArgumentException("Joint must be a child of a wire", "joint");
		}
		if (joint.Wire.Parent == null || !(joint.Wire.Parent is Diagram))
		{
			throw new ArgumentException("Joint's wire must be a child of a diagram", "joint");
		}
		if (AutoRoutingEnabled && HasRouters)
		{
			WireRouteDirections startDirections = GetJointWireStartDirection(joint, endPoint);
			if (joint.AdjacentJoints.Count == 1 && !joint.Terminating)
			{
				startDirections = GetStartDirectionFromTackedJoint(joint, endPoint);
			}
			Point point = joint.DiagramPoint.TransformTo(joint.Wire.Diagram.RootDiagram).Point;
			Point point2 = endPoint.TransformTo(joint.Wire.Diagram.RootDiagram).Point;
			WireRoutingPurpose wireRoutingPurpose = (retainPreviousRoute ? WireRoutingPurpose.PreviewTryRetainPreviousRoute : WireRoutingPurpose.Preview);
			bool forceLayout = wireRoutingPurpose == WireRoutingPurpose.CleanUp;
			WireableTerminal startTerminal = (joint.Terminating ? joint.Terminal.ConnectedWireableTerminal : null);
			return PreviewRouteWireSmart(joint.Wire, startTerminal, point, joint.DiagramPoint.Diagram, startDirections, endTerminal, point2, endPoint.Diagram, endDirections, endingWireSegment, forceLayout, wireRoutingPurpose, userDirections, isBranchingOperation);
		}
		return PreviewRouteWireDumb(joint, userDirections, endPoint, endDirections);
	}

	private WireRouteDirections GetStartDirectionFromTackedJoint(WireJoint tackedJoint, DiagramPoint point)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		Point point2 = point.TransformTo(tackedJoint.Wire.Diagram).Point;
		bool flag = Math.Abs(point2.X - tackedJoint.X) < 0.0001;
		bool flag2 = Math.Abs(point2.Y - tackedJoint.Y) < 0.0001;
		if (_lastTackedJoint != tackedJoint)
		{
			_lastTackedJoint = tackedJoint;
			Point point3 = tackedJoint.Point;
			_lastTackedDirection = ((point3.X == tackedJoint.AdjacentJoints.First().X) ? WireRouteDirections.Horizontal : WireRouteDirections.Vertical);
		}
		if (flag && flag2)
		{
			_lastTackedDirection = WireRouteDirections.Any;
		}
		else if (_lastTackedDirection == WireRouteDirections.Any)
		{
			if (flag && !flag2)
			{
				_lastTackedDirection = WireRouteDirections.Vertical;
			}
			else if (!flag && flag2)
			{
				_lastTackedDirection = WireRouteDirections.Horizontal;
			}
			else if (!flag && !flag2)
			{
				Point point4 = tackedJoint.Point;
				_lastTackedDirection = ((point4.X == tackedJoint.AdjacentJoints.First().X) ? WireRouteDirections.Horizontal : WireRouteDirections.Vertical);
			}
		}
		return _lastTackedDirection;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "userDirections", Justification = "TODO")]
	private IList<DiagramPoint> PreviewRouteWireDumb(WireJoint joint, WireRouteDirections userDirections, DiagramPoint point, WireRouteDirections endDirections)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		Point point2 = point.TransformTo(joint.Wire.Diagram).Point;
		double num = point2.X - joint.X;
		double num2 = point2.Y - joint.Y;
		if (WireJoint.JointEqual(num, 0.0) && WireJoint.JointEqual(num2, 0.0))
		{
			return new List<DiagramPoint>();
		}
		Size snapToGridSize = SnapToGridSize;
		double num3 = snapToGridSize.Width * InferredJointScaling;
		Size snapToGridSize2 = SnapToGridSize;
		Size val = new Size(num3, snapToGridSize2.Height * InferredJointScaling);
		Size val2 = val;
		WireRouteDirections jointWireStartDirection = GetJointWireStartDirection(joint, point);
		WireRouteDirections wireRouteDirections = SelectSingleDirection(jointWireStartDirection, num, num2, WireRouteDirections.None);
		WireRouteDirections wireRouteDirections2 = WireRouteDirections.None;
		if (endDirections != WireRouteDirections.Any && endDirections != WireRouteDirections.None)
		{
			wireRouteDirections2 = SelectSingleDirection(endDirections, 0.0 - num, 0.0 - num2, wireRouteDirections);
		}
		else
		{
			wireRouteDirections2 = ((!WireJoint.JointEqual(num, 0.0) && !WireJoint.JointEqual(num2, 0.0)) ? SelectSingleDirection(GetOtherDirections(wireRouteDirections) & ~GetOppositeDirection(wireRouteDirections), 0.0 - num, 0.0 - num2, wireRouteDirections) : GetOppositeDirection(wireRouteDirections));
		}
		if ((WireJoint.JointEqual(num, 0.0) || WireJoint.JointEqual(num2, 0.0)) && AreSameOrientation(wireRouteDirections, wireRouteDirections2))
		{
			DirectedDiagramPoint directedDiagramPoint = new DirectedDiagramPoint();
			directedDiagramPoint.Point = point;
			directedDiagramPoint.Direction = wireRouteDirections2;
			DirectedDiagramPoint directedDiagramPoint2 = directedDiagramPoint;
			DirectedDiagramPoint directedDiagramPoint3 = new DirectedDiagramPoint();
			directedDiagramPoint3.Point = joint.DiagramPoint;
			directedDiagramPoint3.Direction = wireRouteDirections;
			DirectedDiagramPoint directedDiagramPoint4 = directedDiagramPoint3;
			if (AreComplimentaryPoints(directedDiagramPoint4, directedDiagramPoint2))
			{
				if (joint.AdjacentJoints.Count == 1)
				{
					if (WireJoint.JointEqual(joint.AdjacentJoints[0].X, joint.X) && WireJoint.JointEqual(num, 0.0))
					{
						return new List<DiagramPoint>();
					}
					if (WireJoint.JointEqual(joint.AdjacentJoints[0].Y, joint.Y) && WireJoint.JointEqual(num2, 0.0))
					{
						return new List<DiagramPoint>();
					}
				}
				return new List<DiagramPoint>(new DiagramPoint[1] { point });
			}
			Queue<DirectedDiagramPoint> queue = new Queue<DirectedDiagramPoint>();
			Stack<DirectedDiagramPoint> stack = new Stack<DirectedDiagramPoint>();
			if (WireJoint.JointEqual(num, 0.0))
			{
				stack.Push(directedDiagramPoint2);
				directedDiagramPoint2 = GetNextDirectedDiagramPoint(directedDiagramPoint2, WireRouteDirections.East, val2);
				stack.Push(directedDiagramPoint2);
				directedDiagramPoint4 = GetNextDirectedDiagramPoint(directedDiagramPoint4, WireRouteDirections.East, val2);
				queue.Enqueue(directedDiagramPoint4);
				directedDiagramPoint4 = GetNextDirectedDiagramPoint(directedDiagramPoint4, WireRouteDirections.East, val2);
				queue.Enqueue(directedDiagramPoint4);
				directedDiagramPoint2 = GetNextDirectedDiagramPoint(directedDiagramPoint2, WireRouteDirections.East, val2);
				stack.Push(directedDiagramPoint2);
			}
			else
			{
				stack.Push(directedDiagramPoint2);
				directedDiagramPoint2 = GetNextDirectedDiagramPoint(directedDiagramPoint2, WireRouteDirections.North, val2);
				stack.Push(directedDiagramPoint2);
				directedDiagramPoint4 = GetNextDirectedDiagramPoint(directedDiagramPoint4, WireRouteDirections.North, val2);
				queue.Enqueue(directedDiagramPoint4);
				directedDiagramPoint4 = GetNextDirectedDiagramPoint(directedDiagramPoint4, WireRouteDirections.North, val2);
				queue.Enqueue(directedDiagramPoint4);
				directedDiagramPoint2 = GetNextDirectedDiagramPoint(directedDiagramPoint2, WireRouteDirections.North, val2);
				stack.Push(directedDiagramPoint2);
			}
			return (from directedPoint in queue.Concat(stack)
				select directedPoint.Point).ToList();
		}
		val2 = AdjustWireGridSize(num, num2, val2);
		Stack<DirectedDiagramPoint> stack2 = new Stack<DirectedDiagramPoint>();
		DirectedDiagramPoint directedDiagramPoint5 = new DirectedDiagramPoint();
		directedDiagramPoint5.Point = point;
		directedDiagramPoint5.Direction = wireRouteDirections2;
		DirectedDiagramPoint directedDiagramPoint6 = directedDiagramPoint5;
		stack2.Push(directedDiagramPoint6);
		Queue<DirectedDiagramPoint> queue2 = new Queue<DirectedDiagramPoint>();
		DirectedDiagramPoint directedDiagramPoint7 = new DirectedDiagramPoint();
		directedDiagramPoint7.Point = joint.DiagramPoint;
		directedDiagramPoint7.Direction = wireRouteDirections;
		DirectedDiagramPoint directedDiagramPoint8 = directedDiagramPoint7;
		int num4 = 0;
		bool flag = false;
		WireRouteDirections previousEnd = wireRouteDirections;
		WireRouteDirections previousEnd2 = wireRouteDirections2;
		while (!AreIntersectingPoints(directedDiagramPoint8, directedDiagramPoint6))
		{
			if (flag)
			{
				WireRouteDirections start = GetOtherDirections(GetOppositeDirection(directedDiagramPoint8.Direction)) & ~directedDiagramPoint8.Direction;
				WireRouteDirections nextDirection = SelectSingleDirection(start, num, num2, previousEnd2);
				previousEnd = directedDiagramPoint8.Direction;
				directedDiagramPoint8 = GetNextDirectedDiagramPoint(directedDiagramPoint8, nextDirection, val2);
				queue2.Enqueue(directedDiagramPoint8);
				flag = false;
			}
			else
			{
				WireRouteDirections start2 = GetOtherDirections(GetOppositeDirection(directedDiagramPoint6.Direction)) & ~directedDiagramPoint6.Direction;
				WireRouteDirections nextDirection2 = SelectSingleDirection(start2, 0.0 - num, 0.0 - num2, previousEnd);
				previousEnd2 = directedDiagramPoint6.Direction;
				directedDiagramPoint6 = GetNextDirectedDiagramPoint(directedDiagramPoint6, nextDirection2, val2);
				stack2.Push(directedDiagramPoint6);
				flag = true;
			}
			DiagramPoint diagramPoint = directedDiagramPoint6.Point.TransformTo(directedDiagramPoint8.Point.Diagram);
			Point point3 = diagramPoint.Point;
			double x = point3.X;
			Point point4 = directedDiagramPoint8.Point.Point;
			num = x - point4.X;
			Point point5 = diagramPoint.Point;
			double y = point5.Y;
			Point point6 = directedDiagramPoint8.Point.Point;
			num2 = y - point6.Y;
			val2 = AdjustWireGridSize(num, num2, val2);
			num4++;
		}
		switch (directedDiagramPoint8.Direction)
		{
		case WireRouteDirections.North:
		case WireRouteDirections.South:
		{
			DirectedDiagramPoint directedDiagramPoint11 = new DirectedDiagramPoint();
			Diagram diagram2 = directedDiagramPoint8.Point.Diagram;
			Point point9 = directedDiagramPoint8.Point.Point;
			double x3 = point9.X;
			Point point10 = directedDiagramPoint6.Point.TransformTo(directedDiagramPoint8.Point.Diagram).Point;
			directedDiagramPoint11.Point = new DiagramPoint(diagram2, new Point(x3, point10.Y));
			DirectedDiagramPoint directedDiagramPoint10 = directedDiagramPoint11;
			if (directedDiagramPoint10.Point != joint.DiagramPoint)
			{
				queue2.Enqueue(directedDiagramPoint10);
			}
			break;
		}
		case WireRouteDirections.East:
		case WireRouteDirections.West:
		{
			DirectedDiagramPoint directedDiagramPoint9 = new DirectedDiagramPoint();
			Diagram diagram = directedDiagramPoint8.Point.Diagram;
			Point point7 = directedDiagramPoint6.Point.TransformTo(directedDiagramPoint8.Point.Diagram).Point;
			double x2 = point7.X;
			Point point8 = directedDiagramPoint8.Point.Point;
			directedDiagramPoint9.Point = new DiagramPoint(diagram, new Point(x2, point8.Y));
			DirectedDiagramPoint directedDiagramPoint10 = directedDiagramPoint9;
			if (directedDiagramPoint10.Point != joint.DiagramPoint)
			{
				queue2.Enqueue(directedDiagramPoint10);
			}
			break;
		}
		}
		return (from directedPoint in queue2.Concat(stack2)
			select directedPoint.Point).ToList();
	}

	private static Size AdjustWireGridSize(double dx, double dy, Size wireGridSize)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		double num = double.NaN;
		if (WireJoint.JointEqual(dx, 0.0))
		{
			num = Math.Abs(dy);
		}
		else
		{
			num = ((!WireJoint.JointEqual(dy, 0.0)) ? Math.Min(Math.Abs(dx), Math.Abs(dy)) : Math.Abs(dx));
		}
		wireGridSize.Width = Math.Min(num, wireGridSize.Width);
		wireGridSize.Height = Math.Min(num, wireGridSize.Height);
		return wireGridSize;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool AreSameOrientation(WireRouteDirections start, WireRouteDirections end)
	{
		if ((start == WireRouteDirections.East && end == WireRouteDirections.West) || (start == WireRouteDirections.West && end == WireRouteDirections.East) || (start == WireRouteDirections.East && end == WireRouteDirections.East) || (start == WireRouteDirections.West && end == WireRouteDirections.West))
		{
			return true;
		}
		if ((start == WireRouteDirections.South && end == WireRouteDirections.North) || (start == WireRouteDirections.North && end == WireRouteDirections.South) || (start == WireRouteDirections.North && end == WireRouteDirections.North) || (start == WireRouteDirections.South && end == WireRouteDirections.South))
		{
			return true;
		}
		return false;
	}

	public static WireRouteDirections GetOppositeDirection(WireRouteDirections dir)
	{
		if ((dir & WireRouteDirections.East) == WireRouteDirections.East)
		{
			return WireRouteDirections.West;
		}
		if ((dir & WireRouteDirections.West) == WireRouteDirections.West)
		{
			return WireRouteDirections.East;
		}
		if ((dir & WireRouteDirections.North) == WireRouteDirections.North)
		{
			return WireRouteDirections.South;
		}
		if ((dir & WireRouteDirections.South) == WireRouteDirections.South)
		{
			return WireRouteDirections.North;
		}
		return WireRouteDirections.None;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private WireRouteDirections GetOtherDirections(WireRouteDirections dir)
	{
		if ((dir & WireRouteDirections.East) == WireRouteDirections.East)
		{
			return WireRouteDirections.Vertical | WireRouteDirections.West;
		}
		if ((dir & WireRouteDirections.West) == WireRouteDirections.West)
		{
			return WireRouteDirections.Vertical | WireRouteDirections.East;
		}
		if ((dir & WireRouteDirections.North) == WireRouteDirections.North)
		{
			return WireRouteDirections.Horizontal | WireRouteDirections.South;
		}
		if ((dir & WireRouteDirections.South) == WireRouteDirections.South)
		{
			return WireRouteDirections.Horizontal | WireRouteDirections.North;
		}
		return WireRouteDirections.None;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool AreComplimentaryPoints(DirectedDiagramPoint start, DirectedDiagramPoint end)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		if (AreComplimentaryDirections(start.Direction, end.Direction))
		{
			DiagramPoint diagramPoint = end.Point.TransformTo(start.Point.Diagram);
			switch (start.Direction)
			{
			case WireRouteDirections.North:
			{
				Point point7 = start.Point.Point;
				double y2 = point7.Y;
				Point point8 = diagramPoint.Point;
				return y2 >= point8.Y;
			}
			case WireRouteDirections.South:
			{
				Point point5 = start.Point.Point;
				double y = point5.Y;
				Point point6 = diagramPoint.Point;
				return y <= point6.Y;
			}
			case WireRouteDirections.East:
			{
				Point point3 = start.Point.Point;
				double x2 = point3.X;
				Point point4 = diagramPoint.Point;
				return x2 <= point4.X;
			}
			case WireRouteDirections.West:
			{
				Point point = start.Point.Point;
				double x = point.X;
				Point point2 = diagramPoint.Point;
				return x >= point2.X;
			}
			}
		}
		return false;
	}

	public static bool AreIntersectingPoints(DirectedDiagramPoint start, DirectedDiagramPoint end)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		start.VerifyArgumentIsNotNull("start");
		end.VerifyArgumentIsNotNull("end");
		if (AreOrthogonalDirections(start.Direction, end.Direction))
		{
			DiagramPoint diagramPoint = end.Point.TransformTo(start.Point.Diagram);
			switch (start.Direction)
			{
			case WireRouteDirections.South:
			{
				Point point19 = start.Point.Point;
				double y6 = point19.Y;
				Point point20 = diagramPoint.Point;
				if (y6 <= point20.Y)
				{
					switch (end.Direction)
					{
					case WireRouteDirections.East:
					{
						Point point23 = start.Point.Point;
						double x6 = point23.X;
						Point point24 = diagramPoint.Point;
						return x6 >= point24.X;
					}
					case WireRouteDirections.West:
					{
						Point point21 = start.Point.Point;
						double x5 = point21.X;
						Point point22 = diagramPoint.Point;
						return x5 <= point22.X;
					}
					}
				}
				break;
			}
			case WireRouteDirections.North:
			{
				Point point7 = start.Point.Point;
				double y3 = point7.Y;
				Point point8 = diagramPoint.Point;
				if (y3 >= point8.Y)
				{
					switch (end.Direction)
					{
					case WireRouteDirections.East:
					{
						Point point11 = start.Point.Point;
						double x3 = point11.X;
						Point point12 = diagramPoint.Point;
						return x3 >= point12.X;
					}
					case WireRouteDirections.West:
					{
						Point point9 = start.Point.Point;
						double x2 = point9.X;
						Point point10 = diagramPoint.Point;
						return x2 <= point10.X;
					}
					}
				}
				break;
			}
			case WireRouteDirections.East:
			{
				Point point13 = start.Point.Point;
				double x4 = point13.X;
				Point point14 = diagramPoint.Point;
				if (x4 <= point14.X)
				{
					switch (end.Direction)
					{
					case WireRouteDirections.North:
					{
						Point point17 = start.Point.Point;
						double y5 = point17.Y;
						Point point18 = diagramPoint.Point;
						return y5 <= point18.Y;
					}
					case WireRouteDirections.South:
					{
						Point point15 = start.Point.Point;
						double y4 = point15.Y;
						Point point16 = diagramPoint.Point;
						return y4 >= point16.Y;
					}
					}
				}
				break;
			}
			case WireRouteDirections.West:
			{
				Point point = start.Point.Point;
				double x = point.X;
				Point point2 = diagramPoint.Point;
				if (x >= point2.X)
				{
					switch (end.Direction)
					{
					case WireRouteDirections.North:
					{
						Point point5 = start.Point.Point;
						double y2 = point5.Y;
						Point point6 = diagramPoint.Point;
						return y2 <= point6.Y;
					}
					case WireRouteDirections.South:
					{
						Point point3 = start.Point.Point;
						double y = point3.Y;
						Point point4 = diagramPoint.Point;
						return y >= point4.Y;
					}
					}
				}
				break;
			}
			}
		}
		return false;
	}

	public static bool AreOrthogonalDirections(WireRouteDirections start, WireRouteDirections end)
	{
		if ((start & WireRouteDirections.Horizontal) != 0 && (end & WireRouteDirections.Vertical) != 0)
		{
			return true;
		}
		if ((start & WireRouteDirections.Vertical) != 0 && (end & WireRouteDirections.Horizontal) != 0)
		{
			return true;
		}
		return false;
	}

	public static DirectedDiagramPoint GetNextDirectedDiagramPoint(DirectedDiagramPoint currentPoint, WireRouteDirections nextDirection, Size offset)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		currentPoint.VerifyArgumentIsNotNull("currentPoint");
		DiagramPoint point = new DiagramPoint(currentPoint.Point.Diagram, OffsetPoint(currentPoint.Point.Point, currentPoint.Direction, offset));
		DirectedDiagramPoint directedDiagramPoint = new DirectedDiagramPoint();
		directedDiagramPoint.Point = point;
		directedDiagramPoint.Direction = nextDirection;
		return directedDiagramPoint;
	}

	public static Point OffsetPoint(Point point, WireRouteDirections dir, Size offset)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return dir switch
		{
			WireRouteDirections.North => new Point(point.X, point.Y - offset.Height), 
			WireRouteDirections.South => new Point(point.X, point.Y + offset.Height), 
			WireRouteDirections.East => new Point(point.X + offset.Width, point.Y), 
			WireRouteDirections.West => new Point(point.X - offset.Width, point.Y), 
			_ => point, 
		};
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dy", Justification = "TODO")]
	public static WireRouteDirections SelectSingleDirection(WireRouteDirections start, double dx, double dy, WireRouteDirections previousEnd)
	{
		if (HasSingleDirection(start))
		{
			return start;
		}
		if (start == WireRouteDirections.None)
		{
			if ((WireJoint.JointEqual(dx, 0.0) || WireJoint.JointEqual(dy, 0.0)) && previousEnd != WireRouteDirections.None)
			{
				return previousEnd;
			}
			return GetSingleMovementDirection(dx, dy);
		}
		WireRouteDirections wireRouteDirections = start & GetPointDirections(dx, dy);
		if (HasSingleDirection(wireRouteDirections))
		{
			return wireRouteDirections;
		}
		wireRouteDirections = start & GetSingleMovementDirection(dx, dy);
		if (HasSingleDirection(wireRouteDirections))
		{
			return wireRouteDirections;
		}
		wireRouteDirections = ((!WireJoint.JointEqual(dx, 0.0) && !WireJoint.JointEqual(dy, 0.0)) ? (start & GetSingleMovementDirection(0.0 - dx, 0.0 - dy)) : (start & previousEnd));
		if (HasSingleDirection(wireRouteDirections))
		{
			return wireRouteDirections;
		}
		return SelectSingleDirection(start);
	}

	public static WireRouteDirections SelectSingleDirection(WireRouteDirections desired)
	{
		if (HasDirection(desired, WireRouteDirections.East))
		{
			return WireRouteDirections.East;
		}
		if (HasDirection(desired, WireRouteDirections.South))
		{
			return WireRouteDirections.South;
		}
		if (HasDirection(desired, WireRouteDirections.North))
		{
			return WireRouteDirections.North;
		}
		if (HasDirection(desired, WireRouteDirections.West))
		{
			return WireRouteDirections.West;
		}
		return WireRouteDirections.East;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dy", Justification = "TODO")]
	public static WireRouteDirections GetSingleMovementDirection(double dx, double dy)
	{
		if (WireJoint.JointEqual(dx, 0.0) && WireJoint.JointEqual(dy, 0.0))
		{
			return WireRouteDirections.None;
		}
		if (Math.Abs(dx) >= Math.Abs(dy))
		{
			if (dx > 0.0)
			{
				return WireRouteDirections.East;
			}
			return WireRouteDirections.West;
		}
		if (dy > 0.0)
		{
			return WireRouteDirections.South;
		}
		return WireRouteDirections.North;
	}

	public static bool AreComplimentaryDirections(WireRouteDirections start, WireRouteDirections end)
	{
		if ((HasDirection(end, WireRouteDirections.North) && HasDirection(start, WireRouteDirections.South)) || (HasDirection(start, WireRouteDirections.North) && HasDirection(end, WireRouteDirections.South)))
		{
			return true;
		}
		if ((HasDirection(end, WireRouteDirections.East) && HasDirection(start, WireRouteDirections.West)) || (HasDirection(start, WireRouteDirections.East) && HasDirection(end, WireRouteDirections.West)))
		{
			return true;
		}
		return false;
	}

	public static bool HasDirection(WireRouteDirections set, WireRouteDirections single)
	{
		return (set & single) == single;
	}

	public static bool HasOnlyDirection(WireRouteDirections set, WireRouteDirections single)
	{
		return (set | single) == single;
	}

	public static bool HasSingleDirection(WireRouteDirections directions)
	{
		if (directions == WireRouteDirections.None)
		{
			return false;
		}
		if (HasOnlyDirection(directions, WireRouteDirections.East) || HasOnlyDirection(directions, WireRouteDirections.West) || HasOnlyDirection(directions, WireRouteDirections.South) || HasOnlyDirection(directions, WireRouteDirections.North))
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool GetDistanceBetweenSegmentAndPoint(WireSegment segment, DiagramPoint p, out double distance)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		distance = double.NaN;
		Point point = p.TransformTo(segment.Wire.Diagram).Point;
		switch (segment.Orientation)
		{
		case SpatialOrientation.Horizontal:
			if (point.X >= segment.Left && point.X <= segment.Right)
			{
				distance = Math.Abs(point.Y - segment.Top);
				return true;
			}
			break;
		case SpatialOrientation.Vertical:
			if (point.Y >= segment.Top && point.Y <= segment.Bottom)
			{
				distance = Math.Abs(point.X - segment.Left);
				return true;
			}
			break;
		}
		return false;
	}

	public static WireRouteDirections GetJointWireStartDirection(WireJoint joint, DiagramPoint point)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		joint.VerifyArgumentIsNotNull("joint");
		Point point2 = point.TransformTo(joint.Wire.Diagram).Point;
		double dx = point2.X - joint.X;
		double dy = point2.Y - joint.Y;
		WireRouteDirections result = GetPointDirections(dx, dy);
		if (joint.Terminating && joint.Terminal.Connected)
		{
			result = GetTerminalWireDirections(joint.Terminal.ConnectedWireableTerminal);
		}
		else
		{
			WireRouteDirections jointWireDirections = GetJointWireDirections(joint);
			if (jointWireDirections != WireRouteDirections.None)
			{
				result = jointWireDirections;
			}
		}
		return result;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dy", Justification = "TODO")]
	public static WireRouteDirections GetPointDirections(double dx, double dy)
	{
		if (WireJoint.JointEqual(dx, 0.0))
		{
			if (!(dy > 0.0))
			{
				return WireRouteDirections.North;
			}
			return WireRouteDirections.South;
		}
		if (WireJoint.JointEqual(dy, 0.0))
		{
			if (!(dx > 0.0))
			{
				return WireRouteDirections.West;
			}
			return WireRouteDirections.East;
		}
		return (WireRouteDirections)(((dx > 0.0) ? 4 : 8) | ((!(dy > 0.0)) ? 1 : 2));
	}

	public static WireRouteDirections GetTerminalWireDirections(WireableTerminal terminal)
	{
		terminal.VerifyValueIsNotNull("terminal");
		return terminal.Side switch
		{
			TerminalSide.Right => WireRouteDirections.East, 
			TerminalSide.Left => WireRouteDirections.West, 
			TerminalSide.Top => WireRouteDirections.North, 
			TerminalSide.Bottom => WireRouteDirections.South, 
			_ => WireRouteDirections.None, 
		};
	}

	public static WireRouteDirections GetJointWireDirections(WireJoint joint)
	{
		joint.VerifyArgumentIsNotNull("joint");
		if (joint.AdjacentJoints.Count == 1)
		{
			double dx = joint.X - joint.AdjacentJoints[0].X;
			double dy = joint.Y - joint.AdjacentJoints[0].Y;
			return GetPointDirections(dx, dy);
		}
		WireRouteDirections wireRouteDirections = WireRouteDirections.Any;
		foreach (WireJoint adjacentJoint in joint.AdjacentJoints)
		{
			if (WireJoint.JointEqual(adjacentJoint.Y, joint.Y) && adjacentJoint.X > joint.X)
			{
				wireRouteDirections &= ~WireRouteDirections.East;
			}
			else if (WireJoint.JointEqual(adjacentJoint.Y, joint.Y) && adjacentJoint.X < joint.X)
			{
				wireRouteDirections &= ~WireRouteDirections.West;
			}
			if (WireJoint.JointEqual(adjacentJoint.X, joint.X) && adjacentJoint.Y > joint.Y)
			{
				wireRouteDirections &= ~WireRouteDirections.South;
			}
			else if (WireJoint.JointEqual(adjacentJoint.X, joint.X) && adjacentJoint.Y < joint.Y)
			{
				wireRouteDirections &= ~WireRouteDirections.North;
			}
		}
		return wireRouteDirections;
	}

	private void LayoutBranches(Wire wire, WireTerminal inputTerminal, IList<WireTerminal> outputTerminals)
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		if (!inputTerminal.Connected)
		{
			return;
		}
		WireableTerminal connectedWireableTerminal = inputTerminal.ConnectedWireableTerminal;
		bool isBranchingOperation = false;
		foreach (WireTerminal outputTerminal in outputTerminals)
		{
			if (outputTerminal.Joint.AdjacentJoints.Count > 0)
			{
				outputTerminal.Joint.Disconnect();
			}
			WireableTerminal connectedWireableTerminal2 = outputTerminal.ConnectedWireableTerminal;
			IList<DiagramPoint> list = PreviewRouteBranch(wire, connectedWireableTerminal, connectedWireableTerminal2, isBranchingOperation);
			isBranchingOperation = true;
			WireJoint wireJoint = inputTerminal.Joint;
			foreach (WireJoint joint in wire.Joints)
			{
				if (joint.DiagramPoint == list[0])
				{
					wireJoint = joint;
					list.RemoveAt(0);
					break;
				}
			}
			WireJoint wireJoint2 = wireJoint;
			bool flag = false;
			do
			{
				flag = false;
				foreach (WireJoint adjacentJoint in wireJoint2.AdjacentJoints)
				{
					if (list.Count > 0 && adjacentJoint.DiagramPoint == list[0])
					{
						wireJoint2 = adjacentJoint;
						list.RemoveAt(0);
						flag = true;
						break;
					}
				}
			}
			while (flag);
			wireJoint = wireJoint2;
			foreach (DiagramPoint item in list)
			{
				if (wireJoint.DiagramPoint != item)
				{
					wireJoint = wire.Joints.AddNew(item.Point, wireJoint);
				}
			}
			if (wireJoint.Point == outputTerminal.Joint.Point && !wireJoint.Terminating)
			{
				WireJoint wireJoint3 = wireJoint;
				wireJoint = wireJoint.AdjacentJoints[0];
				wireJoint3.Disconnect();
				wireJoint3.Delete();
			}
			wireJoint.Connect(outputTerminal.Joint);
		}
		SimplifyWire(wire, null, WireOverlapHandling.Collapse, WireDanglingEndHandling.Clip);
	}

	private IList<DiagramPoint> PreviewRouteBranch(Wire wire, WireableTerminal startTerminal, WireableTerminal endTerminal, bool isBranchingOperation)
	{
		return PreviewRouteWire(wire, startTerminal.HotspotDiagramPoint, endTerminal.HotspotDiagramPoint, GetTerminalWireDirections(startTerminal), GetTerminalWireDirections(endTerminal), startTerminal, endTerminal, WireRoutingPurpose.CleanUp, WireRouteDirections.None, null, isBranchingOperation);
	}

	private IList<DiagramPoint> PreviewRouteWireSmart(Wire wire, Terminal startTerminal, Point startPoint, Diagram startDiagram, WireRouteDirections startDirections, Terminal endTerminal, Point endPoint, Diagram endDiagram, WireRouteDirections endDirections, WireSegment endingWireSegment, bool forceLayout, WireRoutingPurpose purpose, WireRouteDirections userDirections, bool isBranchingOperation)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		IWireAutoRouter defaultRouter = GetDefaultRouter();
		defaultRouter.InitializeRouter(wire, endingWireSegment, startPoint, startTerminal, startDiagram, startDirections, endPoint, endTerminal, endDiagram, endDirections, this, forceLayout, purpose, userDirections, isBranchingOperation);
		IList<Point> points = defaultRouter.RouteWire();
		IList<DiagramPoint> list = ConverRootPointsToDiagramPoints(points, startDiagram);
		CheckPreviewRoutePoints(list);
		return list;
	}

	private static void CheckPreviewRoutePoints(IList<DiagramPoint> newJointPoints)
	{
		for (int i = 1; i < newJointPoints.Count; i++)
		{
			newJointPoints[i].TransformTo(newJointPoints[i - 1].Diagram);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private IList<Point> PreviewRouteWireReallySimple(Point startPosition, Point endPosition, WireRouteDirections orientation, bool split)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		list.Add(startPosition);
		if (!split)
		{
			if ((orientation & WireRouteDirections.East) > WireRouteDirections.None || (orientation & WireRouteDirections.West) > WireRouteDirections.None)
			{
				list.Add(new Point(endPosition.X, startPosition.Y));
			}
			else
			{
				list.Add(new Point(startPosition.X, endPosition.Y));
			}
		}
		else
		{
			Point item = new Point((startPosition.X + endPosition.X) / 2.0, startPosition.Y);
			Point item2 = new Point(item.X, endPosition.Y);
			list.Add(item);
			list.Add(item2);
		}
		list.Add(endPosition);
		return list;
	}

	private static IList<DiagramPoint> ConverRootPointsToDiagramPoints(IList<Point> points, Diagram diagram)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		List<DiagramPoint> list = new List<DiagramPoint>();
		Point val = diagram.RootDiagram.TransformPoint(default, diagram);
		for (int i = 0; i < points.Count; i++)
		{
			Point p = points[i];
			p.X += val.X;
			p.Y += val.Y;
			list.Add(new DiagramPoint(diagram, p));
		}
		return list;
	}

	private static bool PassesThroughHorizontally(Diagram diagram, Point point1, Point point2)
	{
		double x = point1.X;
		double x2 = point2.X;
		if (point1.X > point2.X)
		{
			x = point2.X;
			x2 = point1.X;
		}
		if (x < 0.0)
		{
			return x2 > diagram.Width;
		}
		return false;
	}

	private static bool PassesThroughVertically(Diagram diagram, Point point1, Point point2)
	{
		double y = point1.Y;
		double y2 = point2.Y;
		if (point1.Y > point2.Y)
		{
			y = point2.Y;
			y2 = point1.Y;
		}
		if (y < 0.0)
		{
			return y2 > diagram.Height;
		}
		return false;
	}

	public void OnImportsSatisfied()
	{
		if (HasRouters)
		{
			Routers.Sort((Lazy<IWireAutoRouter, IWiringMetadata> first, Lazy<IWireAutoRouter, IWiringMetadata> second) => first.Metadata.ComponentOrder - second.Metadata.ComponentOrder);
			_defaultRouter = Routers.Last().Value;
		}
		else
		{
			_defaultRouter = null;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public virtual IWireAutoRouter GetDefaultRouter()
	{
		return _defaultRouter;
	}
}
