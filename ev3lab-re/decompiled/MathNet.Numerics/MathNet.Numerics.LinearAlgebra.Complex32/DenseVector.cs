using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.NumberTheory;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Complex32;

[Serializable]
public class DenseVector : Vector
{
	internal MathNet.Numerics.Complex32[] Data { get; private set; }

	public override MathNet.Numerics.Complex32 this[int index]
	{
		get
		{
			return Data[index];
		}
		set
		{
			Data[index] = value;
		}
	}

	public DenseVector(int size)
		: base(size)
	{
		Data = new MathNet.Numerics.Complex32[size];
	}

	public DenseVector(int size, MathNet.Numerics.Complex32 value)
		: this(size)
	{
		for (int i = 0; i < Data.Length; i++)
		{
			Data[i] = value;
		}
	}

	public DenseVector(Vector<MathNet.Numerics.Complex32> other)
		: this(other.Count)
	{
		DenseVector denseVector = this;
		int toExclusive = Data.Length;
		Action<int> body = (int index) =>
		{
			denseVector[index] = other[index];
		};
		CommonParallel.For(0, toExclusive, body);
	}

	public DenseVector(DenseVector other)
		: this(other.Count)
	{
		DenseVector denseVector = this;
		int toExclusive = Data.Length;
		Action<int> body = (int index) =>
		{
			ref MathNet.Numerics.Complex32 reference = ref denseVector.Data[index];
			reference = other.Data[index];
		};
		CommonParallel.For(0, toExclusive, body);
	}

	public DenseVector(MathNet.Numerics.Complex32[] array)
		: base(array.Length)
	{
		Data = array;
	}

	public static implicit operator MathNet.Numerics.Complex32[](DenseVector vector)
	{
		if (vector == null)
		{
			throw new ArgumentNullException();
		}
		return vector.Data;
	}

	public static implicit operator DenseVector(MathNet.Numerics.Complex32[] array)
	{
		if (array == null)
		{
			throw new ArgumentNullException();
		}
		return new DenseVector(array);
	}

	public override Matrix<MathNet.Numerics.Complex32> ToColumnMatrix()
	{
		DenseMatrix denseMatrix = new DenseMatrix(Count, 1);
		for (int i = 0; i < Data.Length; i++)
		{
			denseMatrix[i, 0] = Data[i];
		}
		return denseMatrix;
	}

	public override Matrix<MathNet.Numerics.Complex32> ToRowMatrix()
	{
		DenseMatrix denseMatrix = new DenseMatrix(1, Count);
		for (int i = 0; i < Data.Length; i++)
		{
			denseMatrix[0, i] = Data[i];
		}
		return denseMatrix;
	}

	public override Matrix<MathNet.Numerics.Complex32> CreateMatrix(int rows, int columns)
	{
		return new DenseMatrix(rows, columns);
	}

	public override Vector<MathNet.Numerics.Complex32> CreateVector(int size)
	{
		return new DenseVector(size);
	}

	protected override void DoAdd(MathNet.Numerics.Complex32 scalar, Vector<MathNet.Numerics.Complex32> result)
	{
		DenseVector dense = result as DenseVector;
		if (dense == null)
		{
			base.DoAdd(scalar, result);
			return;
		}
		CommonParallel.For(0, Data.Length, (int index) =>
		{
			ref MathNet.Numerics.Complex32 reference = ref dense.Data[index];
			reference = Data[index] + scalar;
		});
	}

	protected override void DoAdd(Vector<MathNet.Numerics.Complex32> other, Vector<MathNet.Numerics.Complex32> result)
	{
		DenseVector denseVector = result as DenseVector;
		DenseVector denseVector2 = other as DenseVector;
		if (denseVector != null && denseVector2 != null)
		{
			Control.LinearAlgebraProvider.AddVectorToScaledVector(Data, MathNet.Numerics.Complex32.One, denseVector2.Data, denseVector.Data);
		}
		else
		{
			base.DoAdd(other, result);
		}
	}

