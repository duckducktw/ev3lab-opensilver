using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Generic;

[Serializable]
public abstract class Vector<T> : IFormattable, IEnumerable<T>, IEnumerable, IEquatable<Vector<T>> where T : struct, IEquatable<T>, IFormattable
{
	private static readonly T Zero = default;

	private static readonly T One = Common.SetOne<T>();

	public int Count { get; private set; }

	public virtual T this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return At(index);
		}
		set
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			At(index, value);
		}
	}

	protected Vector(int size)
	{
		if (size < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "size");
		}
		Count = size;
	}

	public abstract Matrix<T> CreateMatrix(int rows, int columns);

	public abstract Vector<T> CreateVector(int size);

	public virtual Vector<T> Add(T scalar)
	{
		if (scalar.Equals(Zero))
		{
			return Clone();
		}
		Vector<T> result = CreateVector(Count);
		DoAdd(scalar, result);
		return result;
	}

	public virtual void Add(T scalar, Vector<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (Count != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "result");
		}
		DoAdd(scalar, result);
	}

	protected abstract void DoAdd(T scalar, Vector<T> result);

	public virtual Vector<T> Plus()
	{
		return Clone();
	}

	public virtual Vector<T> Add(Vector<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (Count != other.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "other");
		}
		Vector<T> result = CreateVector(Count);
		DoAdd(other, result);
		return result;
	}

	public virtual void Add(Vector<T> other, Vector<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (Count != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "result");
		}
		DoAdd(other, result);
	}

	protected abstract void DoAdd(Vector<T> other, Vector<T> result);

	public virtual Vector<T> Subtract(T scalar)
	{
		if (scalar.Equals(default))
		{
			return Clone();
		}
		Vector<T> result = CreateVector(Count);
		DoSubtract(scalar, result);
		return result;
	}

	public virtual void Subtract(T scalar, Vector<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (Count != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "result");
		}
		DoSubtract(scalar, result);
	}

	protected abstract void DoSubtract(T scalar, Vector<T> result);

	public abstract Vector<T> Negate();

	public virtual Vector<T> Subtract(Vector<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (Count != other.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "other");
		}
		Vector<T> result = CreateVector(Count);
		DoSubtract(other, result);
		return result;
	}

	public virtual void Subtract(Vector<T> other, Vector<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (Count != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "result");
		}
		DoSubtract(other, result);
	}

	protected abstract void DoSubtract(Vector<T> other, Vector<T> result);

	public virtual Vector<T> Multiply(T scalar)
	{
		if (scalar.Equals(One))
		{
			return Clone();
		}
		Vector<T> result = CreateVector(Count);
		DoMultiply(scalar, result);
		return result;
	}

	public virtual void Multiply(T scalar, Vector<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (Count != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "result");
		}
		DoMultiply(scalar, result);
	}

	protected abstract void DoMultiply(T scalar, Vector<T> result);

	public virtual T DotProduct(Vector<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (Count != other.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "other");
		}
		return DoDotProduct(other);
	}

	protected abstract T DoDotProduct(Vector<T> other);

	public virtual Vector<T> Divide(T scalar)
	{
		if (scalar.Equals(One))
		{
			return Clone();
		}
		Vector<T> result = CreateVector(Count);
		DoDivide(scalar, result);
		return result;
	}

	public virtual void Divide(T scalar, Vector<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (Count != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "result");
		}
		DoDivide(scalar, result);
	}

	protected abstract void DoDivide(T scalar, Vector<T> result);

	public virtual Vector<T> PointwiseMultiply(Vector<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (Count != other.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "other");
		}
		Vector<T> result = CreateVector(Count);
		DoPointwiseMultiply(other, result);
		return result;
	}

	public virtual void PointwiseMultiply(Vector<T> other, Vector<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (Count != other.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "other");
		}
		if (Count != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "result");
		}
		DoPointwiseMultiply(other, result);
	}

	protected abstract void DoPointwiseMultiply(Vector<T> other, Vector<T> result);

	public virtual Vector<T> PointwiseDivide(Vector<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (Count != other.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "other");
		}
		Vector<T> result = CreateVector(Count);
		DoPointwiseDivide(other, result);
		return result;
	}

	public virtual void PointwiseDivide(Vector<T> other, Vector<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (Count != other.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "other");
		}
		if (Count != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "result");
		}
		DoPointwiseDivide(other, result);
	}

	protected abstract void DoPointwiseDivide(Vector<T> other, Vector<T> result);

	public static Matrix<T> OuterProduct(Vector<T> u, Vector<T> v)
	{
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (v == null)
		{
			throw new ArgumentNullException("v");
		}
		Matrix<T> matrix = u.CreateMatrix(u.Count, v.Count);
		for (int i = 0; i < u.Count; i++)
		{
			matrix.SetRow(i, v.Multiply(u[i]));
		}
		return matrix;
	}

	public abstract Vector<T> Random(int length, IContinuousDistribution randomDistribution);

	public abstract Vector<T> Random(int length, IDiscreteDistribution randomDistribution);

	public Matrix<T> OuterProduct(Vector<T> v)
	{
		return OuterProduct(this, v);
	}

	public abstract T AbsoluteMinimum();

	public abstract int AbsoluteMinimumIndex();

	public abstract T AbsoluteMaximum();

	public abstract int AbsoluteMaximumIndex();

	public virtual T Maximum()
	{
		return this[MaximumIndex()];
	}

	public abstract int MaximumIndex();

	public virtual T Minimum()
	{
		return this[MinimumIndex()];
	}

	public abstract int MinimumIndex();

	public abstract T Sum();

	public abstract T SumMagnitudes();

	public virtual Vector<T> Modulus(T divisor)
	{
		Vector<T> result = CreateVector(Count);
		Modulus(divisor, result);
		return result;
	}

	public virtual void Modulus(T divisor, Vector<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (Count != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "result");
		}
		DoModulus(divisor, result);
	}

	protected abstract void DoModulus(T divisor, Vector<T> result);

	public static Vector<T> operator +(Vector<T> rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return rightSide.Plus();
	}

	public static Vector<T> operator +(Vector<T> leftSide, Vector<T> rightSide)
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
		return leftSide.Add(rightSide);
	}

	public static Vector<T> operator -(Vector<T> rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return rightSide.Negate();
	}

	public static Vector<T> operator -(Vector<T> leftSide, Vector<T> rightSide)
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
		return leftSide.Subtract(rightSide);
	}

	public static Vector<T> operator *(Vector<T> leftSide, T rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return leftSide.Multiply(rightSide);
	}

	public static Vector<T> operator *(T leftSide, Vector<T> rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return rightSide.Multiply(leftSide);
	}

	public static T operator *(Vector<T> leftSide, Vector<T> rightSide)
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

	public static Vector<T> operator /(Vector<T> leftSide, T rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return leftSide.Divide(rightSide);
	}

	public static Vector<T> operator %(Vector<T> leftSide, T rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return leftSide.Modulus(rightSide);
	}

	public abstract T Norm(double p);

	public abstract Vector<T> Normalize(double p);

	public Vector<T> Conjugate()
	{
		Vector<T> vector = CreateVector(Count);
		Conjugate(vector);
		return vector;
	}

	public virtual void Conjugate(Vector<T> target)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		if (Count != target.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "target");
		}
		DoConjugate(target);
	}

	protected abstract void DoConjugate(Vector<T> target);

	public Vector<T> Clone()
	{
		Vector<T> vector = CreateVector(Count);
		CopyTo(vector);
		return vector;
	}

	public virtual void CopyTo(Vector<T> target)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		if (Count != target.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "target");
		}
		if (!object.ReferenceEquals(this, target))
		{
			CommonParallel.For(0, Count, (int index) =>
			{
				target[index] = this[index];
			});
		}
	}

	public virtual void CopyTo(Vector<T> destination, int offset, int destinationOffset, int count)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (offset >= Count)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (offset + count > Count)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (destinationOffset >= destination.Count)
		{
			throw new ArgumentOutOfRangeException("destinationOffset");
		}
		if (destinationOffset + count > destination.Count)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (object.ReferenceEquals(this, destination))
		{
			Vector<T> tmpVector = destination.CreateVector(destination.Count);
			CopyTo(tmpVector);
			CommonParallel.For(0, count, (int index) =>
			{
				destination[destinationOffset + index] = tmpVector[offset + index];
			});
		}
		else
		{
			CommonParallel.For(0, count, (int index) =>
			{
				destination[destinationOffset + index] = this[offset + index];
			});
		}
	}

	public virtual T[] ToArray()
	{
		T[] array = new T[Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = At(i);
		}
		return array;
	}

	public virtual Matrix<T> ToColumnMatrix()
	{
		Matrix<T> matrix = CreateMatrix(Count, 1);
		for (int i = 0; i < Count; i++)
		{
			matrix[i, 0] = this[i];
		}
		return matrix;
	}

	public virtual Matrix<T> ToRowMatrix()
	{
		Matrix<T> matrix = CreateMatrix(1, Count);
		for (int i = 0; i < Count; i++)
		{
			matrix[0, i] = this[i];
		}
		return matrix;
	}

	public virtual Vector<T> SubVector(int index, int length)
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
			throw new ArgumentOutOfRangeException("index");
		}
		Vector<T> result = CreateVector(length);
		CommonParallel.For(index, index + length, (int i) =>
		{
			result[i - index] = this[i];
		});
		return result;
	}

	public virtual void SetValues(T[] values)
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
			this[i] = values[i];
		});
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public virtual IEnumerator<T> GetEnumerator()
	{
		for (int index = 0; index < Count; index++)
		{
			yield return this[index];
		}
	}

	public virtual IEnumerable<Tuple<int, T>> GetIndexedEnumerator()
	{
		for (int i = 0; i < Count; i++)
		{
			yield return new Tuple<int, T>(i, this[i]);
		}
	}

	public virtual bool Equals(Vector<T> other)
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
		for (int i = 0; i < Count; i++)
		{
			if (!this[i].Equals(other[i]))
			{
				return false;
			}
		}
		return true;
	}

	public string ToString(IFormatProvider formatProvider)
	{
		return ToString(null, formatProvider);
	}

	public virtual string ToString(string format, IFormatProvider formatProvider)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < Count; i++)
		{
			stringBuilder.Append(this[i].ToString(format, formatProvider));
			if (i != Count - 1)
			{
				stringBuilder.Append(formatProvider.GetTextInfo().ListSeparator);
			}
		}
		return stringBuilder.ToString();
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as Vector<T>);
	}

	public override int GetHashCode()
	{
		int num = Math.Min(Count, 20);
		long num2 = 0L;
		for (int i = 0; i < num; i++)
		{
			num2 ^= Precision.DoubleToInt64Bits(this[i].GetHashCode());
		}
		return BitConverter.ToInt32(BitConverter.GetBytes(num2), 4);
	}

	public override string ToString()
	{
		return ToString(null, null);
	}

	public virtual void Clear()
	{
		CommonParallel.For(0, Count, (int index) =>
		{
			this[index] = default;
		});
	}

	protected internal abstract T At(int index);

	protected internal abstract void At(int index, T value);
}
