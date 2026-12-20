using System;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex.Factorization;

public class UserGramSchmidt : GramSchmidt
{
	public UserGramSchmidt(Matrix<System.Numerics.Complex> matrix)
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
			System.Numerics.Complex complex = MatrixQ.Column(i).Norm(2.0);
			if (complex == 0.0)
			{
				throw new ArgumentException(Resources.ArgumentMatrixNotRankDeficient);
			}
			MatrixR.At(i, i, complex);
			for (int j = 0; j < MatrixQ.RowCount; j++)
			{
				MatrixQ.At(j, i, MatrixQ.At(j, i) / complex);
			}
			for (int k = i + 1; k < MatrixQ.ColumnCount; k++)
			{
				System.Numerics.Complex zero = System.Numerics.Complex.Zero;
				for (int l = 0; l < MatrixQ.RowCount; l++)
				{
					zero += MatrixQ.Column(i)[l].Conjugate() * MatrixQ.Column(k)[l];
				}
				MatrixR.At(i, k, zero);
				for (int m = 0; m < MatrixQ.RowCount; m++)
				{
					System.Numerics.Complex value = MatrixQ.At(m, k) - MatrixQ.At(m, i) * zero;
					MatrixQ.At(m, k, value);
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
		Matrix<System.Numerics.Complex> matrix = input.Clone();
		System.Numerics.Complex[] array = new System.Numerics.Complex[MatrixQ.RowCount];
		for (int i = 0; i < input.ColumnCount; i++)
		{
			for (int j = 0; j < MatrixQ.RowCount; j++)
			{
				ref System.Numerics.Complex reference = ref array[j];
				reference = matrix.At(j, i);
			}
			for (int k = 0; k < MatrixQ.ColumnCount; k++)
			{
				System.Numerics.Complex zero = System.Numerics.Complex.Zero;
				for (int l = 0; l < MatrixQ.RowCount; l++)
				{
					zero += MatrixQ.At(l, k).Conjugate() * array[l];
				}
				matrix.At(k, i, zero);
			}
		}
		for (int num = MatrixQ.ColumnCount - 1; num >= 0; num--)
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
			for (int num4 = 0; num4 < input.ColumnCount; num4++)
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
		if (MatrixQ.RowCount != input.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (MatrixQ.ColumnCount != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> vector = input.Clone();
		System.Numerics.Complex[] array = new System.Numerics.Complex[MatrixQ.RowCount];
		for (int i = 0; i < MatrixQ.RowCount; i++)
		{
			ref System.Numerics.Complex reference = ref array[i];
			reference = vector[i];
		}
		for (int j = 0; j < MatrixQ.ColumnCount; j++)
		{
			System.Numerics.Complex zero = System.Numerics.Complex.Zero;
			for (int k = 0; k < MatrixQ.RowCount; k++)
			{
				zero += MatrixQ.At(k, j).Conjugate() * array[k];
			}
			vector[j] = zero;
		}
		for (int num = MatrixQ.ColumnCount - 1; num >= 0; num--)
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
