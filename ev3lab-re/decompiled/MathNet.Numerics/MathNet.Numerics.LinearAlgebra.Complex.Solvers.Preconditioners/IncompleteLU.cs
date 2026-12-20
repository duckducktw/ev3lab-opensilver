using System;
using System.Numerics;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex.Solvers.Preconditioners;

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
					sparseMatrix[i, j] = 1.0;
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
				if (!(_decompositionLU[i, j] != 0.0))
				{
					continue;
				}
				System.Numerics.Complex complex = _decompositionLU[i, j] / _decompositionLU[j, j];
				_decompositionLU[i, j] = complex;
				if (_decompositionLU[j, i] != 0.0)
				{
					_decompositionLU[i, i] -= complex * _decompositionLU[j, i];
				}
				for (int k = j + 1; k < _decompositionLU.RowCount; k++)
				{
					if (k != i && _decompositionLU[i, k] != 0.0)
					{
						_decompositionLU[i, k] -= complex * _decompositionLU[j, k];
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
			System.Numerics.Complex zero = System.Numerics.Complex.Zero;
			for (int j = 0; j < i; j++)
			{
				zero += vector[j] * lhs[j];
			}
			lhs[i] = rhs[i] - zero;
		}
		for (int num = _decompositionLU.RowCount - 1; num > -1; num--)
		{
			_decompositionLU.Row(num, vector);
			System.Numerics.Complex zero2 = System.Numerics.Complex.Zero;
			for (int num2 = _decompositionLU.RowCount - 1; num2 > num; num2--)
			{
				zero2 += vector[num2] * lhs[num2];
			}
			lhs[num] = 1 / vector[num] * (lhs[num] - zero2);
		}
	}
}
