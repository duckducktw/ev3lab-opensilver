using System;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex.Factorization;

public class UserLU : LU
{
	public UserLU(Matrix<System.Numerics.Complex> matrix)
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
		System.Numerics.Complex[] array = new System.Numerics.Complex[rowCount];
		for (int j = 0; j < rowCount; j++)
		{
			for (int k = 0; k < rowCount; k++)
			{
				ref System.Numerics.Complex reference = ref array[k];
				reference = Factors.At(k, j);
			}
			for (int l = 0; l < rowCount; l++)
			{
				int num = Math.Min(l, j);
				System.Numerics.Complex zero = System.Numerics.Complex.Zero;
				for (int m = 0; m < num; m++)
				{
					zero += Factors.At(l, m) * array[m];
				}
				array[l] -= zero;
				Factors.At(l, j, array[l]);
			}
			int num2 = j;
			for (int n = j + 1; n < rowCount; n++)
			{
				if (array[n].Magnitude > array[num2].Magnitude)
				{
					num2 = n;
				}
			}
			if (num2 != j)
			{
				for (int num3 = 0; num3 < rowCount; num3++)
				{
					System.Numerics.Complex value = Factors.At(num2, num3);
					Factors.At(num2, num3, Factors.At(j, num3));
					Factors.At(j, num3, value);
				}
				Pivots[j] = num2;
			}
			if ((j < rowCount) & (Factors.At(j, j) != 0.0))
			{
				for (int num4 = j + 1; num4 < rowCount; num4++)
				{
					Factors.At(num4, j, Factors.At(num4, j) / Factors.At(j, j));
				}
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
					System.Numerics.Complex value = result.At(row, j);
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
					System.Numerics.Complex complex = result.At(k, m) * Factors.At(l, k);
					result.At(l, m, result.At(l, m) - complex);
				}
			}
		}
		for (int num = rowCount - 1; num >= 0; num--)
		{
			for (int n = 0; n < result.ColumnCount; n++)
			{
				result.At(num, n, result.At(num, n) / Factors.At(num, num));
			}
			for (int num2 = 0; num2 < num; num2++)
			{
				for (int num3 = 0; num3 < result.ColumnCount; num3++)
				{
					System.Numerics.Complex complex2 = result.At(num, num3) * Factors.At(num2, num);
					result.At(num2, num3, result.At(num2, num3) - complex2);
				}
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
				System.Numerics.Complex value = result[index];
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

	public override Matrix<System.Numerics.Complex> Inverse()
	{
		int rowCount = Factors.RowCount;
		Matrix<System.Numerics.Complex> matrix = Factors.CreateMatrix(rowCount, rowCount);
		for (int i = 0; i < rowCount; i++)
		{
			matrix.At(i, i, 1.0);
		}
		return Solve(matrix);
	}
}
