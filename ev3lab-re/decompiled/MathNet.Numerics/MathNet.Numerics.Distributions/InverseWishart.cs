using System;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class InverseWishart
{
	private double _nu;

	private Matrix<double> _s;

	private Cholesky<double> _chol;

	private System.Random _random;

	public double Nu
	{
		get
		{
			return _nu;
		}
		set
		{
			SetParameters(value, _s);
		}
	}

	public Matrix<double> S
	{
		get
		{
			return _s;
		}
		set
		{
			SetParameters(_nu, value);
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

	public Matrix<double> Mean => _s * (1.0 / (_nu - (double)_s.RowCount - 1.0));

	public Matrix<double> Mode => _s * (1.0 / (_nu + (double)_s.RowCount + 1.0));

	public Matrix<double> Variance
	{
		get
		{
			Matrix<double> matrix = _s.CreateMatrix(_s.RowCount, _s.ColumnCount);
			for (int i = 0; i < matrix.RowCount; i++)
			{
				for (int j = 0; j < matrix.ColumnCount; j++)
				{
					double num = (_nu - (double)_s.RowCount + 1.0) * _s.At(i, j) * _s.At(i, j) + (_nu - (double)_s.RowCount - 1.0) * _s.At(i, i) * _s.At(j, j);
					double num2 = (_nu - (double)_s.RowCount) * (_nu - (double)_s.RowCount - 1.0) * (_nu - (double)_s.RowCount - 1.0) * (_nu - (double)_s.RowCount - 3.0);
					matrix.At(i, j, num / num2);
				}
			}
			return matrix;
		}
	}

	public InverseWishart(double nu, Matrix<double> s)
	{
		SetParameters(nu, s);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "InverseWishart(Nu = " + _nu + ", Rows = " + _s.RowCount + ", Columns = " + _s.ColumnCount + ")";
	}

	private void SetParameters(double nu, Matrix<double> s)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(nu, s))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_nu = nu;
		_s = s;
		_chol = Cholesky<double>.Create(_s);
	}

	private static bool IsValidParameterSet(double nu, Matrix<double> s)
	{
		if (s.RowCount != s.ColumnCount)
		{
			return false;
		}
		for (int i = 0; i < s.RowCount; i++)
		{
			if (s[i, i] <= 0.0)
			{
				return false;
			}
		}
		if (nu <= 0.0 || double.IsNaN(nu))
		{
			return false;
		}
		return true;
	}

	public double Density(Matrix<double> x)
	{
		int rowCount = _s.RowCount;
		if (x.RowCount != rowCount || x.ColumnCount != rowCount)
		{
			throw new ArgumentOutOfRangeException("x", Resources.ArgumentMatrixDimensions);
		}
		Cholesky<double> cholesky = Cholesky<double>.Create(x);
		double determinant = cholesky.Determinant;
		Matrix<double> matrix = cholesky.Solve(S);
		double num = Math.Pow(Math.PI, (double)rowCount * ((double)rowCount - 1.0) / 4.0);
		for (int i = 1; i <= rowCount; i++)
		{
			num *= SpecialFunctions.Gamma((_nu + 1.0 - (double)i) / 2.0);
		}
		return Math.Pow(determinant, (0.0 - (_nu + (double)rowCount + 1.0)) / 2.0) * Math.Exp(-0.5 * matrix.Trace()) * Math.Pow(_chol.Determinant, _nu / 2.0) / Math.Pow(2.0, _nu * (double)rowCount / 2.0) / num;
	}

	public Matrix<double> Sample()
	{
		return Sample(RandomSource, _nu, _s);
	}

	public static Matrix<double> Sample(System.Random rnd, double nu, Matrix<double> s)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(nu, s))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		Matrix<double> matrix = Wishart.Sample(rnd, nu, s.Inverse());
		return matrix.Inverse();
	}
}
