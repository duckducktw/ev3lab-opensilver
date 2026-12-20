using System;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Complex32;

[Serializable]
public abstract class Vector : Vector<MathNet.Numerics.Complex32>
{
	protected Vector(int size)
		: base(size)
	{
	}

	protected override void DoAdd(MathNet.Numerics.Complex32 scalar, Vector<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) + scalar);
		}
	}

	protected override void DoAdd(Vector<MathNet.Numerics.Complex32> other, Vector<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) + other.At(i));
		}
	}

	protected override void DoSubtract(MathNet.Numerics.Complex32 scalar, Vector<MathNet.Numerics.Complex32> result)
	{
		DoAdd(-scalar, result);
	}

	protected override void DoSubtract(Vector<MathNet.Numerics.Complex32> other, Vector<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) - other.At(i));
		}
	}

	protected override void DoMultiply(MathNet.Numerics.Complex32 scalar, Vector<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) * scalar);
		}
	}

	protected override void DoDivide(MathNet.Numerics.Complex32 scalar, Vector<MathNet.Numerics.Complex32> result)
	{
		DoMultiply(1f / scalar, result);
	}

	protected override void DoPointwiseMultiply(Vector<MathNet.Numerics.Complex32> other, Vector<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) * other.At(i));
		}
	}

	protected override void DoPointwiseDivide(Vector<MathNet.Numerics.Complex32> other, Vector<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) / other.At(i));
		}
	}

	protected override MathNet.Numerics.Complex32 DoDotProduct(Vector<MathNet.Numerics.Complex32> other)
	{
		MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
		for (int i = 0; i < Count; i++)
		{
			zero += At(i) * other.At(i);
		}
		return zero;
	}

	protected override void DoModulus(MathNet.Numerics.Complex32 divisor, Vector<MathNet.Numerics.Complex32> result)
	{
		throw new NotImplementedException();
	}

	public override MathNet.Numerics.Complex32 AbsoluteMinimum()
	{
		return At(AbsoluteMinimumIndex()).Magnitude;
	}

	public override int AbsoluteMinimumIndex()
	{
		int num = 0;
		float num2 = At(num).Magnitude;
		for (int i = 1; i < Count; i++)
		{
			float magnitude = At(i).Magnitude;
			if (magnitude < num2)
			{
				num = i;
				num2 = magnitude;
			}
		}
		return num;
	}

	public override MathNet.Numerics.Complex32 AbsoluteMaximum()
	{
		return At(AbsoluteMaximumIndex()).Magnitude;
	}

	public override int AbsoluteMaximumIndex()
	{
		int num = 0;
		float num2 = At(num).Magnitude;
		for (int i = 1; i < Count; i++)
		{
			float magnitude = At(i).Magnitude;
			if (magnitude > num2)
			{
				num = i;
				num2 = magnitude;
			}
		}
		return num;
	}

	public override MathNet.Numerics.Complex32 Sum()
	{
		MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
		for (int i = 0; i < Count; i++)
		{
			zero += At(i);
		}
		return zero;
	}

	public override MathNet.Numerics.Complex32 SumMagnitudes()
	{
		MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
		for (int i = 0; i < Count; i++)
		{
			zero += At(i).Magnitude;
		}
		return zero;
	}

	public override MathNet.Numerics.Complex32 Norm(double p)
	{
		if (p < 0.0)
		{
			throw new ArgumentOutOfRangeException("p");
		}
		if (double.IsPositiveInfinity(p))
		{
			return CommonParallel.Select(0, Count, (int index, float localData) => Math.Max(localData, At(index).Magnitude), Common.Max);
		}
		double num = 0.0;
		for (int num2 = 0; num2 < Count; num2++)
		{
			num += Math.Pow(At(num2).Magnitude, p);
		}
		return (float)Math.Pow(num, 1.0 / p);
	}

	protected override void DoConjugate(Vector<MathNet.Numerics.Complex32> target)
	{
		for (int i = 0; i < Count; i++)
		{
			target.At(i, At(i).Conjugate());
		}
	}

	public override Vector<MathNet.Numerics.Complex32> Negate()
	{
		Vector<MathNet.Numerics.Complex32> vector = CreateVector(Count);
		for (int i = 0; i < Count; i++)
		{
			vector.At(i, -At(i));
		}
		return vector;
	}

	public override int MaximumIndex()
	{
		throw new NotSupportedException();
	}

	public override int MinimumIndex()
	{
		throw new NotSupportedException();
	}

	public override Vector<MathNet.Numerics.Complex32> Normalize(double p)
	{
		if (p < 0.0)
		{
			throw new ArgumentOutOfRangeException("p");
		}
		MathNet.Numerics.Complex32 complex = Norm(p);
		Vector<MathNet.Numerics.Complex32> vector = Clone();
		if (complex.Real == 0f)
		{
			return vector;
		}
		vector.Multiply(1f / complex, vector);
		return vector;
	}

	public override Vector<MathNet.Numerics.Complex32> Random(int length, IContinuousDistribution randomDistribution)
	{
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		Vector<MathNet.Numerics.Complex32> vector = CreateVector(length);
		for (int i = 0; i < length; i++)
		{
			vector.At(i, new MathNet.Numerics.Complex32(Convert.ToSingle(randomDistribution.Sample()), Convert.ToSingle(randomDistribution.Sample())));
		}
		return vector;
	}

	public override Vector<MathNet.Numerics.Complex32> Random(int length, IDiscreteDistribution randomDistribution)
	{
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		Vector<MathNet.Numerics.Complex32> vector = CreateVector(length);
		for (int i = 0; i < length; i++)
		{
			vector.At(i, new MathNet.Numerics.Complex32(Convert.ToSingle(randomDistribution.Sample()), Convert.ToSingle(randomDistribution.Sample())));
		}
		return vector;
	}
}
