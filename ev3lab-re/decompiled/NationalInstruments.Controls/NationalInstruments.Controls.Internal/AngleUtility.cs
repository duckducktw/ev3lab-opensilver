using System;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Data.Primitives;

namespace NationalInstruments.Controls.Internal;

internal static class AngleUtility
{
	public const double QuarterCircleDegrees = 90.0;

	public const double HalfCircleDegrees = 180.0;

	public const double FullCircleDegrees = 360.0;

	public const double FullCircleRadians = Math.PI * 2.0;

	public static double GetInverseAngle(Point target, Size area)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Point center = new Point(area.Width / 2.0, area.Height / 2.0);
		return GetInverseAngle(target, center);
	}

	public static double GetInverseAngle(Point target, Point center)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(target.X - center.X, center.Y - target.Y);
		double radians = Math.Atan2(val.Y, val.X);
		return RadiansToDegrees(radians);
	}

	public static double GetAbsoluteAngle(Point target, Point center)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		double num = GetInverseAngle(target, center);
		if (num < 0.0)
		{
			num = 360.0 + num;
		}
		return 360.0 - num;
	}

	public static double GetMinimumCircularAngle(double angle1, double angle2)
	{
		double value = angle1 - angle2;
		return value.NearestModulus(360.0);
	}

	public static double GetMinimumNegativeCircularAngleFromAngle1(double angle1, double angle2)
	{
		angle1 = ModAngleToBetween0And360(angle1);
		angle2 = ModAngleToBetween0And360(angle2);
		if (angle2 > angle1)
		{
			return 360.0 - (angle2 - angle1);
		}
		return angle1 - angle2;
	}

	public static double ModAngleToBetween0And360(double angle)
	{
		double num = angle % 360.0;
		if (num < 0.0)
		{
			num += 360.0;
		}
		return num;
	}

	public static double ModAngleToBetweenNegAndPos360(double angle, bool inclusive)
	{
		bool flag = angle < 0.0;
		double num = ModAngleToBetween0And360(Math.Abs(angle));
		if (inclusive && num == 0.0 && angle != 0.0)
		{
			num = 360.0;
		}
		if (flag)
		{
			num = 0.0 - num;
		}
		return num;
	}

	private static void OffsetStartToZeroAndSweepPositive(double startAngle, double sweepAngle, double currentAngle, out double offsetStartAngle, out double offsetEndAngle, out double offsetCurrentAngle)
	{
		offsetStartAngle = 0.0;
		if (sweepAngle >= 0.0)
		{
			offsetEndAngle = offsetStartAngle + sweepAngle;
			offsetCurrentAngle = ModAngleToBetween0And360(currentAngle - startAngle);
		}
		else
		{
			offsetEndAngle = offsetStartAngle - sweepAngle;
			offsetCurrentAngle = ModAngleToBetween0And360(startAngle - currentAngle);
		}
	}

	public static double PinAnglePercentWithoutWraparound(double startAngle, double sweepAngle, double lastCoercedPercent, double currentAngle)
	{
		OffsetStartToZeroAndSweepPositive(startAngle, sweepAngle, currentAngle, out var offsetStartAngle, out var offsetEndAngle, out currentAngle);
		LinearRangeDataMapper<double, double, DoubleDescriptor> linearRangeDataMapper = new LinearRangeDataMapper<double, double, DoubleDescriptor>();
		Range<double> range = new Range<double>(offsetStartAngle, offsetEndAngle);
		linearRangeDataMapper.Range = range;
		linearRangeDataMapper.TryInverseMap(lastCoercedPercent, out var value);
		double minimumNegativeCircularAngleFromAngle = GetMinimumNegativeCircularAngleFromAngle1(value, currentAngle);
		double num;
		if (currentAngle <= value)
		{
			num = ((!(minimumNegativeCircularAngleFromAngle < 180.0)) ? 1.0 : (currentAngle / offsetEndAngle));
		}
		else if (currentAngle <= offsetEndAngle)
		{
			num = ((!(minimumNegativeCircularAngleFromAngle > 180.0)) ? 0.0 : (currentAngle / offsetEndAngle));
		}
		else
		{
			num = ((!(minimumNegativeCircularAngleFromAngle > 180.0)) ? 0.0 : 1.0);
		}
		if (sweepAngle < 0.0)
		{
			num = 1.0 - num;
		}
		return num;
	}

	public static double PinAnglePercent(double startAngle, double sweepAngle, double currentAngle)
	{
		OffsetStartToZeroAndSweepPositive(startAngle, sweepAngle, currentAngle, out var offsetStartAngle, out var offsetEndAngle, out var offsetCurrentAngle);
		double num3;
		if (offsetCurrentAngle > offsetEndAngle)
		{
			double num = Math.Abs(GetMinimumCircularAngle(currentAngle, startAngle));
			double num2 = Math.Abs(GetMinimumCircularAngle(currentAngle, startAngle + sweepAngle));
			num3 = ((num2 < num) ? 1.0 : 0.0);
		}
		else
		{
			double num4 = offsetCurrentAngle / (offsetEndAngle - offsetStartAngle);
			num3 = num4;
		}
		if (sweepAngle < 0.0)
		{
			num3 = 1.0 - num3;
		}
		return num3;
	}

	public static double PercentToAngleInRange(double percent, double startAngle, double sweepAngle)
	{
		double num = sweepAngle * percent;
		return startAngle + num;
	}

	public static double DegreesToRadians(double degrees)
	{
		return degrees * (Math.PI / 180.0);
	}

	public static double RadiansToDegrees(double radians)
	{
		return radians * (180.0 / Math.PI);
	}
}
