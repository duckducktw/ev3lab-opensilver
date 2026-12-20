using System;
using System.Collections.Generic;

namespace MathNet.Numerics.NumberTheory;

public static class IntegerTheory
{
	public static long GreatestCommonDivisor(long a, long b)
	{
		while (b != 0)
		{
			long num = a % b;
			a = b;
			b = num;
		}
		return Math.Abs(a);
	}

	public static long GreatestCommonDivisor(IList<long> integers)
	{
		if (integers == null)
		{
			throw new ArgumentNullException("integers");
		}
		if (integers.Count == 0)
		{
			return 0L;
		}
		long num = Math.Abs(integers[0]);
		for (int i = 1; i < integers.Count; i++)
		{
			if (num <= 1)
			{
				break;
			}
			num = GreatestCommonDivisor(num, integers[i]);
		}
		return num;
	}

	public static long GreatestCommonDivisor(params long[] integers)
	{
		return GreatestCommonDivisor((IList<long>)integers);
	}

	public static long ExtendedGreatestCommonDivisor(long a, long b, out long x, out long y)
	{
		long num = 1L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 1L;
		while (b != 0)
		{
			long num5 = SilverlightUtilities.DivRem(a, b, out var result);
			a = b;
			b = result;
			long num6 = num3;
			num3 = num - num5 * num3;
			num = num6;
			num6 = num4;
			num4 = num2 - num5 * num4;
			num2 = num6;
		}
		if (a >= 0)
		{
			x = num;
			y = num2;
			return a;
		}
		x = -num;
		y = -num2;
		return -a;
	}

	public static long LeastCommonMultiple(long a, long b)
	{
		if (a == 0 || b == 0)
		{
			return 0L;
		}
		return Math.Abs(a / GreatestCommonDivisor(a, b) * b);
	}

	public static long LeastCommonMultiple(IList<long> integers)
	{
		if (integers == null)
		{
			throw new ArgumentNullException("integers");
		}
		if (integers.Count == 0)
		{
			return 1L;
		}
		long num = Math.Abs(integers[0]);
		for (int i = 1; i < integers.Count; i++)
		{
			num = LeastCommonMultiple(num, integers[i]);
		}
		return num;
	}

	public static long LeastCommonMultiple(params long[] integers)
	{
		return LeastCommonMultiple((IList<long>)integers);
	}

	public static bool IsEven(this int number)
	{
		return (number & 1) == 0;
	}

	public static bool IsEven(this long number)
	{
		return (number & 1) == 0;
	}

	public static bool IsOdd(this int number)
	{
		return (number & 1) == 1;
	}

	public static bool IsOdd(this long number)
	{
		return (number & 1) == 1;
	}

	public static bool IsPowerOfTwo(this int number)
	{
		if (number > 0)
		{
			return (number & (number - 1)) == 0;
		}
		return false;
	}

	public static bool IsPowerOfTwo(this long number)
	{
		if (number > 0)
		{
			return (number & (number - 1)) == 0;
		}
		return false;
	}

	public static int CeilingToPowerOfTwo(this int number)
	{
		if (number == int.MinValue)
		{
			return 0;
		}
		if (number > 1073741824)
		{
			throw new ArgumentOutOfRangeException("number");
		}
		number--;
		number |= number >> 1;
		number |= number >> 2;
		number |= number >> 4;
		number |= number >> 8;
		number |= number >> 16;
		return number + 1;
	}

	public static long CeilingToPowerOfTwo(this long number)
	{
		if (number == long.MinValue)
		{
			return 0L;
		}
		if (number > 4611686018427387904L)
		{
			throw new ArgumentOutOfRangeException("number");
		}
		number--;
		number |= number >> 1;
		number |= number >> 2;
		number |= number >> 4;
		number |= number >> 8;
		number |= number >> 16;
		number |= number >> 32;
		return number + 1;
	}

	public static int PowerOfTwo(this int exponent)
	{
		if (exponent < 0 || exponent >= 31)
		{
			throw new ArgumentOutOfRangeException("exponent");
		}
		return 1 << exponent;
	}

	public static long PowerOfTwo(this long exponent)
	{
		if (exponent < 0 || exponent >= 63)
		{
			throw new ArgumentOutOfRangeException("exponent");
		}
		return 1L << (int)exponent;
	}

	public static bool IsPerfectSquare(this int number)
	{
		if (number < 0)
		{
			return false;
		}
		int num = number & 0xF;
		if (num > 9)
		{
			return false;
		}
		if (num == 0 || num == 1 || num == 4 || num == 9)
		{
			int num2 = (int)Math.Floor(Math.Sqrt(number) + 0.5);
			return num2 * num2 == number;
		}
		return false;
	}

	public static bool IsPerfectSquare(this long number)
	{
		if (number < 0)
		{
			return false;
		}
		int num = (int)(number & 0xF);
		if (num > 9)
		{
			return false;
		}
		if (num == 0 || num == 1 || num == 4 || num == 9)
		{
			long num2 = (long)Math.Floor(Math.Sqrt(number) + 0.5);
			return num2 * num2 == number;
		}
		return false;
	}
}
