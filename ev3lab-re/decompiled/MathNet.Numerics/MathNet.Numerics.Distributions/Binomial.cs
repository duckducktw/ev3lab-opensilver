using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Binomial : IDiscreteDistribution, IDistribution
{
	private double _p;

	private int _n;

	private System.Random _random;

	public double P
	{
		get
		{
			return _p;
		}
		set
		{
			SetParameters(value, _n);
		}
	}

	public int N
	{
		get
		{
			return _n;
		}
		set
		{
			SetParameters(_p, value);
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

	public double Mean => _p * (double)_n;

	public double StdDev => Math.Sqrt(_p * (1.0 - _p) * (double)_n);

	public double Variance => _p * (1.0 - _p) * (double)_n;

	public double Entropy
	{
		get
		{
			if (_p == 0.0 || _p == 1.0)
			{
				return 0.0;
			}
			double num = 0.0;
			for (int i = 0; i <= _n; i++)
			{
				double num2 = Probability(i);
				num -= num2 * Math.Log(num2);
			}
			return num;
		}
	}

	public double Skewness => (1.0 - 2.0 * _p) / Math.Sqrt((double)_n * _p * (1.0 - _p));

	public int Minimum => 0;

	public int Maximum => _n;

	public int Mode
	{
		get
		{
			if (_p == 1.0)
			{
				return _n;
			}
			if (_p == 0.0)
			{
				return 0;
			}
			return (int)Math.Floor((double)(_n + 1) * _p);
		}
	}

	public int Median => (int)Math.Floor(_p * (double)_n);

	public Binomial(double p, int n)
	{
		SetParameters(p, n);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "Binomial(Success Probability = " + _p + ", Number of Trials = " + _n + ")";
	}

	private static bool IsValidParameterSet(double p, int n)
	{
		if (p < 0.0 || p > 1.0 || double.IsNaN(p))
		{
			return false;
		}
		if (n < 0)
		{
			return false;
		}
		return true;
	}

	private void SetParameters(double p, int n)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p, n))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_p = p;
		_n = n;
	}

	public double CumulativeDistribution(double x)
	{
		if (x < 0.0)
		{
			return 0.0;
		}
		if (x > (double)_n)
		{
			return 1.0;
		}
		double num = 0.0;
		for (int i = 0; i <= (int)Math.Floor(x); i++)
		{
			num += Combinatorics.Combinations(_n, i) * Math.Pow(_p, i) * Math.Pow(1.0 - _p, _n - i);
		}
		return num;
	}

	public double Probability(int k)
	{
		if (k < 0)
		{
			return 0.0;
		}
		if (k > _n)
		{
			return 0.0;
		}
		if (_p == 0.0 && k == 0)
		{
			return 1.0;
		}
		if (_p == 0.0)
		{
			return 0.0;
		}
		if (_p == 1.0 && k == _n)
		{
			return 1.0;
		}
		if (_p == 1.0)
		{
			return 0.0;
		}
		return SpecialFunctions.Binomial(_n, k) * Math.Pow(_p, k) * Math.Pow(1.0 - _p, _n - k);
	}

	public double ProbabilityLn(int k)
	{
		if (k < 0)
		{
			return double.NegativeInfinity;
		}
		if (k > _n)
		{
			return double.NegativeInfinity;
		}
		if (_p == 0.0 && k == 0)
		{
			return 0.0;
		}
		if (_p == 0.0)
		{
			return double.NegativeInfinity;
		}
		if (_p == 1.0 && k == _n)
		{
			return 0.0;
		}
		if (_p == 1.0)
		{
			return double.NegativeInfinity;
		}
		return SpecialFunctions.BinomialLn(_n, k) + (double)k * Math.Log(_p) + (double)(_n - k) * Math.Log(1.0 - _p);
	}

	public int Sample()
	{
		return DoSample(RandomSource, _p, _n);
	}

	public IEnumerable<int> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _p, _n);
		}
	}

	public static int Sample(System.Random rnd, double p, int n)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p, n))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return DoSample(rnd, p, n);
	}

	public static IEnumerable<int> Samples(System.Random rnd, double p, int n)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p, n))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		while (true)
		{
			yield return DoSample(rnd, p, n);
		}
	}

	private static int DoSample(System.Random rnd, double p, int n)
	{
		int num = 0;
		for (int i = 0; i < n; i++)
		{
			num += ((rnd.NextDouble() < p) ? 1 : 0);
		}
		return num;
	}
}
