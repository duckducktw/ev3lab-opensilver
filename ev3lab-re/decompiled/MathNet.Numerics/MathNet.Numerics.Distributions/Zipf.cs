using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Zipf : IDiscreteDistribution, IDistribution
{
	private double _s;

	private int _n;

	private System.Random _random;

	public double S
	{
		get
		{
			return _s;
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
			SetParameters(_s, value);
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

	public double Mean => SpecialFunctions.GeneralHarmonic(_n, _s - 1.0) / SpecialFunctions.GeneralHarmonic(_n, _s);

	public double Variance
	{
		get
		{
			if (_s <= 3.0)
			{
				throw new NotSupportedException();
			}
			double num = SpecialFunctions.GeneralHarmonic(_n, _s);
			return SpecialFunctions.GeneralHarmonic(_n, _s - 2.0) * SpecialFunctions.GeneralHarmonic(_n, _s) - Math.Pow(SpecialFunctions.GeneralHarmonic(_n, _s - 1.0), 2.0) / (num * num);
		}
	}

	public double StdDev => Math.Sqrt(Variance);

	public double Entropy
	{
		get
		{
			double num = 0.0;
			for (int i = 0; i < _n; i++)
			{
				num += Math.Log(i + 1) / Math.Pow(i + 1, _s);
			}
			return _s / SpecialFunctions.GeneralHarmonic(_n, _s) * num + Math.Log(SpecialFunctions.GeneralHarmonic(_n, _s));
		}
	}

	public double Skewness
	{
		get
		{
			if (_s <= 4.0)
			{
				throw new NotSupportedException();
			}
			return (SpecialFunctions.GeneralHarmonic(_n, _s - 3.0) * Math.Pow(SpecialFunctions.GeneralHarmonic(_n, _s), 2.0) - SpecialFunctions.GeneralHarmonic(_n, _s - 1.0) * (3.0 * SpecialFunctions.GeneralHarmonic(_n, _s - 2.0) * SpecialFunctions.GeneralHarmonic(_n, _s) - Math.Pow(SpecialFunctions.GeneralHarmonic(_n, _s - 1.0), 2.0))) / Math.Pow(SpecialFunctions.GeneralHarmonic(_n, _s - 2.0) * SpecialFunctions.GeneralHarmonic(_n, _s) - Math.Pow(SpecialFunctions.GeneralHarmonic(_n, _s - 1.0), 2.0), 1.5);
		}
	}

	public int Mode => 1;

	public int Median
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public int Minimum => 1;

	public int Maximum => _n;

	public Zipf(double s, int n)
	{
		SetParameters(s, n);
		RandomSource = new System.Random();
	}

	private void SetParameters(double s, int n)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(s, n))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_s = s;
		_n = n;
	}

	private static bool IsValidParameterSet(double s, int n)
	{
		if (n <= 0 || s <= 0.0 || double.IsNaN(s))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "Zipf(S = " + _s + ", N = " + _n + ")";
	}

	public double CumulativeDistribution(double x)
	{
		if (x <= 1.0)
		{
			return 0.0;
		}
		return SpecialFunctions.GeneralHarmonic((int)x, _s) / SpecialFunctions.GeneralHarmonic(_n, _s);
	}

	public double Probability(int k)
	{
		return 1.0 / Math.Pow(k, _s) / SpecialFunctions.GeneralHarmonic(_n, _s);
	}

	public double ProbabilityLn(int k)
	{
		return Math.Log(Probability(k));
	}

	public int Sample()
	{
		return DoSample(RandomSource, _s, _n);
	}

	public IEnumerable<int> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _s, _n);
		}
	}

	private static int DoSample(System.Random rnd, double s, int n)
	{
		double num;
		for (num = 0.0; num == 0.0; num = rnd.NextDouble())
		{
		}
		double num2 = 1.0 / SpecialFunctions.GeneralHarmonic(n, s);
		double num3 = 0.0;
		int i;
		for (i = 1; i <= n; i++)
		{
			num3 += num2 / Math.Pow(i, s);
			if (num3 >= num)
			{
				break;
			}
		}
		return i;
	}
}
