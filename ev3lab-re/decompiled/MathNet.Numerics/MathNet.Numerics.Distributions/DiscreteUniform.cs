using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class DiscreteUniform : IDiscreteDistribution, IDistribution
{
	private int _lower;

	private int _upper;

	private System.Random _random;

	public int LowerBound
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

	public int UpperBound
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

	public double Mean => (double)(_lower + _upper) / 2.0;

	public double StdDev => Math.Sqrt((((double)(_upper - _lower) + 1.0) * ((double)(_upper - _lower) + 1.0) - 1.0) / 12.0);

	public double Variance => (((double)(_upper - _lower) + 1.0) * ((double)(_upper - _lower) + 1.0) - 1.0) / 12.0;

	public double Entropy => Math.Log((double)(_upper - _lower) + 1.0);

	public double Skewness => 0.0;

	public int Minimum => _lower;

	public int Maximum => _upper;

	public int Mode => (int)Math.Floor((double)(_lower + _upper) / 2.0);

	public int Median => (int)Math.Floor((double)(_lower + _upper) / 2.0);

	public DiscreteUniform(int lower, int upper)
	{
		SetParameters(lower, upper);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "DiscreteUniform(Lower = " + _lower + ", Upper = " + _upper + ")";
	}

	private static bool IsValidParameterSet(int lower, int upper)
	{
		if (lower <= upper)
		{
			return true;
		}
		return false;
	}

	private void SetParameters(int lower, int upper)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(lower, upper))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_lower = lower;
		_upper = upper;
	}

	public double CumulativeDistribution(double x)
	{
		if (x < (double)_lower)
		{
			return 0.0;
		}
		if (x >= (double)_upper)
		{
			return 1.0;
		}
		return Math.Min(1.0, (Math.Floor(x) - (double)_lower + 1.0) / (double)(_upper - _lower + 1));
	}

	public double Probability(int k)
	{
		if (k >= _lower && k <= _upper)
		{
			return 1.0 / (double)(_upper - _lower + 1);
		}
		return 0.0;
	}

	public double ProbabilityLn(int k)
	{
		if (k >= _lower && k <= _upper)
		{
			return 0.0 - Math.Log(_upper - _lower + 1);
		}
		return double.NegativeInfinity;
	}

	public int Sample()
	{
		return DoSample(RandomSource, _lower, _upper);
	}

	public IEnumerable<int> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _lower, _upper);
		}
	}

	public static int Sample(System.Random rnd, int lower, int upper)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(lower, upper))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return DoSample(rnd, lower, upper);
	}

	public static IEnumerable<int> Samples(System.Random rnd, int lower, int upper)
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

	private static int DoSample(System.Random rnd, int lower, int upper)
	{
		return rnd.Next() % (upper - lower + 1) + lower;
	}
}
