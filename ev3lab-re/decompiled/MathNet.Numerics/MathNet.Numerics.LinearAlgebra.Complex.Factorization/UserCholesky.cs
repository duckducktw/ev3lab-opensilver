using System;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Complex.Factorization;

public class UserCholesky : Cholesky
{
	public UserCholesky(Matrix<System.Numerics.Complex> matrix)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (matrix.RowCount != matrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		CholeskyFactor = matrix.Clone();
		System.Numerics.Complex[] array = new System.Numerics.Complex[CholeskyFactor.RowCount];
		for (int i = 0; i < CholeskyFactor.RowCount; i++)
		{
			System.Numerics.Complex complex = CholeskyFactor.At(i, i);
			if (complex.Real > 0.0)
			{
				complex = complex.SquareRoot();
				CholeskyFactor.At(i, i, complex);
				array[i] = complex;
				for (int j = i + 1; j < CholeskyFactor.RowCount; j++)
				{
					CholeskyFactor.At(j, i, CholeskyFactor.At(j, i) / complex);
					ref System.Numerics.Complex reference = ref array[j];
					reference = CholeskyFactor.At(j, i);
				}
				DoCholeskyStep(CholeskyFactor, CholeskyFactor.RowCount, i + 1, CholeskyFactor.RowCount, array, Control.NumberOfParallelWorkerThreads);
				for (int k = i + 1; k < CholeskyFactor.RowCount; k++)
				{
					CholeskyFactor.At(i, k, System.Numerics.Complex.Zero);
				}
				continue;
			}
			throw new ArgumentException(Resources.ArgumentMatrixPositiveDefinite);
		}
	}

	private static void DoCholeskyStep(Matrix<System.Numerics.Complex> data, int rowDim, int firstCol, int colLimit, System.Numerics.Complex[] multipliers, int availableCores)
	{
		int num = colLimit - firstCol;
		if (availableCores > 1 && num > 200)
		{
			int tmpSplit = firstCol + num / 3;
			int tmpCores = availableCores / 2;
			CommonParallel.Invoke(() =>
			{
				DoCholeskyStep(data, rowDim, firstCol, tmpSplit, multipliers, tmpCores);
			}, () =>
			{
				DoCholeskyStep(data, rowDim, tmpSplit, colLimit, multipliers, tmpCores);
			});
			return;
		}
		for (int num2 = firstCol; num2 < colLimit; num2++)
		{
			System.Numerics.Complex complex = multipliers[num2];
			for (int num3 = num2; num3 < rowDim; num3++)
			{
				data.At(num3, num2, data.At(num3, num2) - multipliers[num3] * complex.Conjugate());
			}
		}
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
		input.CopyTo(result);
		int rowCount = CholeskyFactor.RowCount;
		for (int i = 0; i < result.ColumnCount; i++)
		{
			for (int j = 0; j < rowCount; j++)
			{
				System.Numerics.Complex complex = result.At(j, i);
				for (int num = j - 1; num >= 0; num--)
				{
					complex -= CholeskyFactor.At(j, num) * result.At(num, i);
				}
				result.At(j, i, complex / CholeskyFactor.At(j, j));
			}
			for (int num2 = rowCount - 1; num2 >= 0; num2--)
			{
				System.Numerics.Complex complex = result.At(num2, i);
				for (int k = num2 + 1; k < rowCount; k++)
				{
					complex -= CholeskyFactor.At(k, num2).Conjugate() * result.At(k, i);
				}
				result.At(num2, i, complex / CholeskyFactor.At(num2, num2));
			}
		}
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
		input.CopyTo(result);
		int rowCount = CholeskyFactor.RowCount;
		for (int i = 0; i < rowCount; i++)
		{
			System.Numerics.Complex complex = result[i];
			for (int num = i - 1; num >= 0; num--)
			{
				complex -= CholeskyFactor.At(i, num) * result[num];
			}
			result[i] = complex / CholeskyFactor.At(i, i);
		}
		for (int num2 = rowCount - 1; num2 >= 0; num2--)
		{
			System.Numerics.Complex complex = result[num2];
			for (int j = num2 + 1; j < rowCount; j++)
			{
				complex -= CholeskyFactor.At(j, num2).Conjugate() * result[j];
			}
			result[num2] = complex / CholeskyFactor.At(num2, num2);
		}
	}
}
