using System;
using MathNet.Numerics.Algorithms.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Double.Factorization;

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

	private static void Factorize(double[] q, int rowsQ, int columnsQ, double[] r)
	{
		for (int i = 0; i < columnsQ; i++)
		{
			double num = 0.0;
			for (int j = 0; j < rowsQ; j++)
			{
				num += q[i * rowsQ + j] * q[i * rowsQ + j];
			}
			num = Math.Sqrt(num);
			if (num == 0.0)
			{
				throw new ArgumentException(Resources.ArgumentMatrixNotRankDeficient);
			}
			r[i * columnsQ + i] = num;
			for (int k = 0; k < rowsQ; k++)
			{
				q[i * rowsQ + k] /= num;
			}
			for (int l = i + 1; l < columnsQ; l++)
			{
				int num2 = i;
				int num3 = l;
				double num4 = 0.0;
				for (int m = 0; m < rowsQ; m++)
				{
					num4 += q[num2 * rowsQ + m] * q[num3 * rowsQ + m];
				}
				r[l * columnsQ + i] = num4;
				for (int n = 0; n < rowsQ; n++)
				{
					double num5 = q[l * rowsQ + n] - q[i * rowsQ + n] * num4;
					q[l * rowsQ + n] = num5;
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
		if (!(input is DenseMatrix denseMatrix))
		{
			throw new NotSupportedException("Can only do GramSchmidt factorization for dense matrices at the moment.");
		}
		if (!(result is DenseMatrix denseMatrix2))
		{
			throw new NotSupportedException("Can only do GramSchmidt factorization for dense matrices at the moment.");
		}
		_provider.QRSolveFactored(((DenseMatrix)MatrixQ).Data, ((DenseMatrix)MatrixR).Data, MatrixR.RowCount, MatrixR.ColumnCount, null, denseMatrix.Data, input.ColumnCount, denseMatrix2.Data);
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
