using System;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Factorization;

public class UserCholesky : Cholesky
{
	public UserCholesky(Matrix<MathNet.Numerics.Complex32> matrix)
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
		MathNet.Numerics.Complex32[] array = new MathNet.Numerics.Complex32[CholeskyFactor.RowCount];
		for (int i = 0; i < CholeskyFactor.RowCount; i++)
		{
			MathNet.Numerics.Complex32 complex = CholeskyFactor.At(i, i);
			if ((double)complex.Real > 0.0)
			{
				complex = complex.SquareRoot();
				CholeskyFactor.At(i, i, complex);
				array[i] = complex;
				for (int j = i + 1; j < CholeskyFactor.RowCount; j++)
				{
					CholeskyFactor.At(j, i, CholeskyFactor.At(j, i) / complex);
					ref MathNet.Numerics.Complex32 reference = ref array[j];
					reference = CholeskyFactor.At(j, i);
				}
				DoCholeskyStep(CholeskyFactor, CholeskyFactor.RowCount, i + 1, CholeskyFactor.RowCount, array, Control.NumberOfParallelWorkerThreads);
				for (int k = i + 1; k < CholeskyFactor.RowCount; k++)
				{
					CholeskyFactor.At(i, k, MathNet.Numerics.Complex32.Zero);
				}
				continue;
			}
			throw new ArgumentException(Resources.ArgumentMatrixPositiveDefinite);
		}
	}

	private static void DoCholeskyStep(Matrix<MathNet.Numerics.Complex32> data, int rowDim, int firstCol, int colLimit, MathNet.Numerics.Complex32[] multipliers, int availableCores)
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
			MathNet.Numerics.Complex32 complex = multipliers[num2];
			for (int num3 = num2; num3 < rowDim; num3++)
			{
				data.At(num3, num2, data.At(num3, num2) - multipliers[num3] * complex.Conjugate());
			}
		}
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
				MathNet.Numerics.Complex32 complex = result.At(j, i);
				for (int num = j - 1; num >= 0; num--)
				{
					complex -= CholeskyFactor.At(j, num) * result.At(num, i);
				}
				result.At(j, i, complex / CholeskyFactor.At(j, j));
			}
			for (int num2 = rowCount - 1; num2 >= 0; num2--)
			{
				MathNet.Numerics.Complex32 complex = result.At(num2, i);
				for (int k = num2 + 1; k < rowCount; k++)
				{
					complex -= CholeskyFactor.At(k, num2).Conjugate() * result.At(k, i);
				}
				result.At(num2, i, complex / CholeskyFactor.At(num2, num2));
			}
		}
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
			MathNet.Numerics.Complex32 complex = result[i];
			for (int num = i - 1; num >= 0; num--)
			{
				complex -= CholeskyFactor.At(i, num) * result[num];
			}
			result[i] = complex / CholeskyFactor.At(i, i);
		}
		for (int num2 = rowCount - 1; num2 >= 0; num2--)
		{
			MathNet.Numerics.Complex32 complex = result[num2];
			for (int j = num2 + 1; j < rowCount; j++)
			{
				complex -= CholeskyFactor.At(j, num2).Conjugate() * result[j];
			}
			result[num2] = complex / CholeskyFactor.At(num2, num2);
		}
	}
}
