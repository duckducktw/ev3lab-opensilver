using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Chi : IContinuousDistribution, IDistribution
{
	private double _dof;

	private System.Random _random;

	public double DegreesOfFreedom
	{
		get
		{
			return _dof;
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

	public double Mean => Math.Sqrt(2.0) * (SpecialFunctions.Gamma((_dof + 1.0) / 2.0) / SpecialFunctions.Gamma(_dof / 2.0));

	public double Variance => _dof - Mean * Mean;

	public double StdDev => Math.Sqrt(Variance);

	public double Entropy => SpecialFunctions.GammaLn(_dof / 2.0) + (_dof - Math.Log(2.0) - (_dof - 1.0) * SpecialFunctions.DiGamma(_dof / 2.0)) / 2.0;

	public double Skewness
	{
		get
		{
			double stdDev = StdDev;
			return Mean * (1.0 - 2.0 * (stdDev * stdDev)) / (stdDev * stdDev * stdDev);
		}
	}

	public double Mode
	{
		get
		{
			if (_dof < 1.0)
			{
				throw new NotSupportedException();
			}
			return Math.Sqrt(_dof - 1.0);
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

	public Chi(double dof)
	{
		SetParameters(dof);
		RandomSource = new System.Random();
	}

	private void SetParameters(double dof)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(dof))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_dof = dof;
	}

	private static bool IsValidParameterSet(double dof)
	{
		if (dof <= 0.0 || double.IsNaN(dof))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "Chi(DoF = " + _dof + ")";
	}

	public double CumulativeDistribution(double x)
	{
		return SpecialFunctions.GammaLowerIncomplete(_dof / 2.0, x * x / 2.0) / SpecialFunctions.Gamma(_dof / 2.0);
	}

	public double Density(double x)
	{
		return Math.Pow(2.0, 1.0 - _dof / 2.0) * Math.Pow(x, _dof - 1.0) * Math.Exp((0.0 - x) * x / 2.0) / SpecialFunctions.Gamma(_dof / 2.0);
	}

	public double DensityLn(double x)
	{
		return (1.0 - _dof / 2.0) * Math.Log(2.0) + (_dof - 1.0) * Math.Log(x) - x * x / 2.0 - SpecialFunctions.GammaLn(_dof / 2.0);
	}

	public double Sample()
	{
		return DoSample(RandomSource);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource);
		}
	}

	private double DoSample(System.Random rnd)
	{
		double num = 0.0;
		int num2 = (int)_dof;
		for (int i = 0; i < num2; i++)
		{
			num += Math.Pow(Normal.Sample(rnd, 0.0, 1.0), 2.0);
		}
		return Math.Sqrt(num);
	}
}
