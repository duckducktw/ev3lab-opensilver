using System;
using System.Linq;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class Dirichlet
{
	private double[] _alpha;

	private System.Random _random;

	public int Dimension => _alpha.Length;

	public double[] Alpha
	{
		get
		{
			return _alpha;
		}
		set
		{
			SetParameters(value);
		}
	}

	private double AlphaSum => _alpha.Sum();

	public double[] Mean
	{
		get
		{
			double alphaSum = AlphaSum;
			double[] array = new double[Dimension];
			for (int i = 0; i < Dimension; i++)
			{
				array[i] = _alpha[i] / alphaSum;
			}
			return array;
		}
	}

	public double[] Variance
	{
		get
		{
			double alphaSum = AlphaSum;
			double[] array = new double[_alpha.Length];
			for (int i = 0; i < _alpha.Length; i++)
			{
				array[i] = _alpha[i] * (alphaSum - _alpha[i]) / (alphaSum * alphaSum * (alphaSum + 1.0));
			}
			return array;
		}
	}

	public double Entropy
	{
		get
		{
			double num = _alpha.Sum((double t) => (t - 1.0) * SpecialFunctions.DiGamma(t));
			return SpecialFunctions.GammaLn(AlphaSum) + (AlphaSum - (double)Dimension) * SpecialFunctions.DiGamma(AlphaSum) - num;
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

	public Dirichlet(double[] alpha)
	{
		SetParameters(alpha);
		RandomSource = new System.Random();
	}

	public Dirichlet(double alpha, int k)
	{
		double[] array = new double[k];
		for (int i = 0; i < k; i++)
		{
			array[i] = alpha;
		}
		SetParameters(array);
		RandomSource = new System.Random();
	}

	public static bool IsValidParameterSet(double[] alpha)
	{
		bool flag = true;
		foreach (double num in alpha)
		{
			if (num < 0.0)
			{
				return false;
			}
			if (num > 0.0)
			{
				flag = false;
			}
		}
		return !flag;
	}

	private void SetParameters(double[] alpha)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(alpha))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_alpha = (double[])alpha.Clone();
	}

	public override string ToString()
	{
		return "Dirichlet(Dimension = " + Dimension + ")";
	}

	public double Density(double[] x)
	{
		return Math.Exp(DensityLn(x));
	}

	public double DensityLn(double[] x)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		bool flag = x.Length == _alpha.Length - 1;
		if (x.Length != _alpha.Length && !flag)
		{
			throw new ArgumentException("x");
		}
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < x.Length; i++)
		{
			double num3 = x[i];
			if (num3 <= 0.0 || num3 >= 1.0)
			{
				return 0.0;
			}
			num += (_alpha[i] - 1.0) * Math.Log(num3);
			num2 += num3;
		}
		if (flag)
		{
			if (num2 >= 1.0)
			{
				return 0.0;
			}
			num += (_alpha[_alpha.Length - 1] - 1.0) * Math.Log(1.0 - num2);
		}
		else if (!num2.AlmostEqualInDecimalPlaces(1.0, 8))
		{
			return 0.0;
		}
		return 0.0 - SpecialFunctions.GammaLn(AlphaSum) + num;
	}

	public double[] Sample()
	{
		return Sample(RandomSource, _alpha);
	}

	public static double[] Sample(System.Random rnd, double[] alpha)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(alpha))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		int num = alpha.Length;
		double[] array = new double[num];
		double num2 = 0.0;
		for (int i = 0; i < num; i++)
		{
			if (alpha[i] == 0.0)
			{
				array[i] = 0.0;
			}
			else
			{
				array[i] = Gamma.Sample(rnd, alpha[i], 1.0);
			}
			num2 += array[i];
		}
		for (int j = 0; j < num; j++)
		{
			array[j] /= num2;
		}
		return array;
	}
}
