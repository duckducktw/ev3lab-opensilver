using System;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Single;

[Serializable]
public abstract class Vector : Vector<float>
{
	protected Vector(int size)
		: base(size)
	{
	}

	protected override void DoAdd(float scalar, Vector<float> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) + scalar);
		}
	}

	protected override void DoAdd(Vector<float> other, Vector<float> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) + other.At(i));
		}
	}

	protected override void DoSubtract(float scalar, Vector<float> result)
	{
		DoAdd(0f - scalar, result);
	}

	protected override void DoSubtract(Vector<float> other, Vector<float> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) - other.At(i));
		}
	}

	protected override void DoMultiply(float scalar, Vector<float> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) * scalar);
		}
	}

	protected override void DoDivide(float scalar, Vector<float> result)
	{
		DoMultiply(1f / scalar, result);
	}

	protected override void DoPointwiseMultiply(Vector<float> other, Vector<float> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) * other.At(i));
		}
	}

	protected override void DoPointwiseDivide(Vector<float> other, Vector<float> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) / other.At(i));
		}
	}

	protected override float DoDotProduct(Vector<float> other)
	{
		float num = 0f;
		for (int i = 0; i < Count; i++)
		{
			num += At(i) * other.At(i);
		}
		return num;
	}

	protected override void DoModulus(float divisor, Vector<float> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) % divisor);
		}
	}

	public override float AbsoluteMinimum()
	{
		return Math.Abs(At(AbsoluteMinimumIndex()));
	}

	public override int AbsoluteMinimumIndex()
	{
		int num = 0;
		float num2 = Math.Abs(At(num));
		for (int i = 1; i < Count; i++)
		{
			float num3 = Math.Abs(At(i));
			if (num3 < num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return num;
	}

	public override float AbsoluteMaximum()
	{
		return Math.Abs(At(AbsoluteMaximumIndex()));
	}

	public override int AbsoluteMaximumIndex()
	{
		int num = 0;
		float num2 = Math.Abs(At(num));
		for (int i = 1; i < Count; i++)
		{
			float num3 = Math.Abs(At(i));
			if (num3 > num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return num;
	}

	public override float Sum()
	{
		float num = 0f;
		for (int i = 0; i < Count; i++)
		{
			num += At(i);
		}
		return num;
	}

	public override float SumMagnitudes()
	{
		float num = 0f;
		for (int i = 0; i < Count; i++)
		{
			num += Math.Abs(At(i));
		}
		return num;
	}

	public override float Norm(double p)
	{
		if (p < 0.0)
		{
			throw new ArgumentOutOfRangeException("p");
		}
		if (float.IsPositiveInfinity((float)p))
		{
			return CommonParallel.Select(0, Count, (int index, float localData) => Math.Max(localData, Math.Abs(At(index))), Common.Max);
		}
		double num = 0.0;
		for (int num2 = 0; num2 < Count; num2++)
		{
			num += Math.Pow(Math.Abs(At(num2)), p);
		}
		return (float)Math.Pow(num, 1.0 / p);
	}

	protected override void DoConjugate(Vector<float> target)
	{
		if (!object.ReferenceEquals(this, target))
		{
			CopyTo(target);
		}
	}

	public override Vector<float> Negate()
	{
		Vector<float> vector = CreateVector(Count);
		for (int i = 0; i < Count; i++)
		{
			vector.At(i, 0f - At(i));
		}
		return vector;
	}

	public override int MaximumIndex()
	{
		int num = 0;
		float num2 = At(num);
		for (int i = 1; i < Count; i++)
		{
			float num3 = At(i);
			if (num3 > num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return num;
	}

	public override int MinimumIndex()
	{
		int num = 0;
		float num2 = At(num);
		for (int i = 1; i < Count; i++)
		{
			float num3 = At(i);
			if (num3 < num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return num;
	}

	public override Vector<float> Normalize(double p)
	{
		if (p < 0.0)
		{
			throw new ArgumentOutOfRangeException("p");
		}
		float num = Norm(p);
		Vector<float> vector = Clone();
		if ((double)num == 0.0)
		{
			return vector;
		}
		vector.Multiply(1f / num, vector);
		return vector;
	}

	public override Vector<float> Random(int length, IContinuousDistribution randomDistribution)
	{
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		Vector<float> vector = CreateVector(length);
		for (int i = 0; i < Count; i++)
		{
			vector.At(i, Convert.ToSingle(randomDistribution.Sample()));
		}
		return vector;
	}

	public override Vector<float> Random(int length, IDiscreteDistribution randomDistribution)
	{
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		Vector<float> vector = CreateVector(length);
		for (int i = 0; i < Count; i++)
		{
			vector.At(i, Convert.ToSingle(randomDistribution.Sample()));
		}
		return vector;
	}
}
