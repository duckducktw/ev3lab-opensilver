using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Normal : IContinuousDistribution, IDistribution
{
	private double _mean;

	private double _stdDev;

	private System.Random _random;

	public double Precision
	{
		get
		{
			return 1.0 / (_stdDev * _stdDev);
		}
		set
		{
			double num = 1.0 / Math.Sqrt(value);
			if (double.IsInfinity(num))
			{
				num = double.PositiveInfinity;
			}
			SetParameters(_mean, num);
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

	public double Mean
	{
		get
		{
			return _mean;
		}
		set
		{
			SetParameters(value, _stdDev);
		}
	}

	public double Variance
	{
		get
		{
			return _stdDev * _stdDev;
		}
		set
		{
			SetParameters(_mean, value);
		}
	}

	public double StdDev
	{
		get
		{
			return _stdDev;
		}
		set
		{
			SetParameters(_mean, value);
		}
	}

	public double Entropy => Math.Log(_stdDev) + 1.4189385332046727;

	public double Skewness => 0.0;

	public double Mode => _mean;

	public double Median => _mean;

	public double Minimum => double.NegativeInfinity;

	public double Maximum => double.PositiveInfinity;

	public Normal()
		: this(0.0, 1.0)
	{
	}

	public Normal(double mean, double stddev)
	{
		SetParameters(mean, stddev);
		RandomSource = new System.Random();
	}

	public static Normal WithMeanStdDev(double mean, double stddev)
	{
		return new Normal(mean, stddev);
	}

	public static Normal WithMeanVariance(double mean, double var)
	{
		return new Normal(mean, Math.Sqrt(var));
	}

	public static Normal WithMeanPrecision(double mean, double precision)
	{
		return new Normal(mean, 1.0 / Math.Sqrt(precision));
	}

	public override string ToString()
	{
		return "Normal(Mean = " + _mean + ", StdDev = " + _stdDev + ")";
	}

	private static bool IsValidParameterSet(double mean, double stddev)
	{
		if (stddev < 0.0 || double.IsNaN(mean) || double.IsNaN(stddev))
		{
			return false;
		}
		return true;
	}

	private void SetParameters(double mean, double stddev)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(mean, stddev))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_mean = mean;
		_stdDev = stddev;
	}

	internal static double Density(double mean, double sdev, double x)
	{
		double num = (x - mean) / sdev;
		return Math.Exp(-0.5 * num * num) / (2.5066282746310007 * sdev);
	}

	internal static double DensityLn(double mean, double sdev, double x)
	{
		double num = (x - mean) / sdev;
		return -0.5 * num * num - Math.Log(sdev) - 0.9189385332046728;
	}

	public double Density(double x)
	{
		return Density(_mean, _stdDev, x);
	}

	public double DensityLn(double x)
	{
		return DensityLn(_mean, _stdDev, x);
	}

	internal static double CumulativeDistribution(double mean, double sdev, double x)
	{
		return 0.5 * (1.0 + SpecialFunctions.Erf((x - mean) / (sdev * 1.4142135623730951)));
	}

	public double CumulativeDistribution(double x)
	{
		return CumulativeDistribution(_mean, _stdDev, x);
	}

	public double Sample()
	{
		return _mean + _stdDev * SampleBoxMuller(RandomSource).Item1;
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			Tuple<double, double> sample = SampleBoxMuller(RandomSource);
			yield return _mean + _stdDev * sample.Item1;
			yield return _mean + _stdDev * sample.Item2;
		}
	}

	public double InverseCumulativeDistribution(double p)
	{
		return _mean - _stdDev * Math.Sqrt(2.0) * SpecialFunctions.ErfcInv(2.0 * p);
	}

	public static double Sample(System.Random rng, double mean, double stddev)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(mean, stddev))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return mean + stddev * SampleBoxMuller(rng).Item1;
	}

	public static IEnumerable<double> Samples(System.Random rng, double mean, double stddev)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(mean, stddev))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		while (true)
		{
			Tuple<double, double> sample = SampleBoxMuller(rng);
			yield return mean + stddev * sample.Item1;
			yield return mean + stddev * sample.Item2;
		}
	}

	internal static Tuple<double, double> SampleBoxMuller(System.Random rnd)
	{
		double num = 2.0 * rnd.NextDouble() - 1.0;
		double num2 = 2.0 * rnd.NextDouble() - 1.0;
		double num3 = num * num + num2 * num2;
		while (num3 >= 1.0 || num3 == 0.0)
		{
			num = 2.0 * rnd.NextDouble() - 1.0;
			num2 = 2.0 * rnd.NextDouble() - 1.0;
			num3 = num * num + num2 * num2;
		}
		double num4 = Math.Sqrt(-2.0 * Math.Log(num3) / num3);
		return new Tuple<double, double>(num * num4, num2 * num4);
	}
}
