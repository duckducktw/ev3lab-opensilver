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

public abstract class LU<T> : ISolver<T> where T : struct, IEquatable<T>, IFormattable
{
	private static readonly T One = Common.SetOne<T>();

	protected Matrix<T> Factors { get; set; }

	protected int[] Pivots { get; set; }

	public virtual Matrix<T> L
	{
		get
		{
			Matrix<T> matrix = Factors.LowerTriangle();
			for (int i = 0; i < matrix.RowCount; i++)
			{
				matrix.At(i, i, One);
			}
			return matrix;
		}
	}

	public virtual Matrix<T> U => Factors.UpperTriangle();

	public virtual Permutation P => Permutation.FromInversions(Pivots);

	public abstract T Determinant { get; }

	internal static LU<T> Create(Matrix<T> matrix)
	{
		if ((object)typeof(T) == typeof(double))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Double.DenseMatrix matrix2)
			{
				return new MathNet.Numerics.LinearAlgebra.Double.Factorization.DenseLU(matrix2) as LU<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Double.Factorization.UserLU(matrix as Matrix<double>) as LU<T>;
		}
		if ((object)typeof(T) == typeof(float))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Single.DenseMatrix matrix3)
			{
				return new MathNet.Numerics.LinearAlgebra.Single.Factorization.DenseLU(matrix3) as LU<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Single.Factorization.UserLU(matrix as Matrix<float>) as LU<T>;
		}
		if ((object)typeof(T) == typeof(System.Numerics.Complex))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex.DenseMatrix matrix4)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.DenseLU(matrix4) as LU<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.UserLU(matrix as Matrix<System.Numerics.Complex>) as LU<T>;
		}
		if ((object)typeof(T) == typeof(MathNet.Numerics.Complex32))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex32.DenseMatrix matrix5)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.DenseLU(matrix5) as LU<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.UserLU(matrix as Matrix<MathNet.Numerics.Complex32>) as LU<T>;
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

	public abstract Matrix<T> Inverse();
}
