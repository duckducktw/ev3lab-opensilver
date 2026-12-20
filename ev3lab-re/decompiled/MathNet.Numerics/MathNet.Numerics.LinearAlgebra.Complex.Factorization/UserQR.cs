using System;
using System.Linq;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Complex.Factorization;

public class UserQR : QR
{
	public UserQR(Matrix<System.Numerics.Complex> matrix)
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
		System.Numerics.Complex[][] array = new System.Numerics.Complex[num][];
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

	private static System.Numerics.Complex[] GenerateColumn(Matrix<System.Numerics.Complex> a, int row, int column)
	{
		int num = a.RowCount - row;
		System.Numerics.Complex[] array = new System.Numerics.Complex[num];
		for (int i = row; i < a.RowCount; i++)
		{
			ref System.Numerics.Complex reference = ref array[i - row];
			reference = a.At(i, column);
			a.At(i, column, 0.0);
		}
		System.Numerics.Complex complex = array.Aggregate(System.Numerics.Complex.Zero, (System.Numerics.Complex current, System.Numerics.Complex t) => current + t.Magnitude * t.Magnitude);
		complex = complex.SquareRoot();
		if (row == a.RowCount - 1 || complex.Magnitude == 0.0)
		{
			a.At(row, column, -array[0]);
			ref System.Numerics.Complex reference2 = ref array[0];
			reference2 = Math.Sqrt(2.0);
			return array;
		}
		if (array[0].Magnitude != 0.0)
		{
			complex = complex.Magnitude * (array[0] / array[0].Magnitude);
		}
		a.At(row, column, -complex);
		for (int num2 = 0; num2 < num; num2++)
		{
			array[num2] /= complex;
		}
		array[0] += (System.Numerics.Complex)1.0;
		System.Numerics.Complex complex2 = (1.0 / array[0]).SquareRoot();
		for (int num3 = 0; num3 < num; num3++)
		{
			ref System.Numerics.Complex reference3 = ref array[num3];
			reference3 = array[num3].Conjugate() * complex2;
		}
		return array;
	}

	private static void ComputeQR(System.Numerics.Complex[] u, Matrix<System.Numerics.Complex> a, int rowStart, int rowDim, int columnStart, int columnDim, int availableCores)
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
			System.Numerics.Complex zero = System.Numerics.Complex.Zero;
			for (int num3 = rowStart; num3 < rowDim; num3++)
			{
				zero += u[num3 - rowStart] * a.At(num3, num2);
			}
			for (int num4 = rowStart; num4 < rowDim; num4++)
			{
				a.At(num4, num2, a.At(num4, num2) - u[num4 - rowStart].Conjugate() * zero);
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
		Matrix<System.Numerics.Complex> matrix = input.Clone();
		System.Numerics.Complex[] array = new System.Numerics.Complex[MatrixR.RowCount];
		for (int i = 0; i < input.ColumnCount; i++)
		{
			for (int j = 0; j < MatrixR.RowCount; j++)
			{
				ref System.Numerics.Complex reference = ref array[j];
				reference = matrix.At(j, i);
			}
			for (int k = 0; k < MatrixR.RowCount; k++)
			{
				System.Numerics.Complex zero = System.Numerics.Complex.Zero;
				for (int l = 0; l < MatrixR.RowCount; l++)
				{
					zero += MatrixQ.At(l, k).Conjugate() * array[l];
				}
				matrix.At(k, i, zero);
			}
		}
		for (int num = MatrixR.ColumnCount - 1; num >= 0; num--)
		{
			for (int m = 0; m < input.ColumnCount; m++)
			{
				matrix.At(num, m, matrix.At(num, m) / MatrixR.At(num, num));
			}
			for (int n = 0; n < num; n++)
			{
				for (int num2 = 0; num2 < input.ColumnCount; num2++)
				{
					matrix.At(n, num2, matrix.At(n, num2) - matrix.At(num, num2) * MatrixR.At(n, num));
				}
			}
		}
		for (int num3 = 0; num3 < MatrixR.ColumnCount; num3++)
		{
			for (int num4 = 0; num4 < matrix.ColumnCount; num4++)
			{
				result.At(num3, num4, matrix.At(num3, num4));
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
		if (MatrixR.RowCount != input.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (MatrixR.ColumnCount != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> vector = input.Clone();
		System.Numerics.Complex[] array = new System.Numerics.Complex[MatrixR.RowCount];
		for (int i = 0; i < MatrixR.RowCount; i++)
		{
			ref System.Numerics.Complex reference = ref array[i];
			reference = vector[i];
		}
		for (int j = 0; j < MatrixR.RowCount; j++)
		{
			System.Numerics.Complex zero = System.Numerics.Complex.Zero;
			for (int k = 0; k < MatrixR.RowCount; k++)
			{
				zero += MatrixQ.At(k, j).Conjugate() * array[k];
			}
			vector[j] = zero;
		}
		for (int num = MatrixR.ColumnCount - 1; num >= 0; num--)
		{
			vector[num] /= MatrixR.At(num, num);
			for (int l = 0; l < num; l++)
			{
				vector[l] -= vector[num] * MatrixR.At(l, num);
			}
		}
		for (int m = 0; m < MatrixR.ColumnCount; m++)
		{
			result[m] = vector[m];
		}
	}
}
