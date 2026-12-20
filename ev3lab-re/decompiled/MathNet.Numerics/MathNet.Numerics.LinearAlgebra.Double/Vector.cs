using System;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Double;

[Serializable]
public abstract class Vector : Vector<double>
{
	protected Vector(int size)
		: base(size)
	{
	}

	protected override void DoAdd(double scalar, Vector<double> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) + scalar);
		}
	}

	protected override void DoAdd(Vector<double> other, Vector<double> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) + other.At(i));
		}
	}

	protected override void DoSubtract(double scalar, Vector<double> result)
	{
		DoAdd(0.0 - scalar, result);
	}

	protected override void DoSubtract(Vector<double> other, Vector<double> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) - other.At(i));
		}
	}

	protected override void DoMultiply(double scalar, Vector<double> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) * scalar);
		}
	}

	protected override void DoDivide(double scalar, Vector<double> result)
	{
		DoMultiply(1.0 / scalar, result);
	}

	protected override void DoPointwiseMultiply(Vector<double> other, Vector<double> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) * other.At(i));
		}
	}

	protected override void DoPointwiseDivide(Vector<double> other, Vector<double> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) / other.At(i));
		}
	}

	protected override double DoDotProduct(Vector<double> other)
	{
		double num = 0.0;
		for (int i = 0; i < Count; i++)
		{
			num += At(i) * other.At(i);
		}
		return num;
	}

	protected override void DoModulus(double divisor, Vector<double> result)
	{
		for (int i = 0; i < Count; i++)
		{
			result[i] = At(i) % divisor;
		}
	}

	public override double AbsoluteMinimum()
	{
		return Math.Abs(At(AbsoluteMinimumIndex()));
	}

	public override int AbsoluteMinimumIndex()
	{
		int num = 0;
		double num2 = Math.Abs(At(num));
		for (int i = 1; i < Count; i++)
		{
			double num3 = Math.Abs(At(i));
			if (num3 < num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return num;
	}

	public override double AbsoluteMaximum()
	{
		return Math.Abs(At(AbsoluteMaximumIndex()));
	}

	public override int AbsoluteMaximumIndex()
	{
		int num = 0;
		double num2 = Math.Abs(At(num));
		for (int i = 1; i < Count; i++)
		{
			double num3 = Math.Abs(At(i));
			if (num3 > num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return num;
	}

	public override double Sum()
	{
		double num = 0.0;
		for (int i = 0; i < Count; i++)
		{
			num += At(i);
		}
		return num;
	}

	public override double SumMagnitudes()
	{
		double num = 0.0;
		for (int i = 0; i < Count; i++)
		{
			num += Math.Abs(At(i));
		}
		return num;
	}

	public override double Norm(double p)
	{
		if (p < 0.0)
		{
			throw new ArgumentOutOfRangeException("p");
		}
		if (double.IsPositiveInfinity(p))
		{
			return CommonParallel.Select(0, Count, (int index, double localData) => Math.Max(localData, Math.Abs(At(index))), Math.Max);
		}
		double num = 0.0;
		for (int num2 = 0; num2 < Count; num2++)
		{
			num += Math.Pow(Math.Abs(At(num2)), p);
		}
		return Math.Pow(num, 1.0 / p);
	}

	protected override void DoConjugate(Vector<double> target)
	{
		if (!object.ReferenceEquals(this, target))
		{
			CopyTo(target);
		}
	}

	public override Vector<double> Negate()
	{
		Vector<double> vector = CreateVector(Count);
		for (int i = 0; i < Count; i++)
		{
			vector.At(i, 0.0 - At(i));
		}
		return vector;
	}

	public override int MaximumIndex()
	{
		int num = 0;
		double num2 = At(num);
		for (int i = 1; i < Count; i++)
		{
			double num3 = At(i);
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
		double num2 = At(num);
		for (int i = 1; i < Count; i++)
		{
			double num3 = At(i);
			if (num3 < num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return num;
	}

	public override Vector<double> Normalize(double p)
	{
		if (p < 0.0)
		{
			throw new ArgumentOutOfRangeException("p");
		}
		double num = Norm(p);
		Vector<double> vector = Clone();
		if (num == 0.0)
		{
			return vector;
		}
		vector.Multiply(1.0 / num, vector);
		return vector;
	}

	public override Vector<double> Random(int length, IContinuousDistribution randomDistribution)
	{
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		Vector<double> vector = CreateVector(length);
		for (int i = 0; i < Count; i++)
		{
			vector.At(i, randomDistribution.Sample());
		}
		return vector;
	}

	public override Vector<double> Random(int length, IDiscreteDistribution randomDistribution)
	{
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		Vector<double> result = CreateVector(length);
		for (int i = 0; i < Count; i++)
		{
			At(i, randomDistribution.Sample());
		}
		return result;
	}
}
