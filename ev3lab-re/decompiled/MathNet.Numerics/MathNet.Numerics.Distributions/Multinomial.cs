using System;
using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.LinearAlgebra.Double;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Statistics;

namespace MathNet.Numerics.Distributions;

public class Multinomial
{
	private double[] _p;

	private int _n;

	private System.Random _random;

	public double[] P
	{
		get
		{
			return (double[])_p.Clone();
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

	public Vector<double> Mean => (double)_n * (DenseVector)P;

	public Vector<double> Variance
	{
		get
		{
			DenseVector denseVector = P;
			for (int i = 0; i < denseVector.Count; i++)
			{
				denseVector[i] *= (double)_n * (1.0 - denseVector[i]);
			}
			return denseVector;
		}
	}

	public Vector<double> Skewness
	{
		get
		{
			DenseVector denseVector = P;
			for (int i = 0; i < denseVector.Count; i++)
			{
				denseVector[i] = (1.0 - 2.0 * denseVector[i]) / Math.Sqrt((double)_n * (1.0 - denseVector[i]) * denseVector[i]);
			}
			return denseVector;
		}
	}

	public Multinomial(double[] p, int n)
	{
		SetParameters(p, n);
		RandomSource = new System.Random();
	}

	public Multinomial(Histogram h, int n)
	{
		if (h == null)
		{
			throw new ArgumentNullException("h");
		}
		double[] array = new double[h.BucketCount];
		for (int i = 0; i < h.BucketCount; i++)
		{
			array[i] = h[i].Count;
		}
		SetParameters(array, n);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "Multinomial(Dimension = " + _p.Length + ", Number of Trails = " + _n + ")";
	}

	private static bool IsValidParameterSet(IEnumerable<double> p, int n)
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
		if (num == 0.0)
		{
			return false;
		}
		return n >= 0;
	}

	private void SetParameters(double[] p, int n)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p, n))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_p = (double[])p.Clone();
		_n = n;
	}

	public double Probability(int[] x)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (x.Length != _p.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "x");
		}
		if (x.Sum() == _n)
		{
			double num = SpecialFunctions.Multinomial(_n, x);
			double num2 = 1.0;
			for (int i = 0; i < x.Length; i++)
			{
				num2 *= Math.Pow(_p[i], x[i]);
			}
			return num * num2;
		}
		return 0.0;
	}

	public double ProbabilityLn(int[] x)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (x.Length != _p.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "x");
		}
		if (x.Sum() == _n)
		{
			double num = Math.Log(SpecialFunctions.Multinomial(_n, x));
			double num2 = x.Select((int t, int i) => (double)t * Math.Log(_p[i])).Sum();
			return num + num2;
		}
		return 0.0;
	}

	public int[] Sample()
	{
		return Sample(RandomSource, _p, _n);
	}

	public IEnumerable<int[]> Samples()
	{
		while (true)
		{
			yield return Sample(RandomSource, _p, _n);
		}
	}

	public static int[] Sample(System.Random rnd, double[] p, int n)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p, n))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		double[] cdf = Categorical.UnnormalizedCdf(p);
		int[] array = new int[p.Length];
		for (int i = 0; i < n; i++)
		{
			array[Categorical.DoSample(rnd, cdf)]++;
		}
		return array;
	}

	public static IEnumerable<int[]> Samples(System.Random rnd, double[] p, int n)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(p, n))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		double[] cp = Categorical.UnnormalizedCdf(p);
		while (true)
		{
			int[] ret = new int[p.Length];
			for (int i = 0; i < n; i++)
			{
				ret[Categorical.DoSample(rnd, cp)]++;
			}
			yield return ret;
		}
	}
}
