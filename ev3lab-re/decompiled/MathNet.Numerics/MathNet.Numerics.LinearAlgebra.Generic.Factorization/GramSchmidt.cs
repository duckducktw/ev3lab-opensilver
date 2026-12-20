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

public abstract class GramSchmidt<T> : QR<T> where T : struct, IEquatable<T>, IFormattable
{
	internal new static GramSchmidt<T> Create(Matrix<T> matrix)
	{
		if ((object)typeof(T) == typeof(double))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Double.DenseMatrix matrix2)
			{
				return new MathNet.Numerics.LinearAlgebra.Double.Factorization.DenseGramSchmidt(matrix2) as GramSchmidt<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Double.Factorization.UserGramSchmidt(matrix as Matrix<double>) as GramSchmidt<T>;
		}
		if ((object)typeof(T) == typeof(float))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Single.DenseMatrix matrix3)
			{
				return new MathNet.Numerics.LinearAlgebra.Single.Factorization.DenseGramSchmidt(matrix3) as GramSchmidt<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Single.Factorization.UserGramSchmidt(matrix as Matrix<float>) as GramSchmidt<T>;
		}
		if ((object)typeof(T) == typeof(System.Numerics.Complex))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex.DenseMatrix matrix4)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.DenseGramSchmidt(matrix4) as GramSchmidt<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex.Factorization.UserGramSchmidt(matrix as Matrix<System.Numerics.Complex>) as GramSchmidt<T>;
		}
		if ((object)typeof(T) == typeof(MathNet.Numerics.Complex32))
		{
			if (matrix is MathNet.Numerics.LinearAlgebra.Complex32.DenseMatrix matrix5)
			{
				return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.DenseGramSchmidt(matrix5) as GramSchmidt<T>;
			}
			return new MathNet.Numerics.LinearAlgebra.Complex32.Factorization.UserGramSchmidt(matrix as Matrix<MathNet.Numerics.Complex32>) as GramSchmidt<T>;
		}
		throw new NotSupportedException();
	}
}
