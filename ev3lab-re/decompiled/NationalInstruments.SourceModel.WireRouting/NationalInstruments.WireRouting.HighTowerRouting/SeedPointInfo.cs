using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
public class SeedPointInfo
{
	internal const int MaxTypeOfLines = 4;

	private Point _wirePoint;

	internal Point HotPoint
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

	internal List<SeedPoint> SeedPoints { get; set; }

	internal SeedPointInfo()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		HotPoint = default;
		SeedPoints = new List<SeedPoint>();
	}

	internal void Sort(Point wirePoint)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		_wirePoint = wirePoint;
		SeedPoints.Sort(ComparePoints);
	}

	private int ComparePoints(SeedPoint p1, SeedPoint p2)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		if (p1.Hint != p2.Hint && (p1.Hint != LineListType.InvalidDirection || p2.Hint != LineListType.InvalidDirection))
		{
			if (p1.Hint != LineListType.SourceVertical && p1.Hint != LineListType.DestinationVertical)
			{
				if (p2.Hint != LineListType.SourceVertical && p2.Hint != LineListType.DestinationVertical)
				{
					return 0;
				}
				return 1;
			}
			return -1;
		}
		Point point = p1.Point;
		double num = point.X - _wirePoint.X;
		Point point2 = p1.Point;
		double num2 = num * (point2.X - _wirePoint.X);
		Point point3 = p1.Point;
		double num3 = point3.Y - _wirePoint.Y;
		Point point4 = p1.Point;
		double num4 = num2 + num3 * (point4.Y - _wirePoint.Y);
		Point point5 = p2.Point;
		double num5 = point5.X - _wirePoint.X;
		Point point6 = p2.Point;
		double num6 = num5 * (point6.X - _wirePoint.X);
		Point point7 = p2.Point;
		double num7 = point7.Y - _wirePoint.Y;
		Point point8 = p2.Point;
		double num8 = num6 + num7 * (point8.Y - _wirePoint.Y);
		double num9 = num4 - num8;
		if (!(num9 < 0.0))
		{
			if (!(num9 > 0.0))
			{
				return 0;
			}
			return 1;
		}
		return -1;
	}
}
