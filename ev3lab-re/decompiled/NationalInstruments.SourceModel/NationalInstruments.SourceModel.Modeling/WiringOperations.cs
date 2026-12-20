using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public static class WiringOperations
{
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public static void ShapeWires(IEnumerable<BoundsChange<IWireShapingElement>> shapingElementChanges)
	{
		IEnumerable<Tuple<IWireShapingElement, Wire>> source = shapingElementChanges.SelectMany((BoundsChange<IWireShapingElement> c) => c.TargetElement.EffectedJoints.Select((WireJoint j) => Tuple.Create(c.TargetElement, j.Wire)));
		IEnumerable<IGrouping<Wire, Tuple<IWireShapingElement, Wire>>> enumerable = from j in source
			group j by j.Item2;
		foreach (IGrouping<Wire, Tuple<IWireShapingElement, Wire>> item in enumerable)
		{
			if (item.Key != null && item.Key.Parent != null)
			{
				item.Key.Shape(item.Select((Tuple<IWireShapingElement, Wire> j) => j.Item1), simplifyWire: true);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public static void ParentWires(IEnumerable<ParentChildChange<Node, Diagram>> nodeParentChanges, IEnumerable<ParentChildChange<Wire, Diagram>> wireParentChanges)
	{
		List<Node> list = nodeParentChanges.Select((ParentChildChange<Node, Diagram> c) => c.Child).ToList();
		List<Wire> list2 = wireParentChanges.Select((ParentChildChange<Wire, Diagram> c) => c.Child).ToList();
		IEnumerable<Wire> wires = list.GetWires();
		Diagram diagram = list.Select((Node n) => n.Diagram).Distinct().First();
		List<Wire> list3 = list.GetIntraWires().ToList();
		List<Wire> first = wires.Except(list3).ToList();
		ParentInterWires(diagram, first.Except(list2));
		ParentIntraWires(diagram, list3.Except(list2));
		OffsetWires(list2);
	}

	private static void ParentInterWires(Diagram newDiagram, IEnumerable<Wire> interWires)
	{
		foreach (Wire interWire in interWires)
		{
			DiagramPath diagramPath = new DiagramPath(interWire.Diagram, newDiagram);
			bool noTunnelsToBeCreated = interWire.GetWiringBehavior().NoTunnelsToBeCreated;
			if (!noTunnelsToBeCreated)
			{
				interWire.Shape(interWire.ConnectedWireables.OfType<IWireShapingElement>(), simplifyWire: false);
			}
			List<WireJoint> first = interWire.WireTerminals.Select((WireTerminal t) => t.Joint).ToList();
			List<WireJoint> jointsNotConnectedToTerminalsInDiagram = GetJointsNotConnectedToTerminalsInDiagram(newDiagram, interWire);
			List<WireJoint> list = first.Except(jointsNotConnectedToTerminalsInDiagram).ToList();
			if (jointsNotConnectedToTerminalsInDiagram.Count == 0)
			{
				if (!newDiagram.Wires.Contains(interWire))
				{
					newDiagram.Wires.Add(interWire);
					OffsetWire(interWire);
				}
				continue;
			}
			List<WiringRange> list2 = new List<WiringRange>();
			bool flag = false;
			if (noTunnelsToBeCreated)
			{
				DisconnectTunnelCreatingBranches(newDiagram, list, interWire);
			}
			else
			{
				WiringRange wiringRange = MakeWiringRange(newDiagram, interWire, jointsNotConnectedToTerminalsInDiagram, list);
				flag = TryDeleteTunnels(wiringRange, diagramPath);
				list2.Add(wiringRange);
			}
			foreach (WiringRange item in list2)
			{
				List<DiagramPoint> jointPoints = DeleteDanglingJoints(item);
				if (!flag)
				{
					PreventJointHiding(newDiagram, item);
				}
				WireBetweenRange(item, diagramPath, jointPoints);
			}
		}
	}

	private static void DisconnectTunnelCreatingBranches(Diagram newDiagram, List<WireJoint> jointsInNewParent, Wire wire)
	{
		List<WireSegment> list = new List<WireSegment>();
		List<WireSegment> list2 = new List<WireSegment>();
		bool flag = false;
		foreach (WireJoint joint in jointsInNewParent)
		{
			list.Clear();
			list.AddRange(joint.GetSegments());
			foreach (WireSegment item in list)
			{
				IList<WireSegment> branchWithSegment = wire.GetBranchWithSegment(item);
				if (branchWithSegment.Any((WireSegment s) => (s.FirstJoint != joint && jointsInNewParent.Contains(s.FirstJoint)) || (s.SecondJoint != joint && jointsInNewParent.Contains(s.SecondJoint))))
				{
					flag = true;
				}
				else
				{
					list2.AddRange(branchWithSegment);
				}
			}
		}
		IList<Wire> source = wire.DeleteSegments(list2.ToList(), wire.GetWiringBehavior());
		if (flag)
		{
			Wire wire2 = source.First();
			newDiagram.Wires.Add(wire2);
			OffsetWire(wire2);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private static WiringRange MakeWiringRange(Diagram newDiagram, Wire wire, List<WireJoint> jointsInOldDiagram, List<WireJoint> jointsInNewDiagram)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		WiringRange wiringRange = new WiringRange();
		if (jointsInNewDiagram.Count > 1)
		{
			WireJoint commonJointInOldParent = wire.GetCommonBranchJoint(jointsInOldDiagram);
			WireJoint commonJointInNewParent = wire.GetCommonBranchJoint(jointsInNewDiagram);
			if (commonJointInOldParent == commonJointInNewParent && commonJointInNewParent.Terminating)
			{
				WireJoint wireJoint = wire.MakeJoint(commonJointInOldParent.Point);
				List<WireJoint> list = commonJointInOldParent.AdjacentJoints.ToList();
				wireJoint.Connect(commonJointInOldParent);
				foreach (WireJoint item in list)
				{
					commonJointInOldParent.Disconnect(item);
					wireJoint.Connect(item);
				}
				commonJointInNewParent = wireJoint;
			}
			wiringRange.Start = commonJointInOldParent;
			_ = commonJointInOldParent;
			jointsInOldDiagram.SelectMany((WireJoint j) => wire.GetPathBetweenJoints(commonJointInOldParent, j)).Distinct().ToList();
			List<WireJoint> list2 = jointsInNewDiagram.SelectMany((WireJoint j) => wire.GetPathBetweenJoints(commonJointInNewParent, j)).Distinct().ToList();
			Dictionary<WireJoint, WireJoint> dictionary = new Dictionary<WireJoint, WireJoint>();
			foreach (WireJoint item2 in jointsInOldDiagram)
			{
				IEnumerable<WireJoint> pathBetweenJoints = wire.GetPathBetweenJoints(commonJointInNewParent, item2);
				if (!pathBetweenJoints.Any())
				{
					continue;
				}
				WireJoint wireJoint2 = pathBetweenJoints.First();
				foreach (WireJoint item3 in pathBetweenJoints.Skip(1))
				{
					if (!list2.Contains(item3))
					{
						dictionary[item3] = wireJoint2;
						item3.Disconnect(wireJoint2);
						break;
					}
					wireJoint2 = item3;
				}
			}
			Wire wire2 = wire.GetWiringBehavior().CreateWire();
			List<Mapping<WireJoint>> list3 = wire2.CopyJoints(wire.WalkJoints(commonJointInNewParent));
			newDiagram.Wires.Add(wire2);
			foreach (Mapping<WireJoint> item4 in list3)
			{
				if (item4.From.Terminating && item4.From.Terminal.Connected)
				{
					item4.To.Terminal.ConnectedWireableTerminal = item4.From.Terminal.ConnectedWireableTerminal;
				}
			}
			WireJoint wireJoint3 = (from m in list3
				where m.From == jointsInNewDiagram.First()
				select m.To).First();
			Point val = wireJoint3.Terminal.ConnectedWireableTerminal.TransformActualHotspot(newDiagram);
			double num = val.X - wireJoint3.X;
			double num2 = val.Y - wireJoint3.Y;
			foreach (WireJoint joint in wire2.Joints)
			{
				joint.X += num;
				joint.Y += num2;
			}
			WireJoint end = (from m in list3
				where m.From == commonJointInNewParent
				select m.To).First();
			wiringRange.End = end;
			foreach (KeyValuePair<WireJoint, WireJoint> item5 in dictionary)
			{
				item5.Key.Connect(item5.Value);
			}
			foreach (WireJoint item6 in jointsInNewDiagram)
			{
				List<WireJoint> list4 = wire.GetPathBetweenJoints(item6, commonJointInOldParent).ToList();
				if (list4.Count > 0)
				{
					IEnumerable<WireJoint> enumerable = list4.TakeWhile((WireJoint j) => j.AdjacentJoints.Count == 1 && j != commonJointInOldParent);
					foreach (WireJoint item7 in enumerable)
					{
						item7.Delete();
					}
					continue;
				}
				if (item6.AdjacentJoints.Count == 0)
				{
					item6.Delete();
					continue;
				}
				IEnumerable<AdjacentOrderedPair<WireJoint>> enumerable2 = wire.WalkJoints(item6);
				foreach (AdjacentOrderedPair<WireJoint> item8 in enumerable2)
				{
					if (item8.Previous != null)
					{
						item8.Current.Disconnect(item8.Previous);
						item8.Previous.Delete();
					}
				}
			}
		}
		else if (jointsInNewDiagram.Count == 1)
		{
			WireJoint wireJoint4 = (WireJoint)(wiringRange.Start = jointsInNewDiagram.First());
			if (!wireJoint4.Dangling)
			{
				WireableTerminal connectedWireableTerminal = wireJoint4.Terminal.ConnectedWireableTerminal;
				connectedWireableTerminal.ConnectedWireTerminal.Delete();
				connectedWireableTerminal.ConnectedWireTerminal = null;
				wiringRange.End = connectedWireableTerminal;
			}
			else
			{
				wiringRange.End = wireJoint4;
			}
		}
		return wiringRange;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private static void PreventJointHiding(Diagram newDiagram, WiringRange range)
	{
		if (newDiagram is NestedDiagram && range.End is WireJoint)
		{
			EnsureJointInDiagramBounds((WireJoint)range.End, (NestedDiagram)newDiagram);
		}
		if (newDiagram is NestedDiagram && range.Start is WireJoint)
		{
			EnsureJointNotInDiagramBounds((WireJoint)range.Start, (NestedDiagram)newDiagram);
		}
	}

	private static List<WireJoint> GetJointsNotConnectedToTerminalsInDiagram(Diagram diagram, Wire wire)
	{
		List<WireJoint> list = new List<WireJoint>();
		IEnumerable<WireJoint> enumerable = wire.Joints.Where((WireJoint j) => j.Dangling);
		foreach (WireJoint item in enumerable)
		{
			if (!item.DiagramPoint.TransformTo(diagram).InBounds)
			{
				list.Add(item);
			}
		}
		return (from t in wire.WireTerminals
			where t.ConnectedWireableTerminal.Diagram != diagram
			select t.Joint).Concat(list).ToList();
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private static bool TryDeleteTunnels(WiringRange wiringRange, DiagramPath diagramPath)
	{
		bool result = false;
		if (wiringRange.Start is WireJoint wireJoint)
		{
			List<AdjacentOrderedPair<ICompositeWireJoint>> list = wireJoint.WalkCompositeJoints(null).ToList();
			List<CompositeWireJointDistance> list2 = new List<CompositeWireJointDistance>();
			foreach (AdjacentOrderedPair<ICompositeWireJoint> compositeJoint in list)
			{
				int distance = ((compositeJoint.Previous != null) ? (list2.First((CompositeWireJointDistance j) => j.End == compositeJoint.Previous).Distance + 1) : 0);
				list2.Add(new CompositeWireJointDistance(wireJoint, compositeJoint.Current, distance));
			}
			IEnumerable<IGrouping<Wire, CompositeWireJointDistance>> source = from j in list2
				group j by j.End.ElementalWire;
			List<ICompositeWireJoint> list3 = new List<ICompositeWireJoint>();
			Queue<Diagram> queue = new Queue<Diagram>(diagramPath.PathFromEnd);
			bool flag = false;
			while (queue.Count > 0 && !flag)
			{
				Diagram currentWiringDiagram = queue.Dequeue();
				List<IGrouping<Wire, ICompositeWireJoint>> source2 = (from o in list
					where o.Current.GetWiringStart(currentWiringDiagram) != null
					select o.Current into j
					group j by j.ElementalWire).ToList();
				List<Diagram> pathToDiagram = diagramPath.Start.GetPathToDiagram(currentWiringDiagram);
				foreach (IGrouping<Wire, ICompositeWireJoint> startGroup in source2.Where((IGrouping<Wire, ICompositeWireJoint> g) => g.Key != null))
				{
					ICompositeWireJoint furthestJoint = null;
					Func<IGrouping<Wire, CompositeWireJointDistance>, bool> predicate = (IGrouping<Wire, CompositeWireJointDistance> g) => g.Key == startGroup.Key;
					furthestJoint = (from g in source.First(predicate)
						orderby g.Distance descending
						select g).First().End;
					IEnumerable<ICompositeWireJoint> pathBetweenCompositeJoints = wireJoint.GetPathBetweenCompositeJoints(furthestJoint, list);
					IEnumerable<Diagram> wireDiagrams = from j in pathBetweenCompositeJoints
						where j.ElementalWire != null
						select j.ElementalWire.Diagram;
					if (!CheckWirePath(pathToDiagram, wireDiagrams))
					{
						continue;
					}
					IEnumerable<ICompositeWireJoint> enumerable = null;
					if (pathBetweenCompositeJoints.First().IsCompositeDangling)
					{
						list3 = pathBetweenCompositeJoints.TakeWhile((ICompositeWireJoint j) => j.CanTrimCompositeWireJoint && !j.IsCompositeBranch && j != furthestJoint).ToList();
						enumerable = pathBetweenCompositeJoints.Except(list3);
						result = list3.Any((ICompositeWireJoint j) => j is Tunnel);
					}
					else
					{
						enumerable = pathBetweenCompositeJoints;
					}
					wiringRange.Start = enumerable.Select((ICompositeWireJoint j) => j.GetWiringStart(currentWiringDiagram)).FirstOrDefault((IWiringStart s) => s != null);
					flag = true;
					break;
				}
			}
			List<Wire> list4 = new List<Wire>();
			foreach (ICompositeWireJoint item in list3)
			{
				list4.Add(item.ElementalWire);
				item.TrimCompositeWireJoint();
			}
			foreach (Wire item2 in list4.Where((Wire w) => w != null && w.Joints.Count == 0).Distinct())
			{
				item2.Delete();
			}
		}
		return result;
	}

	private static void WireBetweenRange(WiringRange wiringRange, DiagramPath diagramPath, List<DiagramPoint> jointPoints)
	{
		WiringContext wiringContext = wiringRange.Start.StartWiring(WiringScope.InterDiagram, WireDanglingEndHandling.None);
		bool autoRoutingEnabled = wiringContext.Behavior.AutoRoutingEnabled;
		wiringContext.Behavior.AutoRoutingEnabled = false;
		List<Diagram> pathFromStart = diagramPath.PathFromStart;
		if (jointPoints.Count > 1)
		{
			foreach (DiagramPoint jointPoint in jointPoints)
			{
				DiagramPoint pathDiagramForPoint = GetPathDiagramForPoint(pathFromStart, jointPoint);
				wiringContext.TackCurrentWire(WireRouteHint.AnyDirection, pathDiagramForPoint, WiringTackBehavior.UseDiagramInPoint);
			}
		}
		WiringResult wiringResult = wiringRange.End.EndWiring(wiringContext, WireRouteHint.AnyDirection);
		wiringContext.Behavior.AutoRoutingEnabled = autoRoutingEnabled;
		foreach (SingleWireResult singleResult in wiringResult.SingleResults)
		{
			singleResult.Wire.Shape(singleResult.Wire.ConnectedWireables.OfType<IWireShapingElement>(), simplifyWire: true);
		}
	}

	private static List<DiagramPoint> DeleteDanglingJoints(WiringRange range)
	{
		List<DiagramPoint> list = new List<DiagramPoint>();
		if (range.Start is WireJoint { Dangling: not false } wireJoint)
		{
			List<WireJoint> list2 = (from j in wireJoint.WalkJoints()
				select j.Current).ToList();
			List<WireJoint> list3 = list2.Take(list2.Count - 1).TakeWhile((WireJoint j) => j.Purpose == WireJointPurpose.End || j.Purpose == WireJointPurpose.Bend).ToList();
			WireJoint start = list2.Except(list3).First();
			foreach (WireJoint item in list3)
			{
				list.Add(item.DiagramPoint);
				item.Delete();
			}
			range.Start = start;
			list.Reverse();
		}
		return list;
	}

	private static DiagramPoint GetPathDiagramForPoint(List<Diagram> pathDiagrams, DiagramPoint p)
	{
		int i;
		for (i = 0; i < pathDiagrams.Count - 1; i++)
		{
			DiagramPoint result = p.TransformTo(pathDiagrams[i]);
			DiagramPoint diagramPoint = p.TransformTo(pathDiagrams[i + 1]);
			if (result.InBounds && !diagramPoint.InBounds)
			{
				return result;
			}
			if (result.InBounds && diagramPoint.InBounds && !pathDiagrams[i + 1].IsDescendantOf(pathDiagrams[i]))
			{
				return result;
			}
		}
		return p.TransformTo(pathDiagrams[i]);
	}

	internal static void EnsureJointInDiagramBounds(WireJoint joint, NestedDiagram diagram)
	{
		if (joint.AdjacentJoints.Count <= 0 || (!(joint.X < 0.0) && !(joint.Y < 0.0) && !(joint.X > diagram.Width) && !(joint.Y > diagram.Height)))
		{
			return;
		}
		switch (diagram.GetNearestOrthogonalDistance(joint.DiagramPoint).Position)
		{
		case RelativePositionOfPointToRectangle.Left:
		{
			WireSegment wireSegment4 = joint.GetSegments().FirstOrDefault((WireSegment s) => s.Orientation == SpatialOrientation.Vertical);
			if (wireSegment4 == null)
			{
				wireSegment4 = joint.GetSegments().FirstOrDefault();
			}
			wireSegment4.Left = 10.0;
			joint.Wire.Shape(new WireSegment[1] { wireSegment4 }, simplifyWire: false);
			break;
		}
		case RelativePositionOfPointToRectangle.Right:
		{
			WireSegment wireSegment3 = joint.GetSegments().FirstOrDefault((WireSegment s) => s.Orientation == SpatialOrientation.Vertical);
			if (wireSegment3 == null)
			{
				wireSegment3 = joint.GetSegments().FirstOrDefault();
			}
			wireSegment3.Left = diagram.Width - 10.0;
			joint.Wire.Shape(new WireSegment[1] { wireSegment3 }, simplifyWire: false);
			break;
		}
		case RelativePositionOfPointToRectangle.Top:
		{
			WireSegment wireSegment2 = joint.GetSegments().FirstOrDefault((WireSegment s) => s.Orientation == SpatialOrientation.Horizontal);
			if (wireSegment2 == null)
			{
				wireSegment2 = joint.GetSegments().FirstOrDefault();
			}
			wireSegment2.Top = 10.0;
			joint.Wire.Shape(new WireSegment[1] { wireSegment2 }, simplifyWire: false);
			break;
		}
		case RelativePositionOfPointToRectangle.Bottom:
		{
			WireSegment wireSegment = joint.GetSegments().FirstOrDefault((WireSegment s) => s.Orientation == SpatialOrientation.Horizontal);
			if (wireSegment == null)
			{
				wireSegment = joint.GetSegments().FirstOrDefault();
			}
			wireSegment.Top = diagram.Height - 10.0;
			joint.Wire.Shape(new WireSegment[1] { wireSegment }, simplifyWire: false);
			break;
		}
		case RelativePositionOfPointToRectangle.None:
		case RelativePositionOfPointToRectangle.Left | RelativePositionOfPointToRectangle.Right:
		case RelativePositionOfPointToRectangle.Left | RelativePositionOfPointToRectangle.Top:
		case RelativePositionOfPointToRectangle.Right | RelativePositionOfPointToRectangle.Top:
		case RelativePositionOfPointToRectangle.Left | RelativePositionOfPointToRectangle.Right | RelativePositionOfPointToRectangle.Top:
			break;
		}
	}

	internal static void EnsureJointNotInDiagramBounds(WireJoint joint, NestedDiagram diagram)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (joint.AdjacentJoints.Count <= 0 || !diagram.Contains(joint.DiagramPoint.TransformTo(diagram).Point))
		{
			return;
		}
		switch (diagram.GetNearestOrthogonalDistance(joint.DiagramPoint).Position)
		{
		case RelativePositionOfPointToRectangle.Left:
		{
			WireSegment wireSegment4 = joint.GetSegments().FirstOrDefault((WireSegment s) => s.Orientation == SpatialOrientation.Vertical);
			if (wireSegment4 == null)
			{
				wireSegment4 = joint.GetSegments().FirstOrDefault();
			}
			wireSegment4.Left = diagram.Structure.Left - 10.0;
			joint.Wire.Shape(new WireSegment[1] { wireSegment4 }, simplifyWire: false);
			break;
		}
		case RelativePositionOfPointToRectangle.Right:
		{
			WireSegment wireSegment3 = joint.GetSegments().FirstOrDefault((WireSegment s) => s.Orientation == SpatialOrientation.Vertical);
			if (wireSegment3 == null)
			{
				wireSegment3 = joint.GetSegments().FirstOrDefault();
			}
			wireSegment3.Left = diagram.Structure.Left + diagram.Structure.Width + 10.0;
			joint.Wire.Shape(new WireSegment[1] { wireSegment3 }, simplifyWire: false);
			break;
		}
		case RelativePositionOfPointToRectangle.Top:
		{
			WireSegment wireSegment2 = joint.GetSegments().FirstOrDefault((WireSegment s) => s.Orientation == SpatialOrientation.Horizontal);
			if (wireSegment2 == null)
			{
				wireSegment2 = joint.GetSegments().FirstOrDefault();
			}
			wireSegment2.Top = diagram.Structure.Top - 10.0;
			joint.Wire.Shape(new WireSegment[1] { wireSegment2 }, simplifyWire: false);
			break;
		}
		case RelativePositionOfPointToRectangle.Bottom:
		{
			WireSegment wireSegment = joint.GetSegments().FirstOrDefault((WireSegment s) => s.Orientation == SpatialOrientation.Horizontal);
			if (wireSegment == null)
			{
				wireSegment = joint.GetSegments().FirstOrDefault();
			}
			wireSegment.Top = diagram.Structure.Top + diagram.Structure.Height + 10.0;
			joint.Wire.Shape(new WireSegment[1] { wireSegment }, simplifyWire: false);
			break;
		}
		case RelativePositionOfPointToRectangle.None:
		case RelativePositionOfPointToRectangle.Left | RelativePositionOfPointToRectangle.Right:
		case RelativePositionOfPointToRectangle.Left | RelativePositionOfPointToRectangle.Top:
		case RelativePositionOfPointToRectangle.Right | RelativePositionOfPointToRectangle.Top:
		case RelativePositionOfPointToRectangle.Left | RelativePositionOfPointToRectangle.Right | RelativePositionOfPointToRectangle.Top:
			break;
		}
	}

	private static void OffsetWires(IEnumerable<Wire> wires)
	{
		foreach (Wire wire in wires)
		{
			OffsetWire(wire);
		}
	}

	private static void OffsetWire(Wire wire)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Point wireOffset = GetWireOffset(wire);
		foreach (WireJoint joint in wire.Joints)
		{
			joint.X += wireOffset.X;
			joint.Y += wireOffset.Y;
		}
	}

	private static Point GetWireOffset(Wire wire)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		WireJoint startJoint = wire.StartJoint;
		if (startJoint != null && startJoint.Terminal != null)
		{
			Point val = startJoint.Terminal.ConnectedWireableTerminal.TransformActualHotspot(startJoint.Terminal.ConnectedWireableTerminal.Diagram);
			Point point = startJoint.Point;
			if (!WireJoint.JointEqual(val.X, point.X) || !WireJoint.JointEqual(val.Y, point.Y))
			{
				return new Point(val.X - point.X, val.Y - point.Y);
			}
		}
		return new Point(0.0, 0.0);
	}

	private static bool CheckWirePath(List<Diagram> nodeDiagrams, IEnumerable<Diagram> wireDiagrams)
	{
		List<Diagram>.Enumerator enumerator = nodeDiagrams.GetEnumerator();
		IEnumerator<Diagram> enumerator2 = wireDiagrams.GetEnumerator();
		enumerator2.MoveNext();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current != enumerator2.Current)
			{
				return false;
			}
			while (enumerator.Current == enumerator2.Current && enumerator2.MoveNext())
			{
			}
		}
		if (!enumerator.MoveNext())
		{
			return !enumerator2.MoveNext();
		}
		return false;
	}

	private static void ParentIntraWires(Diagram diagram, IEnumerable<Wire> wires)
	{
		foreach (Wire wire in wires)
		{
			diagram.Wires.Add(wire);
			OffsetWire(wire);
		}
	}
}
