using System;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Single.Factorization;

public class UserLU : LU
{
	public UserLU(Matrix<float> matrix)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (matrix.RowCount != matrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		int rowCount = matrix.RowCount;
		Factors = matrix.Clone();
		Pivots = new int[rowCount];
		for (int i = 0; i < rowCount; i++)
		{
			Pivots[i] = i;
		}
		float[] array = new float[rowCount];
		for (int j = 0; j < rowCount; j++)
		{
			for (int k = 0; k < rowCount; k++)
			{
				array[k] = Factors.At(k, j);
			}
			for (int l = 0; l < rowCount; l++)
			{
				int num = Math.Min(l, j);
				float num2 = 0f;
				for (int m = 0; m < num; m++)
				{
					num2 += Factors.At(l, m) * array[m];
				}
				array[l] -= num2;
				Factors.At(l, j, array[l]);
			}
			int num3 = j;
			for (int n = j + 1; n < rowCount; n++)
			{
				if (Math.Abs(array[n]) > Math.Abs(array[num3]))
				{
					num3 = n;
				}
			}
			if (num3 != j)
			{
				for (int num4 = 0; num4 < rowCount; num4++)
				{
					float value = Factors.At(num3, num4);
					Factors.At(num3, num4, Factors.At(j, num4));
					Factors.At(j, num4, value);
				}
				Pivots[j] = num3;
			}
			if ((j < rowCount) & ((double)Factors.At(j, j) != 0.0))
			{
				for (int num5 = j + 1; num5 < rowCount; num5++)
				{
					Factors.At(num5, j, Factors.At(num5, j) / Factors.At(j, j));
				}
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
		if (input.RowCount != Factors.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		input.CopyTo(result);
		for (int i = 0; i < Pivots.Length; i++)
		{
			if (Pivots[i] != i)
			{
				int row = Pivots[i];
				for (int j = 0; j < result.ColumnCount; j++)
				{
					float value = result.At(row, j);
					result.At(row, j, result.At(i, j));
					result.At(i, j, value);
				}
			}
		}
		int rowCount = Factors.RowCount;
		for (int k = 0; k < rowCount; k++)
		{
			for (int l = k + 1; l < rowCount; l++)
			{
				for (int m = 0; m < result.ColumnCount; m++)
				{
					float num = result.At(k, m) * Factors.At(l, k);
					result.At(l, m, result.At(l, m) - num);
				}
			}
		}
		for (int num2 = rowCount - 1; num2 >= 0; num2--)
		{
			for (int n = 0; n < result.ColumnCount; n++)
			{
				result.At(num2, n, result.At(num2, n) / Factors.At(num2, num2));
			}
			for (int num3 = 0; num3 < num2; num3++)
			{
				for (int num4 = 0; num4 < result.ColumnCount; num4++)
				{
					float num5 = result.At(num2, num4) * Factors.At(num3, num2);
					result.At(num3, num4, result.At(num3, num4) - num5);
				}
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
		if (input.Count != Factors.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		input.CopyTo(result);
		for (int i = 0; i < Pivots.Length; i++)
		{
			if (Pivots[i] != i)
			{
				int index = Pivots[i];
				float value = result[index];
				result[index] = result[i];
				result[i] = value;
			}
		}
		int rowCount = Factors.RowCount;
		for (int j = 0; j < rowCount; j++)
		{
			for (int k = j + 1; k < rowCount; k++)
			{
				result[k] -= result[j] * Factors.At(k, j);
			}
		}
		for (int num = rowCount - 1; num >= 0; num--)
		{
			result[num] /= Factors.At(num, num);
			for (int l = 0; l < num; l++)
			{
				result[l] -= result[num] * Factors.At(l, num);
			}
		}
	}

	public override Matrix<float> Inverse()
	{
		int rowCount = Factors.RowCount;
		Matrix<float> matrix = Factors.CreateMatrix(rowCount, rowCount);
		for (int i = 0; i < rowCount; i++)
		{
			matrix.At(i, i, 1f);
		}
		return Solve(matrix);
	}
}
