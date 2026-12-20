using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Beta : IContinuousDistribution, IDistribution
{
	private double _shapeA;

	private double _shapeB;

	private System.Random _random;

	public double A
	{
		get
		{
			return _shapeA;
		}
		set
		{
			SetParameters(value, _shapeB);
		}
	}

	public double B
	{
		get
		{
			return _shapeB;
		}
		set
		{
			SetParameters(_shapeA, value);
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
			if (_shapeA == 0.0 && _shapeB == 0.0)
			{
				return 0.5;
			}
			if (_shapeA == 0.0)
			{
				return 0.0;
			}
			if (_shapeB == 0.0)
			{
				return 1.0;
			}
			if (double.IsPositiveInfinity(_shapeA) && double.IsPositiveInfinity(_shapeB))
			{
				return 0.5;
			}
			if (double.IsPositiveInfinity(_shapeA))
			{
				return 1.0;
			}
			if (double.IsPositiveInfinity(_shapeB))
			{
				return 0.0;
			}
			return _shapeA / (_shapeA + _shapeB);
		}
	}

	public double Variance => _shapeA * _shapeB / ((_shapeA + _shapeB) * (_shapeA + _shapeB) * (_shapeA + _shapeB + 1.0));

	public double StdDev => Math.Sqrt(_shapeA * _shapeB / ((_shapeA + _shapeB) * (_shapeA + _shapeB) * (_shapeA + _shapeB + 1.0)));

	public double Entropy
	{
		get
		{
			if (double.IsPositiveInfinity(_shapeA) || double.IsPositiveInfinity(_shapeB))
			{
				return 0.0;
			}
			if (_shapeA == 0.0 && _shapeB == 0.0)
			{
				return 0.0 - Math.Log(0.5);
			}
			if (_shapeA == 0.0 || _shapeB == 0.0)
			{
				return 0.0;
			}
			return SpecialFunctions.BetaLn(_shapeA, _shapeB) - (_shapeA - 1.0) * SpecialFunctions.DiGamma(_shapeA) - (_shapeB - 1.0) * SpecialFunctions.DiGamma(_shapeB) + (_shapeA + _shapeB - 2.0) * SpecialFunctions.DiGamma(_shapeA + _shapeB);
		}
	}

	public double Skewness
	{
		get
		{
			if (double.IsPositiveInfinity(_shapeA) && double.IsPositiveInfinity(_shapeB))
			{
				return 0.0;
			}
			if (double.IsPositiveInfinity(_shapeA))
			{
				return -2.0;
			}
			if (double.IsPositiveInfinity(_shapeB))
			{
				return 2.0;
			}
			if (_shapeA == 0.0 && _shapeB == 0.0)
			{
				return 0.0;
			}
			if (_shapeA == 0.0)
			{
				return 2.0;
			}
			if (_shapeB == 0.0)
			{
				return -2.0;
			}
			return 2.0 * (_shapeB - _shapeA) * Math.Sqrt(_shapeA + _shapeB + 1.0) / ((_shapeA + _shapeB + 2.0) * Math.Sqrt(_shapeA * _shapeB));
		}
	}

	public double Mode
	{
		get
		{
			if (_shapeA == 0.0 && _shapeB == 0.0)
			{
				return 0.5;
			}
			if (_shapeA == 0.0)
			{
				return 0.0;
			}
			if (_shapeB == 0.0)
			{
				return 1.0;
			}
			if (double.IsPositiveInfinity(_shapeA) && double.IsPositiveInfinity(_shapeB))
			{
				return 0.5;
			}
			if (double.IsPositiveInfinity(_shapeA))
			{
				return 1.0;
			}
			if (double.IsPositiveInfinity(_shapeB))
			{
				return 0.0;
			}
			if (_shapeA == 1.0 && _shapeB == 1.0)
			{
				return 0.5;
			}
			return (_shapeA - 1.0) / (_shapeA + _shapeB - 2.0);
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

	public double Maximum => 1.0;

	public Beta(double a, double b)
	{
		SetParameters(a, b);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "Beta(A = " + _shapeA + ", B = " + _shapeB + ")";
	}

	private static bool IsValidParameterSet(double a, double b)
	{
		if (a < 0.0 || b < 0.0 || double.IsNaN(a) || double.IsNaN(b))
		{
			return false;
		}
		return true;
	}

	private void SetParameters(double a, double b)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(a, b))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_shapeA = a;
		_shapeB = b;
	}

	public double Density(double x)
	{
		if (x < 0.0 || x > 1.0)
		{
			return 0.0;
		}
		if (double.IsPositiveInfinity(_shapeA) && double.IsPositiveInfinity(_shapeB))
		{
			if (x != 0.5)
			{
				return 0.0;
			}
			return double.PositiveInfinity;
		}
		if (double.IsPositiveInfinity(_shapeA))
		{
			if (x != 1.0)
			{
				return 0.0;
			}
			return double.PositiveInfinity;
		}
		if (double.IsPositiveInfinity(_shapeB))
		{
			if (x != 0.0)
			{
				return 0.0;
			}
			return double.PositiveInfinity;
		}
		if (_shapeA == 0.0 && _shapeB == 0.0)
		{
			if (x == 0.0 || x == 1.0)
			{
				return double.PositiveInfinity;
			}
			return 0.0;
		}
		if (_shapeA == 0.0)
		{
			if (x != 0.0)
			{
				return 0.0;
			}
			return double.PositiveInfinity;
		}
		if (_shapeB == 0.0)
		{
			if (x != 1.0)
			{
				return 0.0;
			}
			return double.PositiveInfinity;
		}
		if (_shapeA == 1.0 && _shapeB == 1.0)
		{
			return 1.0;
		}
		double num = SpecialFunctions.Gamma(_shapeA + _shapeB) / (SpecialFunctions.Gamma(_shapeA) * SpecialFunctions.Gamma(_shapeB));
		return num * Math.Pow(x, _shapeA - 1.0) * Math.Pow(1.0 - x, _shapeB - 1.0);
	}

	public double DensityLn(double x)
	{
		if (x < 0.0 || x > 1.0)
		{
			return double.NegativeInfinity;
		}
		if (double.IsPositiveInfinity(_shapeA) && double.IsPositiveInfinity(_shapeB))
		{
			if (x != 0.5)
			{
				return double.NegativeInfinity;
			}
			return double.PositiveInfinity;
		}
		if (double.IsPositiveInfinity(_shapeA))
		{
			if (x != 1.0)
			{
				return double.NegativeInfinity;
			}
			return double.PositiveInfinity;
		}
		if (double.IsPositiveInfinity(_shapeB))
		{
			if (x != 0.0)
			{
				return double.NegativeInfinity;
			}
			return double.PositiveInfinity;
		}
		if (_shapeA == 0.0 && _shapeB == 0.0)
		{
			if (x == 0.0 || x == 1.0)
			{
				return double.PositiveInfinity;
			}
			return double.NegativeInfinity;
		}
		if (_shapeA == 0.0)
		{
			if (x != 0.0)
			{
				return double.NegativeInfinity;
			}
			return double.PositiveInfinity;
		}
		if (_shapeB == 0.0)
		{
			if (x != 1.0)
			{
				return double.NegativeInfinity;
			}
			return double.PositiveInfinity;
		}
		if (_shapeA == 1.0 && _shapeB == 1.0)
		{
			return 0.0;
		}
		double num = SpecialFunctions.GammaLn(_shapeA + _shapeB) - SpecialFunctions.GammaLn(_shapeA) - SpecialFunctions.GammaLn(_shapeB);
		double num2;
		if (x != 0.0)
		{
			num2 = (_shapeA - 1.0) * Math.Log(x);
		}
		else
		{
			num2 = ((_shapeA == 1.0) ? 0.0 : double.NegativeInfinity);
		}
		double num3;
		if (x != 1.0)
		{
			num3 = (_shapeB - 1.0) * Math.Log(1.0 - x);
		}
		else
		{
			num3 = ((_shapeB == 1.0) ? 0.0 : double.NegativeInfinity);
		}
		return num + num2 + num3;
	}

	public double CumulativeDistribution(double x)
	{
		if (x < 0.0)
		{
			return 0.0;
		}
		if (x >= 1.0)
		{
			return 1.0;
		}
		if (double.IsPositiveInfinity(_shapeA) && double.IsPositiveInfinity(_shapeB))
		{
			if (!(x < 0.5))
			{
				return 1.0;
			}
			return 0.0;
		}
		if (double.IsPositiveInfinity(_shapeA))
		{
			if (!(x < 1.0))
			{
				return 1.0;
			}
			return 0.0;
		}
		if (double.IsPositiveInfinity(_shapeB))
		{
			if (!(x >= 0.0))
			{
				return 0.0;
			}
			return 1.0;
		}
		if (_shapeA == 0.0 && _shapeB == 0.0)
		{
			if (x >= 0.0 && x < 1.0)
			{
				return 0.5;
			}
			return 1.0;
		}
		if (_shapeA == 0.0)
		{
			return 1.0;
		}
		if (_shapeB == 0.0)
		{
			if (!(x >= 1.0))
			{
				return 0.0;
			}
			return 1.0;
		}
		if (_shapeA == 1.0 && _shapeB == 1.0)
		{
			return x;
		}
		return SpecialFunctions.BetaRegularized(_shapeA, _shapeB, x);
	}

	public double Sample()
	{
		return SampleBeta(RandomSource, _shapeA, _shapeB);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return SampleBeta(RandomSource, _shapeA, _shapeB);
		}
	}

	public static double Sample(System.Random rng, double a, double b)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(a, b))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return SampleBeta(rng, a, b);
	}

	public static IEnumerable<double> Samples(System.Random rng, double a, double b)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(a, b))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		while (true)
		{
			yield return SampleBeta(rng, a, b);
		}
	}

	internal static double SampleBeta(System.Random rnd, double a, double b)
	{
		double num = Gamma.SampleGamma(rnd, a, 1.0);
		double num2 = Gamma.SampleGamma(rnd, b, 1.0);
		return num / (num + num2);
	}
}
