using System;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public struct RationalInt32 : IEquatable<RationalInt32>, IComparable<RationalInt32>
{
	private const string LogCategory = "RationalInt32";

	private const int MaxNumerator = int.MaxValue;

	private const int MinNumerator = int.MinValue;

	public static readonly RationalInt32 MaxValue = new RationalInt32(int.MaxValue);

	public static readonly RationalInt32 MinValue = new RationalInt32(int.MinValue);

	public static readonly RationalInt32 Zero = new RationalInt32(0);

	public static readonly RationalInt32 One = new RationalInt32(1);

	public static readonly RationalInt32 MinusOne = new RationalInt32(-1);

	private readonly int _numerator;

	private readonly int _denominator;

	public int Numerator => _numerator;

	public int Denominator
	{
		get
		{
			if (_denominator != 0)
			{
				return _denominator;
			}
			return 1;
		}
	}

	public RationalInt32(int numerator)
		: this(numerator, 1)
	{
	}

	public RationalInt32(int numerator, int denominator)
	{
		denominator.GuardParam("denominator").IsInRange(denominator != 0, "Denominator cannot be zero.", new object[0]);
		_numerator = numerator;
		_denominator = denominator;
	}

	public override string ToString()
	{
		int numerator = Numerator;
		int denominator = Denominator;
		return (denominator == 1) ? numerator.ToString() : (numerator + "⁄" + denominator);
	}

	public static bool IsNormalized(RationalInt32 value)
	{
		long num = GreatestCommonDivisor(value.Numerator, value.Denominator);
		return num == 1;
	}

	public static RationalInt32 Normalize(RationalInt32 value)
	{
		long numerator = value.Numerator;
		long denominator = value.Denominator;
		Normalize(ref numerator, ref denominator);
		RationalInt32 rationalInt = new RationalInt32(numerator, denominator);
		Log.Info("RationalInt32", "Normalized value of {0} to {1}.", value, rationalInt);
		return rationalInt;
	}

	public static implicit operator RationalInt32(int value)
	{
		Log.Verbose("RationalInt32", "Converting Int32 value {0} to RationalInt32.", value);
		return new RationalInt32(value, 1);
	}

	public static explicit operator RationalInt32(double value)
	{
		Log.Verbose("RationalInt32", "Converting Double value {0} to RationalInt32.", value);
		double num2;
		double num = (num2 = value);
		long num4;
		long num3 = (num4 = 1L);
		long num6;
		long num5 = (num6 = 0L);
		long num7;
		while (num6 * (num7 = (long)num2) + num4 <= int.MaxValue)
		{
			long num8 = num3 * num7 + num5;
			num5 = num3;
			num3 = num8;
			num8 = num6 * num7 + num4;
			num4 = num6;
			num6 = num8;
			if (num2 == (double)num7)
			{
				break;
			}
			num2 = 1.0 / (num2 - (double)num7);
			if (num2 > 2147483647.0)
			{
				break;
			}
		}
		long num9 = num3;
		long num10 = num6;
		double num11 = Math.Abs(num - (double)num9 / (double)num10);
		num7 = (int.MaxValue - num4) / num6;
		num3 = num3 * num7 + num5;
		num6 = num6 * num7 + num4;
		long num12 = num3;
		long num13 = num6;
		double num14 = Math.Abs(num - (double)num12 / (double)num13);
		long numerator;
		long denominator;
		double num15;
		if (num11 <= num14)
		{
			numerator = num9;
			denominator = num10;
			num15 = num11;
		}
		else
		{
			numerator = num12;
			denominator = num13;
			num15 = num14;
		}
		RationalInt32 rationalInt = new RationalInt32(numerator, denominator);
		Log.Verbose("RationalInt32", "Approximated Double value {0} with RationalInt32 value {1} ({2}, e={3}).", value, rationalInt, (double)rationalInt, num15);
		return rationalInt;
	}

	public static explicit operator int(RationalInt32 value)
	{
		return value.Numerator / value.Denominator;
	}

	public static explicit operator decimal(RationalInt32 value)
	{
		return (decimal)value.Numerator / (decimal)value.Denominator;
	}

	public static explicit operator double(RationalInt32 value)
	{
		return (double)value.Numerator / (double)value.Denominator;
	}

	public static RationalInt32 Negate(RationalInt32 value)
	{
		long num = value.Numerator;
		long denominator = value.Denominator;
		return new RationalInt32(-num, denominator);
	}

	public static RationalInt32 Inverse(RationalInt32 value)
	{
		return Divide(One, value);
	}

	public static RationalInt32 Add(RationalInt32 left, RationalInt32 right)
	{
		return Add(left.Numerator, left.Denominator, right.Numerator, right.Denominator);
	}

	public static RationalInt32 Subtract(RationalInt32 left, RationalInt32 right)
	{
		return Add(left.Numerator, left.Denominator, -right.Numerator, right.Denominator);
	}

	public static RationalInt32 Multiply(RationalInt32 left, RationalInt32 right)
	{
		return Multiply(left.Numerator, left.Denominator, right.Numerator, right.Denominator);
	}

	public static RationalInt32 Divide(RationalInt32 left, RationalInt32 right)
	{
		if (right.Numerator == 0)
		{
			throw ExceptionBuilder.DivideByZero();
		}
		return Multiply(left.Numerator, left.Denominator, right.Denominator, right.Numerator);
	}

	public static RationalInt32 operator +(RationalInt32 value)
	{
		return value;
	}

	public static RationalInt32 operator -(RationalInt32 value)
	{
		return Negate(value);
	}

	public static RationalInt32 operator ++(RationalInt32 value)
	{
		return Add(value, One);
	}

	public static RationalInt32 operator --(RationalInt32 value)
	{
		return Add(value, MinusOne);
	}

	public static RationalInt32 operator +(RationalInt32 left, RationalInt32 right)
	{
		return Add(left, right);
	}

	public static RationalInt32 operator -(RationalInt32 left, RationalInt32 right)
	{
		return Subtract(left, right);
	}

	public static RationalInt32 operator *(RationalInt32 left, RationalInt32 right)
	{
		return Multiply(left, right);
	}

	public static RationalInt32 operator /(RationalInt32 left, RationalInt32 right)
	{
		return Divide(left, right);
	}

	public override bool Equals(object obj)
	{
		if (obj is RationalInt32)
		{
			return Equals((RationalInt32)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		long numerator = Numerator;
		long denominator = Denominator;
		Normalize(ref numerator, ref denominator);
		return (((numerator << 5) + numerator) ^ denominator).GetHashCode();
	}

	public bool Equals(RationalInt32 other)
	{
		long n = Numerator;
		int denominator = Denominator;
		long n2 = other.Numerator;
		int denominator2 = other.Denominator;
		ExpandToCommonDenominator(ref n, denominator, ref n2, denominator2);
		return n == n2;
	}

	public static bool operator ==(RationalInt32 left, RationalInt32 right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(RationalInt32 left, RationalInt32 right)
	{
		return !left.Equals(right);
	}

	public int CompareTo(RationalInt32 other)
	{
		long n = Numerator;
		int denominator = Denominator;
		long n2 = other.Numerator;
		int denominator2 = other.Denominator;
		ExpandToCommonDenominator(ref n, denominator, ref n2, denominator2);
		return n.CompareTo(n2);
	}

	public static bool operator <(RationalInt32 left, RationalInt32 right)
	{
		return left.CompareTo(right) < 0;
	}

	public static bool operator <=(RationalInt32 left, RationalInt32 right)
	{
		return left.CompareTo(right) <= 0;
	}

	public static bool operator >(RationalInt32 left, RationalInt32 right)
	{
		return left.CompareTo(right) > 0;
	}

	public static bool operator >=(RationalInt32 left, RationalInt32 right)
	{
		return left.CompareTo(right) >= 0;
	}

	private RationalInt32(long numerator, long denominator)
	{
		if (!NormalizeIfNecssary(ref numerator, ref denominator))
		{
			throw ExceptionBuilder.Overflow();
		}
		_numerator = (int)numerator;
		_denominator = (int)denominator;
	}

	internal static long GreatestCommonDivisor(long left, long right)
	{
		long num = left;
		long num2 = right;
		while (num2 != 0)
		{
			long num3 = num2;
			num2 = num % num2;
			num = num3;
		}
		if (right < 0 == num < 0)
		{
			return num;
		}
		return -num;
	}

	private static bool IsValidInt32Value(long value)
	{
		if (value >= int.MinValue)
		{
			return value <= int.MaxValue;
		}
		return false;
	}

	private static bool NormalizeIfNecssary(ref long numerator, ref long denominator)
	{
		bool flag = IsValidInt32Value(numerator) && IsValidInt32Value(denominator);
		if (!flag)
		{
			Log.Info("RationalInt32", "Attempting to normalize rational numerator {0} and denominator {1} to bring values in range.", numerator, denominator);
			Normalize(ref numerator, ref denominator);
			flag = IsValidInt32Value(numerator) && IsValidInt32Value(denominator);
		}
		return flag;
	}

	private static void Normalize(ref long numerator, ref long denominator)
	{
		long num = GreatestCommonDivisor(numerator, denominator);
		numerator /= num;
		denominator /= num;
	}

	private static long ExpandToCommonDenominator(ref long n1, int d1, ref long n2, int d2)
	{
		long num;
		if (d1 == d2)
		{
			num = d1;
		}
		else
		{
			num = (long)d1 * (long)d2;
			n1 *= d2;
			n2 *= d1;
		}
		if (num < 0)
		{
			num = -num;
			n1 = -n1;
			n2 = -n2;
		}
		return num;
	}

	private static RationalInt32 Add(long n1, int d1, long n2, int d2)
	{
		long denominator = ExpandToCommonDenominator(ref n1, d1, ref n2, d2);
		return new RationalInt32(n1 + n2, denominator);
	}

	private static RationalInt32 Multiply(int n1, int d1, int n2, int d2)
	{
		long numerator = (long)n1 * (long)n2;
		long denominator = (long)d1 * (long)d2;
		return new RationalInt32(numerator, denominator);
	}
}
