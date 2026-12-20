using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Rayleigh : IContinuousDistribution, IDistribution
{
	private double _scale;

	private System.Random _random;

	public double Scale
	{
		get
		{
			return _scale;
		}
		set
		{
			SetParameters(value);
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

	public double Mean => _scale * Math.Sqrt(Math.PI / 2.0);

	public double Variance => 0.42920367320510344 * _scale * _scale;

	public double StdDev => Math.Sqrt(0.42920367320510344) * _scale;

	public double Entropy => 1.0 + Math.Log(_scale / Math.Sqrt(2.0)) + 0.28860783245076643;

	public double Skewness => 2.0 * Math.Sqrt(Math.PI) * 0.14159265358979312 / Math.Pow(0.8584073464102069, 1.5);

	public double Mode => _scale;

	public double Median => _scale * Math.Sqrt(Math.Log(4.0));

	public double Minimum => 0.0;

	public double Maximum => double.PositiveInfinity;

	public Rayleigh(double scale)
	{
		SetParameters(scale);
		RandomSource = new System.Random();
	}

	private void SetParameters(double scale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(scale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_scale = scale;
	}

	private static bool IsValidParameterSet(double scale)
	{
		if (scale <= 0.0)
		{
			return false;
		}
		if (double.IsNaN(scale))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "Rayleigh(Scale = " + _scale + ")";
	}

	public double CumulativeDistribution(double x)
	{
		return 1.0 - Math.Exp((0.0 - x) * x / (2.0 * _scale * _scale));
	}

	public double Density(double x)
	{
		return x / (_scale * _scale) * Math.Exp((0.0 - x) * x / (2.0 * _scale * _scale));
	}

	public double DensityLn(double x)
	{
		return Math.Log(x / (_scale * _scale)) - x * x / (2.0 * _scale * _scale);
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
		return _scale * Math.Sqrt(-2.0 * Math.Log(rnd.NextDouble()));
	}
}
