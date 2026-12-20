using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.NumberTheory;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Double;

[Serializable]
public class DenseVector : Vector
{
	internal double[] Data { get; private set; }

	public override double this[int index]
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
		Data = new double[size];
	}

	public DenseVector(int size, double value)
		: this(size)
	{
		for (int i = 0; i < Data.Length; i++)
		{
			Data[i] = value;
		}
	}

	public DenseVector(Vector<double> other)
		: this(other.Count)
	{
		DenseVector denseVector = this;
		if (!(other is DenseVector denseVector2))
		{
			CommonParallel.For(0, Data.Length, (int index) =>
			{
				denseVector[index] = other[index];
			});
		}
		else
		{
			Buffer.BlockCopy(denseVector2.Data, 0, Data, 0, Data.Length * 8);
		}
	}

	public DenseVector(DenseVector other)
		: this(other.Count)
	{
		Buffer.BlockCopy(other.Data, 0, Data, 0, Data.Length * 8);
	}

	public DenseVector(double[] array)
		: base(array.Length)
	{
		Data = array;
	}

	public static implicit operator double[](DenseVector vector)
	{
		if (vector == null)
		{
			throw new ArgumentNullException();
		}
		return vector.Data;
	}

	public static implicit operator DenseVector(double[] array)
	{
		if (array == null)
		{
			throw new ArgumentNullException();
		}
		return new DenseVector(array);
	}

	public override Matrix<double> ToColumnMatrix()
	{
		DenseMatrix denseMatrix = new DenseMatrix(Count, 1);
		for (int i = 0; i < Data.Length; i++)
		{
			denseMatrix[i, 0] = Data[i];
		}
		return denseMatrix;
	}

	public override Matrix<double> ToRowMatrix()
	{
		DenseMatrix denseMatrix = new DenseMatrix(1, Count);
		for (int i = 0; i < Data.Length; i++)
		{
			denseMatrix[0, i] = Data[i];
		}
		return denseMatrix;
	}

	public override Matrix<double> CreateMatrix(int rows, int columns)
	{
		return new DenseMatrix(rows, columns);
	}

	public override Vector<double> CreateVector(int size)
	{
		return new DenseVector(size);
	}

	public override void CopyTo(Vector<double> target)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		if (Count != target.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "target");
		}
		if (object.ReferenceEquals(this, target))
		{
			return;
		}
		if (!(target is DenseVector denseVector))
		{
			CommonParallel.For(0, Data.Length, (int index) =>
			{
				target[index] = Data[index];
			});
		}
		else
		{
			Buffer.BlockCopy(Data, 0, denseVector.Data, 0, Data.Length * 8);
		}
	}

	protected override void DoAdd(double scalar, Vector<double> result)
	{
		DenseVector dense = result as DenseVector;
		if (dense == null)
		{
			base.DoAdd(scalar, result);
			return;
		}
		CommonParallel.For(0, Data.Length, (int index) =>
		{
			dense.Data[index] = Data[index] + scalar;
		});
	}

	protected override void DoAdd(Vector<double> other, Vector<double> result)
	{
		DenseVector denseVector = result as DenseVector;
		DenseVector denseVector2 = other as DenseVector;
		if (denseVector != null && denseVector2 != null)
		{
			Control.LinearAlgebraProvider.AddVectorToScaledVector(Data, 1.0, denseVector2.Data, denseVector.Data);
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

	protected override void DoSubtract(double scalar, Vector<double> result)
	{
		DenseVector dense = result as DenseVector;
		if (dense == null)
		{
			base.DoSubtract(scalar, result);
			return;
		}
		CommonParallel.For(0, Data.Length, (int index) =>
		{
			dense.Data[index] = Data[index] - scalar;
		});
	}

	protected override void DoSubtract(Vector<double> other, Vector<double> result)
	{
		DenseVector denseVector = result as DenseVector;
		DenseVector denseVector2 = other as DenseVector;
		if (denseVector != null && denseVector2 != null)
		{
			Control.LinearAlgebraProvider.AddVectorToScaledVector(Data, -1.0, denseVector2.Data, denseVector.Data);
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

	public override Vector<double> Negate()
	{
		DenseVector result = new DenseVector(Count);
		CommonParallel.For(0, Data.Length, (int index) =>
		{
			result[index] = 0.0 - Data[index];
		});
		return result;
	}

	protected override void DoMultiply(double scalar, Vector<double> result)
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

	protected override double DoDotProduct(Vector<double> other)
	{
		if (other is DenseVector denseVector)
		{
			return Control.LinearAlgebraProvider.DotProduct(Data, denseVector.Data);
		}
		return base.DoDotProduct(other);
	}

	public static DenseVector operator *(DenseVector leftSide, double rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseVector)leftSide.Multiply(rightSide);
	}

	public static DenseVector operator *(double leftSide, DenseVector rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (DenseVector)rightSide.Multiply(leftSide);
	}

	public static double operator *(DenseVector leftSide, DenseVector rightSide)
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

	public static DenseVector operator /(DenseVector leftSide, double rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseVector)leftSide.Multiply(1.0 / rightSide);
	}

	protected override void DoModulus(double divisor, Vector<double> result)
	{
		if (!(result is DenseVector denseVector))
		{
			for (int i = 0; i < Count; i++)
			{
				result.At(i, Data[i] % divisor);
			}
		}
		else
		{
			for (int j = 0; j < Count; j++)
			{
				denseVector.Data[j] = Data[j] % divisor;
			}
		}
	}

	public static DenseVector operator %(DenseVector leftSide, float rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseVector)leftSide.Modulus(rightSide);
	}

	public override int AbsoluteMinimumIndex()
	{
		int num = 0;
		double num2 = Math.Abs(Data[num]);
		for (int i = 1; i < Count; i++)
		{
			double num3 = Math.Abs(Data[i]);
			if (num3 < num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return num;
	}

	public override double AbsoluteMinimum()
	{
		return Math.Abs(Data[AbsoluteMinimumIndex()]);
	}

	public override double AbsoluteMaximum()
	{
		return Math.Abs(Data[AbsoluteMaximumIndex()]);
	}

	public override int AbsoluteMaximumIndex()
	{
		int num = 0;
		double num2 = Math.Abs(Data[num]);
		for (int i = 1; i < Count; i++)
		{
			double num3 = Math.Abs(Data[i]);
			if (num3 > num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return num;
	}

	public override Vector<double> SubVector(int index, int length)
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
			result.Data[i - index] = Data[i];
		});
		return result;
	}

	public override void SetValues(double[] values)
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
			Data[i] = values[i];
		});
	}

	public override int MaximumIndex()
	{
		int result = 0;
		double num = Data[0];
		for (int i = 1; i < Count; i++)
		{
			if (num < Data[i])
			{
				result = i;
				num = Data[i];
			}
		}
		return result;
	}

	public override int MinimumIndex()
	{
		int result = 0;
		double num = Data[0];
		for (int i = 1; i < Count; i++)
		{
			if (num > Data[i])
			{
				result = i;
				num = Data[i];
			}
		}
		return result;
	}

	public override double Sum()
	{
		double num = 0.0;
		for (int i = 0; i < Count; i++)
		{
			num += Data[i];
		}
		return num;
	}

	public override double SumMagnitudes()
	{
		double num = 0.0;
		for (int i = 0; i < Count; i++)
		{
			num += Math.Abs(Data[i]);
		}
		return num;
	}

	protected override void DoPointwiseMultiply(Vector<double> other, Vector<double> result)
	{
		DenseVector dense = result as DenseVector;
		if (dense == null)
		{
			base.DoPointwiseMultiply(other, result);
			return;
		}
		CommonParallel.For(0, Data.Length, (int index) =>
		{
			dense.Data[index] = Data[index] * other[index];
		});
	}

	protected override void DoPointwiseDivide(Vector<double> other, Vector<double> result)
	{
		DenseVector dense = result as DenseVector;
		if (dense == null)
		{
			base.DoPointwiseDivide(other, result);
			return;
		}
		CommonParallel.For(0, Data.Length, (int index) =>
		{
			dense.Data[index] = Data[index] / other[index];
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

	public Matrix<double> OuterProduct(DenseVector v)
	{
		return OuterProduct(this, v);
	}

	public override double Norm(double p)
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
			return Data.Aggregate(0.0, SpecialFunctions.Hypotenuse);
		}
		if (double.IsPositiveInfinity(p))
		{
			return CommonParallel.Select(0, Count, (int index, double localData) => Math.Max(localData, Math.Abs(Data[index])), Math.Max);
		}
		double num = 0.0;
		for (int num2 = 0; num2 < Count; num2++)
		{
			num += Math.Pow(Math.Abs(Data[num2]), p);
		}
		return Math.Pow(num, 1.0 / p);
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
		double[] array = new double[linkedList.Count + 1 >> 1];
		for (int i = 0; i < array.Length; i++)
		{
			if (linkedListNode == null || linkedListNode.Value == textInfo.ListSeparator)
			{
				throw new FormatException();
			}
			array[i] = double.Parse(linkedListNode.Value, NumberStyles.Any, formatProvider);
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

	protected internal override double At(int index)
	{
		return Data[index];
	}

	protected internal override void At(int index, double value)
	{
		Data[index] = value;
	}
}
