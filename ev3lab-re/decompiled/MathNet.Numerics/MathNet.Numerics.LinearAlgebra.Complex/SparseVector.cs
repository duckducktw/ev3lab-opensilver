using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.NumberTheory;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Complex;

[Serializable]
public class SparseVector : Vector
{
	private System.Numerics.Complex[] _nonZeroValues = new System.Numerics.Complex[0];

	private int[] _nonZeroIndices = new int[0];

	public int NonZerosCount { get; private set; }

	public SparseVector(int size)
		: base(size)
	{
	}

	public SparseVector(int size, System.Numerics.Complex value)
		: this(size)
	{
		SparseVector sparseVector = this;
		if (!(value == System.Numerics.Complex.Zero))
		{
			_nonZeroValues = new System.Numerics.Complex[size];
			_nonZeroIndices = new int[size];
			NonZerosCount = size;
			CommonParallel.For(0, Count, (int index) =>
			{
				ref System.Numerics.Complex reference = ref sparseVector._nonZeroValues[index];
				reference = value;
				sparseVector._nonZeroIndices[index] = index;
			});
		}
	}

	public SparseVector(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> other)
		: this(other.Count)
	{
		SparseVector vector = other as SparseVector;
		if (vector == null)
		{
			for (int i = 0; i < other.Count; i++)
			{
				this[i] = other.At(i);
			}
			return;
		}
		_nonZeroValues = new System.Numerics.Complex[vector.NonZerosCount];
		_nonZeroIndices = new int[vector.NonZerosCount];
		NonZerosCount = vector.NonZerosCount;
		if (vector.NonZerosCount != 0)
		{
			CommonParallel.For(0, vector.NonZerosCount, (int index) =>
			{
				ref System.Numerics.Complex reference = ref _nonZeroValues[index];
				reference = vector._nonZeroValues[index];
			});
			Buffer.BlockCopy(vector._nonZeroIndices, 0, _nonZeroIndices, 0, vector.NonZerosCount * 4);
		}
	}

	public SparseVector(SparseVector other)
		: this(other.Count)
	{
		SparseVector sparseVector = this;
		_nonZeroValues = new System.Numerics.Complex[other.NonZerosCount];
		_nonZeroIndices = new int[other.NonZerosCount];
		NonZerosCount = other.NonZerosCount;
		if (other.NonZerosCount != 0)
		{
			CommonParallel.For(0, other.NonZerosCount, (int index) =>
			{
				ref System.Numerics.Complex reference = ref sparseVector._nonZeroValues[index];
				reference = other._nonZeroValues[index];
			});
			Buffer.BlockCopy(other._nonZeroIndices, 0, _nonZeroIndices, 0, other.NonZerosCount * 4);
		}
	}

	public SparseVector(IList<System.Numerics.Complex> array)
		: this(array.Count)
	{
		for (int i = 0; i < array.Count; i++)
		{
			this[i] = array[i];
		}
	}

	public override Matrix<System.Numerics.Complex> ToColumnMatrix()
	{
		SparseMatrix sparseMatrix = new SparseMatrix(Count, 1);
		for (int i = 0; i < NonZerosCount; i++)
		{
			sparseMatrix.At(_nonZeroIndices[i], 0, _nonZeroValues[i]);
		}
		return sparseMatrix;
	}

	public override Matrix<System.Numerics.Complex> ToRowMatrix()
	{
		SparseMatrix sparseMatrix = new SparseMatrix(1, Count);
		for (int i = 0; i < NonZerosCount; i++)
		{
			sparseMatrix.At(0, _nonZeroIndices[i], _nonZeroValues[i]);
		}
		return sparseMatrix;
	}

	public override Matrix<System.Numerics.Complex> CreateMatrix(int rows, int columns)
	{
		return new SparseMatrix(rows, columns);
	}

	public override MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> CreateVector(int size)
	{
		return new SparseVector(size);
	}

