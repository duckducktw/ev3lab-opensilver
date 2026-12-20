using System;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Complex.Factorization;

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

	public override void Solve(Matrix<System.Numerics.Complex> input, Matrix<System.Numerics.Complex> result)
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
		DenseMatrix dinput = input as DenseMatrix;
		if (dinput == null)
		{
			throw new NotSupportedException("Can only do Cholesky factorization for dense matrices at the moment.");
		}
		DenseMatrix dresult = result as DenseMatrix;
		if (dresult == null)
		{
			throw new NotSupportedException("Can only do Cholesky factorization for dense matrices at the moment.");
		}
		CommonParallel.For(0, dinput.Data.Length, (int index) =>
		{
			ref System.Numerics.Complex reference = ref dresult.Data[index];
			reference = dinput.Data[index];
		});
		DenseMatrix denseMatrix = (DenseMatrix)CholeskyFactor;
		Control.LinearAlgebraProvider.CholeskySolveFactored(denseMatrix.Data, denseMatrix.RowCount, dresult.Data, dresult.ColumnCount);
	}

	public override void Solve(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> input, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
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
		DenseVector dinput = input as DenseVector;
		if (dinput == null)
		{
			throw new NotSupportedException("Can only do Cholesky factorization for dense vectors at the moment.");
		}
		DenseVector dresult = result as DenseVector;
		if (dresult == null)
		{
			throw new NotSupportedException("Can only do Cholesky factorization for dense vectors at the moment.");
		}
		CommonParallel.For(0, dinput.Data.Length, (int index) =>
		{
			ref System.Numerics.Complex reference = ref dresult.Data[index];
			reference = dinput.Data[index];
		});
		DenseMatrix denseMatrix = (DenseMatrix)CholeskyFactor;
		Control.LinearAlgebraProvider.CholeskySolveFactored(denseMatrix.Data, denseMatrix.RowCount, dresult.Data, 1);
	}
}
