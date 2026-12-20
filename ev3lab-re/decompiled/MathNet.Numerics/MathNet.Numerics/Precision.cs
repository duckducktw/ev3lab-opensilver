using System;
using System.Collections.Generic;
using System.Numerics;

namespace MathNet.Numerics;

public static class Precision
{
	private const int BinaryBaseNumber = 2;

	private const int DoublePrecision = 53;

	private const int SinglePrecision = 24;

	private static readonly double _doubleMachinePrecision;

	private static readonly double _singleMachinePrecision;

	private static readonly int _numberOfDecimalPlacesForDoubles;

	private static readonly int _numberOfDecimalPlacesForFloats;

	private static readonly double _defaultDoubleRelativeAccuracy;

	private static readonly float _defaultSingleRelativeAccuracy;

	public static double DoubleMachinePrecision => _doubleMachinePrecision;

	public static double SingleMachinePrecision => _singleMachinePrecision;

	public static int NumberOfDecimalPlacesForFloats => _numberOfDecimalPlacesForFloats;

	public static int NumberOfDecimalPlacesForDoubles => _numberOfDecimalPlacesForDoubles;

	static Precision()
	{
		_doubleMachinePrecision = Math.Pow(2.0, -53.0);
		_singleMachinePrecision = Math.Pow(2.0, -24.0);
		_defaultDoubleRelativeAccuracy = _doubleMachinePrecision * 10.0;
		_defaultSingleRelativeAccuracy = (float)(_singleMachinePrecision * 10.0);
		_numberOfDecimalPlacesForFloats = (int)Math.Ceiling(Math.Abs(Math.Log10(_singleMachinePrecision)));
		_numberOfDecimalPlacesForDoubles = (int)Math.Ceiling(Math.Abs(Math.Log10(_doubleMachinePrecision)));
	}

	public static int Magnitude(this double value)
	{
		if (value.Equals(0.0))
		{
			return 0;
		}
		double num = Math.Log10(Math.Abs(value));
		if (num < 0.0)
		{
			return (int)Truncate(num - 1.0);
		}
		return (int)Truncate(num);
	}

	public static int Magnitude(this float value)
	{
		if (value.Equals(0f))
		{
			return 0;
		}
		float num = Convert.ToSingle(Math.Log10(Math.Abs(value)));
		if (num < 0f)
		{
			return (int)Truncate(num - 1f);
		}
		return (int)Truncate(num);
	}

	public static double GetMagnitudeScaledValue(this double value)
	{
		if (value.Equals(0.0))
		{
			return value;
		}
		int num = value.Magnitude();
		return value * Math.Pow(10.0, -num);
	}

	private static long GetLongFromDouble(double value)
	{
		return DoubleToInt64Bits(value);
	}

	private static long GetDirectionalLongFromDouble(double value)
	{
		long longFromDouble = GetLongFromDouble(value);
		if (longFromDouble < 0)
		{
			return long.MinValue - longFromDouble;
		}
		return longFromDouble;
	}

	private static int GetDirectionalIntFromFloat(float value)
	{
		int num = FloatToInt32Bits(value);
		if (num < 0)
		{
			return int.MinValue - num;
		}
		return num;
	}

	public static double Increment(this double value)
	{
		return value.Increment(1);
	}

	public static double Increment(this double value, int count)
	{
		if (double.IsInfinity(value) || double.IsNaN(value) || count == 0)
		{
			return value;
		}
		if (count < 0)
		{
			return value.Decrement(-count);
		}
		long longFromDouble = GetLongFromDouble(value);
		longFromDouble = ((longFromDouble >= 0) ? (longFromDouble + count) : (longFromDouble - count));
		if (longFromDouble == long.MinValue)
		{
			return 0.0;
		}
		return Int64BitsToDouble(longFromDouble);
	}

	public static double Decrement(this double value)
	{
		return value.Decrement(1);
	}

	public static double Decrement(this double value, int count)
	{
		if (double.IsInfinity(value) || double.IsNaN(value) || count == 0)
		{
			return value;
		}
		if (count < 0)
		{
			return value.Decrement(-count);
		}
		long num = GetLongFromDouble(value);
		if (num == 0)
		{
			num = long.MinValue;
		}
		num = ((num >= 0) ? (num - count) : (num + count));
		return Int64BitsToDouble(num);
	}

	public static double CoerceZero(this double a, int maxNumbersBetween)
	{
		return a.CoerceZero((long)maxNumbersBetween);
	}

