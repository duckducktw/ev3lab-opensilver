using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class ChiSquare : IContinuousDistribution, IDistribution
{
	private System.Random _random;

	public double DegreesOfFreedom
	{
		get
		{
			return Mean;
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

	public double Mean { get; private set; }

	public double Variance => 2.0 * Mean;

	public double StdDev => Math.Sqrt(2.0 * Mean);

	public double Entropy => Mean / 2.0 + Math.Log(2.0 * SpecialFunctions.Gamma(Mean / 2.0)) + (1.0 - Mean / 2.0) * SpecialFunctions.DiGamma(Mean / 2.0);

	public double Skewness => Math.Sqrt(8.0 / Mean);

	public double Mode => Mean - 2.0;

	public double Median => Mean - 2.0 / 3.0;

	public double Minimum => 0.0;

	public double Maximum => double.PositiveInfinity;

	public ChiSquare(double dof)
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
		Mean = dof;
	}

	private static bool IsValidParameterSet(double dof)
	{
		if (dof > 0.0)
		{
			return !double.IsNaN(dof);
		}
		return false;
	}

	public override string ToString()
	{
		return "ChiSquare(DoF = " + Mean + ")";
	}

	public double CumulativeDistribution(double x)
	{
		return SpecialFunctions.GammaLowerIncomplete(Mean / 2.0, x / 2.0) / SpecialFunctions.Gamma(Mean / 2.0);
	}

	public double Density(double x)
	{
		return Math.Pow(x, Mean / 2.0 - 1.0) * Math.Exp((0.0 - x) / 2.0) / (Math.Pow(2.0, Mean / 2.0) * SpecialFunctions.Gamma(Mean / 2.0));
	}

	public double DensityLn(double x)
	{
		return (0.0 - x) / 2.0 + (Mean / 2.0 - 1.0) * Math.Log(x) - Mean / 2.0 * Math.Log(2.0) - SpecialFunctions.GammaLn(Mean / 2.0);
	}

	public double Sample()
	{
		return DoSample(RandomSource, Mean);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, Mean);
		}
	}

	private static double DoSample(System.Random rnd, double dof)
	{
		double num = 0.0;
		int num2 = (int)dof;
		for (int i = 0; i < num2; i++)
		{
			num += Math.Pow(Normal.Sample(rnd, 0.0, 1.0), 2.0);
		}
		return num;
	}

	public static double Sample(System.Random rnd, double dof)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(dof))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return DoSample(rnd, dof);
	}
}
