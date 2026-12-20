using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Interpolation.Algorithms;

public class LinearSplineInterpolation : IInterpolation
{
	private readonly SplineInterpolation _spline;

	bool IInterpolation.SupportsDifferentiation => true;

	bool IInterpolation.SupportsIntegration => true;

	public LinearSplineInterpolation()
	{
		_spline = new SplineInterpolation();
	}

	public LinearSplineInterpolation(IList<double> samplePoints, IList<double> sampleValues)
	{
		_spline = new SplineInterpolation();
		Initialize(samplePoints, sampleValues);
	}

	public void Initialize(IList<double> samplePoints, IList<double> sampleValues)
	{
		double[] splineCoefficients = EvaluateSplineCoefficients(samplePoints, sampleValues);
		_spline.Initialize(samplePoints, splineCoefficients);
	}

	public static double[] EvaluateSplineCoefficients(IList<double> samplePoints, IList<double> sampleValues)
	{
		if (samplePoints == null)
		{
			throw new ArgumentNullException("samplePoints");
		}
		if (sampleValues == null)
		{
			throw new ArgumentNullException("sampleValues");
		}
		if (samplePoints.Count < 2)
		{
			throw new ArgumentOutOfRangeException("samplePoints");
		}
		if (samplePoints.Count != sampleValues.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		double[] array = new double[4 * (samplePoints.Count - 1)];
		int num = 0;
		int num2 = 0;
		while (num < samplePoints.Count - 1)
		{
			array[num2] = sampleValues[num];
			array[num2 + 1] = (sampleValues[num + 1] - sampleValues[num]) / (samplePoints[num + 1] - samplePoints[num]);
			array[num2 + 2] = 0.0;
			array[num2 + 3] = 0.0;
			num++;
			num2 += 4;
		}
		return array;
	}

	public double Interpolate(double t)
	{
		return _spline.Interpolate(t);
	}

	public double Differentiate(double t)
	{
		return _spline.Differentiate(t);
	}

	public double Differentiate(double t, out double interpolatedValue, out double secondDerivative)
	{
		return _spline.Differentiate(t, out interpolatedValue, out secondDerivative);
	}

	public double Integrate(double t)
	{
		return _spline.Integrate(t);
	}
}
