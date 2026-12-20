using System;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Complex;
using MathNet.Numerics.LinearAlgebra.Complex.Factorization;
using MathNet.Numerics.LinearAlgebra.Complex32;
using MathNet.Numerics.LinearAlgebra.Complex32.Factorization;
using MathNet.Numerics.LinearAlgebra.Double;
using MathNet.Numerics.LinearAlgebra.Double.Factorization;
using MathNet.Numerics.LinearAlgebra.Single;
using MathNet.Numerics.LinearAlgebra.Single.Factorization;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Generic.Factorization;

public abstract class Svd<T> : ISolver<T> where T : struct, IEquatable<T>, IFormattable
{
	protected bool ComputeVectors { get; set; }

	protected Vector<T> VectorS { get; set; }

	protected Matrix<T> MatrixU { get; set; }

	protected Matrix<T> MatrixVT { get; set; }

	public abstract int Rank { get; }

	public abstract T Norm2 { get; }

	public abstract T ConditionNumber { get; }

	public abstract T Determinant { get; }

	internal static Svd<T> Create(Matrix<T> matrix, bool computeVectors)
	{
		if ((object)typeof(T) == typeof(double))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Double.DenseMatrix matrix2)
			{
				return new MathNet.Numerics.LinearAlgebra.Double.Factorization.DenseSvd(matrix2, computeVectors) as Svd<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Double.Factorization.UserSvd(matrix as Matrix<double>, computeVectors) as Svd<T>;
		}
		if ((object)typeof(T) == typeof(float))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Single.DenseMatrix matrix3)
			{
				return new MathNet.Numerics.LinearAlgebra.Single.Factorization.DenseSvd(matrix3, computeVectors) as Svd<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Single.Factorization.UserSvd(matrix as Matrix<float>, computeVectors) as Svd<T>;
		}
		if ((object)typeof(T) == typeof(System.Numerics.Complex))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex.DenseMatrix matrix4)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.DenseSvd(matrix4, computeVectors) as Svd<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.UserSvd(matrix as Matrix<System.Numerics.Complex>, computeVectors) as Svd<T>;
		}
		if ((object)typeof(T) == typeof(MathNet.Numerics.Complex32))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex32.DenseMatrix matrix5)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.DenseSvd(matrix5, computeVectors) as Svd<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.UserSvd(matrix as Matrix<MathNet.Numerics.Complex32>, computeVectors) as Svd<T>;
		}
		throw new NotSupportedException();
	}

	public Matrix<T> U()
	{
		if (!ComputeVectors)
		{
			return null;
		}
		return MatrixU.Clone();
	}

	public Matrix<T> VT()
	{
		if (!ComputeVectors)
		{
			return null;
		}
		return MatrixVT.Clone();
	}

	public Matrix<T> W()
	{
		int rowCount = MatrixU.RowCount;
		int columnCount = MatrixVT.ColumnCount;
		Matrix<T> matrix = MatrixU.CreateMatrix(rowCount, columnCount);
		for (int i = 0; i < rowCount; i++)
		{
			for (int j = 0; j < columnCount; j++)
			{
				if (i == j)
				{
					matrix.At(i, i, VectorS[i]);
				}
			}
		}
		return matrix;
	}

	public Vector<T> S()
	{
		return VectorS.Clone();
	}

	public virtual Matrix<T> Solve(Matrix<T> input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (!ComputeVectors)
		{
			throw new InvalidOperationException(Resources.SingularVectorsNotComputed);
		}
		Matrix<T> result = MatrixU.CreateMatrix(MatrixVT.ColumnCount, input.ColumnCount);
		Solve(input, result);
		return result;
	}

	public abstract void Solve(Matrix<T> input, Matrix<T> result);

	public virtual Vector<T> Solve(Vector<T> input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (!ComputeVectors)
		{
			throw new InvalidOperationException(Resources.SingularVectorsNotComputed);
		}
		Vector<T> result = MatrixU.CreateVector(MatrixVT.ColumnCount);
		Solve(input, result);
		return result;
	}

	public abstract void Solve(Vector<T> input, Vector<T> result);
}
