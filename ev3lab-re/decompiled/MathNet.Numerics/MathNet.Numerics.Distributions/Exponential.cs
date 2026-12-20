using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Exponential : IContinuousDistribution, IDistribution
{
	private double _lambda;

	private System.Random _random;

	public double Lambda
	{
		get
		{
			return _lambda;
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

	public double Mean => 1.0 / _lambda;

	public double Variance => 1.0 / (_lambda * _lambda);

	public double StdDev => 1.0 / _lambda;

	public double Entropy => 1.0 - Math.Log(_lambda);

	public double Skewness => 2.0;

	public double Mode => 0.0;

	public double Median => Math.Log(2.0) / _lambda;

	public double Minimum => 0.0;

	public double Maximum => double.PositiveInfinity;

	public Exponential(double lambda)
	{
		SetParameters(lambda);
		RandomSource = new System.Random();
	}

	private void SetParameters(double lambda)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(lambda))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_lambda = lambda;
	}

	private static bool IsValidParameterSet(double lambda)
	{
		if (lambda < 0.0)
		{
			return false;
		}
		if (double.IsNaN(lambda))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "Exponential(Lambda = " + _lambda + ")";
	}

	public double CumulativeDistribution(double x)
	{
		if (x >= 0.0)
		{
			return 1.0 - Math.Exp((0.0 - _lambda) * x);
		}
		return 0.0;
	}

	public double Density(double x)
	{
		if (x >= 0.0)
		{
			return _lambda * Math.Exp((0.0 - _lambda) * x);
		}
		return 0.0;
	}

	public double DensityLn(double x)
	{
		return Math.Log(_lambda) - _lambda * x;
	}

	public double Sample()
	{
		return DoSample(RandomSource, _lambda);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _lambda);
		}
	}

	public static double Sample(System.Random rnd, double lambda)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(lambda))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return DoSample(rnd, lambda);
	}

	public static IEnumerable<double> Samples(System.Random rnd, double lambda)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(lambda))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		while (true)
		{
			yield return DoSample(rnd, lambda);
		}
	}

	private static double DoSample(System.Random rnd, double lambda)
	{
		double num;
		for (num = rnd.NextDouble(); num == 0.0; num = rnd.NextDouble())
		{
		}
		return (0.0 - Math.Log(num)) / lambda;
	}
}
