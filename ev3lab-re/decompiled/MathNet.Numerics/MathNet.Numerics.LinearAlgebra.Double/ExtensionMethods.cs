using MathNet.Numerics.LinearAlgebra.Double.Factorization;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;

namespace MathNet.Numerics.LinearAlgebra.Double;

public static class ExtensionMethods
{
	public static Cholesky Cholesky(this Matrix<double> matrix)
	{
		return (Cholesky)Cholesky<double>.Create(matrix);
	}

	public static LU LU(this Matrix<double> matrix)
	{
		return (LU)LU<double>.Create(matrix);
	}

	public static QR QR(this Matrix<double> matrix)
	{
		return (QR)QR<double>.Create(matrix);
	}

	public static GramSchmidt GramSchmidt(this Matrix<double> matrix)
	{
		return (GramSchmidt)GramSchmidt<double>.Create(matrix);
	}

	public static Svd Svd(this Matrix<double> matrix, bool computeVectors)
	{
		return (Svd)Svd<double>.Create(matrix, computeVectors);
	}

	public static Evd Evd(this Matrix<double> matrix)
	{
		return (Evd)Evd<double>.Create(matrix);
	}
}
