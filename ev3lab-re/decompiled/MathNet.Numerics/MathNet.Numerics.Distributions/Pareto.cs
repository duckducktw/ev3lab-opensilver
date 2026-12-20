using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Pareto : IContinuousDistribution, IDistribution
{
	private double _scale;

	private double _shape;

	private System.Random _random;

	public double Scale
	{
		get
		{
			return _scale;
		}
		set
		{
			SetParameters(value, _shape);
		}
	}

	public double Shape
	{
		get
		{
			return _shape;
		}
		set
		{
			SetParameters(_scale, value);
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

	public double Mean
	{
		get
		{
			if (_shape <= 1.0)
			{
				throw new NotSupportedException();
			}
			return _shape * _scale / (_shape - 1.0);
		}
	}

	public double Variance
	{
		get
		{
			if (_shape <= 2.0)
			{
				return double.PositiveInfinity;
			}
			return _scale * _scale * _shape / ((_shape - 1.0) * (_shape - 1.0) * (_shape - 2.0));
		}
	}

	public double StdDev => _scale * Math.Sqrt(_shape) / (Math.Abs(_shape - 1.0) * Math.Sqrt(_shape - 2.0));

	public double Entropy => Math.Log(_shape / _scale) - 1.0 / _shape - 1.0;

	public double Skewness => 2.0 * (_shape + 1.0) / (_shape - 3.0) * Math.Sqrt((_shape - 2.0) / _shape);

	public double Mode => _scale;

	public double Median => _scale * Math.Pow(2.0, 1.0 / _shape);

	public double Minimum => _scale;

	public double Maximum => double.PositiveInfinity;

	public Pareto(double scale, double shape)
	{
		SetParameters(scale, shape);
		RandomSource = new System.Random();
	}

	private void SetParameters(double scale, double shape)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(scale, shape))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_scale = scale;
		_shape = shape;
	}

	private static bool IsValidParameterSet(double scale, double shape)
	{
		if (scale <= 0.0 || shape <= 0.0)
		{
			return false;
		}
		if (double.IsNaN(scale) || double.IsNaN(shape))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "Pareto(Scale = " + _scale + ", Shape = " + _shape + ")";
	}

	public double CumulativeDistribution(double x)
	{
		return 1.0 - Math.Pow(_scale / x, _shape);
	}

	public double Density(double x)
	{
		return _shape * Math.Pow(_scale, _shape) / Math.Pow(x, _shape + 1.0);
	}

	public double DensityLn(double x)
	{
		return Math.Log(Density(x));
	}

	public double Sample()
	{
		return DoSample(RandomSource);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource);
		}
	}

	private double DoSample(System.Random rnd)
	{
		return _scale * Math.Pow(rnd.NextDouble(), -1.0 / _shape);
	}
}
