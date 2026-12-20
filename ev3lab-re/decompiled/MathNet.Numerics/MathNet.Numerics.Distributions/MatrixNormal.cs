using System;
using MathNet.Numerics.LinearAlgebra.Double;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Distributions;

public class MatrixNormal
{
	private Matrix<double> _m;

	private Matrix<double> _v;

	private Matrix<double> _k;

	private System.Random _random;

	public Matrix<double> Mean
	{
		get
		{
			return _m;
		}
		set
		{
			SetParameters(value, _v, _k);
		}
	}

	public Matrix<double> RowCovariance
	{
		get
		{
			return _v;
		}
		set
		{
			SetParameters(_m, value, _k);
		}
	}

	public Matrix<double> ColumnCovariance
	{
		get
		{
			return _k;
		}
		set
		{
			SetParameters(_m, _v, value);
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

	public MatrixNormal(Matrix<double> m, Matrix<double> v, Matrix<double> k)
	{
		SetParameters(m, v, k);
		RandomSource = new System.Random();
	}

	public override string ToString()
	{
		return "MatrixNormal(Rows = " + _m.RowCount + ", Columns = " + _m.ColumnCount + ")";
	}

	private void SetParameters(Matrix<double> m, Matrix<double> v, Matrix<double> k)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(m, v, k))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		_m = m;
		_v = v;
		_k = k;
	}

	private static bool IsValidParameterSet(Matrix<double> m, Matrix<double> v, Matrix<double> k)
	{
		int rowCount = m.RowCount;
		int columnCount = m.ColumnCount;
		if (v.ColumnCount != rowCount || v.RowCount != rowCount)
		{
			return false;
		}
		if (k.ColumnCount != columnCount || k.RowCount != columnCount)
		{
			return false;
		}
		for (int i = 0; i < v.RowCount; i++)
		{
			if (v[i, i] <= 0.0)
			{
				return false;
			}
		}
		for (int j = 0; j < k.RowCount; j++)
		{
			if (k[j, j] <= 0.0)
			{
				return false;
			}
		}
		return true;
	}

	public double Density(Matrix<double> x)
	{
		if (x.RowCount != _m.RowCount || x.ColumnCount != _m.ColumnCount)
		{
			throw new ArgumentOutOfRangeException("x", Resources.ArgumentMatrixDimensions);
		}
		Matrix<double> matrix = x - _m;
		Cholesky<double> cholesky = Cholesky<double>.Create(_v);
		Cholesky<double> cholesky2 = Cholesky<double>.Create(_k);
		return Math.Exp(-0.5 * cholesky.Solve(matrix.Transpose() * cholesky2.Solve(matrix)).Trace()) / Math.Pow(Math.PI * 2.0, (double)(x.RowCount * x.ColumnCount) / 2.0) / Math.Pow(cholesky.Determinant, (double)x.RowCount / 2.0) / Math.Pow(cholesky2.Determinant, (double)x.ColumnCount / 2.0);
	}

	public Matrix<double> Sample()
	{
		return Sample(RandomSource, _m, _v, _k);
	}

	public static Matrix<double> Sample(System.Random rnd, Matrix<double> m, Matrix<double> v, Matrix<double> k)
	{
		if (Control.CheckDistributionParameters && !IsValidParameterSet(m, v, k))
		{
			throw new ArgumentOutOfRangeException(Resources.InvalidDistributionParameters);
		}
		int rowCount = m.RowCount;
		int columnCount = m.ColumnCount;
		Matrix<double> covariance = v.KroneckerProduct(k.Inverse());
		Vector<double> vector = SampleVectorNormal(rnd, new DenseVector(rowCount * rowCount, 0.0), covariance);
		Matrix<double> matrix = m.Clone();
		for (int i = 0; i < rowCount; i++)
		{
			for (int j = 0; j < columnCount; j++)
			{
				matrix[i, j] += vector[j * rowCount + i];
			}
		}
		return matrix;
	}

	private static Vector<double> SampleVectorNormal(System.Random rnd, Vector<double> mean, Matrix<double> covariance)
	{
		Cholesky<double> cholesky = Cholesky<double>.Create(covariance);
		return SampleVectorNormal(rnd, mean, cholesky);
	}

	private static Vector<double> SampleVectorNormal(System.Random rnd, Vector<double> mean, Cholesky<double> cholesky)
	{
		int count = mean.Count;
		DenseVector denseVector = new DenseVector(count, 0.0);
		for (int i = 0; i < count; i += 2)
		{
			Tuple<double, double> tuple = Normal.SampleBoxMuller(rnd);
			denseVector[i] = tuple.Item1;
			if (i + 1 < count)
			{
				denseVector[i + 1] = tuple.Item2;
			}
		}
		return mean + cholesky.Factor * denseVector;
	}
}
