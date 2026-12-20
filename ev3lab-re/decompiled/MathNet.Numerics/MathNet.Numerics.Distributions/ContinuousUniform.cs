using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class ContinuousUniform : IContinuousDistribution, IDistribution
{
	private double _lower;

	private double _upper;

	private System.Random _random;

	public double Lower
	{
		get
		{
			return _lower;
		}
		set
		{
			SetParameters(value, _upper);
		}
	}

	public double Upper
	{
		get
		{
			return _upper;
		}
		set
		{
			SetParameters(_lower, value);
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

	public double Mean => (_lower + _upper) / 2.0;

	public double Variance => (_upper - _lower) * (_upper - _lower) / 12.0;

	public double StdDev => (_upper - _lower) / Math.Sqrt(12.0);

	public double Entropy => Math.Log(_upper - _lower);

	public double Skewness => 0.0;

	public double Mode => (_lower + _upper) / 2.0;

	public double Median => (_lower + _upper) / 2.0;

	public double Minimum => _lower;

	public double Maximum => _upper;

	public ContinuousUniform()
		: this(0.0, 1.0)
	{
	}

	public ContinuousUniform(double lower, double upper)
	{
		SetParameters(lower, upper);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "ContinuousUniform(Lower = " + _lower + ", Upper = " + _upper + ")";
	}

	private static bool IsValidParameterSet(double lower, double upper)
	{
		if (upper < lower)
		{
			return false;
		}
		if (double.IsNaN(upper) || double.IsNaN(lower))
		{
			return false;
		}
		return true;
	}

	private void SetParameters(double lower, double upper)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(lower, upper))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_lower = lower;
		_upper = upper;
	}

	public double Density(double x)
	{
		if (x >= _lower && x <= _upper)
		{
			return 1.0 / (_upper - _lower);
		}
		return 0.0;
	}

	public double DensityLn(double x)
	{
		if (x >= _lower && x <= _upper)
		{
			return 0.0 - Math.Log(_upper - _lower);
		}
		return double.NegativeInfinity;
	}

	public double CumulativeDistribution(double x)
	{
		if (x <= _lower)
		{
			return 0.0;
		}
		if (x >= _upper)
		{
			return 1.0;
		}
		return (x - _lower) / (_upper - _lower);
	}

	public double Sample()
	{
		return DoSample(RandomSource, _lower, _upper);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _lower, _upper);
		}
	}

	public static double Sample(System.Random rnd, double lower, double upper)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(lower, upper))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return DoSample(rnd, lower, upper);
	}

	public static IEnumerable<double> Samples(System.Random rnd, double lower, double upper)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(lower, upper))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		while (true)
		{
			yield return DoSample(rnd, lower, upper);
		}
	}

	private static double DoSample(System.Random rnd, double lower, double upper)
	{
		return lower + rnd.NextDouble() * (upper - lower);
	}
}
