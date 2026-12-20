using System;
using System.Collections.Generic;

namespace MathNet.Numerics.Interpolation.Algorithms;

public class SplineInterpolation : IInterpolation
{
	private IList<double> _points;

	private IList<double> _coefficients;

	private int _sampleCount;

	bool IInterpolation.SupportsDifferentiation => true;

	bool IInterpolation.SupportsIntegration => true;

	public SplineInterpolation()
	{
	}

	public SplineInterpolation(IList<double> samplePoints, IList<double> splineCoefficients)
	{
		Initialize(samplePoints, splineCoefficients);
	}

	public void Initialize(IList<double> samplePoints, IList<double> splineCoefficients)
	{
		if (samplePoints == null)
		{
			throw new ArgumentNullException("samplePoints");
		}
		if (splineCoefficients == null)
		{
			throw new ArgumentNullException("splineCoefficients");
		}
		if (samplePoints.Count < 2)
		{
			throw new ArgumentOutOfRangeException("samplePoints");
		}
		if (splineCoefficients.Count != 4 * (samplePoints.Count - 1))
		{
			throw new ArgumentOutOfRangeException("splineCoefficients");
		}
		_points = samplePoints;
		_coefficients = splineCoefficients;
		_sampleCount = samplePoints.Count;
	}

	public double Interpolate(double t)
	{
		int num = IndexOfClosestPointLeftOf(t);
		double num2 = t - _points[num];
		int num3 = num << 2;
		return _coefficients[num3] + num2 * (_coefficients[num3 + 1] + num2 * (_coefficients[num3 + 2] + num2 * _coefficients[num3 + 3]));
	}

	public double Differentiate(double t)
	{
		int num = IndexOfClosestPointLeftOf(t);
		double num2 = t - _points[num];
		int num3 = num << 2;
		return _coefficients[num3 + 1] + 2.0 * num2 * _coefficients[num3 + 2] + 3.0 * num2 * num2 * _coefficients[num3 + 3];
	}

	public double Differentiate(double t, out double interpolatedValue, out double secondDerivative)
	{
		int num = IndexOfClosestPointLeftOf(t);
		double num2 = t - _points[num];
		int num3 = num << 2;
		interpolatedValue = _coefficients[num3] + num2 * (_coefficients[num3 + 1] + num2 * (_coefficients[num3 + 2] + num2 * _coefficients[num3 + 3]));
		secondDerivative = 2.0 * _coefficients[num3 + 2] + 6.0 * num2 * _coefficients[num3 + 3];
		return _coefficients[num3 + 1] + 2.0 * num2 * _coefficients[num3 + 2] + 3.0 * num2 * num2 * _coefficients[num3 + 3];
	}

	public double Integrate(double t)
	{
		int num = IndexOfClosestPointLeftOf(t);
		double num2 = 0.0;
		int num3 = 0;
		int num4 = 0;
		while (num3 < num)
		{
			double num5 = _points[num3 + 1] - _points[num3];
			num2 += num5 * (_coefficients[num4] + (num5 * _coefficients[num4 + 1] * 0.5 + num5 * (_coefficients[num4 + 2] / 3.0 + num5 * _coefficients[num4 + 3] * 0.25)));
			num3++;
			num4 += 4;
		}
		double num6 = t - _points[num];
		int num7 = num << 2;
		return num2 + num6 * (_coefficients[num7] + num6 * _coefficients[num7 + 1] * 0.5 + num6 * _coefficients[num7 + 2] / 3.0 + num6 * _coefficients[num7 + 3] * 0.25);
	}

	private int IndexOfClosestPointLeftOf(double t)
	{
		int num = 0;
		int num2 = _sampleCount - 1;
		while (num != num2 - 1)
		{
			int num3 = (num + num2) / 2;
			if (_points[num3] > t)
			{
				num2 = num3;
			}
			else
			{
				num = num3;
			}
		}
		return num;
	}
}
