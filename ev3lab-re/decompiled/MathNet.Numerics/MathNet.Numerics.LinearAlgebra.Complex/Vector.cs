using System;
using System.Numerics;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Complex;

[Serializable]
public abstract class Vector : MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex>
{
	protected Vector(int size)
		: base(size)
	{
	}

	protected override void DoAdd(System.Numerics.Complex scalar, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) + scalar);
		}
	}

	protected override void DoAdd(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> other, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) + other.At(i));
		}
	}

	protected override void DoSubtract(System.Numerics.Complex scalar, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		DoAdd(-scalar, result);
	}

	protected override void DoSubtract(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> other, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) - other.At(i));
		}
	}

	protected override void DoMultiply(System.Numerics.Complex scalar, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) * scalar);
		}
	}

	protected override void DoDivide(System.Numerics.Complex scalar, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		DoMultiply(1 / scalar, result);
	}

	protected override void DoPointwiseMultiply(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> other, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) * other.At(i));
		}
	}

	protected override void DoPointwiseDivide(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> other, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) / other.At(i));
		}
	}

	protected override System.Numerics.Complex DoDotProduct(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> other)
	{
		System.Numerics.Complex zero = System.Numerics.Complex.Zero;
		for (int i = 0; i < Count; i++)
		{
			zero += At(i) * other.At(i);
		}
		return zero;
	}

	protected override void DoModulus(System.Numerics.Complex divisor, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		throw new NotImplementedException();
	}

	public override System.Numerics.Complex AbsoluteMinimum()
	{
		return At(AbsoluteMinimumIndex()).Magnitude;
	}

	public override int AbsoluteMinimumIndex()
	{
		int num = 0;
		double num2 = At(num).Magnitude;
		for (int i = 1; i < Count; i++)
		{
			double magnitude = At(i).Magnitude;
			if (magnitude < num2)
			{
				num = i;
				num2 = magnitude;
			}
		}
		return num;
	}

	public override System.Numerics.Complex AbsoluteMaximum()
	{
		return At(AbsoluteMaximumIndex()).Magnitude;
	}

	public override int AbsoluteMaximumIndex()
	{
		int num = 0;
		double num2 = At(num).Magnitude;
		for (int i = 1; i < Count; i++)
		{
			double magnitude = At(i).Magnitude;
			if (magnitude > num2)
			{
				num = i;
				num2 = magnitude;
			}
		}
		return num;
	}

	public override System.Numerics.Complex Sum()
	{
		System.Numerics.Complex zero = System.Numerics.Complex.Zero;
		for (int i = 0; i < Count; i++)
		{
			zero += At(i);
		}
		return zero;
	}

	public override System.Numerics.Complex SumMagnitudes()
	{
		System.Numerics.Complex zero = System.Numerics.Complex.Zero;
		for (int i = 0; i < Count; i++)
		{
			zero += (System.Numerics.Complex)At(i).Magnitude;
		}
		return zero;
	}

	public override System.Numerics.Complex Norm(double p)
	{
		if (p < 0.0)
		{
			throw new ArgumentOutOfRangeException("p");
		}
		if (double.IsPositiveInfinity(p))
		{
			return CommonParallel.Select(0, Count, (int index, double localData) => Math.Max(localData, At(index).Magnitude), Math.Max);
		}
		double num = 0.0;
		for (int num2 = 0; num2 < Count; num2++)
		{
			num += Math.Pow(At(num2).Magnitude, p);
		}
		return Math.Pow(num, 1.0 / p);
	}

	protected override void DoConjugate(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> target)
	{
		for (int i = 0; i < Count; i++)
		{
			target.At(i, At(i).Conjugate());
		}
	}

	public override MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> Negate()
	{
		MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> vector = CreateVector(Count);
		for (int i = 0; i < Count; i++)
		{
			vector.At(i, -At(i));
		}
		return vector;
	}

	public override MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> Random(int length, IContinuousDistribution randomDistribution)
	{
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> vector = CreateVector(length);
		for (int i = 0; i < length; i++)
		{
			vector.At(i, new System.Numerics.Complex(randomDistribution.Sample(), randomDistribution.Sample()));
		}
		return vector;
	}

	public override MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> Random(int length, IDiscreteDistribution randomDistribution)
	{
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> vector = CreateVector(length);
		for (int i = 0; i < length; i++)
		{
			vector.At(i, new System.Numerics.Complex(randomDistribution.Sample(), randomDistribution.Sample()));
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

	public override MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> Normalize(double p)
	{
		if (p < 0.0)
		{
			throw new ArgumentOutOfRangeException("p");
		}
		System.Numerics.Complex complex = Norm(p);
		MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> vector = Clone();
		if (complex.Real == 0.0)
		{
			return vector;
		}
		vector.Multiply(1.0 / complex, vector);
		return vector;
	}
}
