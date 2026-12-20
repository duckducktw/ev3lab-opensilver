using System;
using System.Linq;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Single.Factorization;

public class UserQR : QR
{
	public UserQR(Matrix<float> matrix)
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
		MatrixQ = matrix.CreateMatrix(matrix.RowCount, matrix.RowCount);
		for (int i = 0; i < matrix.RowCount; i++)
		{
			MatrixQ.At(i, i, 1f);
		}
		int num = Math.Min(matrix.RowCount, matrix.ColumnCount);
		float[][] array = new float[num][];
		for (int j = 0; j < num; j++)
		{
			array[j] = GenerateColumn(MatrixR, j, j);
			ComputeQR(array[j], MatrixR, j, matrix.RowCount, j + 1, matrix.ColumnCount, Control.NumberOfParallelWorkerThreads);
		}
		for (int num2 = num - 1; num2 >= 0; num2--)
		{
			ComputeQR(array[num2], MatrixQ, num2, matrix.RowCount, num2, matrix.RowCount, Control.NumberOfParallelWorkerThreads);
		}
	}

	private static float[] GenerateColumn(Matrix<float> a, int row, int column)
	{
		int num = a.RowCount - row;
		float[] array = new float[num];
		for (int i = row; i < a.RowCount; i++)
		{
			array[i - row] = a.At(i, row);
			a.At(i, row, 0f);
		}
		float num2 = array.Sum((float t) => t * t);
		num2 = (float)Math.Sqrt(num2);
		if (row == a.RowCount - 1 || num2 == 0f)
		{
			a.At(row, column, 0f - array[0]);
			array[0] = (float)Math.Sqrt(2.0);
			return array;
		}
		float num3 = 1f / num2;
		if ((double)array[0] < 0.0)
		{
			num3 *= -1f;
		}
		a.At(row, column, -1f / num3);
		for (int num4 = 0; num4 < num; num4++)
		{
			array[num4] *= num3;
		}
		array[0]++;
		float num5 = (float)Math.Sqrt(1.0 / (double)array[0]);
		for (int num6 = 0; num6 < num; num6++)
		{
			array[num6] *= num5;
		}
		return array;
	}

	private static void ComputeQR(float[] u, Matrix<float> a, int rowStart, int rowDim, int columnStart, int columnDim, int availableCores)
	{
		if (rowDim < rowStart || columnDim < columnStart)
		{
			return;
		}
		int num = columnDim - columnStart;
		if (availableCores > 1 && num > 200)
		{
			int tmpSplit = columnStart + num / 2;
			int tmpCores = availableCores / 2;
			CommonParallel.Invoke(() =>
			{
				ComputeQR(u, a, rowStart, rowDim, columnStart, tmpSplit, tmpCores);
			}, () =>
			{
				ComputeQR(u, a, rowStart, rowDim, tmpSplit, columnDim, tmpCores);
			});
			return;
		}
		for (int num2 = columnStart; num2 < columnDim; num2++)
		{
			float num3 = 0f;
			for (int num4 = rowStart; num4 < rowDim; num4++)
			{
				num3 += u[num4 - rowStart] * a.At(num4, num2);
			}
			for (int num5 = rowStart; num5 < rowDim; num5++)
			{
				a.At(num5, num2, a.At(num5, num2) - u[num5 - rowStart] * num3);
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
		Matrix<float> matrix = input.Clone();
		float[] array = new float[MatrixR.RowCount];
		for (int i = 0; i < input.ColumnCount; i++)
		{
			for (int j = 0; j < MatrixR.RowCount; j++)
			{
				array[j] = matrix.At(j, i);
			}
			for (int k = 0; k < MatrixR.RowCount; k++)
			{
				float num = 0f;
				for (int l = 0; l < MatrixR.RowCount; l++)
				{
					num += MatrixQ.At(l, k) * array[l];
				}
				matrix.At(k, i, num);
			}
		}
		for (int num2 = MatrixR.ColumnCount - 1; num2 >= 0; num2--)
		{
			for (int m = 0; m < input.ColumnCount; m++)
			{
				matrix.At(num2, m, matrix.At(num2, m) / MatrixR.At(num2, num2));
			}
			for (int n = 0; n < num2; n++)
			{
				for (int num3 = 0; num3 < input.ColumnCount; num3++)
				{
					matrix.At(n, num3, matrix.At(n, num3) - matrix.At(num2, num3) * MatrixR.At(n, num2));
				}
			}
		}
		for (int num4 = 0; num4 < MatrixR.ColumnCount; num4++)
		{
			for (int num5 = 0; num5 < matrix.ColumnCount; num5++)
			{
				result.At(num4, num5, matrix.At(num4, num5));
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
		if (MatrixR.RowCount != input.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (MatrixR.ColumnCount != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		Vector<float> vector = input.Clone();
		float[] array = new float[MatrixR.RowCount];
		for (int i = 0; i < MatrixR.RowCount; i++)
		{
			array[i] = vector[i];
		}
		for (int j = 0; j < MatrixR.RowCount; j++)
		{
			float num = 0f;
			for (int k = 0; k < MatrixR.RowCount; k++)
			{
				num += MatrixQ.At(k, j) * array[k];
			}
			vector[j] = num;
		}
		for (int num2 = MatrixR.ColumnCount - 1; num2 >= 0; num2--)
		{
			vector[num2] /= MatrixR.At(num2, num2);
			for (int l = 0; l < num2; l++)
			{
				vector[l] -= vector[num2] * MatrixR.At(l, num2);
			}
		}
		for (int m = 0; m < MatrixR.ColumnCount; m++)
		{
			result[m] = vector[m];
		}
	}
}