	public static DenseVector operator +(DenseVector rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (DenseVector)rightSide.Plus();
	}

	public static DenseVector operator +(DenseVector leftSide, DenseVector rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		if (leftSide.Count != rightSide.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "rightSide");
		}
		return (DenseVector)leftSide.Add(rightSide);
	}

	protected override void DoSubtract(MathNet.Numerics.Complex32 scalar, Vector<MathNet.Numerics.Complex32> result)
	{
		DenseVector dense = result as DenseVector;
		if (dense == null)
		{
			base.DoSubtract(scalar, result);
			return;
		}
		CommonParallel.For(0, Data.Length, (int index) =>
		{
			ref MathNet.Numerics.Complex32 reference = ref dense.Data[index];
			reference = Data[index] - scalar;
		});
	}

	protected override void DoSubtract(Vector<MathNet.Numerics.Complex32> other, Vector<MathNet.Numerics.Complex32> result)
	{
		DenseVector denseVector = result as DenseVector;
		DenseVector denseVector2 = other as DenseVector;
		if (denseVector != null && denseVector2 != null)
		{
			Control.LinearAlgebraProvider.AddVectorToScaledVector(Data, -1f, denseVector2.Data, denseVector.Data);
		}
		else
		{
			base.DoSubtract(other, result);
		}
	}

	public static DenseVector operator -(DenseVector rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (DenseVector)rightSide.Negate();
	}

	public static DenseVector operator -(DenseVector leftSide, DenseVector rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		if (leftSide.Count != rightSide.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "rightSide");
		}
		return (DenseVector)leftSide.Subtract(rightSide);
	}

	public override Vector<MathNet.Numerics.Complex32> Negate()
	{
		DenseVector result = new DenseVector(Count);
		CommonParallel.For(0, Data.Length, (int index) =>
		{
			result[index] = -Data[index];
		});
		return result;
	}

	protected override void DoMultiply(MathNet.Numerics.Complex32 scalar, Vector<MathNet.Numerics.Complex32> result)
	{
		if (!(result is DenseVector denseVector))
		{
			base.DoMultiply(scalar, result);
		}
		else
		{
			Control.LinearAlgebraProvider.ScaleArray(scalar, Data, denseVector.Data);
		}
	}

	protected override MathNet.Numerics.Complex32 DoDotProduct(Vector<MathNet.Numerics.Complex32> other)
	{
		if (other is DenseVector denseVector)
		{
			return Control.LinearAlgebraProvider.DotProduct(Data, denseVector.Data);
		}
		return base.DoDotProduct(other);
	}

	public static DenseVector operator *(DenseVector leftSide, MathNet.Numerics.Complex32 rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseVector)leftSide.Multiply(rightSide);
	}

	public static DenseVector operator *(MathNet.Numerics.Complex32 leftSide, DenseVector rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (DenseVector)rightSide.Multiply(leftSide);
	}

	public static MathNet.Numerics.Complex32 operator *(DenseVector leftSide, DenseVector rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		if (leftSide.Count != rightSide.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "rightSide");
		}
		return Control.LinearAlgebraProvider.DotProduct(leftSide.Data, rightSide.Data);
	}

	public static DenseVector operator /(DenseVector leftSide, MathNet.Numerics.Complex32 rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseVector)leftSide.Multiply(MathNet.Numerics.Complex32.One / rightSide);
	}

	public override int AbsoluteMinimumIndex()
	{
		int num = 0;
		float num2 = Data[num].Magnitude;
		for (int i = 1; i < Count; i++)
		{
			float magnitude = Data[i].Magnitude;
			if (magnitude < num2)
			{
				num = i;
				num2 = magnitude;
			}
		}
		return num;
	}

	public override MathNet.Numerics.Complex32 AbsoluteMinimum()
	{
		return Data[AbsoluteMinimumIndex()].Magnitude;
	}

	public override MathNet.Numerics.Complex32 AbsoluteMaximum()
	{
		return Data[AbsoluteMaximumIndex()].Magnitude;
	}

	public override int AbsoluteMaximumIndex()
	{
		int num = 0;
		float num2 = Data[num].Magnitude;
		for (int i = 1; i < Count; i++)
		{
			float magnitude = Data[i].Magnitude;
			if (magnitude > num2)
			{
				num = i;
				num2 = magnitude;
			}
		}
		return num;
	}

	public override Vector<MathNet.Numerics.Complex32> SubVector(int index, int length)
	{
		if (index < 0 || index >= Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (length <= 0)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		if (index + length > Count)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		DenseVector result = new DenseVector(length);
		CommonParallel.For(index, index + length, (int i) =>
		{
			ref MathNet.Numerics.Complex32 reference = ref result.Data[i - index];
			reference = Data[i];
		});
		return result;
	}

	public override void SetValues(MathNet.Numerics.Complex32[] values)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		if (values.Length != Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "values");
		}
		CommonParallel.For(0, values.Length, (int i) =>
		{
			ref MathNet.Numerics.Complex32 reference = ref Data[i];
			reference = values[i];
		});
	}

	public override MathNet.Numerics.Complex32 Sum()
	{
		MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
		for (int i = 0; i < Count; i++)
		{
			zero += Data[i];
		}
		return zero;
	}

	public override MathNet.Numerics.Complex32 SumMagnitudes()
	{
		MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
		for (int i = 0; i < Count; i++)
		{
			zero += Data[i].Magnitude;
		}
		return zero;
	}

	protected override void DoPointwiseMultiply(Vector<MathNet.Numerics.Complex32> other, Vector<MathNet.Numerics.Complex32> result)
	{
		DenseVector dense = result as DenseVector;
		if (dense == null)
		{
			base.DoPointwiseMultiply(other, result);
			return;
		}
		CommonParallel.For(0, Data.Length, (int index) =>
		{
			ref MathNet.Numerics.Complex32 reference = ref dense.Data[index];
			reference = Data[index] * other[index];
		});
	}

	protected override void DoPointwiseDivide(Vector<MathNet.Numerics.Complex32> other, Vector<MathNet.Numerics.Complex32> result)
	{
		DenseVector dense = result as DenseVector;
		if (dense == null)
		{
			base.DoPointwiseDivide(other, result);
			return;
		}
		CommonParallel.For(0, Data.Length, (int index) =>
		{
			ref MathNet.Numerics.Complex32 reference = ref dense.Data[index];
			reference = Data[index] / other[index];
		});
	}

	public static DenseMatrix OuterProduct(DenseVector u, DenseVector v)
	{
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (v == null)
		{
			throw new ArgumentNullException("v");
		}
		DenseMatrix matrix = new DenseMatrix(u.Count, v.Count);
		CommonParallel.For(0, u.Count, (int i) =>
		{
			for (int j = 0; j < v.Count; j++)
			{
				matrix.At(i, j, u.Data[i] * v.Data[j]);
			}
		});
		return matrix;
	}

	public override Vector<MathNet.Numerics.Complex32> Random(int length, IContinuousDistribution randomDistribution)
	{
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		DenseVector denseVector = (DenseVector)CreateVector(length);
		for (int i = 0; i < denseVector.Data.Length; i++)
		{
			ref MathNet.Numerics.Complex32 reference = ref denseVector.Data[i];
			reference = new MathNet.Numerics.Complex32((float)randomDistribution.Sample(), (float)randomDistribution.Sample());
		}
		return denseVector;
	}

	public override Vector<MathNet.Numerics.Complex32> Random(int length, IDiscreteDistribution randomDistribution)
	{
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		DenseVector denseVector = (DenseVector)CreateVector(length);
		for (int i = 0; i < denseVector.Data.Length; i++)
		{
			ref MathNet.Numerics.Complex32 reference = ref denseVector.Data[i];
			reference = new MathNet.Numerics.Complex32(randomDistribution.Sample(), randomDistribution.Sample());
		}
		return denseVector;
	}

	public Matrix<MathNet.Numerics.Complex32> OuterProduct(DenseVector v)
	{
		return OuterProduct(this, v);
	}

	public override MathNet.Numerics.Complex32 Norm(double p)
	{
		if (p < 0.0)
		{
			throw new ArgumentOutOfRangeException("p");
		}
		if (1.0 == p)
		{
			return SumMagnitudes();
		}
		if (2.0 == p)
		{
			return Data.Aggregate(MathNet.Numerics.Complex32.Zero, SpecialFunctions.Hypotenuse).Magnitude;
		}
		if (double.IsPositiveInfinity(p))
		{
			return CommonParallel.Select(0, Count, (int index, float localData) => Math.Max(localData, Data[index].Magnitude), Common.Max);
		}
		double num = 0.0;
		for (int num2 = 0; num2 < Count; num2++)
		{
			num += Math.Pow(Data[num2].Magnitude, p);
		}
		return (float)Math.Pow(num, 1.0 / p);
	}

	public static DenseVector Parse(string value)
	{
		return Parse(value, null);
	}

	public static DenseVector Parse(string value, IFormatProvider formatProvider)
	{
		if (value == null)
		{
			throw new ArgumentNullException(value);
		}
		value = value.Trim();
		if (value.Length == 0)
		{
			throw new FormatException();
		}
		if (value.StartsWith("(", StringComparison.Ordinal))
		{
			if (!value.EndsWith(")", StringComparison.Ordinal))
			{
				throw new FormatException();
			}
			value = value.Substring(1, value.Length - 2).Trim();
		}
		if (value.StartsWith("[", StringComparison.Ordinal))
		{
			if (!value.EndsWith("]", StringComparison.Ordinal))
			{
				throw new FormatException();
			}
			value = value.Substring(1, value.Length - 2).Trim();
		}
		TextInfo textInfo = formatProvider.GetTextInfo();
		string[] keywords = new string[1] { textInfo.ListSeparator };
		LinkedList<string> linkedList = new LinkedList<string>();
		GlobalizationHelper.Tokenize(linkedList.AddFirst(value), keywords, 0);
		LinkedListNode<string> linkedListNode = linkedList.First;
		if (linkedListNode == null || linkedList.Count.IsEven())
		{
			throw new FormatException();
		}
		MathNet.Numerics.Complex32[] array = new MathNet.Numerics.Complex32[linkedList.Count + 1 >> 1];
		for (int i = 0; i < array.Length; i++)
		{
			if (linkedListNode == null || linkedListNode.Value == textInfo.ListSeparator)
			{
				throw new FormatException();
			}
			ref MathNet.Numerics.Complex32 reference = ref array[i];
			reference = linkedListNode.Value.ToComplex32(formatProvider);
			linkedListNode = linkedListNode.Next;
			if (linkedListNode != null)
			{
				linkedListNode = linkedListNode.Next;
			}
		}
		return new DenseVector(array);
	}

	public static bool TryParse(string value, out DenseVector result)
	{
		return TryParse(value, null, out result);
	}

	public static bool TryParse(string value, IFormatProvider formatProvider, out DenseVector result)
	{
		try
		{
			result = Parse(value, formatProvider);
			return true;
		}
		catch (ArgumentNullException)
		{
			result = null;
			return false;
		}
		catch (FormatException)
		{
			result = null;
			return false;
		}
	}

	public override void Clear()
	{
		Array.Clear(Data, 0, Data.Length);
	}

	protected override void DoConjugate(Vector<MathNet.Numerics.Complex32> target)
	{
		DenseVector denseTarget = target as DenseVector;
		if (denseTarget == null)
		{
			base.DoConjugate(target);
			return;
		}
		CommonParallel.For(0, Count, (int index) =>
		{
			ref MathNet.Numerics.Complex32 reference = ref denseTarget.Data[index];
			reference = Data[index].Conjugate();
		});
	}

	protected internal override MathNet.Numerics.Complex32 At(int index)
	{
		return Data[index];
	}

	protected internal override void At(int index, MathNet.Numerics.Complex32 value)
	{
		Data[index] = value;
	}
}
