using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Geometric : IDiscreteDistribution, IDistribution
{
	private double _p;

	private System.Random _random;

	public double P
	{
		get
		{
			return _p;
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

	public double Mean => 1.0 / _p;

	public double Variance => (1.0 - _p) / (_p * _p);

	public double StdDev => Math.Sqrt(1.0 - _p) / _p;

	public double Entropy => ((0.0 - _p) * Math.Log(_p, 2.0) - (1.0 - _p) * Math.Log(1.0 - _p, 2.0)) / _p;

	public double Skewness => (2.0 - _p) / Math.Sqrt(1.0 - _p);

	public int Mode => 1;

	public int Median => (int)Math.Ceiling(-0.6931471805599453 / Math.Log(1.0 - _p));

	public int Minimum => 1;

	public int Maximum => int.MaxValue;

	public Geometric(double p)
	{
		SetParameters(p);
		RandomSource = new System.Random();
	}

	private void SetParameters(double p)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_p = p;
	}

	private static bool IsValidParameterSet(double p)
	{
		if (p >= 0.0 && p <= 1.0)
		{
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return "Geometric(P = " + _p + ")";
	}

	public double CumulativeDistribution(double x)
	{
		return 1.0 - Math.Pow(1.0 - _p, x);
	}

	public double Probability(int k)
	{
		if (k <= 0)
		{
			return 0.0;
		}
		return Math.Pow(1.0 - _p, k - 1) * _p;
	}

	public double ProbabilityLn(int k)
	{
		if (k <= 0)
		{
			return double.NegativeInfinity;
		}
		return (double)(k - 1) * Math.Log(1.0 - _p) + Math.Log(_p);
	}

	public int Sample()
	{
		return DoSample(RandomSource, _p);
	}

	public IEnumerable<int> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _p);
		}
	}

	private static int DoSample(System.Random rnd, double p)
	{
		return (int)Math.Ceiling((0.0 - Math.Log(rnd.NextDouble())) / p);
	}
}
