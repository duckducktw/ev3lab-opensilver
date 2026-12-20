using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
public class RoutingLineSegment
{
	internal ScoreData ScoreData { get; set; }

	public Point GenerationPoint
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

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal PointLocation GeneratingPointLocation { get; set; }

	internal int GenerationLineIndex { get; set; }

	public Point StartPoint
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

	internal int StartPointObstacle { get; set; }

	public Point EndPoint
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

	internal int EndPointObstacle { get; set; }

	internal List<CrossingCoordinate> BackCrossingsList { get; set; }

	internal List<CrossingCoordinate> ForwardCrossingsList { get; set; }

	internal LineListType SelfList { get; set; }

	internal double Weight { get; set; }

	internal RoutingLineSegment()
	{
		ScoreData = new ScoreData();
		BackCrossingsList = null;
		ForwardCrossingsList = null;
		GeneratingPointLocation = PointLocation.OutSide;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	public int NumCrossings(Point crossingPoint)
	{
		double coordinate = ((SelfList == LineListType.SourceHorizontal || SelfList == LineListType.DestinationHorizontal) ? crossingPoint.X : crossingPoint.Y);
		int val = 0;
		int val2 = 0;
		if (BackCrossingsList != null)
		{
			int num = BackCrossingsList.BinarySearch(new CrossingCoordinate(coordinate), new BackCrossingsComparer());
			if (num < 0)
			{
				num = ~num;
			}
			val = BackCrossingsList.Count - num;
		}
		if (ForwardCrossingsList != null)
		{
			int num2 = ForwardCrossingsList.BinarySearch(new CrossingCoordinate(coordinate), new ForwardCrossingsComparer());
			if (num2 < 0)
			{
				num2 = ~num2;
			}
			val2 = num2;
		}
		return Math.Max(val2, val);
	}

	internal bool DoesIntersect(RoutingLineSegment intersectLineSegment)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		Point startPoint = StartPoint;
		double x = startPoint.X;
		Point endPoint = EndPoint;
		int result;
		if (x == endPoint.X)
		{
			Point startPoint2 = intersectLineSegment.StartPoint;
			double x2 = startPoint2.X;
			Point startPoint3 = StartPoint;
			if (x2 <= startPoint3.X)
			{
				Point endPoint2 = intersectLineSegment.EndPoint;
				double x3 = endPoint2.X;
				Point endPoint3 = EndPoint;
				if (x3 >= endPoint3.X)
				{
					Point startPoint4 = StartPoint;
					double y = startPoint4.Y;
					Point startPoint5 = intersectLineSegment.StartPoint;
					if (y <= startPoint5.Y)
					{
						Point endPoint4 = EndPoint;
						double y2 = endPoint4.Y;
						Point endPoint5 = intersectLineSegment.EndPoint;
						result = ((y2 >= endPoint5.Y) ? 1 : 0);
					}
					else
					{
						result = 0;
					}
					goto IL_00ab;
				}
			}
			result = 0;
			goto IL_00ab;
		}
		Point startPoint6 = intersectLineSegment.StartPoint;
		double y3 = startPoint6.Y;
		Point startPoint7 = StartPoint;
		int result2;
		if (y3 <= startPoint7.Y)
		{
			Point endPoint6 = intersectLineSegment.EndPoint;
			double y4 = endPoint6.Y;
			Point endPoint7 = EndPoint;
			if (y4 >= endPoint7.Y)
			{
				Point startPoint8 = StartPoint;
				double x4 = startPoint8.X;
				Point startPoint9 = intersectLineSegment.StartPoint;
				if (x4 <= startPoint9.X)
				{
					Point endPoint8 = EndPoint;
					double x5 = endPoint8.X;
					Point endPoint9 = intersectLineSegment.EndPoint;
					result2 = ((x5 >= endPoint9.X) ? 1 : 0);
				}
				else
				{
					result2 = 0;
				}
				goto IL_013a;
			}
		}
		result2 = 0;
		goto IL_013a;
		IL_00ab:
		return (byte)result != 0;
		IL_013a:
		return (byte)result2 != 0;
	}
}
