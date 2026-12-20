using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class LogNormal : IContinuousDistribution, IDistribution
{
	private double _mu;

	private double _sigma;

	private System.Random _random;

	public double Mu
	{
		get
		{
			return _mu;
		}
		set
		{
			SetParameters(value, _sigma);
		}
	}

	public double Sigma
	{
		get
		{
			return _sigma;
		}
		set
		{
			SetParameters(_mu, value);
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

	public double Mean => Math.Exp(_mu + _sigma * _sigma / 2.0);

	public double Variance
	{
		get
		{
			double num = _sigma * _sigma;
			return (Math.Exp(num) - 1.0) * Math.Exp(_mu + _mu + num);
		}
	}

	public double StdDev
	{
		get
		{
			double num = _sigma * _sigma;
			return Math.Sqrt((Math.Exp(num) - 1.0) * Math.Exp(_mu + _mu + num));
		}
	}

	public double Entropy => 0.5 + Math.Log(_sigma) + _mu + 0.9189385332046728;

	public double Skewness
	{
		get
		{
			double num = Math.Exp(_sigma * _sigma);
			return (num + 2.0) * Math.Sqrt(num - 1.0);
		}
	}

	public double Mode => Math.Exp(_mu - _sigma * _sigma);

	public double Median => Math.Exp(_mu);

	public double Minimum => 0.0;

	public double Maximum => double.PositiveInfinity;

	public LogNormal(double mu, double sigma)
	{
		SetParameters(mu, sigma);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "LogNormal(Mu = " + _mu + ", Sigma = " + _sigma + ")";
	}

	private static bool IsValidParameterSet(double mu, double sigma)
	{
		if (sigma < 0.0 || double.IsNaN(mu) || double.IsNaN(mu) || double.IsNaN(sigma))
		{
			return false;
		}
		return true;
	}

	private void SetParameters(double mu, double sigma)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(mu, sigma))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_mu = mu;
		_sigma = sigma;
	}

	public double Density(double x)
	{
		if (x < 0.0)
		{
			return 0.0;
		}
		double num = (Math.Log(x) - _mu) / _sigma;
		return Math.Exp(-0.5 * num * num) / (x * _sigma * 2.5066282746310007);
	}

	public double DensityLn(double x)
	{
		if (x < 0.0)
		{
			return double.NegativeInfinity;
		}
		double num = (Math.Log(x) - _mu) / _sigma;
		return -0.5 * num * num - Math.Log(x * _sigma) - 0.9189385332046728;
	}

	public double CumulativeDistribution(double x)
	{
		if (x < 0.0)
		{
			return 0.0;
		}
		return 0.5 * (1.0 + SpecialFunctions.Erf((Math.Log(x) - _mu) / (_sigma * 1.4142135623730951)));
	}

	public double Sample()
	{
		return Math.Exp(_mu + _sigma * Normal.SampleBoxMuller(RandomSource).Item1);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			Tuple<double, double> sample = Normal.SampleBoxMuller(RandomSource);
			yield return Math.Exp(_mu + _sigma * sample.Item1);
			yield return Math.Exp(_mu + _sigma * sample.Item2);
		}
	}

	public static double Sample(System.Random rng, double mu, double sigma)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(mu, sigma))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return Math.Exp(mu + sigma * Normal.SampleBoxMuller(rng).Item1);
	}

	public static IEnumerable<double> Samples(System.Random rng, double mu, double sigma)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(mu, sigma))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		while (true)
		{
			Tuple<double, double> sample = Normal.SampleBoxMuller(rng);
			yield return Math.Exp(mu + sigma * sample.Item1);
			yield return Math.Exp(mu + sigma * sample.Item2);
		}
	}
}