	public static double CoerceZero(this double a, long maxNumbersBetween)
	{
		if (maxNumbersBetween < 0)
		{
			throw new ArgumentOutOfRangeException("maxNumbersBetween");
		}
		if (double.IsInfinity(a) || double.IsNaN(a))
		{
			return a;
		}
		if (0.0.NumbersBetween(a) <= (ulong)maxNumbersBetween)
		{
			return 0.0;
		}
		return a;
	}

	public static double CoerceZero(this double a, double maximumAbsoluteError)
	{
		if (maximumAbsoluteError < 0.0)
		{
			throw new ArgumentOutOfRangeException("maximumAbsoluteError");
		}
		if (double.IsInfinity(a) || double.IsNaN(a))
		{
			return a;
		}
		if (Math.Abs(a) < maximumAbsoluteError)
		{
			return 0.0;
		}
		return a;
	}

	public static double CoerceZero(this double a)
	{
		return a.CoerceZero(_doubleMachinePrecision);
	}

	public static void RangeOfMatchingFloatingPointNumbers(this double value, long maxNumbersBetween, out double bottomRangeEnd, out double topRangeEnd)
	{
		if (maxNumbersBetween < 1)
		{
			throw new ArgumentOutOfRangeException("maxNumbersBetween");
		}
		if (double.IsInfinity(value))
		{
			topRangeEnd = value;
			bottomRangeEnd = value;
			return;
		}
		if (double.IsNaN(value))
		{
			topRangeEnd = double.NaN;
			bottomRangeEnd = double.NaN;
			return;
		}
		long longFromDouble = GetLongFromDouble(value);
		if (longFromDouble < 0)
		{
			if (Math.Abs(long.MinValue - longFromDouble) < maxNumbersBetween)
			{
				topRangeEnd = Int64BitsToDouble(maxNumbersBetween + (long.MinValue - longFromDouble));
			}
			else
			{
				topRangeEnd = Int64BitsToDouble(longFromDouble - maxNumbersBetween);
			}
			if (Math.Abs(longFromDouble) < maxNumbersBetween)
			{
				bottomRangeEnd = double.MinValue;
			}
			else
			{
				bottomRangeEnd = Int64BitsToDouble(longFromDouble + maxNumbersBetween);
			}
		}
		else
		{
			if (long.MaxValue - longFromDouble < maxNumbersBetween)
			{
				topRangeEnd = double.MaxValue;
			}
			else
			{
				topRangeEnd = Int64BitsToDouble(longFromDouble + maxNumbersBetween);
			}
			if (longFromDouble > maxNumbersBetween)
			{
				bottomRangeEnd = Int64BitsToDouble(longFromDouble - maxNumbersBetween);
			}
			else
			{
				bottomRangeEnd = Int64BitsToDouble(long.MinValue + (maxNumbersBetween - longFromDouble));
			}
		}
	}

	public static double MaximumMatchingFloatingPointNumber(this double value, long maxNumbersBetween)
	{
		value.RangeOfMatchingFloatingPointNumbers(maxNumbersBetween, out var _, out var topRangeEnd);
		return topRangeEnd;
	}

	public static double MinimumMatchingFloatingPointNumber(this double value, long maxNumbersBetween)
	{
		value.RangeOfMatchingFloatingPointNumbers(maxNumbersBetween, out var bottomRangeEnd, out var _);
		return bottomRangeEnd;
	}

	public static void RangeOfMatchingNumbers(this double value, double relativeDifference, out long bottomRangeEnd, out long topRangeEnd)
	{
		if (relativeDifference < 0.0)
		{
			throw new ArgumentOutOfRangeException("relativeDifference");
		}
		if (double.IsInfinity(value))
		{
			throw new ArgumentOutOfRangeException("value");
		}
		if (double.IsNaN(value))
		{
			throw new ArgumentOutOfRangeException("value");
		}
		if (value.Equals(0.0))
		{
			topRangeEnd = GetLongFromDouble(relativeDifference);
			bottomRangeEnd = topRangeEnd;
			return;
		}
		long directionalLongFromDouble = GetDirectionalLongFromDouble(value + relativeDifference * Math.Abs(value));
		long directionalLongFromDouble2 = GetDirectionalLongFromDouble(value - relativeDifference * Math.Abs(value));
		long directionalLongFromDouble3 = GetDirectionalLongFromDouble(value);
		topRangeEnd = Math.Abs(directionalLongFromDouble - directionalLongFromDouble3);
		bottomRangeEnd = Math.Abs(directionalLongFromDouble3 - directionalLongFromDouble2);
	}

