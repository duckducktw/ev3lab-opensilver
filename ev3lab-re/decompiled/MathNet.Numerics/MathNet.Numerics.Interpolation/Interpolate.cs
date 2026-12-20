using System.Collections.Generic;
using MathNet.Numerics.Interpolation.Algorithms;

namespace MathNet.Numerics.Interpolation;

public static class Interpolate
{
	public static IInterpolation Common(IList<double> points, IList<double> values)
	{
		return RationalWithoutPoles(points, values);
	}

	public static IInterpolation LinearBetweenPoints(IList<double> points, IList<double> values)
	{
		LinearSplineInterpolation linearSplineInterpolation = new LinearSplineInterpolation();
		linearSplineInterpolation.Initialize(points, values);
		return linearSplineInterpolation;
	}

	public static IInterpolation RationalWithoutPoles(IList<double> points, IList<double> values)
	{
		FloaterHormannRationalInterpolation floaterHormannRationalInterpolation = new FloaterHormannRationalInterpolation();
		floaterHormannRationalInterpolation.Initialize(points, values);
		return floaterHormannRationalInterpolation;
	}

	public static IInterpolation RationalWithPoles(IList<double> points, IList<double> values)
	{
		BulirschStoerRationalInterpolation bulirschStoerRationalInterpolation = new BulirschStoerRationalInterpolation();
		bulirschStoerRationalInterpolation.Initialize(points, values);
		return bulirschStoerRationalInterpolation;
	}
}
