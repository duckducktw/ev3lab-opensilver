using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Complex.Factorization;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;

namespace MathNet.Numerics.LinearAlgebra.Complex;

public static class ExtensionMethods
{
	public static Cholesky Cholesky(this Matrix<System.Numerics.Complex> matrix)
	{
		return (Cholesky)Cholesky<System.Numerics.Complex>.Create(matrix);
	}

	public static LU LU(this Matrix<System.Numerics.Complex> matrix)
	{
		return (LU)LU<System.Numerics.Complex>.Create(matrix);
	}

	public static QR QR(this Matrix<System.Numerics.Complex> matrix)
	{
		return (QR)QR<System.Numerics.Complex>.Create(matrix);
	}

	public static GramSchmidt GramSchmidt(this Matrix<System.Numerics.Complex> matrix)
	{
		return (GramSchmidt)GramSchmidt<System.Numerics.Complex>.Create(matrix);
	}

	public static Svd Svd(this Matrix<System.Numerics.Complex> matrix, bool computeVectors)
	{
		return (Svd)Svd<System.Numerics.Complex>.Create(matrix, computeVectors);
	}

	public static Evd Evd(this Matrix<System.Numerics.Complex> matrix)
	{
		return (Evd)Evd<System.Numerics.Complex>.Create(matrix);
	}
}
