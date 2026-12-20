using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Laplace : IContinuousDistribution, IDistribution
{
	private double _scale;

	private System.Random _random;

	public double Location
	{
		get
		{
			return Mean;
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
			SetParameters(Mean, value);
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

	public double Mean { get; private set; }

	public double Variance => 2.0 * _scale * _scale;

	public double StdDev => Math.Sqrt(2.0) * _scale;

	public double Entropy => Math.Log(Math.E * 2.0 * _scale);

	public double Skewness => 0.0;

	public double Mode => Mean;

	public double Median => Mean;

	public double Minimum => double.NegativeInfinity;

	public double Maximum => double.PositiveInfinity;

	public Laplace()
		: this(0.0, 1.0)
	{
	}

	public Laplace(double location, double scale)
	{
		SetParameters(location, scale);
		RandomSource = new System.Random();
	}

	private void SetParameters(double location, double scale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(location, scale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		Mean = location;
		_scale = scale;
	}

	private static bool IsValidParameterSet(double location, double scale)
	{
		if (scale <= 0.0)
		{
			return false;
		}
		if (double.IsNaN(location) || double.IsNaN(scale))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "Laplace(Location = " + Mean + ", Scale = " + _scale + ")";
	}

	public double CumulativeDistribution(double x)
	{
		return 0.5 * (1.0 + (double)Math.Sign(x - Mean) * (1.0 - Math.Exp((0.0 - Math.Abs(x - Mean)) / _scale)));
	}

	public double Density(double x)
	{
		return Math.Exp((0.0 - Math.Abs(x - Mean)) / _scale) / (2.0 * _scale);
	}

	public double DensityLn(double x)
	{
		return Math.Log(Density(x));
	}

	public double Sample()
	{
		return DoSample(RandomSource, Mean, _scale);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, Mean, _scale);
		}
	}

	private static double DoSample(System.Random rnd, double location, double scale)
	{
		double value = rnd.NextDouble() - 0.5;
		return location - scale * (double)Math.Sign(value) * Math.Log(1.0 - 2.0 * Math.Abs(value));
	}
}
