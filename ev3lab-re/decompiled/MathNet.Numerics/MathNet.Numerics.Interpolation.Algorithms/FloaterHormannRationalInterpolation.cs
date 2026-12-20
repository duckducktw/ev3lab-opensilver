using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Interpolation.Algorithms;

public class FloaterHormannRationalInterpolation : IInterpolation
{
	private readonly BarycentricInterpolation _barycentric;

	bool IInterpolation.SupportsDifferentiation => false;

	bool IInterpolation.SupportsIntegration => false;

	public FloaterHormannRationalInterpolation()
	{
		_barycentric = new BarycentricInterpolation();
	}

	public FloaterHormannRationalInterpolation(IList<double> samplePoints, IList<double> sampleValues)
	{
		_barycentric = new BarycentricInterpolation();
		Initialize(samplePoints, sampleValues);
	}

	public FloaterHormannRationalInterpolation(IList<double> samplePoints, IList<double> sampleValues, int order)
	{
		_barycentric = new BarycentricInterpolation();
		Initialize(samplePoints, sampleValues, order);
	}

	public void Initialize(IList<double> samplePoints, IList<double> sampleValues)
	{
		if (samplePoints == null)
		{
			throw new ArgumentNullException("samplePoints");
		}
		double[] barycentricWeights = EvaluateBarycentricWeights(samplePoints, sampleValues, Math.Min(3, samplePoints.Count - 1));
		_barycentric.Initialize(samplePoints, sampleValues, barycentricWeights);
	}

	public void Initialize(IList<double> samplePoints, IList<double> sampleValues, int order)
	{
		double[] barycentricWeights = EvaluateBarycentricWeights(samplePoints, sampleValues, order);
		_barycentric.Initialize(samplePoints, sampleValues, barycentricWeights);
	}

	public static double[] EvaluateBarycentricWeights(IList<double> samplePoints, IList<double> sampleValues, int order)
	{
		if (samplePoints == null)
		{
			throw new ArgumentNullException("samplePoints");
		}
		if (sampleValues == null)
		{
			throw new ArgumentNullException("sampleValues");
		}
		if (samplePoints.Count < 1)
		{
			throw new ArgumentOutOfRangeException("samplePoints");
		}
		if (samplePoints.Count != sampleValues.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (0 > order || samplePoints.Count <= order)
		{
			throw new ArgumentOutOfRangeException("order");
		}
		double[] array = new double[sampleValues.Count];
		double[] array2 = new double[samplePoints.Count];
		samplePoints.CopyTo(array2, 0);
		double num = (((order & 1) == 1) ? (-1.0) : 1.0);
		int[] array3 = new int[array.Length];
		for (int i = 0; i < array3.Length; i++)
		{
			array3[i] = i;
		}
		for (int j = 0; j < array3.Length - 1; j++)
		{
			for (int k = j + 1; k < array3.Length; k++)
			{
				if (array2[k] < array2[j])
				{
					double num2 = array2[j];
					array2[j] = array2[k];
					array2[k] = num2;
					int num3 = array3[j];
					array3[j] = array3[k];
					array3[k] = num3;
				}
			}
		}
		for (int l = 0; l < array.Length; l++)
		{
			double num4 = 0.0;
			for (int m = Math.Max(l - order, 0); m <= Math.Min(l, array.Length - 1 - order); m++)
			{
				double num5 = 1.0;
				for (int n = m; n <= m + order; n++)
				{
					if (n != l)
					{
						num5 /= Math.Abs(array2[l] - array2[n]);
					}
				}
				num4 += num5;
			}
			array[l] = num * num4;
			num = 0.0 - num;
		}
		double[] array4 = new double[array.Length];
		for (int num6 = 0; num6 < array4.Length; num6++)
		{
			array4[array3[num6]] = array[num6];
		}
		return array4;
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
