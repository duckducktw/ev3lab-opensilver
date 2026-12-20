using System;
using MathNet.Numerics.Integration.Algorithms;

namespace MathNet.Numerics.Integration;

public static class Integrate
{
	private static readonly DoubleExponentialTransformation Det = new DoubleExponentialTransformation();

	public static double OnClosedInterval(Func<double, double> f, double intervalBegin, double intervalEnd, double targetAbsoluteError)
	{
		return Det.Integrate(f, intervalBegin, intervalEnd, targetAbsoluteError);
	}

	public static double OnClosedInterval(Func<double, double> f, double intervalBegin, double intervalEnd)
	{
		return Det.Integrate(f, intervalBegin, intervalEnd, 1E-08);
	}
}