	[CLSCompliant(false)]
	public static ulong NumbersBetween(this double a, double b)
	{
		if (double.IsNaN(a) || double.IsInfinity(a))
		{
			throw new ArgumentOutOfRangeException("a");
		}
		if (double.IsNaN(b) || double.IsInfinity(b))
		{
			throw new ArgumentOutOfRangeException("b");
		}
		long directionalLongFromDouble = GetDirectionalLongFromDouble(a);
		long directionalLongFromDouble2 = GetDirectionalLongFromDouble(b);
		if (!(a >= b))
		{
			return (ulong)(directionalLongFromDouble2 - directionalLongFromDouble);
		}
		return (ulong)(directionalLongFromDouble - directionalLongFromDouble2);
	}

	public static bool AlmostEqual(this double a, double b)
	{
		double diff = a - b;
		return a.AlmostEqualWithError(b, diff, _defaultDoubleRelativeAccuracy);
	}

	public static bool AlmostEqual(this float a, float b)
	{
		double diff = a - b;
		return AlmostEqualWithError(a, b, diff, _defaultSingleRelativeAccuracy);
	}

	public static bool AlmostEqual(this Complex a, Complex b)
	{
		double diff = a.NormOfDifference(b);
		return a.Norm().AlmostEqualWithError(b.Norm(), diff, _defaultDoubleRelativeAccuracy);
	}

	public static bool AlmostEqual(this Complex32 a, Complex32 b)
	{
		double diff = ((IPrecisionSupport<Complex32>)a).NormOfDifference(b);
		return ((IPrecisionSupport<Complex32>)a).Norm().AlmostEqualWithError(((IPrecisionSupport<Complex32>)b).Norm(), diff, _defaultSingleRelativeAccuracy);
	}

	public static bool AlmostEqual<T>(this T a, T b) where T : IPrecisionSupport<T>
	{
		T otherValue = b;
		double diff = a.NormOfDifference(otherValue);
		return a.Norm().AlmostEqualWithError(b.Norm(), diff, _defaultDoubleRelativeAccuracy);
	}

	public static bool AlmostEqualWithError(this Complex a, Complex b, double maximumError)
	{
		double diff = a.NormOfDifference(b);
		return a.Norm().AlmostEqualWithError(b.Norm(), diff, maximumError);
	}

	public static bool AlmostEqualWithError(this float a, float b, double maximumError)
	{
		return AlmostEqualWithError(a, b, a - b, maximumError);
	}

	public static bool AlmostEqualWithError(this double a, double b, double maximumError)
	{
		return a.AlmostEqualWithError(b, a - b, maximumError);
	}

	public static bool AlmostEqualListWithError(this IList<double> a, IList<double> b, double maximumError)
	{
		if (a == null && b == null)
		{
			return true;
		}
		if (a == null || b == null || a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (!a[i].AlmostEqualWithError(b[i], a[i] - b[i], maximumError))
			{
				return false;
			}
		}
		return true;
	}

	public static bool AlmostEqualListWithError(this IList<Complex> a, IList<Complex> b, double maximumError)
	{
		if (a == null && b == null)
		{
			return true;
		}
		if (a == null || b == null || a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (!a[i].Norm().AlmostEqualWithError(b[i].Norm(), a[i].NormOfDifference(b[i]), maximumError))
			{
				return false;
			}
		}
		return true;
	}

	public static bool AlmostEqualWithError<T>(this T a, T b, double maximumError) where T : IPrecisionSupport<T>
	{
		double a2 = a.Norm();
		double b2 = b.Norm();
		T otherValue = b;
		return a2.AlmostEqualWithError(b2, a.NormOfDifference(otherValue), maximumError);
	}

	public static bool AlmostEqualListWithError<T>(this IList<T> a, IList<T> b, double maximumError) where T : IPrecisionSupport<T>
	{
		if (a == null && b == null)
		{
			return true;
		}
		if (a == null || b == null || a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (!a[i].Norm().AlmostEqualWithError(b[i].Norm(), a[i].NormOfDifference(b[i]), maximumError))
			{
				return false;
			}
		}
		return true;
	}

