using System;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Single.Solvers.Preconditioners;

public sealed class IncompleteLU : IPreConditioner
{
	private SparseMatrix _decompositionLU;

	internal Matrix UpperTriangle()
	{
		SparseMatrix sparseMatrix = new SparseMatrix(_decompositionLU.RowCount);
		for (int i = 0; i < _decompositionLU.RowCount; i++)
		{
			for (int j = i; j < _decompositionLU.ColumnCount; j++)
			{
				sparseMatrix[i, j] = _decompositionLU[i, j];
			}
		}
		return sparseMatrix;
	}

	internal Matrix LowerTriangle()
	{
		SparseMatrix sparseMatrix = new SparseMatrix(_decompositionLU.RowCount);
		for (int i = 0; i < _decompositionLU.RowCount; i++)
		{
			for (int j = 0; j <= i; j++)
			{
				if (i == j)
				{
					sparseMatrix[i, j] = 1f;
				}
				else
				{
					sparseMatrix[i, j] = _decompositionLU[i, j];
				}
			}
		}
		return sparseMatrix;
	}

	public void Initialize(Matrix matrix)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (matrix.RowCount != matrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare, "matrix");
		}
		_decompositionLU = new SparseMatrix(matrix);
		for (int i = 0; i < _decompositionLU.RowCount; i++)
		{
			for (int j = 0; j < i; j++)
			{
				if ((double)_decompositionLU[i, j] == 0.0)
				{
					continue;
				}
				float num = _decompositionLU[i, j] / _decompositionLU[j, j];
				_decompositionLU[i, j] = num;
				if ((double)_decompositionLU[j, i] != 0.0)
				{
					_decompositionLU[i, i] -= num * _decompositionLU[j, i];
				}
				for (int k = j + 1; k < _decompositionLU.RowCount; k++)
				{
					if (k != i && (double)_decompositionLU[i, k] != 0.0)
					{
						_decompositionLU[i, k] -= num * _decompositionLU[j, k];
					}
				}
			}
		}
	}

	public Vector Approximate(Vector rhs)
	{
		if (rhs == null)
		{
			throw new ArgumentNullException("rhs");
		}
		if (_decompositionLU == null)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDoesNotExist);
		}
		if (rhs.Count != _decompositionLU.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "rhs");
		}
		Vector vector = new DenseVector(rhs.Count);
		Approximate(rhs, vector);
		return vector;
	}

	public void Approximate(Vector rhs, Vector lhs)
	{
		if (rhs == null)
		{
			throw new ArgumentNullException("rhs");
		}
		if (lhs == null)
		{
			throw new ArgumentNullException("lhs");
		}
		if (_decompositionLU == null)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDoesNotExist);
		}
		if (lhs.Count != rhs.Count || lhs.Count != _decompositionLU.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		Vector vector = new DenseVector(_decompositionLU.RowCount);
		for (int i = 0; i < _decompositionLU.RowCount; i++)
		{
			vector.Clear();
			_decompositionLU.Row(i, vector);
			float num = 0f;
			for (int j = 0; j < i; j++)
			{
				num += vector[j] * lhs[j];
			}
			lhs[i] = rhs[i] - num;
		}
		for (int num2 = _decompositionLU.RowCount - 1; num2 > -1; num2--)
		{
			_decompositionLU.Row(num2, vector);
			float num3 = 0f;
			for (int num4 = _decompositionLU.RowCount - 1; num4 > num2; num4--)
			{
				num3 += vector[num4] * lhs[num4];
			}
			lhs[num2] = 1f / vector[num2] * (lhs[num2] - num3);
		}
	}
}
