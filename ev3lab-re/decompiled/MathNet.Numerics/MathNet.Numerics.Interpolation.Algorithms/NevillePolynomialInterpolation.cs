using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Interpolation.Algorithms;

public class NevillePolynomialInterpolation : IInterpolation
{
	private IList<double> _points;

	private IList<double> _values;

	bool IInterpolation.SupportsDifferentiation => true;

	bool IInterpolation.SupportsIntegration => false;

	public NevillePolynomialInterpolation()
	{
	}

	public NevillePolynomialInterpolation(IList<double> samplePoints, IList<double> sampleValues)
	{
		Initialize(samplePoints, sampleValues);
	}

	public void Initialize(IList<double> samplePoints, IList<double> sampleValues)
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
		_points = samplePoints;
		_values = sampleValues;
	}

	public double Interpolate(double t)
	{
		double[] array = new double[_values.Count];
		_values.CopyTo(array, 0);
		for (int i = 1; i < array.Length; i++)
		{
			for (int j = 0; j < array.Length - i; j++)
			{
				double num = t - _points[j + i];
				double num2 = _points[j] - t;
				double num3 = _points[j] - _points[j + i];
				array[j] = (num * array[j] + num2 * array[j + 1]) / num3;
			}
		}
		return array[0];
	}

	public double Differentiate(double t)
	{
		double[] array = new double[_values.Count];
		double[] array2 = new double[_values.Count];
		_values.CopyTo(array, 0);
		for (int i = 1; i < array.Length; i++)
		{
			for (int j = 0; j < array.Length - i; j++)
			{
				double num = t - _points[j + i];
				double num2 = _points[j] - t;
				double num3 = _points[j] - _points[j + i];
				array2[j] = (num * array2[j] + array[j] + num2 * array2[j + 1] - array[j + 1]) / num3;
				array[j] = (num * array[j] + num2 * array[j + 1]) / num3;
			}
		}
		return array2[0];
	}

	public double Differentiate(double t, out double interpolatedValue, out double secondDerivative)
	{
		double[] array = new double[_values.Count];
		double[] array2 = new double[_values.Count];
		double[] array3 = new double[_values.Count];
		_values.CopyTo(array, 0);
		for (int i = 1; i < array.Length; i++)
		{
			for (int j = 0; j < array.Length - i; j++)
			{
				double num = t - _points[j + i];
				double num2 = _points[j] - t;
				double num3 = _points[j] - _points[j + i];
				array3[j] = (num * array3[j] + num2 * array3[j + 1] + 2.0 * array2[j] - 2.0 * array2[j + 1]) / num3;
				array2[j] = (num * array2[j] + array[j] + num2 * array2[j + 1] - array[j + 1]) / num3;
				array[j] = (num * array[j] + num2 * array[j + 1]) / num3;
			}
		}
		interpolatedValue = array[0];
		secondDerivative = array3[0];
		return array2[0];
	}

	double IInterpolation.Integrate(double t)
	{
		throw new NotSupportedException();
	}
}
