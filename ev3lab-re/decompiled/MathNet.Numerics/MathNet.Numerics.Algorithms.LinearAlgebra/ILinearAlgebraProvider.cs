using System.Numerics;

namespace MathNet.Numerics.Algorithms.LinearAlgebra;

public interface ILinearAlgebraProvider<T> where T : struct
{
	void AddVectorToScaledVector(T[] y, T alpha, T[] x, T[] result);

	void ScaleArray(T alpha, T[] x, T[] result);

	T DotProduct(T[] x, T[] y);

	void AddArrays(T[] x, T[] y, T[] result);

	void SubtractArrays(T[] x, T[] y, T[] result);

	void PointWiseMultiplyArrays(T[] x, T[] y, T[] result);

	void PointWiseDivideArrays(T[] x, T[] y, T[] result);

	T MatrixNorm(Norm norm, int rows, int columns, T[] matrix);

	void MatrixMultiply(T[] x, int rowsX, int columnsX, T[] y, int rowsY, int columnsY, T[] result);

	void MatrixMultiplyWithUpdate(Transpose transposeA, Transpose transposeB, T alpha, T[] a, int rowsA, int columnsA, T[] b, int rowsB, int columnsB, T beta, T[] c);

	void LUFactor(T[] data, int order, int[] ipiv);

	void LUInverse(T[] a, int order);

	void LUInverseFactored(T[] a, int order, int[] ipiv);

	void LUInverse(T[] a, int order, T[] work);

	void LUInverseFactored(T[] a, int order, int[] ipiv, T[] work);

	void LUSolve(int columnsOfB, T[] a, int order, T[] b);

	void LUSolveFactored(int columnsOfB, T[] a, int order, int[] ipiv, T[] b);

	void CholeskyFactor(T[] a, int order);

	void CholeskySolve(T[] a, int orderA, T[] b, int columnsB);

	void CholeskySolveFactored(T[] a, int orderA, T[] b, int columnsB);

	void QRFactor(T[] r, int rowsR, int columnsR, T[] q, T[] tau);

	void QRFactor(T[] r, int rowsR, int columnsR, T[] q, T[] tau, T[] work);

	void QRSolve(T[] a, int rows, int columns, T[] b, int columnsB, T[] x);

	void QRSolve(T[] a, int rows, int columns, T[] b, int columnsB, T[] x, T[] work);

	void QRSolveFactored(T[] q, T[] r, int rowsR, int columnsR, T[] tau, T[] b, int columnsB, T[] x);

	void QRSolveFactored(T[] q, T[] r, int rowsR, int columnsR, T[] tau, T[] b, int columnsB, T[] x, T[] work);

	void SingularValueDecomposition(bool computeVectors, T[] a, int rowsA, int columnsA, T[] s, T[] u, T[] vt);

	void SingularValueDecomposition(bool computeVectors, T[] a, int rowsA, int columnsA, T[] s, T[] u, T[] vt, T[] work);

	void SvdSolve(T[] a, int rowsA, int columnsA, T[] b, int columnsB, T[] x);

	void SvdSolveFactored(int rowsA, int columnsA, T[] s, T[] u, T[] vt, T[] b, int columnsB, T[] x);
}
public interface ILinearAlgebraProvider : ILinearAlgebraProvider<double>, ILinearAlgebraProvider<float>, ILinearAlgebraProvider<Complex>, ILinearAlgebraProvider<Complex32>
{
	float MatrixNorm(Norm norm, int rows, int columns, float[] matrix, float[] work);

	double MatrixNorm(Norm norm, int rows, int columns, double[] matrix, double[] work);

	Complex32 MatrixNorm(Norm norm, int rows, int columns, Complex32[] matrix, float[] work);

	Complex MatrixNorm(Norm norm, int rows, int columns, Complex[] matrix, double[] work);
}
