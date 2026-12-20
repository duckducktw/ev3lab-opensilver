using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Stable : IContinuousDistribution, IDistribution
{
	private double _alpha;

	private double _beta;

	private double _scale;

	private double _location;

	private System.Random _random;

	public double Alpha
	{
		get
		{
			return _alpha;
		}
		set
		{
			SetParameters(value, _beta, _scale, _location);
		}
	}

	public double Beta
	{
		get
		{
			return _beta;
		}
		set
		{
			SetParameters(_alpha, value, _scale, _location);
		}
	}

	public double Scale
	{
		get
		{
			return _scale;
		}
		set
		{
			SetParameters(_alpha, _beta, value, _location);
		}
	}

	public double Location
	{
		get
		{
			return _location;
		}
		set
		{
			SetParameters(_alpha, _beta, _scale, value);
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
			if (_alpha <= 1.0)
			{
				throw new NotSupportedException();
			}
			return _location;
		}
	}

	public double Variance
	{
		get
		{
			if (_alpha == 2.0)
			{
				return 2.0 * _scale * _scale;
			}
			return double.PositiveInfinity;
		}
	}

	public double StdDev
	{
		get
		{
			if (_alpha == 2.0)
			{
				return Math.Sqrt(2.0) * _scale;
			}
			return double.PositiveInfinity;
		}
	}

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
			if (_alpha != 2.0)
			{
				throw new NotSupportedException();
			}
			return 0.0;
		}
	}

	public double Mode
	{
		get
		{
			if (_beta != 0.0)
			{
				throw new NotSupportedException();
			}
			return _location;
		}
	}

	public double Median
	{
		get
		{
			if (_beta != 0.0)
			{
				throw new NotSupportedException();
			}
			return _location;
		}
	}

	public double Minimum
	{
		get
		{
			if (Math.Abs(_beta) == 1.0)
			{
				return 0.0;
			}
			return double.NegativeInfinity;
		}
	}

	public double Maximum => double.PositiveInfinity;

	public Stable(double alpha, double beta, double scale, double location)
	{
		SetParameters(alpha, beta, scale, location);
		RandomSource = new System.Random();
	}

	private void SetParameters(double alpha, double beta, double scale, double location)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(alpha, beta, scale, location))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_alpha = alpha;
		_beta = beta;
		_scale = scale;
		_location = location;
	}

	private static bool IsValidParameterSet(double alpha, double beta, double scale, double location)
	{
		if (alpha <= 0.0 || alpha > 2.0)
		{
			return false;
		}
		if (beta < -1.0 || beta > 1.0)
		{
			return false;
		}
		if (scale <= 0.0)
		{
			return false;
		}
		if (double.IsNaN(alpha) || double.IsNaN(beta) || double.IsNaN(scale) || double.IsNaN(location))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "Stable(Stability = " + _alpha + ", Skewness = " + _beta + ", Scale = " + _scale + ", Location = " + _location + ")";
	}

	public double CumulativeDistribution(double x)
	{
		if (_alpha == 2.0)
		{
			return new Normal(_location, StdDev).CumulativeDistribution(x);
		}
		if (_alpha == 1.0 && _beta == 0.0)
		{
			return new Cauchy(_location, _scale).CumulativeDistribution(x);
		}
		if (_alpha == 0.5 && _beta == 1.0)
		{
			return LevyCumulativeDistribution(_scale, _location, x);
		}
		throw new NotSupportedException();
	}

	private static double LevyCumulativeDistribution(double scale, double location, double x)
	{
		return SpecialFunctions.Erfc(Math.Sqrt(scale / (2.0 * (x - location))));
	}

	public double Density(double x)
	{
		if (_alpha == 2.0)
		{
			return new Normal(_location, StdDev).Density(x);
		}
		if (_alpha == 1.0 && _beta == 0.0)
		{
			return new Cauchy(_location, _scale).Density(x);
		}
		if (_alpha == 0.5 && _beta == 1.0)
		{
			return LevyDensity(_scale, _location, x);
		}
		throw new NotSupportedException();
	}

	private static double LevyDensity(double scale, double location, double x)
	{
		if (x < location)
		{
			throw new NotSupportedException();
		}
		return Math.Sqrt(scale / (Math.PI * 2.0)) * Math.Exp((0.0 - scale) / (2.0 * (x - location))) / Math.Pow(x - location, 1.5);
	}

	public double DensityLn(double x)
	{
		return Math.Log(Density(x));
	}

	public double Sample()
	{
		return DoSample(RandomSource, _alpha, _beta);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _alpha, _beta);
		}
	}

	private static double DoSample(System.Random rnd, double alpha, double beta)
	{
		double num = ContinuousUniform.Sample(rnd, -Math.PI / 2.0, Math.PI / 2.0);
		double num2 = Exponential.Sample(rnd, 1.0);
		if (!1.0.AlmostEqual(alpha))
		{
			double num3 = 1.0 / alpha * Math.Atan(beta * Math.Tan(Math.PI / 2.0 * alpha));
			double num4 = alpha * (num + num3);
			double num5 = beta * Math.Tan(Math.PI / 2.0 * alpha);
			double num6 = Math.Pow(1.0 + num5 * num5, 1.0 / (2.0 * alpha));
			double num7 = Math.Sin(num4) / Math.Pow(Math.Cos(num), 1.0 / alpha);
			double num8 = Math.Pow(Math.Cos(num - num4) / num2, (1.0 - alpha) / alpha);
			return num6 * num7 * num8;
		}
		double num9 = Math.PI / 2.0 + beta * num;
		double num10 = num9 * Math.Tan(num);
		double num11 = beta * Math.Log(Math.PI / 2.0 * num2 * Math.Cos(num) / num9);
		return 2.0 / Math.PI * (num10 - num11);
	}
}
