using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.WireRouting.HighTowerRouting;

public static class HighTowerHelper
{
	internal static Point GetIntersectionPoint(this RoutingLineSegment line1, LineListType listType, RoutingLineSegment line2)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Point result = default;
		if (listType.IsHorizontalList())
		{
			Point generationPoint = line1.GenerationPoint;
			result.Y = generationPoint.Y;
			Point generationPoint2 = line2.GenerationPoint;
			result.X = generationPoint2.X;
		}
		else
		{
			Point generationPoint3 = line1.GenerationPoint;
			result.X = generationPoint3.X;
			Point generationPoint4 = line2.GenerationPoint;
			result.Y = generationPoint4.Y;
		}
		return result;
	}

	internal static bool IsSourceList(this LineListType list)
	{
		if (list != LineListType.SourceHorizontal)
		{
			return list == LineListType.SourceVertical;
		}
		return true;
	}

	internal static LineListType IntersectList(this LineListType list)
	{
		return list switch
		{
			LineListType.SourceHorizontal => LineListType.DestinationVertical, 
			LineListType.DestinationHorizontal => LineListType.SourceVertical, 
			LineListType.SourceVertical => LineListType.DestinationHorizontal, 
			LineListType.DestinationVertical => LineListType.SourceHorizontal, 
			_ => LineListType.InvalidDirection, 
		};
	}

	public static bool IsHorizontalList(this LineListType list)
	{
		if (list != LineListType.SourceHorizontal)
		{
			return list == LineListType.DestinationHorizontal;
		}
		return true;
	}

	internal static LineListType GetOtherList(this LineListType lineListType)
	{
		return lineListType switch
		{
			LineListType.SourceHorizontal => LineListType.SourceVertical, 
			LineListType.DestinationHorizontal => LineListType.DestinationVertical, 
			LineListType.SourceVertical => LineListType.SourceHorizontal, 
			LineListType.DestinationVertical => LineListType.DestinationHorizontal, 
			_ => LineListType.InvalidDirection, 
		};
	}

	internal static int FindLineWithGenerationPoint(this List<RoutingLineSegment> lineSegments, Point point, LineListType listType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		int result = -1;
		if (listType == LineListType.SourceHorizontal || listType == LineListType.DestinationHorizontal)
		{
			for (int i = 0; i < lineSegments.Count; i++)
			{
				RoutingLineSegment routingLineSegment = lineSegments[i];
				Point generationPoint = routingLineSegment.GenerationPoint;
				if (generationPoint.X != point.X)
				{
					continue;
				}
				double y = point.Y;
				Point startPoint = routingLineSegment.StartPoint;
				if (y >= startPoint.Y)
				{
					double y2 = point.Y;
					Point endPoint = routingLineSegment.EndPoint;
					if (y2 <= endPoint.Y)
					{
						result = i;
						break;
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < lineSegments.Count; j++)
			{
				RoutingLineSegment routingLineSegment2 = lineSegments[j];
				Point generationPoint2 = routingLineSegment2.GenerationPoint;
				if (generationPoint2.Y != point.Y)
				{
					continue;
				}
				double x = point.X;
				Point startPoint2 = routingLineSegment2.StartPoint;
				if (x >= startPoint2.X)
				{
					double x2 = point.X;
					Point endPoint2 = routingLineSegment2.EndPoint;
					if (x2 <= endPoint2.X)
					{
						result = j;
						break;
					}
				}
			}
		}
		return result;
	}

	internal static bool IsPointWithinLastBends(this Point point, HightowerRouter autoRouter)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return autoRouter.GetLastRoutedSegmentRects(autoRouter.Options.LastBendAffinityCushion).Any((Rect r) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			return r.Contains(point);
		});
	}

	internal static long ElapsedMilliseconds(this DateTime t1)
	{
		long ticks = t1.Ticks;
		long ticks2 = DateTime.UtcNow.Ticks;
		long num = ticks2 - ticks;
		return num / 10000;
	}

	internal static RayDirection GetRayType(this Point point, Point otherPoint)
	{
		RayDirection rayDirection = RayDirection.Invalid;
		if (point.X == otherPoint.X)
		{
			if (otherPoint.Y < point.Y)
			{
				return RayDirection.Down;
			}
			return RayDirection.Up;
		}
		if (otherPoint.X < point.X)
		{
			return RayDirection.Right;
		}
		return RayDirection.Left;
	}

	internal static bool NeedsToBeExtended(this RayDirection lastRayType, Point lastRayEndPoint, Point newPoint)
	{
		double num;
		switch (lastRayType)
		{
		case RayDirection.Up:
		case RayDirection.Left:
		{
			double num2 = ((lastRayType == RayDirection.Left) ? lastRayEndPoint.X : lastRayEndPoint.Y);
			double num3 = ((lastRayType == RayDirection.Left) ? newPoint.X : newPoint.Y);
			return num3 < num2;
		}
		default:
			num = lastRayEndPoint.Y;
			break;
		case RayDirection.Right:
			num = lastRayEndPoint.X;
			break;
		}
		double num4 = num;
		double num5 = ((lastRayType == RayDirection.Right) ? newPoint.X : newPoint.Y);
		return num5 > num4;
	}

	internal static void OrderLinePoints(this bool lineHorizontal, ref Point lineStartPoint, ref Point lineEndPoint)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if ((lineHorizontal && lineStartPoint.X > lineEndPoint.X) || (!lineHorizontal && lineStartPoint.Y > lineEndPoint.Y))
		{
			Point val = lineStartPoint;
			lineStartPoint = lineEndPoint;
			lineEndPoint = val;
		}
	}

	internal static bool Intersects(Point horizontalStartPoint, Point horizontalEndPoint, Point verticalStartPoint, Point verticalEndPoint)
	{
		if (verticalStartPoint.X.IsInBetween(horizontalStartPoint.X, horizontalEndPoint.X))
		{
			return horizontalStartPoint.Y.IsInBetween(verticalStartPoint.Y, verticalEndPoint.Y);
		}
		return false;
	}

	public static bool IsInBetween(this double key, double start, double end)
	{
		double num = Math.Min(start, end);
		double num2 = Math.Max(start, end);
		if (num <= key)
		{
			return key <= num2;
		}
		return false;
	}

	internal static bool IsTunnelablePosition(this double constantCoordinate, double snapSize)
	{
		return Math.Abs(constantCoordinate - snapSize) % (snapSize * 1.0) < 0.01;
	}

	internal static double SnapToTunnelablePosition(this double coordinate, double snapSize)
	{
		return Math.Round(coordinate / snapSize) * snapSize;
	}

	internal static bool IsWireDirectionHorizontal(this WireRouteDirections direction)
	{
		if ((direction & WireRouteDirections.East) <= WireRouteDirections.None)
		{
			return (direction & WireRouteDirections.West) > WireRouteDirections.None;
		}
		return true;
	}

	internal static bool IsWireDirectionVertical(this WireRouteDirections direction)
	{
		if ((direction & WireRouteDirections.North) <= WireRouteDirections.None)
		{
			return (direction & WireRouteDirections.South) > WireRouteDirections.None;
		}
		return true;
	}

	internal static void NormalizeBends(this List<Point> bendPoints)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (bendPoints.Count <= 1)
		{
			return;
		}
		if (bendPoints.Count > 1)
		{
			for (int i = 1; i < bendPoints.Count; i++)
			{
				Point val = bendPoints[i - 1];
				double x = val.X;
				Point val2 = bendPoints[i];
				if (!WireJoint.JointEqual(x, val2.X))
				{
					Point val3 = bendPoints[i - 1];
					double y = val3.Y;
					Point val4 = bendPoints[i];
					if (!WireJoint.JointEqual(y, val4.Y))
					{
						Point val5 = bendPoints[i - 1];
						double x2 = val5.X;
						Point val6 = bendPoints[i];
						Point item = new Point(x2, val6.Y);
						bendPoints.Insert(i, item);
					}
				}
			}
		}
		for (int j = 2; j < bendPoints.Count; j++)
		{
			while (j < bendPoints.Count && bendPoints[j] == bendPoints[j - 1])
			{
				bendPoints.RemoveAt(j);
			}
			if (j >= bendPoints.Count)
			{
				break;
			}
			Point val7 = bendPoints[j];
			double x3 = val7.X;
			Point val8 = bendPoints[j - 1];
			bool flag = WireJoint.JointEqual(x3, val8.X);
			Point val9 = bendPoints[j - 1];
			double x4 = val9.X;
			Point val10 = bendPoints[j - 2];
			bool flag2 = WireJoint.JointEqual(x4, val10.X);
			if (flag == flag2)
			{
				bendPoints.RemoveAt(--j);
			}
		}
		if (bendPoints.Count > 1 && bendPoints[0] == bendPoints[1])
		{
			bendPoints.RemoveAt(0);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal static Point MoveInsideDiagram(this Point point, Rect rect)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (point.X < 0.0)
		{
			point.X = 0.0;
		}
		else if (point.X > rect.Width)
		{
			point.X = rect.Width;
		}
		if (point.Y < 0.0)
		{
			point.Y = 0.0;
		}
		else if (point.Y > rect.Height)
		{
			point.Y = rect.Height;
		}
		return point;
	}

	internal static bool CoordinateDistanceBetweenPointsDoesNotExceedLength(this Point firstPoint, Point secondPoint, double distance)
	{
		double val = Math.Abs(firstPoint.Y - secondPoint.Y);
		double val2 = Math.Abs(firstPoint.X - secondPoint.X);
		return Math.Max(val2, val) < distance;
	}

	internal static WireRouteDirections GetDirection(this bool horizontal, Point startPoint, Point endPoint)
	{
		if (horizontal)
		{
			if (!(startPoint.X < endPoint.X))
			{
				return WireRouteDirections.West;
			}
			return WireRouteDirections.East;
		}
		if (!(startPoint.Y < endPoint.Y))
		{
			return WireRouteDirections.North;
		}
		return WireRouteDirections.South;
	}

	internal static IEnumerable<Point> TracePathBetweenPoints(this WireInfo wire, Point startPoint, Point endPoint)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		WireSegmentInfo firstSegment = wire.GetSegmentWithPoint(startPoint);
		WireSegmentInfo secondSegment = wire.GetSegmentWithPoint(endPoint);
		if (firstSegment == null || secondSegment == null)
		{
			yield break;
		}
		if (firstSegment == secondSegment)
		{
			yield return endPoint;
			yield break;
		}
		List<JointInfo> joints = firstSegment.GetPathToSegment(secondSegment);
		if (joints == null)
		{
			joints = secondSegment.GetPathToSegment(firstSegment);
			joints?.Reverse();
		}
		if (joints == null || !joints.Any())
		{
			yield break;
		}
		if (joints.Count == 1)
		{
			yield return startPoint;
			yield return joints[0].Point;
			yield return endPoint;
			yield break;
		}
		yield return startPoint;
		int index = 0;
		if (!startPoint.IsWithinJoints(joints[index], joints[index + 1]))
		{
			yield return joints[0].Point;
		}
		for (index++; index < joints.Count - 1; index++)
		{
			yield return joints[index].Point;
		}
		if (!endPoint.IsWithinJoints(joints[index - 1], joints[index]))
		{
			yield return joints.Last().Point;
		}
		yield return endPoint;
	}

	internal static List<JointInfo> GetPathToSegment(this WireSegmentInfo startSegment, WireSegmentInfo endSegment)
	{
		return startSegment.FirstJoint.GetPathToJoint(endSegment.SecondJoint, null);
	}

	internal static List<JointInfo> GetPathToJoint(this JointInfo startJoint, JointInfo endJoint, HashSet<JointInfo> visitedJoints)
	{
		if (visitedJoints == null)
		{
			visitedJoints = new HashSet<JointInfo>();
		}
		if (startJoint == null || visitedJoints.Any((JointInfo j) => j == startJoint))
		{
			return null;
		}
		visitedJoints.Add(startJoint);
		if (startJoint == endJoint)
		{
			List<JointInfo> list = new List<JointInfo>();
			list.Add(startJoint);
			return list;
		}
		foreach (JointInfo adjacentJoint in startJoint.AdjacentJoints)
		{
			List<JointInfo> pathToJoint = adjacentJoint.GetPathToJoint(endJoint, visitedJoints);
			if (pathToJoint != null)
			{
				pathToJoint.Insert(0, startJoint);
				return pathToJoint;
			}
		}
		return null;
	}

	internal static bool IsWithinSegment(this Point point, WireSegmentInfo segment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return point.IsWithinJoints(segment.FirstJoint, segment.SecondJoint);
	}

	internal static bool IsWithinJoints(this Point point, JointInfo firstJoint, JointInfo secondJoint)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		Point point2 = firstJoint.Point;
		Point point3 = secondJoint.Point;
		bool flag = Math.Abs(point2.Y - point3.Y) < WireJoint.JointDoubleEpsilon;
		if (flag && Math.Abs(point2.Y - point.Y) < WireJoint.JointDoubleEpsilon)
		{
			Point val = ((point2.X < point3.X) ? point2 : point3);
			Point val2 = ((point2.X < point3.X) ? point3 : point2);
			if (val.X <= point.X)
			{
				return point.X <= val2.X;
			}
			return false;
		}
		if (!flag && Math.Abs(point2.X - point.X) < WireJoint.JointDoubleEpsilon)
		{
			Point val3 = ((point2.Y < point3.Y) ? point2 : point3);
			Point val4 = ((point2.Y < point3.Y) ? point3 : point2);
			if (val3.Y <= point.Y)
			{
				return point.Y <= val4.Y;
			}
			return false;
		}
		return false;
	}

	internal static WireSegmentInfo GetSegmentWithPoint(this WireInfo wire, Point point)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return wire.Segments.Where((WireSegmentInfo s) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return point.IsWithinSegment(s);
		}).DefaultIfEmpty(null).First();
	}

	internal static bool DoesMonotonouslyReachPoint(this JointInfo joint, Point point, int maxTurns)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		WireInfo wire = joint.Wire;
		WireSegmentInfo segmentWithPoint = wire.GetSegmentWithPoint(joint.Point);
		if (segmentWithPoint == null)
		{
			return false;
		}
		WireSegmentInfo segmentWithPoint2 = wire.GetSegmentWithPoint(point);
		if (segmentWithPoint2 == null)
		{
			return false;
		}
		if (segmentWithPoint == segmentWithPoint2)
		{
			return true;
		}
		List<JointInfo> pathToSegment = segmentWithPoint.GetPathToSegment(segmentWithPoint2);
		pathToSegment = ((pathToSegment == null) ? segmentWithPoint2.GetPathToSegment(segmentWithPoint) : pathToSegment);
		if (pathToSegment == null || !pathToSegment.Any())
		{
			return false;
		}
		if (Enumerable.Count(pathToSegment) == 1)
		{
			return true;
		}
		int num = 1;
		Point point2 = pathToSegment[0].Point;
		double y = point2.Y;
		Point point3 = pathToSegment[1].Point;
		bool flag = Math.Abs(y - point3.Y) <= WireJoint.JointDoubleEpsilon;
		Point point4 = pathToSegment.First().Point;
		double num2 = Math.Abs(point4.X - point.X);
		Point point5 = pathToSegment.First().Point;
		double num3 = Math.Abs(point5.Y - point.Y);
		int num4 = 1;
		while (num < maxTurns && num4 < pathToSegment.Count && !point.IsWithinJoints(pathToSegment[num4 - 1], pathToSegment[num4]))
		{
			Point point6 = pathToSegment[num4 - 1].Point;
			double y2 = point6.Y;
			Point point7 = pathToSegment[num4].Point;
			bool flag2 = Math.Abs(y2 - point7.Y) <= WireJoint.JointDoubleEpsilon;
			if (flag2 != flag)
			{
				flag = flag2;
				num++;
			}
			Point point8 = pathToSegment[num4].Point;
			double num5 = Math.Abs(point8.X - point.X);
			if (num5 > num2)
			{
				return false;
			}
			Point point9 = pathToSegment[num4].Point;
			double num6 = Math.Abs(point9.Y - point.Y);
			if (num6 > num3)
			{
				return false;
			}
			num2 = num5;
			num3 = num6;
			num4++;
		}
		return num < maxTurns;
	}

	internal static bool IsAValidEndJoint(this JointInfo joint, Rect endRect, HightowerRouter autoRouter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		Point startPoint = autoRouter.StartPoint;
		double x = startPoint.X;
		Point endPoint = autoRouter.EndPoint;
		double num = Math.Min(x, endPoint.X);
		Size gridSize = autoRouter.Options.GridSize;
		double start = num - gridSize.Width;
		Point startPoint2 = autoRouter.StartPoint;
		double x2 = startPoint2.X;
		Point endPoint2 = autoRouter.EndPoint;
		double num2 = Math.Max(x2, endPoint2.X);
		Size gridSize2 = autoRouter.Options.GridSize;
		double end = num2 + gridSize2.Width;
		if (!joint.IsConnectedToTerminal)
		{
			Point point = joint.Point;
			if (point.X.IsInBetween(start, end))
			{
				if (endRect.Contains(joint.Point))
				{
					return true;
				}
				if (joint.Point.IsPointWithinLastBends(autoRouter))
				{
					return joint.DoesMonotonouslyReachPoint(autoRouter.EndPoint, autoRouter.Options.MaxNumberOfBendsDuringMerge);
				}
				return false;
			}
		}
		return false;
	}

	internal static bool IsAValidStartJoint(this JointInfo joint, Rect startRect, Rect endRect, HightowerRouter autoRouter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		Point startPoint = autoRouter.StartPoint;
		double x = startPoint.X;
		Point endPoint = autoRouter.EndPoint;
		double num = Math.Min(x, endPoint.X);
		Size gridSize = autoRouter.Options.GridSize;
		double start = num - gridSize.Width;
		Point startPoint2 = autoRouter.StartPoint;
		double x2 = startPoint2.X;
		Point endPoint2 = autoRouter.EndPoint;
		double num2 = Math.Max(x2, endPoint2.X);
		Size gridSize2 = autoRouter.Options.GridSize;
		double end = num2 + gridSize2.Width;
		if (!joint.IsConnectedToTerminal)
		{
			Point point = joint.Point;
			if (point.X.IsInBetween(start, end))
			{
				if (startRect.Contains(joint.Point) || endRect.Contains(joint.Point))
				{
					return true;
				}
				if (joint.Point.IsPointWithinLastBends(autoRouter))
				{
					return joint.DoesMonotonouslyReachPoint(autoRouter.StartPoint, autoRouter.Options.MaxNumberOfBendsDuringBranching);
				}
				return false;
			}
		}
		return false;
	}

	internal static Point RoundToGrid(this Point point, RoutingLineSegment line, bool floor, HightowerRouter router, out bool possibleWithinLimits)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		Size gridSize = router.Options.GridSize;
		possibleWithinLimits = true;
		if (!router.Options.SnapWiresToGrid)
		{
			return point;
		}
		if (line.SelfList.IsHorizontalList())
		{
			point.X = (floor ? Math.Floor(point.X / gridSize.Width) : Math.Ceiling(point.X / gridSize.Width)) * gridSize.Width;
			double x = point.X;
			Point startPoint = line.StartPoint;
			double x2 = startPoint.X;
			Point endPoint = line.EndPoint;
			possibleWithinLimits = x.IsInBetween(x2, endPoint.X);
		}
		else
		{
			point.Y = (floor ? Math.Floor(point.Y / gridSize.Height) : Math.Ceiling(point.Y / gridSize.Height)) * gridSize.Height;
			double y = point.Y;
			Point startPoint2 = line.StartPoint;
			double y2 = startPoint2.Y;
			Point endPoint2 = line.EndPoint;
			possibleWithinLimits = y.IsInBetween(y2, endPoint2.Y);
		}
		return point;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal static bool OrientationEqualToWireDirection(this SpatialOrientation segmentOrientation, WireRouteDirections wireRouteDirection)
	{
		if ((segmentOrientation == SpatialOrientation.Horizontal && wireRouteDirection == WireRouteDirections.Horizontal) || (segmentOrientation == SpatialOrientation.Vertical && wireRouteDirection == WireRouteDirections.Vertical))
		{
			return true;
		}
		return false;
	}

	internal static Point MovePoint(WireRouteDirections direction, Point point, Size gridSize)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		switch (direction)
		{
		case WireRouteDirections.East:
			point.X += gridSize.Width;
			break;
		case WireRouteDirections.West:
			point.X -= gridSize.Width;
			break;
		case WireRouteDirections.North:
			point.Y -= gridSize.Height;
			break;
		case WireRouteDirections.South:
			point.Y += gridSize.Height;
			break;
		}
		return point;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal static WireRouteDirections GetOppositeDirection(WireRouteDirections startDirection, Wire wire)
	{
		WireRouteDirections wireRouteDirections = WireRouteDirections.None;
		Terminal terminal = ((wire.InputTerminals.Count != 0) ? wire.InputTerminals.First() : null);
		if (terminal != null)
		{
			return GetOppositeDirection((terminal as WireTerminal).ConnectedWireableTerminal);
		}
		return GetOppositeDirection(startDirection);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private static WireRouteDirections GetOppositeDirection(WireableTerminal wireableTerminal)
	{
		WireRouteDirections result = WireRouteDirections.None;
		switch (wireableTerminal.Side)
		{
		case TerminalSide.Left:
			result = WireRouteDirections.East;
			break;
		case TerminalSide.Right:
			result = WireRouteDirections.West;
			break;
		case TerminalSide.Top:
			result = WireRouteDirections.North;
			break;
		case TerminalSide.Bottom:
			result = WireRouteDirections.South;
			break;
		}
		return result;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private static WireRouteDirections GetOppositeDirection(WireRouteDirections startDirection)
	{
		WireRouteDirections result = WireRouteDirections.None;
		switch (startDirection)
		{
		case WireRouteDirections.North:
			result = WireRouteDirections.South;
			break;
		case WireRouteDirections.South:
			result = WireRouteDirections.North;
			break;
		case WireRouteDirections.East:
			result = WireRouteDirections.West;
			break;
		case WireRouteDirections.West:
			result = WireRouteDirections.East;
			break;
		case WireRouteDirections.Horizontal:
			result = WireRouteDirections.Vertical;
			break;
		case WireRouteDirections.Vertical:
			result = WireRouteDirections.Horizontal;
			break;
		}
		return result;
	}

	internal static double GetWhiskerDistance(double gridSize, int cushion)
	{
		return Math.Ceiling((double)cushion / gridSize) * gridSize;
	}
}
