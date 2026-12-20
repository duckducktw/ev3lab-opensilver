using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Math;

public static class Trig
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static double Sec(double x)
	{
		return 1.0 / System.Math.Cos(x);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Csc", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static double Csc(double x)
	{
		return 1.0 / System.Math.Sin(x);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static double Cot(double x)
	{
		return 1.0 / System.Math.Tan(x);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Asec", Justification = "TODO")]
	public static double Asec(double x)
	{
		if (double.IsNaN(x))
		{
			return x;
		}
		return 2.0 * System.Math.Atan(1.0) - System.Math.Atan((double)System.Math.Sign(x) / System.Math.Sqrt(x * x - 1.0));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Acsc", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static double Acsc(double x)
	{
		if (double.IsNaN(x))
		{
			return x;
		}
		return System.Math.Atan((double)System.Math.Sign(x) / System.Math.Sqrt(x * x - 1.0));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Acot", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static double Acot(double x)
	{
		return System.Math.Atan(1.0 / x);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sech", Justification = "TODO")]
	public static double Sech(double x)
	{
		return 1.0 / System.Math.Cosh(x);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Csch", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static double Csch(double x)
	{
		if (x == 0.0)
		{
			return double.NaN;
		}
		return 1.0 / System.Math.Sinh(x);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Coth", Justification = "TODO")]
	public static double Coth(double x)
	{
		if (x == 0.0)
		{
			return double.NaN;
		}
		return 1.0 / System.Math.Tanh(x);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Asinh", Justification = "TODO")]
	public static double Asinh(double x)
	{
		if (double.IsNegativeInfinity(x))
		{
			return double.NegativeInfinity;
		}
		return System.Math.Log(x + System.Math.Sqrt(x * x + 1.0));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Acosh", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static double Acosh(double x)
	{
		return System.Math.Log(x + System.Math.Sqrt(x * x - 1.0));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Atanh", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static double Atanh(double x)
	{
		return System.Math.Log((1.0 + x) / (1.0 - x)) / 2.0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Asech", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static double Asech(double x)
	{
		return System.Math.Log((System.Math.Sqrt((0.0 - x) * x + 1.0) + 1.0) / x);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Acsch", Justification = "TODO")]
	public static double Acsch(double x)
	{
		if (x == 0.0 || double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsInfinity(x))
		{
			return 0.0;
		}
		return System.Math.Log(((double)System.Math.Sign(x) * System.Math.Sqrt(x * x + 1.0) + 1.0) / x);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Acoth", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static double Acoth(double x)
	{
		if (double.IsInfinity(x))
		{
			return 0.0;
		}
		return System.Math.Log((x + 1.0) / (x - 1.0)) / 2.0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sinc", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static double Sinc(double x)
	{
		if (x == 0.0)
		{
			return 1.0;
		}
		return System.Math.Sin(x) / x;
	}
}
