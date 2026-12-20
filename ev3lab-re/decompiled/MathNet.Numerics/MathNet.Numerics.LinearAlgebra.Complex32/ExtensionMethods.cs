using MathNet.Numerics.LinearAlgebra.Complex32.Factorization;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;

namespace MathNet.Numerics.LinearAlgebra.Complex32;

public static class ExtensionMethods
{
	public static Cholesky Cholesky(this Matrix<MathNet.Numerics.Complex32> matrix)
	{
		return (Cholesky)Cholesky<MathNet.Numerics.Complex32>.Create(matrix);
	}

	public static LU LU(this Matrix<MathNet.Numerics.Complex32> matrix)
	{
		return (LU)LU<MathNet.Numerics.Complex32>.Create(matrix);
	}

	public static QR QR(this Matrix<MathNet.Numerics.Complex32> matrix)
	{
		return (QR)QR<MathNet.Numerics.Complex32>.Create(matrix);
	}

	public static GramSchmidt GramSchmidt(this Matrix<MathNet.Numerics.Complex32> matrix)
	{
		return (GramSchmidt)GramSchmidt<MathNet.Numerics.Complex32>.Create(matrix);
	}

	public static Svd Svd(this Matrix<MathNet.Numerics.Complex32> matrix, bool computeVectors)
	{
		return (Svd)Svd<MathNet.Numerics.Complex32>.Create(matrix, computeVectors);
	}

	public static Evd Evd(this Matrix<MathNet.Numerics.Complex32> matrix)
	{
		return (Evd)Evd<MathNet.Numerics.Complex32>.Create(matrix);
	}
}
