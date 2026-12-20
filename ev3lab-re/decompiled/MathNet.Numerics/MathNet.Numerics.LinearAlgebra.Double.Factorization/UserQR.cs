using System;
using System.Linq;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Double.Factorization;

public class UserQR : QR
{
	public UserQR(Matrix<double> matrix)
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
			MatrixQ.At(i, i, 1.0);
		}
		int num = Math.Min(matrix.RowCount, matrix.ColumnCount);
		double[][] array = new double[num][];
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

	private static double[] GenerateColumn(Matrix<double> a, int row, int column)
	{
		int num = a.RowCount - row;
		double[] array = new double[num];
		for (int i = row; i < a.RowCount; i++)
		{
			array[i - row] = a.At(i, row);
			a.At(i, row, 0.0);
		}
		double d = array.Sum((double t) => t * t);
		d = Math.Sqrt(d);
		if (row == a.RowCount - 1 || d == 0.0)
		{
			a.At(row, column, 0.0 - array[0]);
			array[0] = Math.Sqrt(2.0);
			return array;
		}
		double num2 = 1.0 / d;
		if (array[0] < 0.0)
		{
			num2 *= -1.0;
		}
		a.At(row, column, -1.0 / num2);
		for (int num3 = 0; num3 < num; num3++)
		{
			array[num3] *= num2;
		}
		array[0]++;
		double num4 = Math.Sqrt(1.0 / array[0]);
		for (int num5 = 0; num5 < num; num5++)
		{
			array[num5] *= num4;
		}
		return array;
	}

	private static void ComputeQR(double[] u, Matrix<double> a, int rowStart, int rowDim, int columnStart, int columnDim, int availableCores)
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
			double num3 = 0.0;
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
		Matrix<double> matrix = input.Clone();
		double[] array = new double[MatrixR.RowCount];
		for (int i = 0; i < input.ColumnCount; i++)
		{
			for (int j = 0; j < MatrixR.RowCount; j++)
			{
				array[j] = matrix.At(j, i);
			}
			for (int k = 0; k < MatrixR.RowCount; k++)
			{
				double num = 0.0;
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
		if (MatrixR.RowCount != input.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (MatrixR.ColumnCount != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		Vector<double> vector = input.Clone();
		double[] array = new double[MatrixR.RowCount];
		for (int i = 0; i < MatrixR.RowCount; i++)
		{
			array[i] = vector[i];
		}
		for (int j = 0; j < MatrixR.RowCount; j++)
		{
			double num = 0.0;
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
