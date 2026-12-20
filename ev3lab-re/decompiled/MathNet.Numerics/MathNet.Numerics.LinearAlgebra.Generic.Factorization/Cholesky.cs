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

namespace MathNet.Numerics.LinearAlgebra.Generic.Factorization;

public abstract class Cholesky<T> : ISolver<T> where T : struct, IEquatable<T>, IFormattable
{
	protected Matrix<T> CholeskyFactor { get; set; }

	public virtual Matrix<T> Factor => CholeskyFactor.Clone();

	public abstract T Determinant { get; }

	public abstract T DeterminantLn { get; }

	internal static Cholesky<T> Create(Matrix<T> matrix)
	{
		if ((object)typeof(T) == typeof(double))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Double.DenseMatrix matrix2)
			{
				return new MathNet.Numerics.LinearAlgebra.Double.Factorization.DenseCholesky(matrix2) as Cholesky<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Double.Factorization.UserCholesky(matrix as Matrix<double>) as Cholesky<T>;
		}
		if ((object)typeof(T) == typeof(float))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Single.DenseMatrix matrix3)
			{
				return new MathNet.Numerics.LinearAlgebra.Single.Factorization.DenseCholesky(matrix3) as Cholesky<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Single.Factorization.UserCholesky(matrix as Matrix<float>) as Cholesky<T>;
		}
		if ((object)typeof(T) == typeof(System.Numerics.Complex))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex.DenseMatrix matrix4)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.DenseCholesky(matrix4) as Cholesky<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.UserCholesky(matrix as Matrix<System.Numerics.Complex>) as Cholesky<T>;
		}
		if ((object)typeof(T) == typeof(MathNet.Numerics.Complex32))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex32.DenseMatrix matrix5)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.DenseCholesky(matrix5) as Cholesky<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.UserCholesky(matrix as Matrix<MathNet.Numerics.Complex32>) as Cholesky<T>;
		}
		throw new NotSupportedException();
	}

	public virtual Matrix<T> Solve(Matrix<T> input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		Matrix<T> result = input.CreateMatrix(input.RowCount, input.ColumnCount);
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
		Vector<T> result = input.CreateVector(input.Count);
		Solve(input, result);
		return result;
	}

	public abstract void Solve(Vector<T> input, Vector<T> result);
}
