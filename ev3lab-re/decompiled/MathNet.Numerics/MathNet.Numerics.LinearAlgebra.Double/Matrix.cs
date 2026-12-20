using System;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Double;

[Serializable]
public abstract class Matrix : Matrix<double>
{
	protected Matrix(int rows, int columns)
		: base(rows, columns)
	{
	}

	protected Matrix(int order)
		: base(order)
	{
	}

	public override double L1Norm()
	{
		double num = 0.0;
		for (int i = 0; i < ColumnCount; i++)
		{
			double num2 = 0.0;
			for (int j = 0; j < RowCount; j++)
			{
				num2 += Math.Abs(At(j, i));
			}
			num = Math.Max(num, num2);
		}
		return num;
	}

	public override Matrix<double> ConjugateTranspose()
	{
		return Transpose();
	}

	public override double FrobeniusNorm()
	{
		Matrix<double> matrix = Transpose();
		Matrix<double> matrix2 = this * matrix;
		double num = 0.0;
		for (int i = 0; i < RowCount; i++)
		{
			num += Math.Abs(matrix2.At(i, i));
		}
		return Math.Sqrt(num);
	}

	public override double InfinityNorm()
	{
		double num = 0.0;
		for (int i = 0; i < RowCount; i++)
		{
			double num2 = 0.0;
			for (int j = 0; j < ColumnCount; j++)
			{
				num2 += Math.Abs(At(i, j));
			}
			num = Math.Max(num, num2);
		}
		return num;
	}

	protected override void DoAdd(Matrix<double> other, Matrix<double> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) + other.At(i, j));
			}
		}
	}

	protected override void DoSubtract(Matrix<double> other, Matrix<double> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) - other.At(i, j));
			}
		}
	}

	protected override void DoMultiply(double scalar, Matrix<double> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) * scalar);
			}
		}
	}

	protected override void DoMultiply(Vector<double> rightSide, Vector<double> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			double num = 0.0;
			for (int j = 0; j != ColumnCount; j++)
			{
				num += At(i, j) * rightSide[j];
			}
			result[i] = num;
		}
	}

	protected override void DoDivide(double scalar, Matrix<double> result)
	{
		DoMultiply(1.0 / scalar, result);
	}

	protected override void DoLeftMultiply(Vector<double> leftSide, Vector<double> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			double num = 0.0;
			for (int j = 0; j != leftSide.Count; j++)
			{
				num += leftSide[j] * At(j, i);
			}
			result[i] = num;
		}
	}

	protected override void DoMultiply(Matrix<double> other, Matrix<double> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j != other.ColumnCount; j++)
			{
				double num = 0.0;
				for (int k = 0; k < ColumnCount; k++)
				{
					num += At(i, k) * other.At(k, j);
				}
				result.At(i, j, num);
			}
		}
	}

	protected override void DoTransposeAndMultiply(Matrix<double> other, Matrix<double> result)
	{
		for (int i = 0; i < other.RowCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				double num = 0.0;
				for (int k = 0; k < ColumnCount; k++)
				{
					num += At(j, k) * other.At(i, k);
				}
				result.At(j, i, num);
			}
		}
	}

	protected override void DoTransposeThisAndMultiply(Matrix<double> other, Matrix<double> result)
	{
		for (int i = 0; i < other.ColumnCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				double num = 0.0;
				for (int k = 0; k < RowCount; k++)
				{
					num += At(k, j) * other.At(k, i);
				}
				result.At(j, i, num);
			}
		}
	}

	protected override void DoTransposeThisAndMultiply(Vector<double> rightSide, Vector<double> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			double num = 0.0;
			for (int j = 0; j != RowCount; j++)
			{
				num += At(j, i) * rightSide[j];
			}
			result[i] = num;
		}
	}

	protected override void DoNegate(Matrix<double> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j != ColumnCount; j++)
			{
				result[i, j] = 0.0 - At(i, j);
			}
		}
	}

	protected override void DoPointwiseMultiply(Matrix<double> other, Matrix<double> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				result.At(j, i, At(j, i) * other.At(j, i));
			}
		}
	}

	protected override void DoPointwiseDivide(Matrix<double> other, Matrix<double> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				result.At(j, i, At(j, i) / other.At(j, i));
			}
		}
	}

	protected override void DoModulus(double divisor, Matrix<double> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) % divisor);
			}
		}
	}

	public override double Trace()
	{
		if (RowCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		double num = 0.0;
		for (int i = 0; i < RowCount; i++)
		{
			num += At(i, i);
		}
		return num;
	}

	protected override void DoRandom(Matrix<double> matrix, IContinuousDistribution distribution)
	{
		for (int i = 0; i < matrix.RowCount; i++)
		{
			for (int j = 0; j < matrix.ColumnCount; j++)
			{
				matrix.At(i, j, distribution.Sample());
			}
		}
	}

	protected override void DoRandom(Matrix<double> matrix, IDiscreteDistribution distribution)
	{
		for (int i = 0; i < matrix.RowCount; i++)
		{
			for (int j = 0; j < matrix.ColumnCount; j++)
			{
				matrix.At(i, j, distribution.Sample());
			}
		}
	}
}