	public override void Clear()
	{
		NonZerosCount = 0;
	}

	public override void CopyTo(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> target)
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
		SparseVector otherVector = target as SparseVector;
		if (otherVector == null)
		{
			target.Clear();
			for (int i = 0; i < NonZerosCount; i++)
			{
				target.At(_nonZeroIndices[i], _nonZeroValues[i]);
			}
			return;
		}
		otherVector._nonZeroValues = new System.Numerics.Complex[NonZerosCount];
		otherVector._nonZeroIndices = new int[NonZerosCount];
		otherVector.NonZerosCount = NonZerosCount;
		if (NonZerosCount != 0)
		{
			CommonParallel.For(0, NonZerosCount, (int index) =>
			{
				ref System.Numerics.Complex reference = ref otherVector._nonZeroValues[index];
				reference = _nonZeroValues[index];
			});
			Buffer.BlockCopy(_nonZeroIndices, 0, otherVector._nonZeroIndices, 0, NonZerosCount * 4);
		}
	}

	public override void Conjugate(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> target)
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
			MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> vector = CreateVector(Count);
			Conjugate(vector);
			vector.CopyTo(target);
		}
		SparseVector otherVector = target as SparseVector;
		if (otherVector == null)
		{
			base.Conjugate(target);
			return;
		}
		otherVector._nonZeroValues = new System.Numerics.Complex[NonZerosCount];
		otherVector._nonZeroIndices = new int[NonZerosCount];
		otherVector.NonZerosCount = NonZerosCount;
		if (NonZerosCount != 0)
		{
			CommonParallel.For(0, NonZerosCount, (int index) =>
			{
				ref System.Numerics.Complex reference = ref otherVector._nonZeroValues[index];
				reference = _nonZeroValues[index].Conjugate();
			});
			Buffer.BlockCopy(_nonZeroIndices, 0, otherVector._nonZeroIndices, 0, NonZerosCount * 4);
		}
	}

	protected override void DoAdd(System.Numerics.Complex scalar, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		if (scalar == System.Numerics.Complex.Zero)
		{
			if (!object.ReferenceEquals(this, result))
			{
				CopyTo(result);
			}
		}
		else if (object.ReferenceEquals(this, result))
		{
			CommonParallel.For(0, NonZerosCount, (int index) =>
			{
				_nonZeroValues[index] += scalar;
			});
		}
		else
		{
			for (int num = 0; num < Count; num++)
			{
				result.At(num, At(num) + scalar);
			}
		}
	}

	protected override void DoAdd(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> other, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		if (object.ReferenceEquals(this, result))
		{
			CommonParallel.For(0, NonZerosCount, (int index) =>
			{
				_nonZeroValues[index] += _nonZeroValues[index];
			});
			return;
		}
		for (int num = 0; num < Count; num++)
		{
			result.At(num, At(num) + other.At(num));
		}
	}

	public static SparseVector operator +(SparseVector rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (SparseVector)rightSide.Plus();
	}

	public static SparseVector operator +(SparseVector leftSide, SparseVector rightSide)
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
		return (SparseVector)leftSide.Add(rightSide);
	}

	protected override void DoSubtract(System.Numerics.Complex scalar, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		DoAdd(-scalar, result);
	}

	protected override void DoSubtract(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> other, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		if (object.ReferenceEquals(this, other))
		{
			result.Clear();
			return;
		}
		for (int i = 0; i < Count; i++)
		{
			result.At(i, At(i) - other.At(i));
		}
	}

	public static SparseVector operator -(SparseVector rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (SparseVector)rightSide.Negate();
	}

	public static SparseVector operator -(SparseVector leftSide, SparseVector rightSide)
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
		return (SparseVector)leftSide.Subtract(rightSide);
	}

	public override MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> Negate()
	{
		SparseVector result = new SparseVector(Count)
		{
			_nonZeroValues = new System.Numerics.Complex[NonZerosCount],
			_nonZeroIndices = new int[NonZerosCount],
			NonZerosCount = NonZerosCount
		};
		if (NonZerosCount != 0)
		{
			CommonParallel.For(0, NonZerosCount, (int index) =>
			{
				ref System.Numerics.Complex reference = ref result._nonZeroValues[index];
				reference = -_nonZeroValues[index];
			});
			Buffer.BlockCopy(_nonZeroIndices, 0, result._nonZeroIndices, 0, NonZerosCount * 4);
		}
		return result;
	}

	protected override void DoMultiply(System.Numerics.Complex scalar, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		if (scalar == System.Numerics.Complex.One)
		{
			if (!object.ReferenceEquals(this, result))
			{
				CopyTo(result);
			}
			return;
		}
		if (scalar == System.Numerics.Complex.Zero)
		{
			result.Clear();
			return;
		}
		if (!(result is SparseVector sparseVector))
		{
			result.Clear();
			for (int i = 0; i < NonZerosCount; i++)
			{
				result.At(_nonZeroIndices[i], scalar * _nonZeroValues[i]);
			}
			return;
		}
		if (!object.ReferenceEquals(this, result))
		{
			sparseVector.NonZerosCount = NonZerosCount;
			sparseVector._nonZeroIndices = new int[NonZerosCount];
			Buffer.BlockCopy(_nonZeroIndices, 0, sparseVector._nonZeroIndices, 0, _nonZeroIndices.Length * 4);
			sparseVector._nonZeroValues = new System.Numerics.Complex[_nonZeroValues.Length];
		}
		Control.LinearAlgebraProvider.ScaleArray(scalar, _nonZeroValues, sparseVector._nonZeroValues);
	}

	protected override System.Numerics.Complex DoDotProduct(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> other)
	{
		System.Numerics.Complex zero = System.Numerics.Complex.Zero;
		if (object.ReferenceEquals(this, other))
		{
			for (int i = 0; i < NonZerosCount; i++)
			{
				zero += _nonZeroValues[i] * _nonZeroValues[i];
			}
		}
		else
		{
			for (int j = 0; j < NonZerosCount; j++)
			{
				zero += _nonZeroValues[j] * other.At(_nonZeroIndices[j]);
			}
		}
		return zero;
	}

	public static SparseVector operator *(SparseVector leftSide, System.Numerics.Complex rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (SparseVector)leftSide.Multiply(rightSide);
	}

	public static SparseVector operator *(System.Numerics.Complex leftSide, SparseVector rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (SparseVector)rightSide.Multiply(leftSide);
	}

	public static System.Numerics.Complex operator *(SparseVector leftSide, SparseVector rightSide)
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
		return leftSide.DotProduct(rightSide);
	}

	public static SparseVector operator /(SparseVector leftSide, System.Numerics.Complex rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (SparseVector)leftSide.Multiply(System.Numerics.Complex.One / rightSide);
	}

	public override int AbsoluteMinimumIndex()
	{
		if (NonZerosCount == 0)
		{
			return 0;
		}
		int num = 0;
		double num2 = _nonZeroValues[num].Magnitude;
		for (int i = 1; i < NonZerosCount; i++)
		{
			double magnitude = _nonZeroValues[i].Magnitude;
			if (magnitude < num2)
			{
				num = i;
				num2 = magnitude;
			}
		}
		return _nonZeroIndices[num];
	}

	public override MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> SubVector(int index, int length)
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
		SparseVector sparseVector = new SparseVector(length);
		for (int i = index; i < index + length; i++)
		{
			sparseVector.At(i - index, At(i));
		}
		return sparseVector;
	}

	public override void SetValues(System.Numerics.Complex[] values)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		if (values.Length != Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "values");
		}
		for (int i = 0; i < values.Length; i++)
		{
			At(i, values[i]);
		}
	}

	public override System.Numerics.Complex Sum()
	{
		System.Numerics.Complex zero = System.Numerics.Complex.Zero;
		for (int i = 0; i < NonZerosCount; i++)
		{
			zero += _nonZeroValues[i];
		}
		return zero;
	}

	public override System.Numerics.Complex SumMagnitudes()
	{
		double num = 0.0;
		for (int i = 0; i < NonZerosCount; i++)
		{
			num += _nonZeroValues[i].Magnitude;
		}
		return num;
	}

	protected override void DoPointwiseMultiply(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> other, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		if (object.ReferenceEquals(this, other))
		{
			for (int i = 0; i < NonZerosCount; i++)
			{
				_nonZeroValues[i] *= _nonZeroValues[i];
			}
			return;
		}
		for (int j = 0; j < NonZerosCount; j++)
		{
			int index = _nonZeroIndices[j];
			result.At(index, other.At(index) * _nonZeroValues[j]);
		}
	}

	protected override void DoPointwiseDivide(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> other, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		if (object.ReferenceEquals(this, other))
		{
			for (int i = 0; i < NonZerosCount; i++)
			{
				_nonZeroValues[i] /= _nonZeroValues[i];
			}
			return;
		}
		for (int j = 0; j < NonZerosCount; j++)
		{
			int index = _nonZeroIndices[j];
			result.At(index, _nonZeroValues[j] / other.At(index));
		}
	}

	public static Matrix<System.Numerics.Complex> OuterProduct(SparseVector u, SparseVector v)
	{
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (v == null)
		{
			throw new ArgumentNullException("v");
		}
		SparseMatrix sparseMatrix = new SparseMatrix(u.Count, v.Count);
		for (int i = 0; i < u.NonZerosCount; i++)
		{
			for (int j = 0; j < v.NonZerosCount; j++)
			{
				if (u._nonZeroIndices[i] == v._nonZeroIndices[j])
				{
					sparseMatrix.At(i, j, u._nonZeroValues[i] * v._nonZeroValues[j]);
				}
			}
		}
		return sparseMatrix;
	}

	public Matrix<System.Numerics.Complex> OuterProduct(SparseVector v)
	{
		return OuterProduct(this, v);
	}

	public override System.Numerics.Complex Norm(double p)
	{
		if (1.0 > p)
		{
			throw new ArgumentOutOfRangeException("p");
		}
		if (NonZerosCount == 0)
		{
			return 0.0;
		}
		if (2.0 == p)
		{
			return _nonZeroValues.Aggregate(System.Numerics.Complex.Zero, SpecialFunctions.Hypotenuse).Magnitude;
		}
		if (double.IsPositiveInfinity(p))
		{
			return CommonParallel.Select(0, NonZerosCount, (int index, double localData) => Math.Max(localData, _nonZeroValues[index].Magnitude), Math.Max);
		}
		double num = 0.0;
		for (int num2 = 0; num2 < NonZerosCount; num2++)
		{
			num += Math.Pow(_nonZeroValues[num2].Magnitude, p);
		}
		return Math.Pow(num, 1.0 / p);
	}

	public static SparseVector Parse(string value)
	{
		return Parse(value, null);
	}

	public static SparseVector Parse(string value, IFormatProvider formatProvider)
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
		System.Numerics.Complex[] array = new System.Numerics.Complex[linkedList.Count + 1 >> 1];
		for (int i = 0; i < array.Length; i++)
		{
			if (linkedListNode == null || linkedListNode.Value == textInfo.ListSeparator)
			{
				throw new FormatException();
			}
			ref System.Numerics.Complex reference = ref array[i];
			reference = linkedListNode.Value.ToComplex(formatProvider);
			linkedListNode = linkedListNode.Next;
			if (linkedListNode != null)
			{
				linkedListNode = linkedListNode.Next;
			}
		}
		return new SparseVector(array);
	}

	public static bool TryParse(string value, out SparseVector result)
	{
		return TryParse(value, null, out result);
	}

	public static bool TryParse(string value, IFormatProvider formatProvider, out SparseVector result)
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

	protected internal override System.Numerics.Complex At(int index)
	{
		int num = Array.BinarySearch(_nonZeroIndices, 0, NonZerosCount, index);
		if (num < 0)
		{
			return System.Numerics.Complex.Zero;
		}
		return _nonZeroValues[num];
	}

	protected internal override void At(int index, System.Numerics.Complex value)
	{
		int num = Array.BinarySearch(_nonZeroIndices, 0, NonZerosCount, index);
		if (num >= 0)
		{
			if (value == System.Numerics.Complex.Zero)
			{
				for (int i = num + 1; i < NonZerosCount; i++)
				{
					ref System.Numerics.Complex reference = ref _nonZeroValues[i - 1];
					reference = _nonZeroValues[i];
					_nonZeroIndices[i - 1] = _nonZeroIndices[i];
				}
				NonZerosCount--;
				if (NonZerosCount > 1024 && NonZerosCount < _nonZeroIndices.Length / 2)
				{
					Array.Resize(ref _nonZeroValues, NonZerosCount);
					Array.Resize(ref _nonZeroIndices, NonZerosCount);
				}
			}
			else
			{
				_nonZeroValues[num] = value;
			}
		}
		else if (!(value == System.Numerics.Complex.Zero))
		{
			num = ~num;
			if (NonZerosCount == _nonZeroValues.Length && NonZerosCount < Count)
			{
				int newSize = Math.Min(_nonZeroValues.Length + GrowthSize(), Count);
				Array.Resize(ref _nonZeroValues, newSize);
				Array.Resize(ref _nonZeroIndices, newSize);
			}
			for (int num2 = NonZerosCount - 1; num2 > num - 1; num2--)
			{
				ref System.Numerics.Complex reference2 = ref _nonZeroValues[num2 + 1];
				reference2 = _nonZeroValues[num2];
				_nonZeroIndices[num2 + 1] = _nonZeroIndices[num2];
			}
			_nonZeroValues[num] = value;
			_nonZeroIndices[num] = index;
			NonZerosCount++;
		}
	}

	private int GrowthSize()
	{
		if (_nonZeroValues.Length > 1024)
		{
			return _nonZeroValues.Length / 4;
		}
		if (_nonZeroValues.Length > 256)
		{
			return 512;
		}
		return (_nonZeroValues.Length > 64) ? 128 : 32;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is SparseVector sparseVector))
		{
			return base.Equals(obj);
		}
		if (object.ReferenceEquals(this, sparseVector))
		{
			return true;
		}
		if (Count != sparseVector.Count || NonZerosCount != sparseVector.NonZerosCount)
		{
			return false;
		}
		for (int i = 0; i < NonZerosCount; i++)
		{
			if (!_nonZeroValues[i].AlmostEqual(sparseVector._nonZeroValues[i]) || _nonZeroIndices[i] != sparseVector._nonZeroIndices[i])
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		int num = Math.Min(NonZerosCount, 20);
		long num2 = 0L;
		for (int i = 0; i < num; i++)
		{
			num2 ^= Precision.DoubleToInt64Bits(_nonZeroValues[i].GetHashCode());
		}
		return BitConverter.ToInt32(BitConverter.GetBytes(num2), 4);
	}

	public override IEnumerable<Tuple<int, System.Numerics.Complex>> GetIndexedEnumerator()
	{
		for (int i = 0; i < NonZerosCount; i++)
		{
			yield return new Tuple<int, System.Numerics.Complex>(_nonZeroIndices[i], _nonZeroValues[i]);
		}
	}

	public override System.Numerics.Complex[] ToArray()
	{
		System.Numerics.Complex[] array = new System.Numerics.Complex[Count];
		for (int i = 0; i < NonZerosCount; i++)
		{
			ref System.Numerics.Complex reference = ref array[_nonZeroIndices[i]];
			reference = _nonZeroValues[i];
		}
		return array;
	}
}
