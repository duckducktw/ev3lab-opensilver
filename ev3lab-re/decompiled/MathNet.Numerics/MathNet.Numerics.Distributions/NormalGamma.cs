using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class NormalGamma
{
	private double _meanLocation;

	private double _meanScale;

	private double _precisionShape;

	private double _precisionInvScale;

	private System.Random _random;

	public double MeanLocation
	{
		get
		{
			return _meanLocation;
		}
		set
		{
			SetParameters(value, _meanScale, _precisionShape, _precisionInvScale);
		}
	}

	public double MeanScale
	{
		get
		{
			return _meanScale;
		}
		set
		{
			SetParameters(_meanLocation, value, _precisionShape, _precisionInvScale);
		}
	}

	public double PrecisionShape
	{
		get
		{
			return _precisionShape;
		}
		set
		{
			SetParameters(_meanLocation, _meanScale, value, _precisionInvScale);
		}
	}

	public double PrecisionInverseScale
	{
		get
		{
			return _precisionInvScale;
		}
		set
		{
			SetParameters(_meanLocation, _meanScale, _precisionShape, value);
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

	public MeanPrecisionPair Mean
	{
		get
		{
			if (!double.IsPositiveInfinity(_precisionInvScale))
			{
				return new MeanPrecisionPair(_meanLocation, _precisionShape / _precisionInvScale);
			}
			return new MeanPrecisionPair(_meanLocation, _precisionShape);
		}
	}

	public MeanPrecisionPair Variance => new MeanPrecisionPair(_precisionInvScale / (_meanScale * (_precisionShape - 1.0)), _precisionShape / Math.Sqrt(_precisionInvScale));

	public NormalGamma(double meanLocation, double meanScale, double precisionShape, double precisionInverseScale)
	{
		SetParameters(meanLocation, meanScale, precisionShape, precisionInverseScale);
		_random = new System.Random();
	}

	private static bool IsValidParameterSet(double meanLocation, double meanScale, double precShape, double precInvScale)
	{
		if (meanScale <= 0.0 || precShape <= 0.0 || precInvScale <= 0.0 || double.IsNaN(meanLocation) || double.IsNaN(meanScale) || double.IsNaN(precShape) || double.IsNaN(precInvScale))
		{
			return false;
		}
		return true;
	}

	private void SetParameters(double meanLocation, double meanScale, double precShape, double precInvScale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(meanLocation, meanScale, precShape, precInvScale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_meanLocation = meanLocation;
		_meanScale = meanScale;
		_precisionShape = precShape;
		_precisionInvScale = precInvScale;
	}

	public override string ToString()
	{
		return "NormalGamma(Mean Location = " + _meanLocation + ", Mean Scale = " + _meanScale + ", Precision Shape = " + _precisionShape + ", Precision Inverse Scale = " + _precisionInvScale + ")";
	}

	public StudentT MeanMarginal()
	{
		if (double.IsPositiveInfinity(_precisionInvScale))
		{
			return new StudentT(_meanLocation, 1.0 / (_meanScale * _precisionShape), double.PositiveInfinity);
		}
		return new StudentT(_meanLocation, Math.Sqrt(_precisionInvScale / (_meanScale * _precisionShape)), 2.0 * _precisionShape);
	}

	public Gamma PrecisionMarginal()
	{
		return new Gamma(_precisionShape, _precisionInvScale);
	}

	public double Density(MeanPrecisionPair mp)
	{
		return Density(mp.Mean, mp.Precision);
	}

	public double Density(double mean, double prec)
	{
		if (double.IsPositiveInfinity(_precisionInvScale) && _meanScale == 0.0)
		{
			throw new NotSupportedException();
		}
		if (double.IsPositiveInfinity(_precisionInvScale))
		{
			throw new NotSupportedException();
		}
		if (_meanScale <= 0.0)
		{
			throw new NotSupportedException();
		}
		double d = 0.0 - 0.5 * prec * _meanScale * (mean - _meanLocation) * (mean - _meanLocation) - prec * _precisionInvScale;
		return Math.Pow(prec * _precisionInvScale, _precisionShape) * Math.Exp(d) * Math.Sqrt(_meanScale) / (2.5066282746310007 * Math.Sqrt(prec) * SpecialFunctions.Gamma(_precisionShape));
	}

	public double DensityLn(MeanPrecisionPair mp)
	{
		return DensityLn(mp.Mean, mp.Precision);
	}

	public double DensityLn(double mean, double prec)
	{
		if (double.IsPositiveInfinity(_precisionInvScale) && _meanScale == 0.0)
		{
			throw new NotSupportedException();
		}
		if (double.IsPositiveInfinity(_precisionInvScale))
		{
			throw new NotSupportedException();
		}
		if (_meanScale <= 0.0)
		{
			throw new NotSupportedException();
		}
		double num = 0.0 - 0.5 * prec * _meanScale * (mean - _meanLocation) * (mean - _meanLocation) - prec * _precisionInvScale;
		return (_precisionShape - 0.5) * Math.Log(prec) + _precisionShape * Math.Log(_precisionInvScale) - 0.5 * Math.Log(_meanScale) + num - 0.9189385332046728 - SpecialFunctions.GammaLn(_precisionShape);
	}

	public MeanPrecisionPair Sample()
	{
		return Sample(RandomSource, _meanLocation, _meanScale, _precisionShape, _precisionInvScale);
	}

	public IEnumerable<MeanPrecisionPair> Samples()
	{
		while (true)
		{
			yield return Sample(RandomSource, _meanLocation, _meanScale, _precisionShape, _precisionInvScale);
		}
	}

	public static MeanPrecisionPair Sample(System.Random rnd, double meanLocation, double meanScale, double precisionShape, double precisionInverseScale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(meanLocation, meanScale, precisionShape, precisionInverseScale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		MeanPrecisionPair result = default;
		result.Precision = (double.IsPositiveInfinity(precisionInverseScale) ? precisionShape : Gamma.Sample(rnd, precisionShape, precisionInverseScale));
		result.Mean = ((meanScale == 0.0) ? meanLocation : Normal.Sample(rnd, meanLocation, Math.Sqrt(1.0 / (meanScale * result.Precision))));
		return result;
	}

	public static IEnumerable<MeanPrecisionPair> Samples(System.Random rnd, double meanLocation, double meanScale, double precisionShape, double precisionInvScale)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(meanLocation, meanScale, precisionShape, precisionInvScale))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		while (true)
		{
			MeanPrecisionPair mp = default;
			mp.Precision = (double.IsPositiveInfinity(precisionInvScale) ? precisionShape : Gamma.Sample(rnd, precisionShape, precisionInvScale));
			mp.Mean = ((meanScale == 0.0) ? meanLocation : Normal.Sample(rnd, meanLocation, Math.Sqrt(1.0 / (meanScale * mp.Precision))));
			yield return mp;
		}
	}
}
