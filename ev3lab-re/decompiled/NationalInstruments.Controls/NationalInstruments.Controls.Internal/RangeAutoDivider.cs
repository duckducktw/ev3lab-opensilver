using System;
using System.Collections.Generic;
using System.Diagnostics;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class RangeAutoDivider<TData>
{
	public Range<TData> Range { get; set; }

	public TData[] SubdivideRange(int desiredSubdivisions, DivisionType divisionType)
	{
		desiredSubdivisions.GuardParam("desiredSubdivisions").IsInRange(desiredSubdivisions >= 0, "Number of subdivisions must be non-negative.", new object[0]);
		switch (desiredSubdivisions)
		{
		case 0:
			return Default<TData>.EmptyArray;
		case 1:
			desiredSubdivisions = 2;
			return CalculateSubdivisions(desiredSubdivisions, divisionType);
		default:
			return CalculateSubdivisions(desiredSubdivisions, divisionType);
		}
	}

	[DebuggerHidden]
	private static double ToDouble(TData value)
	{
		return DataConverter.Convert<double>(value);
	}

	private TData[] CalculateSubdivisions(int desiredSubdivisions, DivisionType divisionType)
	{
		double num = ToDouble(Range.Minimum);
		double num2 = ToDouble(Range.Maximum);
		double num3 = CalculateAutoTicks(desiredSubdivisions);
		double num4 = CalculateSmallestTickValue(0.0, num, num3);
		int capacity = CalculateTickCount(num4, num3);
		double num5 = num4;
		List<TData> list = new List<TData>(capacity);
		int num6 = 0;
		while (num5 - num2 < 1E-06 && num5 - num2 < num3 && num4 + (double)num6 * num3 <= num2)
		{
			double num7 = Math.Round(num5, 7);
			TData item = DataConverter.Convert<TData>(num7);
			if (list.Count == 0 || !item.Equals(list[list.Count - 1]))
			{
				list.Add(item);
			}
			num5 += num3;
			if (divisionType == DivisionType.MajorDivisions)
			{
				num5 = RoundToSignificantDigits(num5);
			}
			num6++;
		}
		double num8 = ToDouble(list[0]);
		if (num8 > num)
		{
			list.Insert(0, Range.Minimum);
		}
		double num9 = ToDouble(list[list.Count - 1]);
		if (num9 < num2)
		{
			list.Add(Range.Maximum);
		}
		return list.ToArray();
	}

	private static double RoundToSignificantDigits(double value)
	{
		double num = value;
		bool flag = false;
		if (value == Math.Floor(value))
		{
			return value;
		}
		if (value == 0.0)
		{
			return 0.0;
		}
		if (value < 0.0)
		{
			flag = true;
		}
		value = Math.Abs(value);
		double num2 = Math.Floor(Math.Log10(value));
		double value2 = value * Math.Pow(10.0, 0.0 - num2);
		value2 = Math.Round(value2, 14);
		num = value2 * Math.Pow(10.0, num2);
		if (flag)
		{
			num = 0.0 - Math.Abs(num);
		}
		return num;
	}

	private double CalculateAutoTicks(int divisionsEstimate)
	{
		double num = ToDouble(Range.Minimum);
		double num2 = ToDouble(Range.Maximum);
		double num3 = 0.0;
		if (num != num2)
		{
			num3 = CalculateNiceInterval(num, num2, divisionsEstimate);
			double num4 = num2 - num;
			if (num3 > num4)
			{
				num3 = NiceNumber(num4, round: false);
			}
		}
		return num3;
	}

	private int CalculateTickCount(double firstTickValue, double divisionInterval)
	{
		double num = 1.0 + Math.Round((ToDouble(Range.Maximum) - firstTickValue) / divisionInterval);
		if (!(num > 2147483647.0))
		{
			return (int)num;
		}
		return 360;
	}

	private static double CalculateSmallestTickValue(double baseVal, double minimum, double interval)
	{
		double num = Math.Ceiling((minimum - baseVal) / interval);
		return baseVal + interval * num;
	}

	private static double CalculateNiceInterval(double min, double max, int divisionsEstimate)
	{
		double num = NiceNumber(max - min, round: false);
		if (double.IsInfinity(num))
		{
			return double.MaxValue;
		}
		_ = num / (max - min);
		return NiceNumber(num / (double)divisionsEstimate, round: true);
	}

	private static double NiceNumber(double x, bool round)
	{
		double y = Math.Floor(Math.Log10(x));
		double num = x / Math.Pow(10.0, y);
		double num2;
		if (round)
		{
			if (num < 1.5)
			{
				num2 = 1.0;
			}
			else if (num < 3.0)
			{
				num2 = 2.0;
			}
			else
			{
				num2 = ((!(num < 7.0)) ? 10.0 : 5.0);
			}
		}
		else if (num <= 1.0)
		{
			num2 = 1.0;
		}
		else if (num <= 2.0)
		{
			num2 = 2.0;
		}
		else
		{
			num2 = ((!(num <= 5.0)) ? 10.0 : 5.0);
		}
		return num2 * Math.Pow(10.0, y);
	}
}
