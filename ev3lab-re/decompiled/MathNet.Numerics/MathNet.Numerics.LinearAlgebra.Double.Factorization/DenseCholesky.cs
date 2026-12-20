using System;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Double.Factorization;

public class DenseCholesky : Cholesky
{
	public DenseCholesky(DenseMatrix matrix)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (matrix.RowCount != matrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		DenseMatrix denseMatrix = (DenseMatrix)matrix.Clone();
		Control.LinearAlgebraProvider.CholeskyFactor(denseMatrix.Data, denseMatrix.RowCount);
		CholeskyFactor = denseMatrix;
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
		if (input.RowCount != CholeskyFactor.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (!(input is DenseMatrix denseMatrix))
		{
			throw new NotSupportedException("Can only do Cholesky factorization for dense matrices at the moment.");
		}
		if (!(result is DenseMatrix denseMatrix2))
		{
			throw new NotSupportedException("Can only do Cholesky factorization for dense matrices at the moment.");
		}
		Buffer.BlockCopy(denseMatrix.Data, 0, denseMatrix2.Data, 0, denseMatrix.Data.Length * 8);
		DenseMatrix denseMatrix3 = (DenseMatrix)CholeskyFactor;
		Control.LinearAlgebraProvider.CholeskySolveFactored(denseMatrix3.Data, denseMatrix3.RowCount, denseMatrix2.Data, denseMatrix2.ColumnCount);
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
		if (input.Count != CholeskyFactor.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (!(input is DenseVector denseVector))
		{
			throw new NotSupportedException("Can only do Cholesky factorization for dense vectors at the moment.");
		}
		if (!(result is DenseVector denseVector2))
		{
			throw new NotSupportedException("Can only do Cholesky factorization for dense vectors at the moment.");
		}
		Buffer.BlockCopy(denseVector.Data, 0, denseVector2.Data, 0, denseVector.Data.Length * 8);
		DenseMatrix denseMatrix = (DenseMatrix)CholeskyFactor;
		Control.LinearAlgebraProvider.CholeskySolveFactored(denseMatrix.Data, denseMatrix.RowCount, denseVector2.Data, 1);
	}
}
