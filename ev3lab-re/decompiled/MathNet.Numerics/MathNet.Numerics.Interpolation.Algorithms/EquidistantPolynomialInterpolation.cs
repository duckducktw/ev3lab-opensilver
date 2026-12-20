using System;
using System.Collections.Generic;

namespace MathNet.Numerics.Interpolation.Algorithms;

public class EquidistantPolynomialInterpolation : IInterpolation
{
	private readonly BarycentricInterpolation _barycentric;

	bool IInterpolation.SupportsDifferentiation => false;

	bool IInterpolation.SupportsIntegration => false;

	public EquidistantPolynomialInterpolation()
	{
		_barycentric = new BarycentricInterpolation();
	}

	public EquidistantPolynomialInterpolation(double leftBound, double rightBound, IList<double> sampleValues)
	{
		_barycentric = new BarycentricInterpolation();
		Initialize(leftBound, rightBound, sampleValues);
	}

	public EquidistantPolynomialInterpolation(IList<double> samplePoints, IList<double> sampleValues)
	{
		_barycentric = new BarycentricInterpolation();
		Initialize(samplePoints, sampleValues);
	}

	public void Initialize(double leftBound, double rightBound, IList<double> sampleValues)
	{
		if (sampleValues == null)
		{
			throw new ArgumentNullException("sampleValues");
		}
		if (sampleValues.Count < 1)
		{
			throw new ArgumentOutOfRangeException("sampleValues");
		}
		double[] array = new double[sampleValues.Count];
		array[0] = leftBound;
		double num = (rightBound - leftBound) / (double)(array.Length - 1);
		for (int i = 1; i < array.Length; i++)
		{
			array[i] = array[i - 1] + num;
		}
		double[] barycentricWeights = EvaluateBarycentricWeights(sampleValues.Count);
		_barycentric.Initialize(array, sampleValues, barycentricWeights);
	}

	public void Initialize(IList<double> samplePoints, IList<double> sampleValues)
	{
		if (sampleValues == null)
		{
			throw new ArgumentNullException("sampleValues");
		}
		double[] barycentricWeights = EvaluateBarycentricWeights(sampleValues.Count);
		_barycentric.Initialize(samplePoints, sampleValues, barycentricWeights);
	}

	public static double[] EvaluateBarycentricWeights(int sampleCount)
	{
		if (sampleCount < 1)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		double[] array = new double[sampleCount];
		array[0] = 1.0;
		for (int i = 1; i < array.Length; i++)
		{
			array[i] = (0.0 - array[i - 1] * (double)(array.Length - i)) / (double)i;
		}
		return array;
	}

	public double Interpolate(double t)
	{
		return _barycentric.Interpolate(t);
	}

	double IInterpolation.Differentiate(double t)
	{
		throw new NotSupportedException();
	}

	double IInterpolation.Differentiate(double t, out double interpolatedValue, out double secondDerivative)
	{
		throw new NotSupportedException();
	}

	double IInterpolation.Integrate(double t)
	{
		throw new NotSupportedException();
	}
}
