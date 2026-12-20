using System;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers.Preconditioners;

internal sealed class UnitPreconditioner : IPreConditioner
{
	private int _size;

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
		_size = matrix.RowCount;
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
		if (lhs.Count != rhs.Count || lhs.Count != _size)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		rhs.CopyTo(lhs);
	}

	public Vector Approximate(Vector rhs)
	{
		if (rhs == null)
		{
			throw new ArgumentNullException("rhs");
		}
		if (rhs.Count != _size)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		Vector vector = new DenseVector(rhs.Count);
		Approximate(rhs, vector);
		return vector;
	}
}
