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

public abstract class Evd<T> : ISolver<T> where T : struct, IEquatable<T>, IFormattable
{
	public bool IsSymmetric { get; protected set; }

	public abstract T Determinant { get; }

	public abstract int Rank { get; }

	public abstract bool IsFullRank { get; }

	protected Vector<System.Numerics.Complex> VectorEv { get; set; }

	protected Matrix<T> MatrixEv { get; set; }

	protected Matrix<T> MatrixD { get; set; }

	internal static Evd<T> Create(Matrix<T> matrix)
	{
		if ((object)typeof(T) == typeof(double))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Double.DenseMatrix matrix2)
			{
				return new MathNet.Numerics.LinearAlgebra.Double.Factorization.DenseEvd(matrix2) as Evd<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Double.Factorization.UserEvd(matrix as Matrix<double>) as Evd<T>;
		}
		if ((object)typeof(T) == typeof(float))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Single.DenseMatrix matrix3)
			{
				return new MathNet.Numerics.LinearAlgebra.Single.Factorization.DenseEvd(matrix3) as Evd<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Single.Factorization.UserEvd(matrix as Matrix<float>) as Evd<T>;
		}
		if ((object)typeof(T) == typeof(System.Numerics.Complex))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex.DenseMatrix matrix4)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.DenseEvd(matrix4) as Evd<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.UserEvd(matrix as Matrix<System.Numerics.Complex>) as Evd<T>;
		}
		if ((object)typeof(T) == typeof(MathNet.Numerics.Complex32))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex32.DenseMatrix matrix5)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.DenseEvd(matrix5) as Evd<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.UserEvd(matrix as Matrix<MathNet.Numerics.Complex32>) as Evd<T>;
		}
		throw new NotSupportedException();
	}

	public Vector<System.Numerics.Complex> EigenValues()
	{
		return VectorEv.Clone();
	}

	public Matrix<T> EigenVectors()
	{
		return MatrixEv.Clone();
	}

	public Matrix<T> D()
	{
		return MatrixD.Clone();
	}

	public virtual Matrix<T> Solve(Matrix<T> input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		Matrix<T> result = MatrixEv.CreateMatrix(MatrixEv.ColumnCount, input.ColumnCount);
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
		Vector<T> result = MatrixEv.CreateVector(MatrixEv.ColumnCount);
		Solve(input, result);
		return result;
	}

	public abstract void Solve(Vector<T> input, Vector<T> result);
}
