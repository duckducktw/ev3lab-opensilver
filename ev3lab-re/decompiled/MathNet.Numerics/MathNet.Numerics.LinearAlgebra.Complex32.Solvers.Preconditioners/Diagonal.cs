using System;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers.Preconditioners;

public sealed class Diagonal : IPreConditioner
{
	private MathNet.Numerics.Complex32[] _inverseDiagonals;

	internal DiagonalMatrix DiagonalEntries()
	{
		DiagonalMatrix diagonalMatrix = new DiagonalMatrix(_inverseDiagonals.Length);
		for (int i = 0; i < _inverseDiagonals.Length; i++)
		{
			diagonalMatrix[i, i] = 1f / _inverseDiagonals[i];
		}
		return diagonalMatrix;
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
		_inverseDiagonals = new MathNet.Numerics.Complex32[matrix.RowCount];
		for (int i = 0; i < matrix.RowCount; i++)
		{
			ref MathNet.Numerics.Complex32 reference = ref _inverseDiagonals[i];
			reference = 1f / matrix[i, i];
		}
	}

	public Vector Approximate(Vector rhs)
	{
		if (rhs == null)
		{
			throw new ArgumentNullException("rhs");
		}
		if (_inverseDiagonals == null)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDoesNotExist);
		}
		if (rhs.Count != _inverseDiagonals.Length)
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
		if (_inverseDiagonals == null)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDoesNotExist);
		}
		if (lhs.Count != rhs.Count || lhs.Count != _inverseDiagonals.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "rhs");
		}
		for (int i = 0; i < _inverseDiagonals.Length; i++)
		{
			lhs[i] = rhs[i] * _inverseDiagonals[i];
		}
	}
}
