using System;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Double.Factorization;

public class DenseLU : LU
{
	public DenseLU(DenseMatrix matrix)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (matrix.RowCount != matrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		Pivots = new int[matrix.RowCount];
		DenseMatrix denseMatrix = (DenseMatrix)matrix.Clone();
		Control.LinearAlgebraProvider.LUFactor(denseMatrix.Data, denseMatrix.RowCount, Pivots);
		Factors = denseMatrix;
	}

	public override void Solve(Matrix<double> input, Matrix<double> result)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != input.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension);
		}
		if (result.ColumnCount != input.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension);
		}
		if (input.RowCount != Factors.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (!(input is DenseMatrix denseMatrix))
		{
			throw new NotSupportedException("Can only do LU factorization for dense matrices at the moment.");
		}
		if (!(result is DenseMatrix denseMatrix2))
		{
			throw new NotSupportedException("Can only do LU factorization for dense matrices at the moment.");
		}
		Buffer.BlockCopy(denseMatrix.Data, 0, denseMatrix2.Data, 0, denseMatrix.Data.Length * 8);
		DenseMatrix denseMatrix3 = (DenseMatrix)Factors;
		Control.LinearAlgebraProvider.LUSolveFactored(input.ColumnCount, denseMatrix3.Data, denseMatrix3.RowCount, Pivots, denseMatrix2.Data);
	}

	public override void Solve(Vector<double> input, Vector<double> result)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (input.Count != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (input.Count != Factors.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (!(input is DenseVector denseVector))
		{
			throw new NotSupportedException("Can only do LU factorization for dense vectors at the moment.");
		}
		if (!(result is DenseVector denseVector2))
		{
			throw new NotSupportedException("Can only do LU factorization for dense vectors at the moment.");
		}
		Buffer.BlockCopy(denseVector.Data, 0, denseVector2.Data, 0, denseVector.Data.Length * 8);
		DenseMatrix denseMatrix = (DenseMatrix)Factors;
		Control.LinearAlgebraProvider.LUSolveFactored(1, denseMatrix.Data, denseMatrix.RowCount, Pivots, denseVector2.Data);
	}

	public override Matrix<double> Inverse()
	{
		DenseMatrix denseMatrix = (DenseMatrix)Factors.Clone();
		Control.LinearAlgebraProvider.LUInverseFactored(denseMatrix.Data, denseMatrix.RowCount, Pivots);
		return denseMatrix;
	}
}
