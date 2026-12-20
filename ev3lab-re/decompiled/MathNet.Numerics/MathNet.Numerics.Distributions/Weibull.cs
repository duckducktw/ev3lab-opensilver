using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Weibull : IContinuousDistribution, IDistribution
{
	private double _shape;

	private double _scale;

	private double _scalePowShapeInv;

	private System.Random _random;

	public double Shape
	{
		get
		{
			return _shape;
		}
		set
		{
			SetParameters(value, _scale);
		}
	}

	public double Scale
	{
		get
		{
			return _scale;
		}
		set
		{
			SetParameters(_shape, value);
		}
	}

	public System.Random RandomSource
	{
		get
		{
			return _random;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			_random = value;
		}
	}

	public double Mean => _scale * SpecialFunctions.Gamma(1.0 + 1.0 / _shape);

	public double Variance => _scale * _scale * SpecialFunctions.Gamma(1.0 + 2.0 / _shape) - Mean * Mean;

	public double StdDev => Math.Sqrt(Variance);

	public double Entropy => 0.5772156649015329 * (1.0 - 1.0 / _shape) + Math.Log(_scale / _shape) + 1.0;

	public double Skewness
	{
		get
		{
			double mean = Mean;
			double stdDev = StdDev;
			double num = stdDev * stdDev;
			double num2 = num * stdDev;
			return (_scale * _scale * _scale * SpecialFunctions.Gamma(1.0 + 3.0 / _shape) - 3.0 * num * mean - mean * mean * mean) / num2;
		}
	}

	public double Mode
	{
		get
		{
			if (_shape <= 1.0)
			{
				return 0.0;
			}
			return _scale * Math.Pow((_shape - 1.0) / _shape, 1.0 / _shape);
		}
	}

	public double Median => _scale * Math.Pow(0.6931471805599453, 1.0 / _shape);

	public double Minimum => 0.0;

	public double Maximum => double.PositiveInfinity;

	public Weibull(double shape, double scale)
	{
		SetParameters(shape, scale);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "Weibull(Shape = " + _shape + ", Scale = " + _scale + ")";
	}

	private static bool IsValidParameterSet(double shape, double scale)
	{
		if (shape <= 0.0 || scale <= 0.0 || double.IsNaN(shape) || double.IsNaN(scale))
		{
			return false;
		}
		return true;
	}

	private void SetParameters(double shape, double scale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(shape, scale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_shape = shape;
		_scale = scale;
		_scalePowShapeInv = Math.Pow(scale, 0.0 - shape);
	}

	public double Density(double x)
	{
		if (x >= 0.0)
		{
			if (x == 0.0 && _shape == 1.0)
			{
				return _shape / _scale;
			}
			return _shape * Math.Pow(x / _scale, _shape - 1.0) * Math.Exp((0.0 - Math.Pow(x, _shape)) * _scalePowShapeInv) / _scale;
		}
		return 0.0;
	}

	public double DensityLn(double x)
	{
		if (x >= 0.0)
		{
			if (x == 0.0 && _shape == 1.0)
			{
				return Math.Log(_shape) - Math.Log(_scale);
			}
			return Math.Log(_shape) + (_shape - 1.0) * Math.Log(x / _scale) - Math.Pow(x, _shape) * _scalePowShapeInv - Math.Log(_scale);
		}
		return double.NegativeInfinity;
	}

	public double CumulativeDistribution(double x)
	{
		if (x < 0.0)
		{
			return 0.0;
		}
		return 0.0 - SpecialFunctions.ExponentialMinusOne((0.0 - Math.Pow(x, _shape)) * _scalePowShapeInv);
	}

	public double Sample()
	{
		return SampleWeibull(RandomSource, _shape, _scale);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return SampleWeibull(RandomSource, _shape, _scale);
		}
	}

	public static double Sample(System.Random rng, double shape, double scale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(shape, scale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return SampleWeibull(rng, shape, scale);
	}

	public static IEnumerable<double> Samples(System.Random rng, double shape, double scale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(shape, scale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		while (true)
		{
			yield return SampleWeibull(rng, shape, scale);
		}
	}

	internal static double SampleWeibull(System.Random rnd, double shape, double scale)
	{
		double d = rnd.NextDouble();
		return scale * Math.Pow(0.0 - Math.Log(d), 1.0 / shape);
	}
}
