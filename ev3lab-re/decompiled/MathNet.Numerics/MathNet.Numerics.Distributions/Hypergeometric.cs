using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Hypergeometric : IDiscreteDistribution, IDistribution
{
	private int _populationSize;

	private int _m;

	private int _n;

	private System.Random _random;

	public int PopulationSize
	{
		get
		{
			return _populationSize;
		}
		set
		{
			SetParameters(value, _m, _n);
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
			SetParameters(_populationSize, value, _n);
		}
	}

	public int M
	{
		get
		{
			return _m;
		}
		set
		{
			SetParameters(_populationSize, _m, value);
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

	public double Mean => (double)_m * (double)_n / (double)_populationSize;

	public double Variance => (double)(_n * _m * (_populationSize - _n) * (_populationSize - _m)) / ((double)(_populationSize * _populationSize) * ((double)_populationSize - 1.0));

	public double StdDev => Math.Sqrt(Variance);

	public double Entropy
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public double Skewness => Math.Sqrt((double)_populationSize - 1.0) * (double)(_populationSize - 2 * _n) * (double)(_populationSize - 2 * _m) / (Math.Sqrt(_n * _m * (_populationSize - _m) * (_populationSize - _n)) * ((double)_populationSize - 2.0));

	public int Mode => (_n + 1) * (_m + 1) / (_populationSize + 2);

	public int Median
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public int Minimum => Math.Max(0, _n + _m - _populationSize);

	public int Maximum => Math.Min(_m, _n);

	public Hypergeometric(int populationSize, int m, int n)
	{
		SetParameters(populationSize, m, n);
		RandomSource = new System.Random();
	}

	private void SetParameters(int total, int m, int n)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(total, m, n))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_populationSize = total;
		_m = m;
		_n = n;
	}

	private static bool IsValidParameterSet(int total, int m, int n)
	{
		if (total < 0 || m < 0 || n < 0)
		{
			return false;
		}
		if (m > total || n > total)
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "Hypergeometric(N = " + _populationSize + ", m = " + _m + ", n = " + _n + ")";
	}

	public double CumulativeDistribution(double x)
	{
		int minimum = Minimum;
		int maximum = Maximum;
		if (x <= (double)minimum)
		{
			return 0.0;
		}
		if (x > (double)maximum)
		{
			return 1.0;
		}
		double num = 0.0;
		int num2 = (int)Math.Ceiling(x - (double)minimum) - 1;
		for (int i = minimum; i <= minimum + num2; i++)
		{
			num += SpecialFunctions.Binomial(_m, i) * SpecialFunctions.Binomial(_populationSize - _m, _n - i);
		}
		return num / SpecialFunctions.Binomial(_populationSize, _n);
	}

	public double Probability(int k)
	{
		return SpecialFunctions.Binomial(_m, k) * SpecialFunctions.Binomial(_populationSize - _m, _n - k) / SpecialFunctions.Binomial(_populationSize, _n);
	}

	public double ProbabilityLn(int k)
	{
		return Math.Log(Probability(k));
	}

	public int Sample()
	{
		return DoSample(RandomSource, _populationSize, _m, _n);
	}

	public IEnumerable<int> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _populationSize, _m, _n);
		}
	}

	private static int DoSample(System.Random rnd, int size, int m, int n)
	{
		int num = 0;
		do
		{
			double num2 = (double)m / (double)size;
			double num3 = rnd.NextDouble();
			if (num3 < num2)
			{
				num++;
				m--;
			}
			size--;
			n--;
		}
		while (0 < n);
		return num;
	}
}
