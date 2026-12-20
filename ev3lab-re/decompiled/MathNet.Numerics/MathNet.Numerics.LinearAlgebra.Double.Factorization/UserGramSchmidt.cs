using System;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Double.Factorization;

public class UserGramSchmidt : GramSchmidt
{
	public UserGramSchmidt(Matrix<double> matrix)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (matrix.RowCount < matrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		MatrixQ = matrix.Clone();
		MatrixR = matrix.CreateMatrix(matrix.ColumnCount, matrix.ColumnCount);
		for (int i = 0; i < MatrixQ.ColumnCount; i++)
		{
			double num = MatrixQ.Column(i).Norm(2.0);
			if (num == 0.0)
			{
				throw new ArgumentException(Resources.ArgumentMatrixNotRankDeficient);
			}
			MatrixR.At(i, i, num);
			for (int j = 0; j < MatrixQ.RowCount; j++)
			{
				MatrixQ.At(j, i, MatrixQ.At(j, i) / num);
			}
			for (int k = i + 1; k < MatrixQ.ColumnCount; k++)
			{
				double num2 = MatrixQ.Column(i).DotProduct(MatrixQ.Column(k));
				MatrixR.At(i, k, num2);
				for (int l = 0; l < MatrixQ.RowCount; l++)
				{
					double value = MatrixQ.At(l, k) - MatrixQ.At(l, i) * num2;
					MatrixQ.At(l, k, value);
				}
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
		if (MatrixQ.RowCount != input.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension);
		}
		if (MatrixQ.ColumnCount != result.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension);
		}
		Matrix<double> matrix = input.Clone();
		double[] array = new double[MatrixQ.RowCount];
		for (int i = 0; i < input.ColumnCount; i++)
		{
			for (int j = 0; j < MatrixQ.RowCount; j++)
			{
				array[j] = matrix.At(j, i);
			}
			for (int k = 0; k < MatrixQ.ColumnCount; k++)
			{
				double num = 0.0;
				for (int l = 0; l < MatrixQ.RowCount; l++)
				{
					num += MatrixQ.At(l, k) * array[l];
				}
				matrix.At(k, i, num);
			}
		}
		for (int num2 = MatrixQ.ColumnCount - 1; num2 >= 0; num2--)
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
			for (int num5 = 0; num5 < input.ColumnCount; num5++)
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
		if (MatrixQ.RowCount != input.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (MatrixQ.ColumnCount != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		Vector<double> vector = input.Clone();
		double[] array = new double[MatrixQ.RowCount];
		for (int i = 0; i < MatrixQ.RowCount; i++)
		{
			array[i] = vector[i];
		}
		for (int j = 0; j < MatrixQ.ColumnCount; j++)
		{
			double num = 0.0;
			for (int k = 0; k < MatrixQ.RowCount; k++)
			{
				num += MatrixQ.At(k, j) * array[k];
			}
			vector[j] = num;
		}
		for (int num2 = MatrixQ.ColumnCount - 1; num2 >= 0; num2--)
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
