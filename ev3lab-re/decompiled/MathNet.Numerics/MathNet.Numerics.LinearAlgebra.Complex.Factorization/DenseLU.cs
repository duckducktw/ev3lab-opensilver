using System;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Complex.Factorization;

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
		if (input.RowCount != Factors.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		DenseMatrix dinput = input as DenseMatrix;
		if (dinput == null)
		{
			throw new NotSupportedException("Can only do LU factorization for dense matrices at the moment.");
		}
		DenseMatrix dresult = result as DenseMatrix;
		if (dresult == null)
		{
			throw new NotSupportedException("Can only do LU factorization for dense matrices at the moment.");
		}
		CommonParallel.For(0, dinput.Data.Length, (int index) =>
		{
			ref System.Numerics.Complex reference = ref dresult.Data[index];
			reference = dinput.Data[index];
		});
		DenseMatrix denseMatrix = (DenseMatrix)Factors;
		Control.LinearAlgebraProvider.LUSolveFactored(input.ColumnCount, denseMatrix.Data, denseMatrix.RowCount, Pivots, dresult.Data);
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
		if (input.Count != Factors.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		DenseVector dinput = input as DenseVector;
		if (dinput == null)
		{
			throw new NotSupportedException("Can only do LU factorization for dense vectors at the moment.");
		}
		DenseVector dresult = result as DenseVector;
		if (dresult == null)
		{
			throw new NotSupportedException("Can only do LU factorization for dense vectors at the moment.");
		}
		CommonParallel.For(0, dinput.Data.Length, (int index) =>
		{
			ref System.Numerics.Complex reference = ref dresult.Data[index];
			reference = dinput.Data[index];
		});
		DenseMatrix denseMatrix = (DenseMatrix)Factors;
		Control.LinearAlgebraProvider.LUSolveFactored(1, denseMatrix.Data, denseMatrix.RowCount, Pivots, dresult.Data);
	}

	public override Matrix<System.Numerics.Complex> Inverse()
	{
		DenseMatrix denseMatrix = (DenseMatrix)Factors.Clone();
		Control.LinearAlgebraProvider.LUInverseFactored(denseMatrix.Data, denseMatrix.RowCount, Pivots);
		return denseMatrix;
	}
}
