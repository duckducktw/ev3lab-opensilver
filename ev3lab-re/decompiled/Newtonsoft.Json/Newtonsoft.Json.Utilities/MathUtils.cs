using System;

namespace Newtonsoft.Json.Utilities;

internal class MathUtils
{
	public static int IntLength(int i)
	{
		if (i < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (i == 0)
		{
			return 1;
		}
		return (int)Math.Floor(Math.Log10(i)) + 1;
	}

	public static char IntToHex(int n)
	{
		if (n <= 9)
		{
			return (char)(n + 48);
		}
		return (char)(n - 10 + 97);
	}

	public static int? Min(int? val1, int? val2)
	{
		if (!val1.HasValue)
		{
			return val2;
		}
		if (!val2.HasValue)
		{
			return val1;
		}
		return Math.Min(val1.Value, val2.Value);
	}

	public static int? Max(int? val1, int? val2)
	{
		if (!val1.HasValue)
		{
			return val2;
		}
		if (!val2.HasValue)
		{
			return val1;
		}
		return Math.Max(val1.Value, val2.Value);
	}

	public static double? Max(double? val1, double? val2)
	{
		if (!val1.HasValue)
		{
			return val2;
		}
		if (!val2.HasValue)
		{
			return val1;
		}
		return Math.Max(val1.Value, val2.Value);
	}

	public static bool ApproxEquals(double d1, double d2)
	{
		if (d1 == d2)
		{
			return true;
		}
		double num = (Math.Abs(d1) + Math.Abs(d2) + 10.0) * 2.220446049250313E-16;
		double num2 = d1 - d2;
		if (0.0 - num < num2)
		{
			return num > num2;
		}
		return false;
	}
}
