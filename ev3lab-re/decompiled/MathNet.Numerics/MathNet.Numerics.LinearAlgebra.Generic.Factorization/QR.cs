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

public abstract class QR<T> : ISolver<T> where T : struct, IEquatable<T>, IFormattable
{
	protected Matrix<T> MatrixQ { get; set; }

	protected Matrix<T> MatrixR { get; set; }

	public virtual Matrix<T> Q => MatrixQ.Clone();

	public virtual Matrix<T> R => MatrixR.UpperTriangle();

	public abstract T Determinant { get; }

	public abstract bool IsFullRank { get; }

	internal static QR<T> Create(Matrix<T> matrix)
	{
		if ((object)typeof(T) == typeof(double))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Double.DenseMatrix matrix2)
			{
				return new MathNet.Numerics.LinearAlgebra.Double.Factorization.DenseQR(matrix2) as QR<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Double.Factorization.UserQR(matrix as Matrix<double>) as QR<T>;
		}
		if ((object)typeof(T) == typeof(float))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Single.DenseMatrix matrix3)
			{
				return new MathNet.Numerics.LinearAlgebra.Single.Factorization.DenseQR(matrix3) as QR<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Single.Factorization.UserQR(matrix as Matrix<float>) as QR<T>;
		}
		if ((object)typeof(T) == typeof(System.Numerics.Complex))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex.DenseMatrix matrix4)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.DenseQR(matrix4) as QR<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.UserQR(matrix as Matrix<System.Numerics.Complex>) as QR<T>;
		}
		if ((object)typeof(T) == typeof(MathNet.Numerics.Complex32))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex32.DenseMatrix matrix5)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.DenseQR(matrix5) as QR<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.UserQR(matrix as Matrix<MathNet.Numerics.Complex32>) as QR<T>;
		}
		throw new NotSupportedException();
	}

	public virtual Matrix<T> Solve(Matrix<T> input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		Matrix<T> result = input.CreateMatrix(MatrixR.ColumnCount, input.ColumnCount);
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
		Vector<T> result = input.CreateVector(MatrixR.ColumnCount);
		Solve(input, result);
		return result;
	}

	public abstract void Solve(Vector<T> input, Vector<T> result);
}
