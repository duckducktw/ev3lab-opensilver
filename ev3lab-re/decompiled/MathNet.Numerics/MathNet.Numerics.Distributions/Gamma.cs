using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Gamma : IContinuousDistribution, IDistribution
{
	private double _shape;

	private double _invScale;

	private System.Random _random;

	public double Shape
	{
		get
		{
			return _shape;
		}
		set
		{
			SetParameters(value, _invScale);
		}
	}

	public double Scale
	{
		get
		{
			return 1.0 / _invScale;
		}
		set
		{
			double num = 1.0 / value;
			if (double.IsNegativeInfinity(num))
			{
				num = 0.0 - num;
			}
			SetParameters(_shape, num);
		}
	}

	public double InvScale
	{
		get
		{
			return _invScale;
		}
		set
		{
			SetParameters(_shape, value);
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
			if (double.IsPositiveInfinity(_invScale))
			{
				return _shape;
			}
			if (_invScale == 0.0 && _shape == 0.0)
			{
				return double.NaN;
			}
			return _shape / _invScale;
		}
	}

	public double Variance
	{
		get
		{
			if (double.IsPositiveInfinity(_invScale))
			{
				return 0.0;
			}
			if (_invScale == 0.0 && _shape == 0.0)
			{
				return double.NaN;
			}
			return _shape / (_invScale * _invScale);
		}
	}

	public double StdDev
	{
		get
		{
			if (double.IsPositiveInfinity(_invScale))
			{
				return 0.0;
			}
			if (_invScale == 0.0 && _shape == 0.0)
			{
				return double.NaN;
			}
			return Math.Sqrt(_shape / (_invScale * _invScale));
		}
	}

	public double Entropy
	{
		get
		{
			if (double.IsPositiveInfinity(_invScale))
			{
				return 0.0;
			}
			if (_invScale == 0.0 && _shape == 0.0)
			{
				return double.NaN;
			}
			return _shape - Math.Log(_invScale) + SpecialFunctions.GammaLn(_shape) + (1.0 - _shape) * SpecialFunctions.DiGamma(_shape);
		}
	}

	public double Skewness
	{
		get
		{
			if (double.IsPositiveInfinity(_invScale))
			{
				return 0.0;
			}
			if (_invScale == 0.0 && _shape == 0.0)
			{
				return double.NaN;
			}
			return 2.0 / Math.Sqrt(_shape);
		}
	}

	public double Mode
	{
		get
		{
			if (double.IsPositiveInfinity(_invScale))
			{
				return _shape;
			}
			if (_invScale == 0.0 && _shape == 0.0)
			{
				return double.NaN;
			}
			return (_shape - 1.0) / _invScale;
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

	public Gamma(double shape, double invScale)
	{
		SetParameters(shape, invScale);
		RandomSource = new System.Random();
	}

	public static Gamma WithShapeScale(double shape, double scale)
	{
		return new Gamma(shape, 1.0 / scale);
	}

	public static Gamma WithShapeInvScale(double shape, double invScale)
	{
		return new Gamma(shape, invScale);
	}

	public override string ToString()
	{
		return "Gamma(Shape = " + _shape + ", Inverse Scale = " + _invScale + ")";
	}

	private static bool IsValidParameterSet(double shape, double invScale)
	{
		if (shape < 0.0 || invScale < 0.0 || double.IsNaN(shape) || double.IsNaN(invScale))
		{
			return false;
		}
		return true;
	}

	private void SetParameters(double shape, double invScale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(shape, invScale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_shape = shape;
		_invScale = invScale;
	}

	public double Density(double x)
	{
		if (double.IsPositiveInfinity(_invScale))
		{
			if (x != _shape)
			{
				return 0.0;
			}
			return double.PositiveInfinity;
		}
		if (_shape == 0.0 && _invScale == 0.0)
		{
			return 0.0;
		}
		if (_shape == 1.0)
		{
			return _invScale * Math.Exp((0.0 - _invScale) * x);
		}
		return Math.Pow(_invScale, _shape) * Math.Pow(x, _shape - 1.0) * Math.Exp((0.0 - _invScale) * x) / SpecialFunctions.Gamma(_shape);
	}

	public double DensityLn(double x)
	{
		if (double.IsPositiveInfinity(_invScale))
		{
			if (x != _shape)
			{
				return double.NegativeInfinity;
			}
			return double.PositiveInfinity;
		}
		if (_shape == 0.0 && _invScale == 0.0)
		{
			return double.NegativeInfinity;
		}
		if (_shape == 1.0)
		{
			return Math.Log(_invScale) - _invScale * x;
		}
		return _shape * Math.Log(_invScale) + (_shape - 1.0) * Math.Log(x) - _invScale * x - SpecialFunctions.GammaLn(_shape);
	}

	public double CumulativeDistribution(double x)
	{
		if (double.IsPositiveInfinity(_invScale))
		{
			if (!(x >= _shape))
			{
				return 0.0;
			}
			return 1.0;
		}
		if (_shape == 0.0 && _invScale == 0.0)
		{
			return 0.0;
		}
		return SpecialFunctions.GammaLowerRegularized(_shape, x * _invScale);
	}

	public double Sample()
	{
		return SampleGamma(RandomSource, _shape, _invScale);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return SampleGamma(RandomSource, _shape, _invScale);
		}
	}

	public static double Sample(System.Random rng, double shape, double invScale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(shape, invScale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return SampleGamma(rng, shape, invScale);
	}

	public static IEnumerable<double> Samples(System.Random rng, double shape, double invScale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(shape, invScale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		while (true)
		{
			yield return SampleGamma(rng, shape, invScale);
		}
	}

	internal static double SampleGamma(System.Random rnd, double shape, double invScale)
	{
		if (double.IsPositiveInfinity(invScale))
		{
			return shape;
		}
		double num = shape;
		double num2 = 1.0;
		if (shape < 1.0)
		{
			num = shape + 1.0;
			num2 = Math.Pow(rnd.NextDouble(), 1.0 / shape);
		}
		double num3 = num - 1.0 / 3.0;
		double num4 = 1.0 / Math.Sqrt(9.0 * num3);
		double num6;
		double num7;
		double num5;
		do
		{
			num5 = Normal.Sample(rnd, 0.0, 1.0);
			for (num6 = 1.0 + num4 * num5; num6 <= 0.0; num6 = 1.0 + num4 * num5)
			{
				num5 = Normal.Sample(rnd, 0.0, 1.0);
			}
			num6 = num6 * num6 * num6;
			num7 = rnd.NextDouble();
			num5 *= num5;
			if (num7 < 1.0 - 0.0331 * num5 * num5)
			{
				return num2 * num3 * num6 / invScale;
			}
		}
		while (!(Math.Log(num7) < 0.5 * num5 + num3 * (1.0 - num6 + Math.Log(num6))));
		return num2 * num3 * num6 / invScale;
	}
}
