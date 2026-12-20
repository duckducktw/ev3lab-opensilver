using System;
using System.Numerics;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex;

[Serializable]
public abstract class Matrix : Matrix<System.Numerics.Complex>
{
	protected Matrix(int rows, int columns)
		: base(rows, columns)
	{
	}

	protected Matrix(int order)
		: base(order)
	{
	}

	public override System.Numerics.Complex L1Norm()
	{
		double num = 0.0;
		for (int i = 0; i < ColumnCount; i++)
		{
			double num2 = 0.0;
			for (int j = 0; j < RowCount; j++)
			{
				num2 += At(j, i).Magnitude;
			}
			num = Math.Max(num, num2);
		}
		return num;
	}

	public override Matrix<System.Numerics.Complex> ConjugateTranspose()
	{
		Matrix<System.Numerics.Complex> matrix = CreateMatrix(ColumnCount, RowCount);
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				matrix.At(i, j, At(j, i).Conjugate());
			}
		}
		return matrix;
	}

	public override System.Numerics.Complex FrobeniusNorm()
	{
		Matrix<System.Numerics.Complex> matrix = Transpose();
		Matrix<System.Numerics.Complex> matrix2 = this * matrix;
		double num = 0.0;
		for (int i = 0; i < RowCount; i++)
		{
			num += matrix2.At(i, i).Magnitude;
		}
		num = Math.Sqrt(num);
		return num;
	}

	public override System.Numerics.Complex InfinityNorm()
	{
		double num = 0.0;
		for (int i = 0; i < RowCount; i++)
		{
			double num2 = 0.0;
			for (int j = 0; j < ColumnCount; j++)
			{
				num2 += At(i, j).Magnitude;
			}
			num = Math.Max(num, num2);
		}
		return num;
	}

	protected override void DoAdd(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) + other.At(i, j));
			}
		}
	}

	protected override void DoSubtract(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) - other.At(i, j));
			}
		}
	}

	protected override void DoMultiply(System.Numerics.Complex scalar, Matrix<System.Numerics.Complex> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j) * scalar);
			}
		}
	}

	protected override void DoMultiply(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> rightSide, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			System.Numerics.Complex zero = System.Numerics.Complex.Zero;
			for (int j = 0; j != ColumnCount; j++)
			{
				zero += At(i, j) * rightSide[j];
			}
			result[i] = zero;
		}
	}

	protected override void DoLeftMultiply(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> leftSide, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			System.Numerics.Complex zero = System.Numerics.Complex.Zero;
			for (int j = 0; j != leftSide.Count; j++)
			{
				zero += leftSide[j] * At(j, i);
			}
			result[i] = zero;
		}
	}

	protected override void DoMultiply(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j != other.ColumnCount; j++)
			{
				System.Numerics.Complex zero = System.Numerics.Complex.Zero;
				for (int k = 0; k < ColumnCount; k++)
				{
					zero += At(i, k) * other.At(k, j);
				}
				result.At(i, j, zero);
			}
		}
	}

	protected override void DoDivide(System.Numerics.Complex scalar, Matrix<System.Numerics.Complex> result)
	{
		DoMultiply(1.0 / scalar, result);
	}

	protected override void DoTransposeAndMultiply(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
	{
		for (int i = 0; i < other.RowCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				System.Numerics.Complex zero = System.Numerics.Complex.Zero;
				for (int k = 0; k < ColumnCount; k++)
				{
					zero += At(j, k) * other.At(i, k);
				}
				result.At(j, i, zero);
			}
		}
	}

	protected override void DoTransposeThisAndMultiply(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
	{
		for (int i = 0; i < other.ColumnCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				System.Numerics.Complex zero = System.Numerics.Complex.Zero;
				for (int k = 0; k < RowCount; k++)
				{
					zero += At(k, j) * other.At(k, i);
				}
				result.At(j, i, zero);
			}
		}
	}

	protected override void DoTransposeThisAndMultiply(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> rightSide, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			System.Numerics.Complex zero = System.Numerics.Complex.Zero;
			for (int j = 0; j != RowCount; j++)
			{
				zero += At(j, i) * rightSide[j];
			}
			result[i] = zero;
		}
	}

	protected override void DoNegate(Matrix<System.Numerics.Complex> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j != ColumnCount; j++)
			{
				result[i, j] = -At(i, j);
			}
		}
	}

	protected override void DoPointwiseMultiply(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				result.At(j, i, At(j, i) * other.At(j, i));
			}
		}
	}

	protected override void DoPointwiseDivide(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				result.At(j, i, At(j, i) / other.At(j, i));
			}
		}
	}

	protected override void DoModulus(System.Numerics.Complex divisor, Matrix<System.Numerics.Complex> result)
	{
		throw new NotImplementedException();
	}

	public override System.Numerics.Complex Trace()
	{
		if (RowCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		System.Numerics.Complex zero = System.Numerics.Complex.Zero;
		for (int i = 0; i < RowCount; i++)
		{
			zero += At(i, i);
		}
		return zero;
	}

	protected override void DoRandom(Matrix<System.Numerics.Complex> matrix, IContinuousDistribution distribution)
	{
		for (int i = 0; i < matrix.RowCount; i++)
		{
			for (int j = 0; j < matrix.ColumnCount; j++)
			{
				matrix.At(i, j, distribution.Sample());
			}
		}
	}

	protected override void DoRandom(Matrix<System.Numerics.Complex> matrix, IDiscreteDistribution distribution)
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
