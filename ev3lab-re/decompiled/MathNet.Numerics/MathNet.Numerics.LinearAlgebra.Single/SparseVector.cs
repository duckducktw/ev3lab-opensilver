using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.NumberTheory;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Single;

[Serializable]
public class SparseVector : Vector
{
	private float[] _nonZeroValues = new float[0];

	private int[] _nonZeroIndices = new int[0];

	public int NonZerosCount { get; private set; }

	public override float this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new IndexOutOfRangeException();
			}
			return At(index);
		}
		set
		{
			if (index < 0 || index >= Count)
			{
				throw new IndexOutOfRangeException();
			}
			At(index, value);
		}
	}

	public SparseVector(int size)
		: base(size)
	{
	}

	public SparseVector(int size, float value)
		: this(size)
	{
		SparseVector sparseVector = this;
		if ((double)value != 0.0)
		{
			_nonZeroValues = new float[size];
			_nonZeroIndices = new int[size];
			NonZerosCount = size;
			CommonParallel.For(0, Count, (int index) =>
			{
				sparseVector._nonZeroValues[index] = value;
				sparseVector._nonZeroIndices[index] = index;
			});
		}
	}

	public SparseVector(Vector<float> other)
		: this(other.Count)
	{
		if (!(other is SparseVector sparseVector))
		{
			for (int i = 0; i < other.Count; i++)
			{
				this[i] = other.At(i);
			}
		}
		else
		{
			_nonZeroValues = new float[sparseVector.NonZerosCount];
			_nonZeroIndices = new int[sparseVector.NonZerosCount];
			NonZerosCount = sparseVector.NonZerosCount;
			Buffer.BlockCopy(sparseVector._nonZeroValues, 0, _nonZeroValues, 0, sparseVector.NonZerosCount * 4);
			Buffer.BlockCopy(sparseVector._nonZeroIndices, 0, _nonZeroIndices, 0, sparseVector.NonZerosCount * 4);
		}
	}

	public SparseVector(SparseVector other)
		: this(other.Count)
	{
		_nonZeroValues = new float[other.NonZerosCount];
		_nonZeroIndices = new int[other.NonZerosCount];
		NonZerosCount = other.NonZerosCount;
		Buffer.BlockCopy(other._nonZeroValues, 0, _nonZeroValues, 0, other.NonZerosCount * 4);
		Buffer.BlockCopy(other._nonZeroIndices, 0, _nonZeroIndices, 0, other.NonZerosCount * 4);
	}

	public SparseVector(IList<float> array)
		: this(array.Count)
	{
		for (int i = 0; i < array.Count; i++)
		{
			this[i] = array[i];
		}
	}

	public override Matrix<float> ToColumnMatrix()
	{
		SparseMatrix sparseMatrix = new SparseMatrix(Count, 1);
		for (int i = 0; i < NonZerosCount; i++)
		{
			sparseMatrix.At(_nonZeroIndices[i], 0, _nonZeroValues[i]);
		}
		return sparseMatrix;
	}

	public override Matrix<float> ToRowMatrix()
	{
		SparseMatrix sparseMatrix = new SparseMatrix(1, Count);
		for (int i = 0; i < NonZerosCount; i++)
		{
			sparseMatrix.At(0, _nonZeroIndices[i], _nonZeroValues[i]);
		}
		return sparseMatrix;
	}

	public override Matrix<float> CreateMatrix(int rows, int columns)
	{
		return new SparseMatrix(rows, columns);
	}

	public override Vector<float> CreateVector(int size)
	{
		return new SparseVector(size);
	}

	public override void Clear()
	{
		NonZerosCount = 0;
	}

	public override void CopyTo(Vector<float> target)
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
		if (!(target is SparseVector sparseVector))
		{
			target.Clear();
			for (int i = 0; i < NonZerosCount; i++)
			{
				target.At(_nonZeroIndices[i], _nonZeroValues[i]);
			}
		}
		else
		{
			sparseVector._nonZeroValues = new float[NonZerosCount];
			sparseVector._nonZeroIndices = new int[NonZerosCount];
			sparseVector.NonZerosCount = NonZerosCount;
			Buffer.BlockCopy(_nonZeroValues, 0, sparseVector._nonZeroValues, 0, NonZerosCount * 4);
			Buffer.BlockCopy(_nonZeroIndices, 0, sparseVector._nonZeroIndices, 0, NonZerosCount * 4);
		}
	}

	protected override void DoAdd(float scalar, Vector<float> result)
	{
		if (scalar == 0f)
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

	protected override void DoAdd(Vector<float> other, Vector<float> result)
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

	protected override void DoSubtract(float scalar, Vector<float> result)
	{
		DoAdd(0f - scalar, result);
	}

	protected override void DoSubtract(Vector<float> other, Vector<float> result)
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

	public override Vector<float> Negate()
	{
		SparseVector result = new SparseVector(Count)
		{
			_nonZeroValues = new float[NonZerosCount],
			_nonZeroIndices = new int[NonZerosCount],
			NonZerosCount = NonZerosCount
		};
		if (NonZerosCount != 0)
		{
			CommonParallel.For(0, NonZerosCount, (int index) =>
			{
				result._nonZeroValues[index] = 0f - _nonZeroValues[index];
			});
			Buffer.BlockCopy(_nonZeroIndices, 0, result._nonZeroIndices, 0, NonZerosCount * 4);
		}
		return result;
	}

	protected override void DoMultiply(float scalar, Vector<float> result)
	{
		if ((double)scalar == 1.0)
		{
			if (!object.ReferenceEquals(this, result))
			{
				CopyTo(result);
			}
			return;
		}
		if (scalar == 0f)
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
			sparseVector._nonZeroValues = new float[_nonZeroValues.Length];
		}
		Control.LinearAlgebraProvider.ScaleArray(scalar, _nonZeroValues, sparseVector._nonZeroValues);
	}

	protected override float DoDotProduct(Vector<float> other)
	{
		float num = 0f;
		if (object.ReferenceEquals(this, other))
		{
			for (int i = 0; i < NonZerosCount; i++)
			{
				num += _nonZeroValues[i] * _nonZeroValues[i];
			}
		}
		else
		{
			for (int j = 0; j < NonZerosCount; j++)
			{
				num += _nonZeroValues[j] * other.At(_nonZeroIndices[j]);
			}
		}
		return num;
	}

	public static SparseVector operator *(SparseVector leftSide, float rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (SparseVector)leftSide.Multiply(rightSide);
	}

	public static SparseVector operator *(float leftSide, SparseVector rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (SparseVector)rightSide.Multiply(leftSide);
	}

	public static float operator *(SparseVector leftSide, SparseVector rightSide)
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

	public static SparseVector operator /(SparseVector leftSide, float rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (SparseVector)leftSide.Multiply(1f / rightSide);
	}

	protected override void DoModulus(float divisor, Vector<float> result)
	{
		if (object.ReferenceEquals(this, result))
		{
			for (int i = 0; i < NonZerosCount; i++)
			{
				_nonZeroValues[i] %= divisor;
			}
			return;
		}
		result.Clear();
		for (int j = 0; j < NonZerosCount; j++)
		{
			result.At(_nonZeroIndices[j], _nonZeroValues[j] % divisor);
		}
	}

	public static SparseVector operator %(SparseVector leftSide, float rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (SparseVector)leftSide.Modulus(rightSide);
	}

	public override int AbsoluteMinimumIndex()
	{
		if (NonZerosCount == 0)
		{
			return 0;
		}
		int num = 0;
		float num2 = Math.Abs(_nonZeroValues[num]);
		for (int i = 1; i < NonZerosCount; i++)
		{
			float num3 = Math.Abs(_nonZeroValues[i]);
			if (num3 < num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return _nonZeroIndices[num];
	}

	public override Vector<float> SubVector(int index, int length)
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
			sparseVector[i - index] = this[i];
		}
		return sparseVector;
	}

	public override void SetValues(float[] values)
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

	public override int MaximumIndex()
	{
		if (NonZerosCount == 0)
		{
			return 0;
		}
		int num = 0;
		float num2 = _nonZeroValues[0];
		for (int i = 1; i < NonZerosCount; i++)
		{
			if (num2 < _nonZeroValues[i])
			{
				num = i;
				num2 = _nonZeroValues[i];
			}
		}
		return _nonZeroIndices[num];
	}

	public override int MinimumIndex()
	{
		if (NonZerosCount == 0)
		{
			return 0;
		}
		int num = 0;
		float num2 = _nonZeroValues[0];
		for (int i = 1; i < NonZerosCount; i++)
		{
			if (num2 > _nonZeroValues[i])
			{
				num = i;
				num2 = _nonZeroValues[i];
			}
		}
		return _nonZeroIndices[num];
	}

	public override float Sum()
	{
		float num = 0f;
		for (int i = 0; i < NonZerosCount; i++)
		{
			num += _nonZeroValues[i];
		}
		return num;
	}

	public override float SumMagnitudes()
	{
		float num = 0f;
		for (int i = 0; i < NonZerosCount; i++)
		{
			num += Math.Abs(_nonZeroValues[i]);
		}
		return num;
	}

	protected override void DoPointwiseMultiply(Vector<float> other, Vector<float> result)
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

	protected override void DoPointwiseDivide(Vector<float> other, Vector<float> result)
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

	public static Matrix<float> OuterProduct(SparseVector u, SparseVector v)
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

	public Matrix<float> OuterProduct(SparseVector v)
	{
		return OuterProduct(this, v);
	}

	public override float Norm(double p)
	{
		if (1.0 > p)
		{
			throw new ArgumentOutOfRangeException("p");
		}
		if (NonZerosCount == 0)
		{
			return 0f;
		}
		if (2.0 == p)
		{
			return _nonZeroValues.Aggregate(0f, SpecialFunctions.Hypotenuse);
		}
		if (double.IsPositiveInfinity(p))
		{
			return CommonParallel.Select(0, NonZerosCount, (int index, float localData) => Math.Max(localData, Math.Abs(_nonZeroValues[index])), Common.Max);
		}
		double num = 0.0;
		for (int num2 = 0; num2 < NonZerosCount; num2++)
		{
			num += Math.Pow(Math.Abs(_nonZeroValues[num2]), p);
		}
		return (float)Math.Pow(num, 1.0 / p);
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
		float[] array = new float[linkedList.Count + 1 >> 1];
		for (int i = 0; i < array.Length; i++)
		{
			if (linkedListNode == null || linkedListNode.Value == textInfo.ListSeparator)
			{
				throw new FormatException();
			}
			array[i] = float.Parse(linkedListNode.Value, NumberStyles.Any, formatProvider);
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

	protected internal override float At(int index)
	{
		int num = Array.BinarySearch(_nonZeroIndices, 0, NonZerosCount, index);
		if (num < 0)
		{
			return 0f;
		}
		return _nonZeroValues[num];
	}

	protected internal override void At(int index, float value)
	{
		int num = Array.BinarySearch(_nonZeroIndices, 0, NonZerosCount, index);
		if (num >= 0)
		{
			if ((double)value == 0.0)
			{
				for (int i = num + 1; i < NonZerosCount; i++)
				{
					_nonZeroValues[i - 1] = _nonZeroValues[i];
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
		else if ((double)value != 0.0)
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
				_nonZeroValues[num2 + 1] = _nonZeroValues[num2];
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

	public override bool Equals(Vector<float> other)
	{
		if (other == null)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (!(other is SparseVector sparseVector))
		{
			return base.Equals(other);
		}
		if (NonZerosCount != sparseVector.NonZerosCount)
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

	public override IEnumerable<Tuple<int, float>> GetIndexedEnumerator()
	{
		for (int i = 0; i < NonZerosCount; i++)
		{
			yield return new Tuple<int, float>(_nonZeroIndices[i], _nonZeroValues[i]);
		}
	}

	public override float[] ToArray()
	{
		float[] array = new float[Count];
		for (int i = 0; i < NonZerosCount; i++)
		{
			array[_nonZeroIndices[i]] = _nonZeroValues[i];
		}
		return array;
	}
}
