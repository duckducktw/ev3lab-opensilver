using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class FisherSnedecor : IContinuousDistribution, IDistribution
{
	private double _d1;

	private double _d2;

	private System.Random _random;

	public double DegreeOfFreedom1
	{
		get
		{
			return _d1;
		}
		set
		{
			SetParameters(value, _d2);
		}
	}

	public double DegreeOfFreedom2
	{
		get
		{
			return _d2;
		}
		set
		{
			SetParameters(_d1, value);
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
				throw new ArgumentNullException(Resources.InvalidDistributionParameters);
			}
			_random = value;
		}
	}

	public double Mean
	{
		get
		{
			if (_d2 <= 2.0)
			{
				throw new NotSupportedException();
			}
			return _d2 / (_d2 - 2.0);
		}
	}

	public double Variance
	{
		get
		{
			if (_d2 <= 4.0)
			{
				throw new NotSupportedException();
			}
			return 2.0 * _d2 * _d2 * (_d1 + _d2 - 2.0) / (_d1 * (_d2 - 2.0) * (_d2 - 2.0) * (_d2 - 4.0));
		}
	}

	public double StdDev => Math.Sqrt(Variance);

	public double Entropy
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public double Skewness
	{
		get
		{
			if (_d2 <= 6.0)
			{
				throw new NotSupportedException();
			}
			return (2.0 * _d1 + _d2 - 2.0) * Math.Sqrt(8.0 * (_d2 - 4.0)) / ((_d2 - 6.0) * Math.Sqrt(_d1 * (_d1 + _d2 - 2.0)));
		}
	}

	public double Mode
	{
		get
		{
			if (_d1 <= 2.0)
			{
				throw new NotSupportedException();
			}
			return _d2 * (_d1 - 2.0) / (_d1 * (_d2 + 2.0));
		}
	}

	public double Median
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public double Minimum => 0.0;

	public double Maximum => double.PositiveInfinity;

	public FisherSnedecor(double d1, double d2)
	{
		SetParameters(d1, d2);
		RandomSource = new System.Random();
	}

	private void SetParameters(double d1, double d2)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(d1, d2))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_d1 = d1;
		_d2 = d2;
	}

	private static bool IsValidParameterSet(double d1, double d2)
	{
		if (d1 <= 0.0 || d2 <= 0.0)
		{
			return false;
		}
		if (double.IsNaN(d1) || double.IsNaN(d2))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "FisherSnedecor(DegreeOfFreedom1 = " + _d1 + ", DegreeOfFreedom2 = " + _d2 + ")";
	}

	public double CumulativeDistribution(double x)
	{
		return SpecialFunctions.BetaRegularized(_d1 / 2.0, _d2 / 2.0, _d1 * x / (_d1 * x + _d2));
	}

	public double Density(double x)
	{
		return Math.Sqrt(Math.Pow(_d1 * x, _d1) * Math.Pow(_d2, _d2) / Math.Pow(_d1 * x + _d2, _d1 + _d2)) / (x * SpecialFunctions.Beta(_d1 / 2.0, _d2 / 2.0));
	}

	public double DensityLn(double x)
	{
		return Math.Log(Density(x));
	}

	public double Sample()
	{
		return DoSample(RandomSource, _d1, _d2);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _d1, _d2);
		}
	}

	private static double DoSample(System.Random rnd, double d1, double d2)
	{
		return ChiSquare.Sample(rnd, d1) / d1 / (ChiSquare.Sample(rnd, d2) / d2);
	}
}
