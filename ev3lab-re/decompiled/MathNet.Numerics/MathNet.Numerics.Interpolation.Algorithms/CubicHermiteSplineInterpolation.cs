using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Interpolation.Algorithms;

public class CubicHermiteSplineInterpolation : IInterpolation
{
	private readonly SplineInterpolation _spline;

	bool IInterpolation.SupportsDifferentiation => true;

	bool IInterpolation.SupportsIntegration => true;

	public CubicHermiteSplineInterpolation()
	{
		_spline = new SplineInterpolation();
	}

	public CubicHermiteSplineInterpolation(IList<double> samplePoints, IList<double> sampleValues, IList<double> sampleDerivatives)
	{
		_spline = new SplineInterpolation();
		Initialize(samplePoints, sampleValues, sampleDerivatives);
	}

	public void Initialize(IList<double> samplePoints, IList<double> sampleValues, IList<double> sampleDerivatives)
	{
		double[] splineCoefficients = EvaluateSplineCoefficients(samplePoints, sampleValues, sampleDerivatives);
		_spline.Initialize(samplePoints, splineCoefficients);
	}

	public static double[] EvaluateSplineCoefficients(IList<double> samplePoints, IList<double> sampleValues, IList<double> sampleDerivatives)
	{
		if (samplePoints == null)
		{
			throw new ArgumentNullException("samplePoints");
		}
		if (sampleValues == null)
		{
			throw new ArgumentNullException("sampleValues");
		}
		if (sampleDerivatives == null)
		{
			throw new ArgumentNullException("sampleDerivatives");
		}
		if (samplePoints.Count < 2)
		{
			throw new ArgumentOutOfRangeException("samplePoints");
		}
		if (samplePoints.Count != sampleValues.Count || samplePoints.Count != sampleDerivatives.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		double[] array = new double[4 * (samplePoints.Count - 1)];
		int num = 0;
		int num2 = 0;
		while (num < samplePoints.Count - 1)
		{
			double num3 = samplePoints[num + 1] - samplePoints[num];
			double num4 = num3 * num3;
			double num5 = num3 * num4;
			array[num2] = sampleValues[num];
			array[num2 + 1] = sampleDerivatives[num];
			array[num2 + 2] = (3.0 * (sampleValues[num + 1] - sampleValues[num]) - 2.0 * sampleDerivatives[num] * num3 - sampleDerivatives[num + 1] * num3) / num4;
			array[num2 + 3] = (2.0 * (sampleValues[num] - sampleValues[num + 1]) + sampleDerivatives[num] * num3 + sampleDerivatives[num + 1] * num3) / num5;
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