	public static bool AlmostEqualWithError(this double a, double b, double diff, double maximumError)
	{
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			return a == b;
		}
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return false;
		}
		if (Math.Abs(a) < _doubleMachinePrecision || Math.Abs(b) < _doubleMachinePrecision)
		{
			return a.AlmostEqualWithAbsoluteError(b, diff, maximumError);
		}
		return a.AlmostEqualWithRelativeError(b, diff, maximumError);
	}

	public static bool AlmostEqualWithAbsoluteError(this double a, double b, double diff, double maximumAbsoluteError)
	{
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			return a == b;
		}
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return false;
		}
		return Math.Abs(diff) < maximumAbsoluteError;
	}

	public static bool AlmostEqualWithRelativeError(this double a, double b, double diff, double maximumRelativeError)
	{
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			return a == b;
		}
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return false;
		}
		if ((a == 0.0 && Math.Abs(b) < maximumRelativeError) || (b == 0.0 && Math.Abs(a) < maximumRelativeError))
		{
			return true;
		}
		return Math.Abs(diff) < maximumRelativeError * Math.Max(Math.Abs(a), Math.Abs(b));
	}

	public static bool AlmostEqualInDecimalPlaces(this double a, double b, int decimalPlaces)
	{
		if (decimalPlaces <= 0)
		{
			throw new ArgumentOutOfRangeException("decimalPlaces");
		}
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return false;
		}
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			return a == b;
		}
		if (Math.Abs(a) < _doubleMachinePrecision || Math.Abs(b) < _doubleMachinePrecision)
		{
			return a.AlmostEqualWithAbsoluteDecimalPlaces(b, decimalPlaces);
		}
		if (a.Equals(b))
		{
			return true;
		}
		return a.AlmostEqualWithRelativeDecimalPlaces(b, decimalPlaces);
	}

	public static bool AlmostEqualInDecimalPlaces(this float a, float b, int decimalPlaces)
	{
		if (decimalPlaces <= 0)
		{
			throw new ArgumentOutOfRangeException("decimalPlaces");
		}
		if (float.IsNaN(a) || float.IsNaN(b))
		{
			return false;
		}
		if (float.IsInfinity(a) || float.IsInfinity(b))
		{
			return a == b;
		}
		if ((double)Math.Abs(a) < _doubleMachinePrecision || (double)Math.Abs(b) < _doubleMachinePrecision)
		{
			return a.AlmostEqualWithAbsoluteDecimalPlaces(b, decimalPlaces);
		}
		if (a.Equals(b))
		{
			return true;
		}
		return a.AlmostEqualWithRelativeDecimalPlaces(b, decimalPlaces);
	}

	private static bool AlmostEqualWithRelativeDecimalPlaces(this double a, double b, int decimalPlaces)
	{
		int num = a.Magnitude();
		int num2 = b.Magnitude();
		if (Math.Max(num, num2) > Math.Min(num, num2) + 1)
		{
			return false;
		}
		double num3 = Math.Pow(10.0, -(decimalPlaces - 1));
		double num4 = num3 / 2.0;
		if (a > b)
		{
			return a * Math.Pow(10.0, -num) - num4 < b * Math.Pow(10.0, -num);
		}
		return b * Math.Pow(10.0, -num2) - num4 < a * Math.Pow(10.0, -num2);
	}

	private static bool AlmostEqualWithRelativeDecimalPlaces(this float a, float b, int decimalPlaces)
	{
		int num = a.Magnitude();
		int num2 = b.Magnitude();
		if (Math.Max(num, num2) > Math.Min(num, num2) + 1)
		{
			return false;
		}
		float num3 = (float)Math.Pow(10.0, -(decimalPlaces - 1));
		float num4 = num3 / 2f;
		if (a > b)
		{
			return a * (float)Math.Pow(10.0, -num) - num4 < b * (float)Math.Pow(10.0, -num);
		}
		return b * (float)Math.Pow(10.0, -num2) - num4 < a * (float)Math.Pow(10.0, -num2);
	}

	private static bool AlmostEqualWithAbsoluteDecimalPlaces(this double a, double b, int decimalPlaces)
	{
		double num = Math.Pow(10.0, -(decimalPlaces - 1));
		return Math.Abs(a - b) < num / 2.0;
	}

	private static bool AlmostEqualWithAbsoluteDecimalPlaces(this float a, float b, int decimalPlaces)
	{
		float num = (float)Math.Pow(10.0, -(decimalPlaces - 1));
		return Math.Abs(a - b) < num / 2f;
	}

	public static bool AlmostEqual(this double a, double b, long maxNumbersBetween)
	{
		if (maxNumbersBetween < 1)
		{
			throw new ArgumentOutOfRangeException("maxNumbersBetween");
		}
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			return a == b;
		}
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return false;
		}
		long directionalLongFromDouble = GetDirectionalLongFromDouble(a);
		long directionalLongFromDouble2 = GetDirectionalLongFromDouble(b);
		if (!(a > b))
		{
			return directionalLongFromDouble + maxNumbersBetween >= directionalLongFromDouble2;
		}
		return directionalLongFromDouble2 + maxNumbersBetween >= directionalLongFromDouble;
	}

	public static bool AlmostEqual(this float a, float b, int maxNumbersBetween)
	{
		if (maxNumbersBetween < 1)
		{
			throw new ArgumentOutOfRangeException("maxNumbersBetween");
		}
		if (float.IsInfinity(a) || float.IsInfinity(b))
		{
			return a == b;
		}
		if (float.IsNaN(a) || float.IsNaN(b))
		{
			return false;
		}
		int directionalIntFromFloat = GetDirectionalIntFromFloat(a);
		int directionalIntFromFloat2 = GetDirectionalIntFromFloat(b);
		if (!(a > b))
		{
			return directionalIntFromFloat + maxNumbersBetween >= directionalIntFromFloat2;
		}
		return directionalIntFromFloat2 + maxNumbersBetween >= directionalIntFromFloat;
	}

	public static bool IsLarger(this double a, double b, long maxNumbersBetween)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return false;
		}
		return a.CompareTo(b, maxNumbersBetween) > 0;
	}

	public static bool IsLargerWithDecimalPlaces(this double a, double b, int decimalPlaces)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return false;
		}
		return a.CompareToInDecimalPlaces(b, decimalPlaces) > 0;
	}

	public static bool IsSmaller(this double a, double b, long maxNumbersBetween)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return false;
		}
		return a.CompareTo(b, maxNumbersBetween) < 0;
	}

	public static bool IsSmaller(this float a, float b, long maxNumbersBetween)
	{
		if (float.IsNaN(a) || float.IsNaN(b))
		{
			return false;
		}
		return CompareTo(a, b, maxNumbersBetween) < 0;
	}

	public static bool IsSmallerWithDecimalPlaces(this double a, double b, int decimalPlaces)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return false;
		}
		return a.CompareToInDecimalPlaces(b, decimalPlaces) < 0;
	}

	public static bool IsSmallerWithDecimalPlaces(this float a, float b, int decimalPlaces)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return false;
		}
		return CompareToInDecimalPlaces(a, b, decimalPlaces) < 0;
	}

	public static int CompareTo(this double a, double b, long maxNumbersBetween)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return a.CompareTo(b);
		}
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			return a.CompareTo(b);
		}
		if (a.AlmostEqual(b, maxNumbersBetween))
		{
			return 0;
		}
		return a.CompareTo(b);
	}

	public static int CompareToInDecimalPlaces(this double a, double b, int decimalPlaces)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return a.CompareTo(b);
		}
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			return a.CompareTo(b);
		}
		if (a.AlmostEqualInDecimalPlaces(b, decimalPlaces))
		{
			return 0;
		}
		return a.CompareTo(b);
	}

	public static double EpsilonOf(this double value)
	{
		if (double.IsInfinity(value) || double.IsNaN(value))
		{
			return double.NaN;
		}
		long num = DoubleToInt64Bits(value);
		if (num == 0)
		{
			num++;
			return Int64BitsToDouble(num) - value;
		}
		if (num-- < 0)
		{
			return Int64BitsToDouble(num) - value;
		}
		return value - Int64BitsToDouble(num);
	}

	public static double PositiveEpsilonOf(this double value)
	{
		return 2.0 * value.EpsilonOf();
	}

	internal static int FloatToInt32Bits(float value)
	{
		return BitConverter.ToInt32(BitConverter.GetBytes(value), 0);
	}

	internal static long DoubleToInt64Bits(double value)
	{
		return BitConverter.ToInt64(BitConverter.GetBytes(value), 0);
	}

	internal static double Int64BitsToDouble(long value)
	{
		return BitConverter.ToDouble(BitConverter.GetBytes(value), 0);
	}

	internal static double Truncate(double value)
	{
		if (!(value >= 0.0))
		{
			return Math.Ceiling(value);
		}
		return Math.Floor(value);
	}
}
