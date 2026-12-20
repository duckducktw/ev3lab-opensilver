using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class StudentT : IContinuousDistribution, IDistribution
{
	private double _location;

	private double _dof;

	private double _scale;

	private System.Random _random;

	public double Location
	{
		get
		{
			return _location;
		}
		set
		{
			SetParameters(value, _scale, _dof);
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
			SetParameters(_location, value, _dof);
		}
	}

	public double DegreesOfFreedom
	{
		get
		{
			return _dof;
		}
		set
		{
			SetParameters(_location, _scale, value);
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
			if (!(_dof > 1.0))
			{
				return double.NaN;
			}
			return _location;
		}
	}

	public double Variance
	{
		get
		{
			if (double.IsPositiveInfinity(_dof))
			{
				return _scale * _scale;
			}
			if (_dof > 2.0)
			{
				return _dof * _scale * _scale / (_dof - 2.0);
			}
			if (!(_dof > 1.0))
			{
				return double.NaN;
			}
			return double.PositiveInfinity;
		}
	}

	public double StdDev
	{
		get
		{
			if (double.IsPositiveInfinity(_dof))
			{
				return Math.Sqrt(_scale * _scale);
			}
			if (_dof > 2.0)
			{
				return Math.Sqrt(_dof * _scale * _scale / (_dof - 2.0));
			}
			if (!(_dof > 1.0))
			{
				return double.NaN;
			}
			return double.PositiveInfinity;
		}
	}

	public double Entropy
	{
		get
		{
			if (_location != 0.0 || _scale != 1.0)
			{
				throw new NotSupportedException();
			}
			return (_dof + 1.0) / 2.0 * (SpecialFunctions.DiGamma((1.0 + _dof) / 2.0) - SpecialFunctions.DiGamma(_dof / 2.0)) + Math.Log(Math.Sqrt(_dof) * SpecialFunctions.Beta(_dof / 2.0, 0.5));
		}
	}

	public double Skewness
	{
		get
		{
			if (_dof <= 3.0)
			{
				throw new NotSupportedException();
			}
			return 0.0;
		}
	}

	public double Mode => _location;

	public double Median => _location;

	public double Minimum => double.NegativeInfinity;

	public double Maximum => double.PositiveInfinity;

	public StudentT()
		: this(0.0, 1.0, 1.0)
	{
	}

	public StudentT(double location, double scale, double dof)
	{
		SetParameters(location, scale, dof);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "StudentT(Location = " + _location + ", Scale = " + _scale + ", DoF = " + _dof + ")";
	}

	private static bool IsValidParameterSet(double location, double scale, double dof)
	{
		if (scale <= 0.0 || dof <= 0.0 || double.IsNaN(scale) || double.IsNaN(location) || double.IsNaN(dof))
		{
			return false;
		}
		return true;
	}

	private void SetParameters(double location, double scale, double dof)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(location, scale, dof))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_location = location;
		_scale = scale;
		_dof = dof;
	}

	public double Density(double x)
	{
		if (double.IsPositiveInfinity(_dof))
		{
			return Normal.Density(_location, _scale, x);
		}
		double num = (x - _location) / _scale;
		return SpecialFunctions.Gamma((_dof + 1.0) / 2.0) * Math.Pow(1.0 + num * num / _dof, -0.5 * (_dof + 1.0)) / SpecialFunctions.Gamma(_dof / 2.0) / Math.Sqrt(_dof * Math.PI) / _scale;
	}

	public double DensityLn(double x)
	{
		if (double.IsPositiveInfinity(_dof))
		{
			return Normal.DensityLn(_location, _scale, x);
		}
		double num = (x - _location) / _scale;
		return SpecialFunctions.GammaLn((_dof + 1.0) / 2.0) - 0.5 * ((_dof + 1.0) * Math.Log(1.0 + num * num / _dof)) - SpecialFunctions.GammaLn(_dof / 2.0) - 0.5 * Math.Log(_dof * Math.PI) - Math.Log(_scale);
	}

	public double CumulativeDistribution(double x)
	{
		if (double.IsPositiveInfinity(_dof))
		{
			return Normal.CumulativeDistribution(_location, _scale, x);
		}
		double num = (x - _location) / _scale;
		double x2 = _dof / (_dof + num * num);
		double num2 = 0.5 * SpecialFunctions.BetaRegularized(_dof / 2.0, 0.5, x2);
		if (!(x <= _location))
		{
			return 1.0 - num2;
		}
		return num2;
	}

	public double Sample()
	{
		return _location + _scale * Sample(RandomSource, _dof);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return _location + _scale * Sample(RandomSource, _dof);
		}
	}

	public static double Sample(System.Random rng, double location, double scale, double dof)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(location, scale, dof))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		return location + scale * Sample(rng, dof);
	}

	public static IEnumerable<double> Samples(System.Random rng, double location, double scale, double dof)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(location, scale, dof))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		while (true)
		{
			yield return location + scale * Sample(rng, dof);
		}
	}

	internal static double Sample(System.Random rnd, double dof)
	{
		double item = Normal.SampleBoxMuller(rnd).Item1;
		double num = Gamma.Sample(rnd, 0.5 * dof, 0.5);
		return Math.Sqrt(dof / num) * item;
	}
}
