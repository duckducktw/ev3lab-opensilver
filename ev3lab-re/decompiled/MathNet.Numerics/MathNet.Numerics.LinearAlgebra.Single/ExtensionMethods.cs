using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;
using MathNet.Numerics.LinearAlgebra.Single.Factorization;

namespace MathNet.Numerics.LinearAlgebra.Single;

public static class ExtensionMethods
{
	public static Cholesky Cholesky(this Matrix<float> matrix)
	{
		return (Cholesky)Cholesky<float>.Create(matrix);
	}

	public static LU LU(this Matrix<float> matrix)
	{
		return (LU)LU<float>.Create(matrix);
	}

	public static QR QR(this Matrix<float> matrix)
	{
		return (QR)QR<float>.Create(matrix);
	}

	public static GramSchmidt GramSchmidt(this Matrix<float> matrix)
	{
		return (GramSchmidt)GramSchmidt<float>.Create(matrix);
	}

	public static Svd Svd(this Matrix<float> matrix, bool computeVectors)
	{
		return (Svd)Svd<float>.Create(matrix, computeVectors);
	}

	public static Evd Evd(this Matrix<float> matrix)
	{
		return (Evd)Evd<float>.Create(matrix);
	}
}
