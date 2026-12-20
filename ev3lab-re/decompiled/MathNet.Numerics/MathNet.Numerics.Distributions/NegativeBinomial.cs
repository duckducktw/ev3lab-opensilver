using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class NegativeBinomial : IDiscreteDistribution, IDistribution
{
	private double _r;

	private double _p;

	private System.Random _random;

	public double R
	{
		get
		{
			return _r;
		}
		set
		{
			SetParameters(value, _p);
		}
	}

	public double P
	{
		get
		{
			return _p;
		}
		set
		{
			SetParameters(_r, value);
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

	public double Mean => _r * (1.0 - _p) / _p;

	public double Variance => _r * (1.0 - _p) / (_p * _p);

	public double StdDev => Math.Sqrt(_r * (1.0 - _p)) / _p;

	public double Entropy
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public double Skewness => (2.0 - _p) / Math.Sqrt(_r * (1.0 - _p));

	public int Mode
	{
		get
		{
			if (!(_r > 1.0))
			{
				return 0;
			}
			return (int)Math.Floor((_r - 1.0) * (1.0 - _p) / _p);
		}
	}

	public int Median
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public int Minimum => 0;

	public int Maximum => int.MaxValue;

	public NegativeBinomial(double r, double p)
	{
		SetParameters(r, p);
		RandomSource = new System.Random();
	}

	private void SetParameters(double r, double p)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(r, p))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_p = p;
		_r = r;
	}

	private static bool IsValidParameterSet(double r, double p)
	{
		if (r < 0.0 || double.IsNaN(r))
		{
			return false;
		}
		if (p < 0.0 || p > 1.0 || double.IsNaN(p))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "NegativeBinomial(R = " + _r + ", P = " + _p + ")";
	}

	public double CumulativeDistribution(double x)
	{
		return 1.0 - SpecialFunctions.BetaRegularized(x + 1.0, _r, 1.0 - _p);
	}

	public double Probability(int k)
	{
		double d = SpecialFunctions.GammaLn(_r + (double)k) - SpecialFunctions.GammaLn(_r) - SpecialFunctions.GammaLn((double)k + 1.0) + _r * Math.Log(_p) + (double)k * Math.Log(1.0 - _p);
		return Math.Exp(d);
	}

	public double ProbabilityLn(int k)
	{
		return SpecialFunctions.GammaLn(_r + (double)k) - SpecialFunctions.GammaLn(_r) - SpecialFunctions.GammaLn((double)k + 1.0) + _r * Math.Log(_p) + (double)k * Math.Log(1.0 - _p);
	}

	public int Sample()
	{
		return DoSample(RandomSource, _r, _p);
	}

	public IEnumerable<int> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _r, _p);
		}
	}

	private static int DoSample(System.Random rnd, double r, double p)
	{
		double lambda = Gamma.Sample(rnd, r, p);
		return DoPoissonSample(rnd, lambda);
	}

	private static int DoPoissonSample(System.Random rnd, double lambda)
	{
		double num = Math.Exp(0.0 - lambda);
		double num2 = 1.0;
		int num3 = 0;
		do
		{
			num3++;
			num2 *= rnd.NextDouble();
		}
		while (num2 >= num);
		return num3 - 1;
	}
}
