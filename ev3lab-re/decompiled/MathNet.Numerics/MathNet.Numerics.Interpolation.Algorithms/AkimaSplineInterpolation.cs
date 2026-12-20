using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Interpolation.Algorithms;

public class AkimaSplineInterpolation : IInterpolation
{
	private readonly CubicHermiteSplineInterpolation _spline;

	bool IInterpolation.SupportsDifferentiation => true;

	bool IInterpolation.SupportsIntegration => true;

	public AkimaSplineInterpolation()
	{
		_spline = new CubicHermiteSplineInterpolation();
	}

	public AkimaSplineInterpolation(IList<double> samplePoints, IList<double> sampleValues)
	{
		_spline = new CubicHermiteSplineInterpolation();
		Initialize(samplePoints, sampleValues);
	}

	public void Initialize(IList<double> samplePoints, IList<double> sampleValues)
	{
		double[] sampleDerivatives = EvaluateSplineDerivatives(samplePoints, sampleValues);
		_spline.Initialize(samplePoints, sampleValues, sampleDerivatives);
	}

	public static double[] EvaluateSplineDerivatives(IList<double> samplePoints, IList<double> sampleValues)
	{
		if (samplePoints == null)
		{
			throw new ArgumentNullException("samplePoints");
		}
		if (sampleValues == null)
		{
			throw new ArgumentNullException("sampleValues");
		}
		if (samplePoints.Count < 5)
		{
			throw new ArgumentOutOfRangeException("samplePoints");
		}
		if (samplePoints.Count != sampleValues.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		int count = samplePoints.Count;
		double[] array = new double[count - 1];
		double[] array2 = new double[count - 1];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (sampleValues[i + 1] - sampleValues[i]) / (samplePoints[i + 1] - samplePoints[i]);
		}
		for (int j = 1; j < array2.Length; j++)
		{
			array2[j] = Math.Abs(array[j] - array[j - 1]);
		}
		double[] array3 = new double[count];
		for (int k = 2; k < array3.Length - 2; k++)
		{
			array3[k] = ((array2[k - 1].AlmostEqual(0.0) && array2[k + 1].AlmostEqual(0.0)) ? (((samplePoints[k + 1] - samplePoints[k]) * array[k - 1] + (samplePoints[k] - samplePoints[k - 1]) * array[k]) / (samplePoints[k + 1] - samplePoints[k - 1])) : ((array2[k + 1] * array[k - 1] + array2[k - 1] * array[k]) / (array2[k + 1] + array2[k - 1])));
		}
		array3[0] = DifferentiateThreePoint(samplePoints, sampleValues, 0, 0, 1, 2);
		array3[1] = DifferentiateThreePoint(samplePoints, sampleValues, 1, 0, 1, 2);
		array3[count - 2] = DifferentiateThreePoint(samplePoints, sampleValues, count - 2, count - 3, count - 2, count - 1);
		array3[count - 1] = DifferentiateThreePoint(samplePoints, sampleValues, count - 1, count - 3, count - 2, count - 1);
		return array3;
	}

	public static double[] EvaluateSplineCoefficients(IList<double> samplePoints, IList<double> sampleValues)
	{
		double[] sampleDerivatives = EvaluateSplineDerivatives(samplePoints, sampleValues);
		return CubicHermiteSplineInterpolation.EvaluateSplineCoefficients(samplePoints, sampleValues, sampleDerivatives);
	}

	private static double DifferentiateThreePoint(IList<double> samplePoints, IList<double> sampleValues, int indexT, int index0, int index1, int index2)
	{
		double num = sampleValues[index0];
		double num2 = sampleValues[index1];
		double num3 = sampleValues[index2];
		double num4 = samplePoints[indexT] - samplePoints[index0];
		double num5 = samplePoints[index1] - samplePoints[index0];
		double num6 = samplePoints[index2] - samplePoints[index0];
		double num7 = (num3 - num - num6 / num5 * (num2 - num)) / (num6 * num6 - num5 * num6);
		double num8 = (num2 - num - num7 * num5 * num5) / num5;
		return 2.0 * num7 * num4 + num8;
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
