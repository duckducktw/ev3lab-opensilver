using System;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Single;

[Serializable]
public abstract class Matrix : Matrix<float>
{
	protected Matrix(int rows, int columns)
		: base(rows, columns)
	{
	}

	protected Matrix(int order)
		: base(order)
	{
	}

	public override float L1Norm()
	{
		float num = 0f;
		for (int i = 0; i < ColumnCount; i++)
		{
			float num2 = 0f;
			for (int j = 0; j < RowCount; j++)
			{
				num2 += Math.Abs(At(j, i));
			}
			num = Math.Max(num, num2);
		}
		return num;
	}

	public override Matrix<float> ConjugateTranspose()
	{
		return Transpose();
	}

	public override float FrobeniusNorm()
	{
		Matrix<float> matrix = Transpose();
		Matrix<float> matrix2 = this * matrix;
		float num = 0f;
		for (int i = 0; i < RowCount; i++)
		{
			num += Math.Abs(matrix2.At(i, i));
		}
		return Convert.ToSingle(Math.Sqrt(num));
	}

	public override float InfinityNorm()
	{
		float num = 0f;
		for (int i = 0; i < RowCount; i++)
		{
			float num2 = 0f;
			for (int j = 0; j < ColumnCount; j++)
			{
				num2 += Math.Abs(At(i, j));
			}
			num = Math.Max(num, num2);
		}
		return num;
	}

	protected override void DoAdd(Matrix<float> other, Matrix<float> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) + other.At(i, j));
			}
		}
	}

	protected override void DoSubtract(Matrix<float> other, Matrix<float> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) - other.At(i, j));
			}
		}
	}

	protected override void DoMultiply(float scalar, Matrix<float> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) * scalar);
			}
		}
	}

	protected override void DoMultiply(Vector<float> rightSide, Vector<float> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			float num = 0f;
			for (int j = 0; j != ColumnCount; j++)
			{
				num += At(i, j) * rightSide[j];
			}
			result[i] = num;
		}
	}

	protected override void DoLeftMultiply(Vector<float> leftSide, Vector<float> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			float num = 0f;
			for (int j = 0; j != leftSide.Count; j++)
			{
				num += leftSide[j] * At(j, i);
			}
			result[i] = num;
		}
	}

	protected override void DoMultiply(Matrix<float> other, Matrix<float> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j != other.ColumnCount; j++)
			{
				float num = 0f;
				for (int k = 0; k < ColumnCount; k++)
				{
					num += At(i, k) * other.At(k, j);
				}
				result.At(i, j, num);
			}
		}
	}

	protected override void DoDivide(float scalar, Matrix<float> result)
	{
		DoMultiply(1f / scalar, result);
	}

	protected override void DoTransposeAndMultiply(Matrix<float> other, Matrix<float> result)
	{
		for (int i = 0; i < other.RowCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				float num = 0f;
				for (int k = 0; k < ColumnCount; k++)
				{
					num += At(j, k) * other.At(i, k);
				}
				result.At(j, i, num);
			}
		}
	}

	protected override void DoTransposeThisAndMultiply(Matrix<float> other, Matrix<float> result)
	{
		for (int i = 0; i < other.ColumnCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				float num = 0f;
				for (int k = 0; k < RowCount; k++)
				{
					num += At(k, j) * other.At(k, i);
				}
				result.At(j, i, num);
			}
		}
	}

	protected override void DoTransposeThisAndMultiply(Vector<float> rightSide, Vector<float> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			float num = 0f;
			for (int j = 0; j != RowCount; j++)
			{
				num += At(j, i) * rightSide[j];
			}
			result[i] = num;
		}
	}

	protected override void DoModulus(float divisor, Matrix<float> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) % divisor);
			}
		}
	}

	protected override void DoNegate(Matrix<float> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j != ColumnCount; j++)
			{
				result[i, j] = 0f - At(i, j);
			}
		}
	}

	protected override void DoPointwiseMultiply(Matrix<float> other, Matrix<float> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				result.At(j, i, At(j, i) * other.At(j, i));
			}
		}
	}

	protected override void DoPointwiseDivide(Matrix<float> other, Matrix<float> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				result.At(j, i, At(j, i) / other.At(j, i));
			}
		}
	}

	public override float Trace()
	{
		if (RowCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		float num = 0f;
		for (int i = 0; i < RowCount; i++)
		{
			num += At(i, i);
		}
		return num;
	}

	protected override void DoRandom(Matrix<float> matrix, IContinuousDistribution distribution)
	{
		for (int i = 0; i < matrix.RowCount; i++)
		{
			for (int j = 0; j < matrix.ColumnCount; j++)
			{
				matrix.At(i, j, Convert.ToSingle(distribution.Sample()));
			}
		}
	}

	protected override void DoRandom(Matrix<float> matrix, IDiscreteDistribution distribution)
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
