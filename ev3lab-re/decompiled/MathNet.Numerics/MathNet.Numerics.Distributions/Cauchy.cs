using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Cauchy : IContinuousDistribution, IDistribution
{
	private double _scale;

	private System.Random _random;

	public double Location
	{
		get
		{
			return Median;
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
			SetParameters(Median, value);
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
			throw new NotSupportedException();
		}
	}

	public double Variance
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public double StdDev
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public double Entropy => Math.Log(Math.PI * 4.0 * _scale);

	public double Skewness
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public double Mode => Median;

	public double Median { get; private set; }

	public double Minimum => double.NegativeInfinity;

	public double Maximum => double.PositiveInfinity;

	public Cauchy()
		: this(0.0, 1.0)
	{
	}

	public Cauchy(double location, double scale)
	{
		SetParameters(location, scale);
		RandomSource = new System.Random();
	}

	private void SetParameters(double location, double scale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(location, scale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		Median = location;
		_scale = scale;
	}

	private static bool IsValidParameterSet(double location, double scale)
	{
		if (scale <= 0.0)
		{
			return false;
		}
		if (double.IsNaN(location) || double.IsNaN(scale))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return "Cauchy(Location = " + Median + ", Scale = " + _scale + ")";
	}

	public double CumulativeDistribution(double x)
	{
		return 1.0 / Math.PI * Math.Atan((x - Median) / _scale) + 0.5;
	}

	public double Density(double x)
	{
		return 1.0 / (Math.PI * _scale * (1.0 + (x - Median) / _scale * ((x - Median) / _scale)));
	}

	public double DensityLn(double x)
	{
		return 0.0 - Math.Log(Math.PI * _scale * (1.0 + (x - Median) / _scale * ((x - Median) / _scale)));
	}

	public double Sample()
	{
		return DoSample(RandomSource, Median, _scale);
	}

	public IEnumerable<double> Samples()
	{
		while (true)
		{
			yield return DoSample(RandomSource, Median, _scale);
		}
	}

	private static double DoSample(System.Random rnd, double location, double scale)
	{
		double num = rnd.NextDouble();
		return location + scale * Math.Tan(Math.PI * (num - 0.5));
	}
}
