using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Bernoulli : IDiscreteDistribution, IDistribution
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

	public double Mean => _p;

	public double StdDev => Math.Sqrt(_p * (1.0 - _p));

	public double Variance => _p * (1.0 - _p);

	public double Entropy => 0.0 - _p * Math.Log(_p) - (1.0 - _p) * Math.Log(1.0 - _p);

	public double Skewness => (1.0 - 2.0 * _p) / Math.Sqrt(_p * (1.0 - _p));

	public int Minimum => 0;

	public int Maximum => 1;

	public int Mode
	{
		get
		{
			if (!(_p > 0.5))
			{
				return 0;
			}
			return 1;
		}
	}

	public int Median
	{
		get
		{
			throw new NotSupportedException("The median of the Bernoulli distribution is undefined.");
		}
	}

	public Bernoulli(double p)
	{
		SetParameters(p);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "Bernoulli(P = " + _p + ")";
	}

	private static bool IsValidParameterSet(double p)
	{
		if (p >= 0.0 && p <= 1.0)
		{
			return true;
		}
		return false;
	}

	private void SetParameters(double p)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_p = p;
	}

	public double CumulativeDistribution(double x)
	{
		if (x < 0.0)
		{
			return 0.0;
		}
		if (x < 1.0)
		{
			return 1.0 - _p;
		}
		return 1.0;
	}

	public double Probability(int k)
	{
		return k switch
		{
			0 => 1.0 - _p, 
			1 => _p, 
			_ => 0.0, 
		};
	}

	public double ProbabilityLn(int k)
	{
		return k switch
		{
			0 => Math.Log(1.0 - _p), 
			1 => Math.Log(_p), 
			_ => double.NegativeInfinity, 
		};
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

	public static int Sample(System.Random rnd, double p)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return DoSample(rnd, p);
	}

	public static IEnumerable<int> Samples(System.Random rnd, double p)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		while (true)
		{
			yield return DoSample(rnd, p);
		}
	}

	private static int DoSample(System.Random rnd, double p)
	{
		if (rnd.NextDouble() < p)
		{
			return 1;
		}
		return 0;
	}
}
