using System;
using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Statistics;

namespace MathNet.Numerics.Distributions;

public class Categorical : IDiscreteDistribution, IDistribution
{
	private double[] _p;

	private System.Random _random;

	public double[] P
	{
		get
		{
			double[] array = (double[])_p.Clone();
			double num = array.Sum();
			for (int i = 0; i < array.Length; i++)
			{
				array[i] /= num;
			}
			return array;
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

	public double Mean => _p.Mean();

	public double StdDev => _p.StandardDeviation();

	public double Variance => _p.Variance();

	public double Entropy => _p.Sum((double p) => p * Math.Log(p));

	public double Skewness
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public int Minimum => 0;

	public int Maximum => _p.Length - 1;

	public int Mode
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public int Median => (int)_p.Median();

	public Categorical(double[] p)
	{
		SetParameters(p);
		RandomSource = new System.Random();
	}

	public Categorical(Histogram histogram)
	{
		if (histogram == null)
		{
			throw new ArgumentNullException("histogram");
		}
		double[] array = new double[histogram.BucketCount];
		for (int i = 0; i < histogram.BucketCount; i++)
		{
			array[i] = histogram[i].Count;
		}
		SetParameters(array);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "Categorical(Dimension = " + _p.Length + ")";
	}

	private static bool IsValidParameterSet(IEnumerable<double> p)
	{
		double num = 0.0;
		foreach (double item in p)
		{
			double num2 = item;
			if (num2 < 0.0 || double.IsNaN(num2))
			{
				return false;
			}
			num += num2;
		}
		return num != 0.0;
	}

	private void SetParameters(double[] p)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_p = (double[])p.Clone();
	}

	public double CumulativeDistribution(double x)
	{
		if (x < 0.0)
		{
			return 0.0;
		}
		if (x >= (double)_p.Length)
		{
			return 1.0;
		}
		double[] array = UnnormalizedCdf(_p);
		return array[(int)Math.Floor(x)] / array[_p.Length - 1];
	}

	public double Probability(int k)
	{
		if (k < 0)
		{
			return 0.0;
		}
		if (k >= _p.Length)
		{
			return 0.0;
		}
		return _p[k];
	}

	public double ProbabilityLn(int k)
	{
		if (k < 0)
		{
			return 0.0;
		}
		if (k >= _p.Length)
		{
			return 0.0;
		}
		return Math.Log(_p[k]);
	}

	public int Sample()
	{
		return Sample(RandomSource, _p);
	}

	public IEnumerable<int> Samples()
	{
		return Samples(RandomSource, _p);
	}

	public static int Sample(System.Random rnd, double[] p)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		double[] cdf = UnnormalizedCdf(p);
		return DoSample(rnd, cdf);
	}

	public static IEnumerable<int> Samples(System.Random rnd, double[] p)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		double[] cp = UnnormalizedCdf(p);
		while (true)
		{
			yield return DoSample(rnd, cp);
		}
	}

	internal static double[] UnnormalizedCdf(double[] p)
	{
		double[] array = (double[])p.Clone();
		for (int i = 1; i < p.Length; i++)
		{
			array[i] += array[i - 1];
		}
		return array;
	}

	internal static int DoSample(System.Random rnd, double[] cdf)
	{
		double num = rnd.NextDouble() * cdf[^1];
		int i;
		for (i = 0; num > cdf[i]; i++)
		{
		}
		return i;
	}
}
