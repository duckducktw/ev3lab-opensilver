using System;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32;

[Serializable]
public abstract class Matrix : Matrix<MathNet.Numerics.Complex32>
{
	protected Matrix(int rows, int columns)
		: base(rows, columns)
	{
	}

	protected Matrix(int order)
		: base(order)
	{
	}

	public override MathNet.Numerics.Complex32 L1Norm()
	{
		float num = 0f;
		for (int i = 0; i < ColumnCount; i++)
		{
			float num2 = 0f;
			for (int j = 0; j < RowCount; j++)
			{
				num2 += At(j, i).Magnitude;
			}
			num = Math.Max(num, num2);
		}
		return num;
	}

	public override Matrix<MathNet.Numerics.Complex32> ConjugateTranspose()
	{
		Matrix<MathNet.Numerics.Complex32> matrix = CreateMatrix(ColumnCount, RowCount);
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				matrix.At(i, j, At(j, i).Conjugate());
			}
		}
		return matrix;
	}

	public override MathNet.Numerics.Complex32 FrobeniusNorm()
	{
		Matrix<MathNet.Numerics.Complex32> matrix = Transpose();
		Matrix<MathNet.Numerics.Complex32> matrix2 = this * matrix;
		float num = 0f;
		for (int i = 0; i < RowCount; i++)
		{
			num += matrix2.At(i, i).Magnitude;
		}
		num = Convert.ToSingle(Math.Sqrt(num));
		return num;
	}

	public override MathNet.Numerics.Complex32 InfinityNorm()
	{
		float num = 0f;
		for (int i = 0; i < RowCount; i++)
		{
			float num2 = 0f;
			for (int j = 0; j < ColumnCount; j++)
			{
				num2 += At(i, j).Magnitude;
			}
			num = Math.Max(num, num2);
		}
		return num;
	}

	protected override void DoAdd(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) + other.At(i, j));
			}
		}
	}

	protected override void DoSubtract(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) - other.At(i, j));
			}
		}
	}

	protected override void DoMultiply(MathNet.Numerics.Complex32 scalar, Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) * scalar);
			}
		}
	}

	protected override void DoMultiply(Vector<MathNet.Numerics.Complex32> rightSide, Vector<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
			for (int j = 0; j != ColumnCount; j++)
			{
				zero += At(i, j) * rightSide[j];
			}
			result[i] = zero;
		}
	}

	protected override void DoDivide(MathNet.Numerics.Complex32 scalar, Matrix<MathNet.Numerics.Complex32> result)
	{
		DoMultiply(1f / scalar, result);
	}

	protected override void DoLeftMultiply(Vector<MathNet.Numerics.Complex32> leftSide, Vector<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
			for (int j = 0; j != leftSide.Count; j++)
			{
				zero += leftSide[j] * At(j, i);
			}
			result[i] = zero;
		}
	}

	protected override void DoMultiply(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j != other.ColumnCount; j++)
			{
				MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
				for (int k = 0; k < ColumnCount; k++)
				{
					zero += At(i, k) * other.At(k, j);
				}
				result.At(i, j, zero);
			}
		}
	}

	protected override void DoTransposeAndMultiply(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < other.RowCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
				for (int k = 0; k < ColumnCount; k++)
				{
					zero += At(j, k) * other.At(i, k);
				}
				result.At(j, i, zero);
			}
		}
	}

	protected override void DoTransposeThisAndMultiply(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < other.ColumnCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
				for (int k = 0; k < RowCount; k++)
				{
					zero += At(k, j) * other.At(k, i);
				}
				result.At(j, i, zero);
			}
		}
	}

	protected override void DoTransposeThisAndMultiply(Vector<MathNet.Numerics.Complex32> rightSide, Vector<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
			for (int j = 0; j != RowCount; j++)
			{
				zero += At(j, i) * rightSide[j];
			}
			result[i] = zero;
		}
	}

	protected override void DoNegate(Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j != ColumnCount; j++)
			{
				result[i, j] = -At(i, j);
			}
		}
	}

	protected override void DoPointwiseMultiply(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				result.At(j, i, At(j, i) * other.At(j, i));
			}
		}
	}

	protected override void DoPointwiseDivide(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				result.At(j, i, At(j, i) / other.At(j, i));
			}
		}
	}

	protected override void DoModulus(MathNet.Numerics.Complex32 divisor, Matrix<MathNet.Numerics.Complex32> result)
	{
		throw new NotImplementedException();
	}

	public override MathNet.Numerics.Complex32 Trace()
	{
		if (RowCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
		for (int i = 0; i < RowCount; i++)
		{
			zero += At(i, i);
		}
		return zero;
	}

	protected override void DoRandom(Matrix<MathNet.Numerics.Complex32> matrix, IContinuousDistribution distribution)
	{
		for (int i = 0; i < matrix.RowCount; i++)
		{
			for (int j = 0; j < matrix.ColumnCount; j++)
			{
				matrix.At(i, j, Convert.ToSingle(distribution.Sample()));
			}
		}
	}

	protected override void DoRandom(Matrix<MathNet.Numerics.Complex32> matrix, IDiscreteDistribution distribution)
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
