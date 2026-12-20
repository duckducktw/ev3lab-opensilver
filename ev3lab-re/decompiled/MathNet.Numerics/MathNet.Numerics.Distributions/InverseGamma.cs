using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class InverseGamma : IContinuousDistribution, IDistribution
{
	private double _shape;

	private double _scale;

	private System.Random _random;

	public double Shape
	{
		get
		{
			return _shape;
		}
		set
		{
			SetParameters(value, _scale);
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
			if (_shape <= 1.0)
			{
				throw new NotSupportedException();
			}
			return _scale / (_shape - 1.0);
		}
	}

	public double Variance
	{
		get
		{
			if (_shape <= 2.0)
			{
				throw new NotSupportedException();
			}
			return _scale * _scale / ((_shape - 1.0) * (_shape - 1.0) * (_shape - 2.0));
		}
	}

	public double StdDev => _scale / (Math.Abs(_shape - 1.0) * Math.Sqrt(_shape - 2.0));

	public double Entropy => _shape + Math.Log(_scale) + SpecialFunctions.GammaLn(_shape) - (1.0 + _shape) * SpecialFunctions.DiGamma(_shape);

	public double Skewness
	{
		get
		{
			if (_shape <= 3.0)
			{
				throw new NotSupportedException();
			}
			return 4.0 * Math.Sqrt(_shape - 2.0) / (_shape - 3.0);
		}
	}

	public double Mode => _scale / (_shape + 1.0);

	public double Median
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public double Minimum => 0.0;

	public double Maximum => double.PositiveInfinity;

	public InverseGamma(double shape, double scale)
	{
		SetParameters(shape, scale);
		_random = new System.Random();
	}

	private void SetParameters(double shape, double scale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(shape, scale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_shape = shape;
		_scale = scale;
	}

	private static bool IsValidParameterSet(double shape, double scale)
	{
		if (shape <= 0.0 || scale <= 0.0)
		{
			return false;
		}
		if (double.IsNaN(shape) || double.IsNaN(scale))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "InverseGamma(Shape = " + _shape + ", Inverse Scale = " + _scale + ")";
	}

	public double CumulativeDistribution(double x)
	{
		return SpecialFunctions.GammaUpperRegularized(_shape, _scale / x);
	}

	public double Density(double x)
	{
		if (x >= 0.0)
		{
			return Math.Pow(_scale, _shape) * Math.Pow(x, 0.0 - _shape - 1.0) * Math.Exp((0.0 - _scale) / x) / SpecialFunctions.Gamma(_shape);
		}
		return 0.0;
	}

	public double DensityLn(double x)
	{
		return Math.Log(Density(x));
	}

	public double Sample()
	{
		return DoSample(RandomSource, _shape, _scale);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, _shape, _scale);
		}
	}

	private static double DoSample(System.Random rnd, double shape, double scale)
	{
		return 1.0 / Gamma.Sample(rnd, shape, scale);
	}
}
