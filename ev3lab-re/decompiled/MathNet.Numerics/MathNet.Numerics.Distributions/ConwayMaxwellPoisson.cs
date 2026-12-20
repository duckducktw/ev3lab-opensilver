using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class ConwayMaxwellPoisson : IDiscreteDistribution, IDistribution
{
	private const double Tolerance = 1E-12;

	private double _mean = double.MinValue;

	private double _variance = double.MinValue;

	private double _z = double.MinValue;

	private double _lambda;

	private double _nu;

	private System.Random _random;

	public double Lambda
	{
		get
		{
			return _lambda;
		}
		set
		{
			SetParameters(value, _nu);
		}
	}

	public double Nu
	{
		get
		{
			return _nu;
		}
		set
		{
			SetParameters(_lambda, value);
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
			if (_lambda == 0.0)
			{
				return 0.0;
			}
			if (_mean != double.MinValue)
			{
				return _mean;
			}
			double num = 1.0 + _lambda;
			double num2 = _lambda * _lambda / Math.Pow(2.0, _nu);
			double num3 = _lambda;
			double num4 = 2.0 * num2;
			for (int i = 3; i < 1000; i++)
			{
				double num5 = _lambda / Math.Pow(i, _nu);
				double num6 = _lambda / Math.Pow(i, _nu - 1.0) / (double)(i - 1);
				double num7 = num2 * num5;
				double num8 = num4 * num6;
				double num9 = num3 / num;
				double num10 = (num3 + num4 / (1.0 - num8 / num4)) / num;
				double num11 = num3 / (num + num2 / (1.0 - num7 / num2));
				if (num8 < num4 && num7 < num2)
				{
					double num12 = (num10 - num11) / num9;
					if (num12 < 1E-12)
					{
						break;
					}
				}
				num += num2;
				num3 += num4;
				num2 = num7;
				num4 = num8;
			}
			_mean = num3 / num;
			return _mean;
		}
	}

	public double Variance
	{
		get
		{
			if (_lambda == 0.0)
			{
				return 0.0;
			}
			if (_variance != double.MinValue)
			{
				return _variance;
			}
			double num = 1.0 + _lambda;
			double num2 = _lambda * _lambda / Math.Pow(2.0, _nu);
			double num3 = _lambda;
			double num4 = 4.0 * num2;
			for (int i = 3; i < 1000; i++)
			{
				double num5 = _lambda / Math.Pow(i, _nu);
				double num6 = _lambda / Math.Pow(i, _nu - 2.0) / (double)(i - 1) / (double)(i - 1);
				double num7 = num2 * num5;
				double num8 = num4 * num6;
				double num9 = num3 / num;
				double num10 = (num3 + num4 / (1.0 - num8 / num4)) / num;
				double num11 = num3 / (num + num2 / (1.0 - num7 / num2));
				if (num8 < num4 && num7 < num2)
				{
					double num12 = (num10 - num11) / num9;
					if (num12 < 1E-12)
					{
						break;
					}
				}
				num += num2;
				num3 += num4;
				num2 = num7;
				num4 = num8;
			}
			double mean = Mean;
			_variance = num3 / num - mean * mean;
			return _variance;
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
			throw new NotSupportedException();
		}
	}

	public int Mode
	{
		get
		{
			throw new NotSupportedException();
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

	public int Maximum
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	private double Z
	{
		get
		{
			if (_z != double.MinValue)
			{
				return _z;
			}
			_z = Normalization(_lambda, _nu);
			return _z;
		}
	}

	public ConwayMaxwellPoisson(double lambda, double nu)
	{
		SetParameters(lambda, nu);
		RandomSource = new System.Random();
	}

	private void SetParameters(double lambda, double nu)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(lambda, nu))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_lambda = lambda;
		_nu = nu;
	}

	private static bool IsValidParameterSet(double lambda, double nu)
	{
		if (lambda <= 0.0)
		{
			return false;
		}
		if (nu < 0.0)
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "ConwayMaxwellPoisson(Lambda = " + _lambda + ", Nu = " + _nu + ")";
	}

	public double CumulativeDistribution(double x)
	{
		double num = 0.0;
		for (int i = 0; (double)i < x + 1.0; i++)
		{
			num += Probability(i);
		}
		return num;
	}

	public double Probability(int k)
	{
		return Math.Pow(_lambda, k) / Math.Pow(SpecialFunctions.Factorial(k), _nu) / Z;
	}

	public double ProbabilityLn(int k)
	{
		return Math.Log(Probability(k));
	}

	public int Sample()
	{
		return DoSample(RandomSource, _lambda, _nu, Z);
	}

	public IEnumerable<int> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _lambda, _nu, Z);
		}
	}

	private static double Normalization(double lambda, double nu)
	{
		double num = 1.0 + lambda;
		double num2 = lambda;
		for (int i = 2; i < 1000; i++)
		{
			double num3 = lambda / Math.Pow(i, nu);
			num2 *= num3;
			num += num2;
			if (num3 < 1.0 && num2 / (1.0 - num3) / num < 1E-12)
			{
				break;
			}
		}
		return num;
	}

	private static int DoSample(System.Random rnd, double lambda, double nu, double z)
	{
		double num = rnd.NextDouble();
		double num2 = 1.0 / z;
		double num3 = num2;
		int num4 = 0;
		for (; num > num3; num3 += num2)
		{
			num4++;
			num2 = num2 * lambda / Math.Pow(num4, nu);
		}
		return num4;
	}
}
