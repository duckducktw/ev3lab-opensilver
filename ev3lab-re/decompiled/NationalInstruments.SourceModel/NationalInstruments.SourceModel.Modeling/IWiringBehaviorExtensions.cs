using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public static class IWiringBehaviorExtensions
{
	public static IEnumerable<WireJoint> RouteWireToPoint(this IWiringBehavior behavior, WireJoint joint, WireRouteHint userHint, DiagramPoint point, bool isBranchingOperation, bool retainPreviousRoute)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		IList<DiagramPoint> list = behavior.PreviewRouteWireToPoint(joint, userHint, point, isBranchingOperation, retainPreviousRoute);
		if (list.Any())
		{
			return AddNewJoints(joint, list);
		}
		Point point2 = point.TransformTo(joint.Wire.Diagram).Point;
		joint.X = point2.X;
		Point point3 = point.TransformTo(joint.Wire.Diagram).Point;
		joint.Y = point3.Y;
		return Enumerable.Empty<WireJoint>();
	}

	public static IEnumerable<WireJoint> RouteWireToTerminal(this IWiringBehavior behavior, WireJoint joint, WireRouteHint userHint, WireableTerminal terminal, bool isBranchingOperation, bool retainPreviousRoute)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		IList<DiagramPoint> list = behavior.PreviewRouteWireToTerminal(joint, userHint, terminal, isBranchingOperation, retainPreviousRoute);
		if (list.Any())
		{
			return AddNewJoints(joint, list);
		}
		Point val = terminal.TransformActualHotspot(terminal.Diagram);
		joint.X = val.X;
		joint.Y = val.Y;
		return Enumerable.Empty<WireJoint>();
	}

	public static IEnumerable<WireJoint> RouteWireToJoint(this IWiringBehavior behavior, WireJoint joint, WireRouteHint userHint, WireJoint existingJoint, bool isBranchingOperation, bool retainPreviousRoute)
	{
		IList<DiagramPoint> list = behavior.PreviewRouteWireToJoint(joint, userHint, existingJoint, isBranchingOperation, retainPreviousRoute);
		if (list.Any())
		{
			return AddNewJoints(joint, list);
		}
		joint.X = existingJoint.X;
		joint.Y = existingJoint.Y;
		return Enumerable.Empty<WireJoint>();
	}

	public static IEnumerable<WireJoint> RouteWireToSegment(this IWiringBehavior behavior, WireJoint joint, WireRouteHint userHint, WireSegment segment, DiagramPoint point, bool isBranchingOperation, bool retainPreviousRoute)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		IList<DiagramPoint> list = behavior.PreviewRouteWireToSegment(joint, userHint, segment, point, isBranchingOperation, retainPreviousRoute);
		if (list.Any())
		{
			return AddNewJoints(joint, list);
		}
		Point point2 = point.TransformTo(joint.Wire.Diagram).Point;
		joint.X = point2.X;
		Point point3 = point.TransformTo(joint.Wire.Diagram).Point;
		joint.Y = point3.Y;
		return Enumerable.Empty<WireJoint>();
	}

	internal static IEnumerable<WireJoint> AddNewJoints(WireJoint joint, IEnumerable<DiagramPoint> points)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		List<WireJoint> list = new List<WireJoint>();
		WireJoint wireJoint = joint;
		foreach (DiagramPoint point in points)
		{
			if (point != wireJoint.DiagramPoint)
			{
				wireJoint = joint.Wire.Joints.AddNew(point.TransformTo(joint.Wire.Diagram).Point, wireJoint);
				list.Add(wireJoint);
			}
		}
		return list;
	}

	internal static IList<DiagramPoint> ConverPointToDiagramPoint(this IList<Point> points, Diagram diagram)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		List<DiagramPoint> list = new List<DiagramPoint>();
		foreach (Point point in points)
		{
			list.Add(new DiagramPoint(diagram, point));
		}
		return list;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "behavior", Justification = "TODO")]
	public static IEnumerable<WireJoint> AddThisDiagramPoints(this IWiringBehavior behavior, WireJoint previousJoint, IList<DiagramPoint> points, int lastJointIndex, DiagramPoint additionalPoint)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		previousJoint.VerifyArgumentIsNotNull("previousJoint");
		Point previousPoint = previousJoint.Point;
		List<DiagramPoint> list = new List<DiagramPoint>();
		int num = 0;
		while (num <= lastJointIndex)
		{
			previousPoint = CheckAndAddDiagramPoint(list, points[num++], previousPoint);
		}
		CheckAndAddDiagramPoint(list, additionalPoint, list.Last().Point);
		return AddNewJoints(previousJoint, list);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "behavior", Justification = "TODO")]
	public static IEnumerable<WireJoint> AddThisDiagramPoints(this IWiringBehavior behavior, WireJoint previousJoint, IList<DiagramPoint> points, int lastJointIndex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		previousJoint.VerifyArgumentIsNotNull("previousJoint");
		Point previousPoint = previousJoint.Point;
		List<DiagramPoint> list = new List<DiagramPoint>();
		int num = 0;
		while (num <= lastJointIndex)
		{
			previousPoint = CheckAndAddDiagramPoint(list, points[num++], previousPoint);
		}
		return AddNewJoints(previousJoint, list);
	}

	private static Point CheckAndAddDiagramPoint(List<DiagramPoint> newDiagramPoints, DiagramPoint diagramPoint, Point previousPoint)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		double x = previousPoint.X;
		Point point = diagramPoint.Point;
		if (!WireJoint.JointEqual(x, point.X))
		{
			double y = previousPoint.Y;
			Point point2 = diagramPoint.Point;
			if (!WireJoint.JointEqual(y, point2.Y))
			{
				double x2 = previousPoint.X;
				Point point3 = diagramPoint.Point;
				Point p = new Point(x2, point3.Y);
				DiagramPoint item = new DiagramPoint(diagramPoint.Diagram, p);
				newDiagramPoints.Add(item);
				newDiagramPoints.Add(diagramPoint);
				goto IL_007e;
			}
		}
		newDiagramPoints.Add(diagramPoint);
		goto IL_007e;
		IL_007e:
		return diagramPoint.Point;
	}
}
