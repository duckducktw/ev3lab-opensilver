using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Interpolation.Algorithms;

public class BulirschStoerRationalInterpolation : IInterpolation
{
	private IList<double> _points;

	private IList<double> _values;

	bool IInterpolation.SupportsDifferentiation => false;

	bool IInterpolation.SupportsIntegration => false;

	public BulirschStoerRationalInterpolation()
	{
	}

	public BulirschStoerRationalInterpolation(IList<double> samplePoints, IList<double> sampleValues)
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
		int count = _points.Count;
		double[] array = new double[count];
		double[] array2 = new double[count];
		int num = 0;
		double num2 = Math.Abs(t - _points[0]);
		for (int i = 0; i < count; i++)
		{
			double num3 = Math.Abs(t - _points[i]);
			if (num3.AlmostEqual(0.0))
			{
				return _values[i];
			}
			if (num3 < num2)
			{
				num = i;
				num2 = num3;
			}
			array[i] = _values[i];
			array2[i] = _values[i] + 1E-25;
		}
		double num4 = _values[num];
		for (int j = 1; j < count; j++)
		{
			for (int k = 0; k < count - j; k++)
			{
				double num5 = _points[k + j] - t;
				double num6 = (_points[k] - t) * array2[k] / num5;
				double num7 = num6 - array[k + 1];
				if (num7.AlmostEqual(0.0))
				{
					return double.NaN;
				}
				num7 = (array[k + 1] - array2[k]) / num7;
				array2[k] = array[k + 1] * num7;
				array[k] = num6 * num7;
			}
			num4 += ((2 * num < count - j) ? array[num] : array2[--num]);
		}
		return num4;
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
