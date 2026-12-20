using System;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Single.Factorization;

public class UserCholesky : Cholesky
{
	public UserCholesky(Matrix<float> matrix)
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
		float[] array = new float[CholeskyFactor.RowCount];
		for (int i = 0; i < CholeskyFactor.RowCount; i++)
		{
			float num = CholeskyFactor.At(i, i);
			if ((double)num > 0.0)
			{
				num = (float)Math.Sqrt(num);
				CholeskyFactor.At(i, i, num);
				array[i] = num;
				for (int j = i + 1; j < CholeskyFactor.RowCount; j++)
				{
					CholeskyFactor.At(j, i, CholeskyFactor.At(j, i) / num);
					array[j] = CholeskyFactor.At(j, i);
				}
				DoCholeskyStep(CholeskyFactor, CholeskyFactor.RowCount, i + 1, CholeskyFactor.RowCount, array, Control.NumberOfParallelWorkerThreads);
				for (int k = i + 1; k < CholeskyFactor.RowCount; k++)
				{
					CholeskyFactor.At(i, k, 0f);
				}
				continue;
			}
			throw new ArgumentException(Resources.ArgumentMatrixPositiveDefinite);
		}
	}

	private static void DoCholeskyStep(Matrix<float> data, int rowDim, int firstCol, int colLimit, float[] multipliers, int availableCores)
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
			float num3 = multipliers[num2];
			for (int num4 = num2; num4 < rowDim; num4++)
			{
				data.At(num4, num2, data.At(num4, num2) - multipliers[num4] * num3);
			}
		}
	}

	public override void Solve(Matrix<float> input, Matrix<float> result)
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
				float num = result.At(j, i);
				for (int num2 = j - 1; num2 >= 0; num2--)
				{
					num -= CholeskyFactor.At(j, num2) * result.At(num2, i);
				}
				result.At(j, i, num / CholeskyFactor.At(j, j));
			}
			for (int num3 = rowCount - 1; num3 >= 0; num3--)
			{
				float num = result.At(num3, i);
				for (int k = num3 + 1; k < rowCount; k++)
				{
					num -= CholeskyFactor.At(k, num3) * result.At(k, i);
				}
				result.At(num3, i, num / CholeskyFactor.At(num3, num3));
			}
		}
	}

	public override void Solve(Vector<float> input, Vector<float> result)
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
			float num = result[i];
			for (int num2 = i - 1; num2 >= 0; num2--)
			{
				num -= CholeskyFactor.At(i, num2) * result[num2];
			}
			result[i] = num / CholeskyFactor.At(i, i);
		}
		for (int num3 = rowCount - 1; num3 >= 0; num3--)
		{
			float num = result[num3];
			for (int j = num3 + 1; j < rowCount; j++)
			{
				num -= CholeskyFactor.At(j, num3) * result[j];
			}
			result[num3] = num / CholeskyFactor.At(num3, num3);
		}
	}
}
