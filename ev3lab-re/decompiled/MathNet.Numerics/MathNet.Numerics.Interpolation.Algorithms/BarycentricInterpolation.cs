using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Interpolation.Algorithms;

public class BarycentricInterpolation : IInterpolation
{
	private IList<double> _points;

	private IList<double> _values;

	private IList<double> _weights;

	bool IInterpolation.SupportsDifferentiation => false;

	bool IInterpolation.SupportsIntegration => false;

	public BarycentricInterpolation()
	{
	}

	public BarycentricInterpolation(IList<double> samplePoints, IList<double> sampleValues, IList<double> barycentricWeights)
	{
		Initialize(samplePoints, sampleValues, barycentricWeights);
	}

	public void Initialize(IList<double> samplePoints, IList<double> sampleValues, IList<double> barycentricWeights)
	{
		if (samplePoints == null)
		{
			throw new ArgumentNullException("samplePoints");
		}
		if (sampleValues == null)
		{
			throw new ArgumentNullException("sampleValues");
		}
		if (barycentricWeights == null)
		{
			throw new ArgumentNullException("barycentricWeights");
		}
		if (samplePoints.Count < 1)
		{
			throw new ArgumentOutOfRangeException("samplePoints");
		}
		if (samplePoints.Count != sampleValues.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (samplePoints.Count != barycentricWeights.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		_points = samplePoints;
		_values = sampleValues;
		_weights = barycentricWeights;
	}

	public double Interpolate(double t)
	{
		if (_points.Count == 1)
		{
			return _values[0];
		}
		int num = 0;
		double num2 = t - _points[0];
		for (int i = 1; i < _points.Count; i++)
		{
			if (Math.Abs(t - _points[i]) < Math.Abs(num2))
			{
				num2 = t - _points[i];
				num = i;
			}
		}
		if (num2 == 0.0)
		{
			return _values[num];
		}
		if (Math.Abs(num2) > 1E-150)
		{
			num = -1;
			num2 = 1.0;
		}
		double num3 = 0.0;
		double num4 = 0.0;
		for (int j = 0; j < _points.Count; j++)
		{
			if (j != num)
			{
				double num5 = num2 * _weights[j] / (t - _points[j]);
				num3 += num5 * _values[j];
				num4 += num5;
			}
			else
			{
				double num6 = _weights[j];
				num3 += num6 * _values[j];
				num4 += num6;
			}
		}
		return num3 / num4;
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
