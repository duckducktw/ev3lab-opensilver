using System;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Factorization;

public class DenseQR : QR
{
	public MathNet.Numerics.Complex32[] Tau { get; set; }

	public DenseQR(DenseMatrix matrix)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (matrix.RowCount < matrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		MatrixR = matrix.Clone();
		MatrixQ = new DenseMatrix(matrix.RowCount);
		Tau = new MathNet.Numerics.Complex32[Math.Min(matrix.RowCount, matrix.ColumnCount)];
		Control.LinearAlgebraProvider.QRFactor(((DenseMatrix)MatrixR).Data, matrix.RowCount, matrix.ColumnCount, ((DenseMatrix)MatrixQ).Data, Tau);
	}

	public override void Solve(Matrix<MathNet.Numerics.Complex32> input, Matrix<MathNet.Numerics.Complex32> result)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (input.ColumnCount != result.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension);
		}
		if (MatrixR.RowCount != input.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension);
		}
		if (MatrixR.ColumnCount != result.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension);
		}
		if (!(input is DenseMatrix denseMatrix))
		{
			throw new NotSupportedException("Can only do QR factorization for dense matrices at the moment.");
		}
		if (!(result is DenseMatrix denseMatrix2))
		{
			throw new NotSupportedException("Can only do QR factorization for dense matrices at the moment.");
		}
		Control.LinearAlgebraProvider.QRSolveFactored(((DenseMatrix)MatrixQ).Data, ((DenseMatrix)MatrixR).Data, MatrixR.RowCount, MatrixR.ColumnCount, Tau, denseMatrix.Data, input.ColumnCount, denseMatrix2.Data);
	}

	public override void Solve(Vector<MathNet.Numerics.Complex32> input, Vector<MathNet.Numerics.Complex32> result)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (MatrixR.RowCount != input.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (MatrixR.ColumnCount != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (!(input is DenseVector denseVector))
		{
			throw new NotSupportedException("Can only do QR factorization for dense vectors at the moment.");
		}
		if (!(result is DenseVector denseVector2))
		{
			throw new NotSupportedException("Can only do QR factorization for dense vectors at the moment.");
		}
		Control.LinearAlgebraProvider.QRSolveFactored(((DenseMatrix)MatrixQ).Data, ((DenseMatrix)MatrixR).Data, MatrixR.RowCount, MatrixR.ColumnCount, Tau, denseVector.Data, 1, denseVector2.Data);
	}
}
