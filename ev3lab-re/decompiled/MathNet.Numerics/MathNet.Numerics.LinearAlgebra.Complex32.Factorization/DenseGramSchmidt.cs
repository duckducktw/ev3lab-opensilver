using System;
using MathNet.Numerics.Algorithms.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Factorization;

public class DenseGramSchmidt : GramSchmidt
{
	private readonly ILinearAlgebraProvider _provider = new ManagedLinearAlgebraProvider();

	public DenseGramSchmidt(DenseMatrix matrix)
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
		Factorize(((DenseMatrix)MatrixQ).Data, MatrixQ.RowCount, MatrixQ.ColumnCount, ((DenseMatrix)MatrixR).Data);
	}

	private static void Factorize(MathNet.Numerics.Complex32[] q, int rowsQ, int columnsQ, MathNet.Numerics.Complex32[] r)
	{
		for (int i = 0; i < columnsQ; i++)
		{
			float num = 0f;
			for (int j = 0; j < rowsQ; j++)
			{
				num += q[i * rowsQ + j].Magnitude * q[i * rowsQ + j].Magnitude;
			}
			num = (float)Math.Sqrt(num);
			if (num == 0f)
			{
				throw new ArgumentException(Resources.ArgumentMatrixNotRankDeficient);
			}
			ref MathNet.Numerics.Complex32 reference = ref r[i * columnsQ + i];
			reference = num;
			for (int k = 0; k < rowsQ; k++)
			{
				q[i * rowsQ + k] /= num;
			}
			for (int l = i + 1; l < columnsQ; l++)
			{
				int num2 = i;
				int num3 = l;
				MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
				for (int m = 0; m < rowsQ; m++)
				{
					zero += q[num2 * rowsQ + m].Conjugate() * q[num3 * rowsQ + m];
				}
				r[l * columnsQ + i] = zero;
				for (int n = 0; n < rowsQ; n++)
				{
					MathNet.Numerics.Complex32 complex = q[l * rowsQ + n] - q[i * rowsQ + n] * zero;
					q[l * rowsQ + n] = complex;
				}
			}
		}
	}

	public override void Solve(Matrix<MathNet.Numerics.Complex32> input, Matrix<MathNet.Numerics.Complex32> result)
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
		if (!(input is DenseMatrix denseMatrix))
		{
			throw new NotSupportedException("Can only do GramSchmidt factorization for dense matrices at the moment.");
		}
		if (!(result is DenseMatrix denseMatrix2))
		{
			throw new NotSupportedException("Can only do GramSchmidt factorization for dense matrices at the moment.");
		}
		_provider.QRSolveFactored(((DenseMatrix)MatrixQ).Data, ((DenseMatrix)MatrixR).Data, MatrixQ.RowCount, MatrixQ.ColumnCount, null, denseMatrix.Data, input.ColumnCount, denseMatrix2.Data);
	}

	public override void Solve(Vector<MathNet.Numerics.Complex32> input, Vector<MathNet.Numerics.Complex32> result)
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
		if (!(input is DenseVector denseVector))
		{
			throw new NotSupportedException("Can only do GramSchmidt factorization for dense vectors at the moment.");
		}
		if (!(result is DenseVector denseVector2))
		{
			throw new NotSupportedException("Can only do GramSchmidt factorization for dense vectors at the moment.");
		}
		_provider.QRSolveFactored(((DenseMatrix)MatrixQ).Data, ((DenseMatrix)MatrixR).Data, MatrixQ.RowCount, MatrixQ.ColumnCount, null, denseVector.Data, 1, denseVector2.Data);
	}
}
