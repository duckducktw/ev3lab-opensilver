using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal static class Scorer
{
	private static double GetGridLinePenalty(Point point, HighTowerOptions options, bool isHorizontal)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Size gridSize = options.GridSize;
		double result = 0.0;
		double num = (isHorizontal ? Math.Abs(point.Y) : Math.Abs(point.X));
		double num2 = (isHorizontal ? gridSize.Height : gridSize.Width);
		if (num % num2 > WireJoint.JointDoubleEpsilon)
		{
			result = options.BendCost;
		}
		return result;
	}

	private static double GetScoreForFullRoute(HightowerRouter highTowerRouter, List<RoutingLineSegment>[] lineList, RoutingLineSegment sourceLineSegment, RoutingLineSegment destinationLineSegment, Point intersectPoint)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		ScoreData scoreFromIntersectPointToEnd = GetScoreFromIntersectPointToEnd(highTowerRouter, lineList, sourceLineSegment, intersectPoint);
		ScoreData scoreFromIntersectPointToEnd2 = GetScoreFromIntersectPointToEnd(highTowerRouter, lineList, destinationLineSegment, intersectPoint);
		if (!scoreFromIntersectPointToEnd.MostRecentSegWasHoriz != !scoreFromIntersectPointToEnd2.MostRecentSegWasHoriz)
		{
			scoreFromIntersectPointToEnd.NumberOfBends++;
		}
		Point generationPoint = sourceLineSegment.GenerationPoint;
		Point generationPoint2 = destinationLineSegment.GenerationPoint;
		int penalty = 0;
		Point startPoint = sourceLineSegment.StartPoint;
		double y = startPoint.Y;
		Point endPoint = sourceLineSegment.EndPoint;
		Math.Abs(y - endPoint.Y);
		Point startPoint2 = destinationLineSegment.StartPoint;
		double y2 = startPoint2.Y;
		Point endPoint2 = destinationLineSegment.EndPoint;
		Math.Abs(y2 - endPoint2.Y);
		if (generationPoint.X == generationPoint2.X || generationPoint.Y == generationPoint2.Y)
		{
			scoreFromIntersectPointToEnd.Weight++;
		}
		double num = 0.0 - GetScore(scoreFromIntersectPointToEnd.Length + scoreFromIntersectPointToEnd2.Length, scoreFromIntersectPointToEnd.NumberOfBends + scoreFromIntersectPointToEnd2.NumberOfBends, scoreFromIntersectPointToEnd.NumberOfCrossings + scoreFromIntersectPointToEnd2.NumberOfCrossings, penalty, scoreFromIntersectPointToEnd2.Weight + scoreFromIntersectPointToEnd.Weight, highTowerRouter, fullRoute: true);
		return num - 1.0;
	}

	private static ScoreData GetScoreFromIntersectPointToEnd(HightowerRouter highTowerRouter, List<RoutingLineSegment>[] lineList, RoutingLineSegment lineSegment, Point intersectPoint)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		CalculateScoreAndCacheIt(highTowerRouter, lineList, lineSegment);
		ScoreData scoreData = lineSegment.ScoreData;
		ScoreData scoreData2 = new ScoreData();
		scoreData2.Copy(scoreData);
		Point generationPoint = lineSegment.GenerationPoint;
		UpdateScoreData(lineSegment, generationPoint, intersectPoint, ref scoreData2, isInitialSegment: false, penalizeIniitialSegment: false, highTowerRouter);
		return scoreData2;
	}

	private static void CalculateScoreAndCacheIt(HightowerRouter highTowerRouter, List<RoutingLineSegment>[] lineList, RoutingLineSegment lineSegment)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (lineSegment.ScoreData.Initialized)
		{
			return;
		}
		ScoreData scoreData = lineSegment.ScoreData;
		bool flag = lineSegment.GenerationLineIndex < 0;
		bool penalizeIniitialSegment = false;
		RoutingLineSegment lineSegment2 = null;
		Point generationPoint;
		if (!flag)
		{
			LineListType otherList = lineSegment.SelfList.GetOtherList();
			RoutingLineSegment routingLineSegment = lineList[(int)otherList][lineSegment.GenerationLineIndex];
			lineSegment2 = routingLineSegment;
			CalculateScoreAndCacheIt(highTowerRouter, lineList, routingLineSegment);
			generationPoint = routingLineSegment.GenerationPoint;
			lineSegment.ScoreData.Copy(routingLineSegment.ScoreData);
		}
		else
		{
			SeedPointInfo seedPointInfo = ((!lineSegment.SelfList.IsSourceList()) ? highTowerRouter.RoutingAlgorithm.DestinationSeedPointInfo : highTowerRouter.RoutingAlgorithm.SourceSeedPointInfo);
			generationPoint = lineSegment.GenerationPoint;
			penalizeIniitialSegment = true;
			for (int i = 0; i < seedPointInfo.SeedPoints.Count; i++)
			{
				if (lineSegment.GenerationPoint == seedPointInfo.SeedPoints[i].Point && lineSegment.SelfList == seedPointInfo.SeedPoints[i].Hint)
				{
					if (i == 0)
					{
						penalizeIniitialSegment = false;
					}
					if (seedPointInfo.SeedPoints[i].Hint.IsHorizontalList())
					{
						generationPoint.X += 1.0;
					}
					else
					{
						generationPoint.Y += 1.0;
					}
					break;
				}
			}
		}
		UpdateScoreData(lineSegment2, generationPoint, lineSegment.GenerationPoint, ref scoreData, flag, penalizeIniitialSegment, highTowerRouter);
		scoreData.Weight += lineSegment.Weight;
		lineSegment.ScoreData = scoreData;
	}

	private static void UpdateScoreData(RoutingLineSegment lineSegment, Point beginPoint, Point pointOnLine, ref ScoreData scoreData, bool isInitialSegment, bool penalizeIniitialSegment, HightowerRouter autoRouter)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		if (isInitialSegment)
		{
			scoreData.NumberOfCrossings = 0;
			scoreData.NumberOfBends = 0;
			scoreData.Length = 0.0;
			scoreData.Initialized = false;
			scoreData.HadANonEmptySegment = false;
			scoreData.PenalizeInitialSegment = penalizeIniitialSegment;
		}
		scoreData.Initialized = true;
		if (pointOnLine == beginPoint)
		{
			return;
		}
		bool flag = Math.Abs(pointOnLine.Y - beginPoint.Y) < 0.0001;
		if (scoreData.HadANonEmptySegment)
		{
			if (!flag != !scoreData.MostRecentSegWasHoriz)
			{
				scoreData.NumberOfBends++;
			}
		}
		else
		{
			scoreData.HadANonEmptySegment = true;
		}
		scoreData.MostRecentSegWasHoriz = flag;
		if (lineSegment != null)
		{
			scoreData.NumberOfCrossings += lineSegment.NumCrossings(pointOnLine);
			scoreData.Weight = lineSegment.Weight;
		}
		if (!isInitialSegment)
		{
			scoreData.Length += DistanceScore(pointOnLine, beginPoint);
			if (autoRouter.Options.SnapWiresToGrid && lineSegment.GenerationLineIndex >= 0)
			{
				scoreData.Weight += GetGridLinePenalty(pointOnLine, autoRouter.Options, flag);
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "destinationLineList", Justification = "TODO")]
	internal static double CalculateScoreOfLine(HightowerRouter highTowerRouter, List<RoutingLineSegment>[] lineList, RoutingLineSegment sourceLineSegment, LineListType sourceLineListType, RoutingLineSegment destinationLineSegment, LineListType destinationLineList)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Point intersectionPoint = sourceLineSegment.GetIntersectionPoint(sourceLineListType, destinationLineSegment);
		return GetScoreForFullRoute(highTowerRouter, lineList, sourceLineSegment, destinationLineSegment, intersectionPoint);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "fullRoute", Justification = "TODO")]
	internal static double GetScore(double pathLength, int bendsCount, int crossingCount, int penalty, double weight, HightowerRouter router, bool fullRoute)
	{
		return pathLength + (double)(bendsCount * router.Options.BendCost) + (double)(crossingCount * router.Options.CrossingCost) + (double)penalty + weight;
	}

	internal static double DistanceScore(Point escapePoint, SeedPointInfo goals, HightowerRouter autoRouter)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		double num = 2147483647.0;
		foreach (SeedPoint seedPoint in goals.SeedPoints)
		{
			double val = DistanceScore(escapePoint, seedPoint.Point);
			num = Math.Min(num, val);
		}
		Point startPoint = autoRouter.StartPoint;
		double x = startPoint.X;
		Point endPoint = autoRouter.EndPoint;
		double num2 = Math.Min(x, endPoint.X);
		Point startPoint2 = autoRouter.StartPoint;
		double x2 = startPoint2.X;
		Point endPoint2 = autoRouter.EndPoint;
		double num3 = Math.Max(x2, endPoint2.X);
		if (Math.Abs(num2 - num3) > WireJoint.JointDoubleEpsilon)
		{
			double num4;
			if (escapePoint.X < num2)
			{
				num4 = num2 - escapePoint.X;
			}
			else
			{
				num4 = ((escapePoint.X > num3) ? (escapePoint.X - num3) : 0.0);
			}
			if (num4 > 0.0)
			{
				num += num4 * autoRouter.Options.HorizontalBackEdgePenalty;
			}
		}
		Point startPoint3 = autoRouter.StartPoint;
		double y = startPoint3.Y;
		Point endPoint3 = autoRouter.EndPoint;
		double num5 = Math.Min(y, endPoint3.Y);
		Point startPoint4 = autoRouter.StartPoint;
		double y2 = startPoint4.Y;
		Point endPoint4 = autoRouter.EndPoint;
		double num6 = Math.Max(y2, endPoint4.Y);
		if (Math.Abs(num5 - num6) > WireJoint.JointDoubleEpsilon)
		{
			double num7;
			if (escapePoint.Y < num5)
			{
				num7 = num5 - escapePoint.Y;
			}
			else
			{
				num7 = ((escapePoint.Y > num6) ? (escapePoint.Y - num6) : 0.0);
			}
			if (num7 > 0.0)
			{
				num += num7 * autoRouter.Options.VerticalBackEdgePenalty;
			}
		}
		return num;
	}

	internal static double DistanceScore(Point p1, Point p2)
	{
		return Math.Abs(p1.X - p2.X) + Math.Abs(p1.Y - p2.Y);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal static double DistanceScoreWithLastRoutedPenalty(Point p1, Point p2, HightowerRouter autoRouter)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		double num = DistanceScore(p1, p2);
		if (autoRouter != null && autoRouter.LastRoutedBendPoints.Any())
		{
			double num2 = DistanceScore(p1, autoRouter.LastRoutedBendPoints.First());
			foreach (Point lastRoutedBendPoint in autoRouter.LastRoutedBendPoints)
			{
				num2 = Math.Min(num2, DistanceScore(p1, lastRoutedBendPoint));
			}
			num += num2;
		}
		return num;
	}
}
