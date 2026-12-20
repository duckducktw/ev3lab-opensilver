using System;
using System.Collections.Generic;
using System.Text;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Generic;

[Serializable]
public abstract class Matrix<T> : IFormattable, IEquatable<Matrix<T>> where T : struct, IEquatable<T>, IFormattable
{
	private static readonly T One = Common.SetOne<T>();

	private static readonly T Zero = default;

	public virtual int ColumnCount { get; private set; }

	public virtual int RowCount { get; private set; }

	public virtual T this[int row, int column]
	{
		get
		{
			RangeCheck(row, column);
			return At(row, column);
		}
		set
		{
			RangeCheck(row, column);
			At(row, column, value);
		}
	}

	public virtual bool IsSymmetric
	{
		get
		{
			if (RowCount != ColumnCount)
			{
				return false;
			}
			for (int i = 0; i < RowCount; i++)
			{
				for (int j = i + 1; j < ColumnCount; j++)
				{
					if (!At(i, j).Equals(At(j, i)))
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	protected Matrix(int rows, int columns)
	{
		if (rows <= 0)
		{
			throw new ArgumentOutOfRangeException(Resources.MatrixRowsMustBePositive);
		}
		if (columns <= 0)
		{
			throw new ArgumentOutOfRangeException(Resources.MatrixColumnsMustBePositive);
		}
		RowCount = rows;
		ColumnCount = columns;
	}

	protected Matrix(int order)
	{
		if (order <= 0)
		{
			throw new ArgumentOutOfRangeException(Resources.MatrixRowsOrColumnsMustBePositive);
		}
		RowCount = order;
		ColumnCount = order;
	}

	public abstract T At(int row, int column);

	public abstract void At(int row, int column, T value);

	public virtual Matrix<T> Clone()
	{
		Matrix<T> matrix = CreateMatrix(RowCount, ColumnCount);
		CopyTo(matrix);
		return matrix;
	}

	public virtual void CopyTo(Matrix<T> target)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		if (object.ReferenceEquals(this, target))
		{
			return;
		}
		if (RowCount != target.RowCount || ColumnCount != target.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "target");
		}
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				target.At(i, j, At(i, j));
			}
		}
	}

	public abstract Matrix<T> CreateMatrix(int numberOfRows, int numberOfColumns);

	public abstract Vector<T> CreateVector(int size);

	public override string ToString()
	{
		return ToString(null);
	}

	public virtual Vector<T> Row(int index)
	{
		Vector<T> result = CreateVector(ColumnCount);
		Row(index, 0, ColumnCount, result);
		return result;
	}

	public virtual void Row(int index, Vector<T> result)
	{
		Row(index, 0, ColumnCount, result);
	}

	public virtual Vector<T> Row(int rowIndex, int columnIndex, int length)
	{
		Vector<T> result = CreateVector(length);
		Row(rowIndex, columnIndex, length, result);
		return result;
	}

	public virtual void Row(int rowIndex, int columnIndex, int length, Vector<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (rowIndex >= RowCount || rowIndex < 0)
		{
			throw new ArgumentOutOfRangeException("rowIndex");
		}
		if (columnIndex >= ColumnCount || columnIndex < 0)
		{
			throw new ArgumentOutOfRangeException("columnIndex");
		}
		if (columnIndex + length > ColumnCount)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		if (result.Count < length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "result");
		}
		int num = columnIndex;
		int num2 = 0;
		while (num < columnIndex + length)
		{
			result[num2] = At(rowIndex, num);
			num++;
			num2++;
		}
	}

	public virtual Vector<T> Column(int index)
	{
		Vector<T> result = CreateVector(RowCount);
		Column(index, 0, RowCount, result);
		return result;
	}

	public virtual void Column(int index, Vector<T> result)
	{
		Column(index, 0, RowCount, result);
	}

	public virtual Vector<T> Column(int columnIndex, int rowIndex, int length)
	{
		Vector<T> result = CreateVector(length);
		Column(columnIndex, rowIndex, length, result);
		return result;
	}

	public virtual void Column(int columnIndex, int rowIndex, int length, Vector<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (columnIndex >= ColumnCount || columnIndex < 0)
		{
			throw new ArgumentOutOfRangeException("columnIndex");
		}
		if (rowIndex >= RowCount || rowIndex < 0)
		{
			throw new ArgumentOutOfRangeException("rowIndex");
		}
		if (rowIndex + length > RowCount)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		if (result.Count < length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "result");
		}
		int num = rowIndex;
		int num2 = 0;
		while (num < rowIndex + length)
		{
			result[num2] = At(num, columnIndex);
			num++;
			num2++;
		}
	}

	public virtual Matrix<T> LowerTriangle()
	{
		Matrix<T> matrix = CreateMatrix(RowCount, ColumnCount);
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j <= i && j < ColumnCount; j++)
			{
				matrix.At(i, j, At(i, j));
			}
		}
		return matrix;
	}

	public virtual void LowerTriangle(Matrix<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, (i >= j) ? At(i, j) : default(T));
			}
		}
	}

	public virtual Matrix<T> UpperTriangle()
	{
		Matrix<T> matrix = CreateMatrix(RowCount, ColumnCount);
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = i; j < ColumnCount; j++)
			{
				matrix.At(i, j, At(i, j));
			}
		}
		return matrix;
	}

	public virtual void UpperTriangle(Matrix<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, (i <= j) ? At(i, j) : default(T));
			}
		}
	}

	public virtual Matrix<T> SubMatrix(int rowIndex, int rowLength, int columnIndex, int columnLength)
	{
		if (rowIndex >= RowCount || rowIndex < 0)
		{
			throw new ArgumentOutOfRangeException("rowIndex");
		}
		if (columnIndex >= ColumnCount || columnIndex < 0)
		{
			throw new ArgumentOutOfRangeException("columnIndex");
		}
		if (rowLength < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "rowLength");
		}
		if (columnLength < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "columnLength");
		}
		int num = columnIndex + columnLength;
		int num2 = rowIndex + rowLength;
		if (num2 > RowCount)
		{
			throw new ArgumentOutOfRangeException("rowLength");
		}
		if (num > ColumnCount)
		{
			throw new ArgumentOutOfRangeException("columnLength");
		}
		Matrix<T> matrix = CreateMatrix(rowLength, columnLength);
		for (int i = columnIndex; i < num; i++)
		{
			int num3 = rowIndex;
			int num4 = 0;
			while (num3 < num2)
			{
				matrix.At(num4, i - columnIndex, At(num3, i));
				num3++;
				num4++;
			}
		}
		return matrix;
	}

	public virtual IEnumerable<Tuple<int, Vector<T>>> ColumnEnumerator()
	{
		for (int i = 0; i < ColumnCount; i++)
		{
			yield return new Tuple<int, Vector<T>>(i, Column(i));
		}
	}

	public virtual IEnumerable<Tuple<int, Vector<T>>> ColumnEnumerator(int index, int length)
	{
		if (index >= ColumnCount || index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (index + length > ColumnCount)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		int maxIndex = index + length;
		for (int i = index; i < maxIndex; i++)
		{
			yield return new Tuple<int, Vector<T>>(i, Column(i));
		}
	}

	public virtual IEnumerable<Tuple<int, Vector<T>>> RowEnumerator(int index, int length)
	{
		if (index >= RowCount || index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (index + length > RowCount)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		if (length < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "length");
		}
		int maxi = index + length;
		for (int i = index; i < maxi; i++)
		{
			yield return new Tuple<int, Vector<T>>(i, Row(i));
		}
	}

	public virtual IEnumerable<Tuple<int, Vector<T>>> RowEnumerator()
	{
		for (int i = 0; i < RowCount; i++)
		{
			yield return new Tuple<int, Vector<T>>(i, Row(i));
		}
	}

	public virtual Vector<T> Diagonal()
	{
		int num = Math.Min(RowCount, ColumnCount);
		Vector<T> vector = CreateVector(num);
		for (int i = 0; i < num; i++)
		{
			vector[i] = At(i, i);
		}
		return vector;
	}

	public virtual Matrix<T> StrictlyLowerTriangle()
	{
		Matrix<T> matrix = CreateMatrix(RowCount, ColumnCount);
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < i; j++)
			{
				matrix.At(i, j, At(i, j));
			}
		}
		return matrix;
	}

	public virtual void StrictlyLowerTriangle(Matrix<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, (i > j) ? At(i, j) : default(T));
			}
		}
	}

	public virtual Matrix<T> StrictlyUpperTriangle()
	{
		Matrix<T> matrix = CreateMatrix(RowCount, ColumnCount);
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = i + 1; j < ColumnCount; j++)
			{
				matrix.At(i, j, At(i, j));
			}
		}
		return matrix;
	}

	public virtual void StrictlyUpperTriangle(Matrix<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, (i < j) ? At(i, j) : default(T));
			}
		}
	}

	public virtual Matrix<T> InsertColumn(int columnIndex, Vector<T> column)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		if (columnIndex < 0 || columnIndex > ColumnCount)
		{
			throw new ArgumentOutOfRangeException("columnIndex");
		}
		if (column.Count != RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension, "column");
		}
		Matrix<T> matrix = CreateMatrix(RowCount, ColumnCount + 1);
		for (int i = 0; i < columnIndex; i++)
		{
			matrix.SetColumn(i, Column(i));
		}
		matrix.SetColumn(columnIndex, column);
		for (int j = columnIndex + 1; j < ColumnCount + 1; j++)
		{
			matrix.SetColumn(j, Column(j - 1));
		}
		return matrix;
	}

	public virtual void SetColumn(int columnIndex, T[] column)
	{
		if (columnIndex < 0 || columnIndex >= ColumnCount)
		{
			throw new ArgumentOutOfRangeException("columnIndex");
		}
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		if (column.Length != RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension, "column");
		}
		for (int i = 0; i < RowCount; i++)
		{
			At(i, columnIndex, column[i]);
		}
	}

	public virtual void SetColumn(int columnIndex, Vector<T> column)
	{
		if (columnIndex < 0 || columnIndex >= ColumnCount)
		{
			throw new ArgumentOutOfRangeException("columnIndex");
		}
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		if (column.Count != RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension, "column");
		}
		for (int i = 0; i < RowCount; i++)
		{
			At(i, columnIndex, column[i]);
		}
	}

	public virtual Matrix<T> InsertRow(int rowIndex, Vector<T> row)
	{
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		if (rowIndex < 0 || rowIndex > RowCount)
		{
			throw new ArgumentOutOfRangeException("rowIndex");
		}
		if (row.Count != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension, "row");
		}
		Matrix<T> matrix = CreateMatrix(RowCount + 1, ColumnCount);
		for (int i = 0; i < rowIndex; i++)
		{
			matrix.SetRow(i, Row(i));
		}
		matrix.SetRow(rowIndex, row);
		for (int j = rowIndex + 1; j < RowCount + 1; j++)
		{
			matrix.SetRow(j, Row(j - 1));
		}
		return matrix;
	}

	public virtual void SetRow(int rowIndex, Vector<T> row)
	{
		if (rowIndex < 0 || rowIndex >= RowCount)
		{
			throw new ArgumentOutOfRangeException("rowIndex");
		}
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		if (row.Count != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension, "row");
		}
		for (int i = 0; i < ColumnCount; i++)
		{
			At(rowIndex, i, row[i]);
		}
	}

	public virtual void SetRow(int rowIndex, T[] row)
	{
		if (rowIndex < 0 || rowIndex >= RowCount)
		{
			throw new ArgumentOutOfRangeException("rowIndex");
		}
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		if (row.Length != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension, "row");
		}
		for (int i = 0; i < ColumnCount; i++)
		{
			At(rowIndex, i, row[i]);
		}
	}

	public virtual void SetSubMatrix(int rowIndex, int rowLength, int columnIndex, int columnLength, Matrix<T> subMatrix)
	{
		if (rowIndex >= RowCount || rowIndex < 0)
		{
			throw new ArgumentOutOfRangeException("rowIndex");
		}
		if (columnIndex >= ColumnCount || columnIndex < 0)
		{
			throw new ArgumentOutOfRangeException("columnIndex");
		}
		if (rowLength < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "rowLength");
		}
		if (columnLength < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "columnLength");
		}
		if (subMatrix == null)
		{
			throw new ArgumentNullException("subMatrix");
		}
		if (columnLength > subMatrix.ColumnCount)
		{
			throw new ArgumentOutOfRangeException("columnLength", "columnLength can be at most the number of columns in subMatrix.");
		}
		if (rowLength > subMatrix.RowCount)
		{
			throw new ArgumentOutOfRangeException("rowLength", "rowLength can be at most the number of rows in subMatrix.");
		}
		int num = columnIndex + columnLength;
		int num2 = rowIndex + rowLength;
		if (num2 > RowCount)
		{
			throw new ArgumentOutOfRangeException("rowLength");
		}
		if (num > ColumnCount)
		{
			throw new ArgumentOutOfRangeException("columnLength");
		}
		for (int i = columnIndex; i < num; i++)
		{
			int num3 = rowIndex;
			int num4 = 0;
			while (num3 < num2)
			{
				At(num3, i, subMatrix[num4, i - columnIndex]);
				num3++;
				num4++;
			}
		}
	}

	public virtual void SetDiagonal(Vector<T> source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		int num = Math.Min(RowCount, ColumnCount);
		if (source.Count != num)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "source");
		}
		for (int i = 0; i < num; i++)
		{
			At(i, i, source[i]);
		}
	}

	public virtual void SetDiagonal(T[] source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		int num = Math.Min(RowCount, ColumnCount);
		if (source.Length != num)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "source");
		}
		for (int i = 0; i < num; i++)
		{
			At(i, i, source[i]);
		}
	}

	public virtual T[,] ToArray()
	{
		T[,] ret = new T[RowCount, ColumnCount];
		CommonParallel.For(0, ColumnCount, (int j) =>
		{
			for (int i = 0; i < RowCount; i++)
			{
				ret[i, j] = At(i, j);
			}
		});
		return ret;
	}

	public virtual T[] ToColumnWiseArray()
	{
		T[] array = new T[RowCount * ColumnCount];
		foreach (Tuple<int, Vector<T>> item in ColumnEnumerator())
		{
			int num = item.Item1 * RowCount;
			foreach (Tuple<int, T> item2 in item.Item2.GetIndexedEnumerator())
			{
				array[num + item2.Item1] = item2.Item2;
			}
		}
		return array;
	}

	public virtual T[] ToRowWiseArray()
	{
		T[] array = new T[RowCount * ColumnCount];
		foreach (Tuple<int, Vector<T>> item in RowEnumerator())
		{
			int num = item.Item1 * ColumnCount;
			foreach (Tuple<int, T> item2 in item.Item2.GetIndexedEnumerator())
			{
				array[num + item2.Item1] = item2.Item2;
			}
		}
		return array;
	}

	public virtual bool Equals(Matrix<T> other)
	{
		if (other == null)
		{
			return false;
		}
		if (ColumnCount != other.ColumnCount || RowCount != other.RowCount)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				if (!At(i, j).Equals(other.At(i, j)))
				{
					return false;
				}
			}
		}
		return true;
	}

	public virtual string ToString(string format, IFormatProvider formatProvider = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				stringBuilder.Append(At(i, j).ToString(format, formatProvider));
				if (j != ColumnCount - 1)
				{
					stringBuilder.Append(formatProvider.GetTextInfo().ListSeparator);
				}
			}
			if (i != RowCount - 1)
			{
				stringBuilder.Append(Environment.NewLine);
			}
		}
		return stringBuilder.ToString();
	}

	private void RangeCheck(int row, int column)
	{
		if (row < 0 || row >= RowCount)
		{
			throw new ArgumentOutOfRangeException("row");
		}
		if (column < 0 || column >= ColumnCount)
		{
			throw new ArgumentOutOfRangeException("column");
		}
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as Matrix<T>);
	}

	public override int GetHashCode()
	{
		int num = Math.Min(RowCount * ColumnCount, 25);
		long num2 = 0L;
		for (int i = 0; i < num; i++)
		{
			int num3 = i % ColumnCount;
			int row = (i - num3) / RowCount;
			num2 ^= Precision.DoubleToInt64Bits(this[row, num3].GetHashCode());
		}
		return BitConverter.ToInt32(BitConverter.GetBytes(num2), 4);
	}

	public virtual void Clear()
	{
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				At(i, j, default);
			}
		}
	}

	public virtual Matrix<T> Transpose()
	{
		Matrix<T> matrix = CreateMatrix(ColumnCount, RowCount);
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				matrix.At(i, j, At(j, i));
			}
		}
		return matrix;
	}

	public abstract Matrix<T> ConjugateTranspose();

	public virtual void PermuteRows(Permutation p)
	{
		if (p.Dimension != RowCount)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "p");
		}
		int[] array = p.ToInversions();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != i)
			{
				int row = array[i];
				for (int j = 0; j < ColumnCount; j++)
				{
					T value = At(row, j);
					At(row, j, At(i, j));
					At(i, j, value);
				}
			}
		}
	}

	public virtual void PermuteColumns(Permutation p)
	{
		if (p.Dimension != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "p");
		}
		int[] array = p.ToInversions();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != i)
			{
				int column = array[i];
				for (int j = 0; j < RowCount; j++)
				{
					T value = At(j, column);
					At(j, column, At(j, i));
					At(j, i, value);
				}
			}
		}
	}

	public virtual Matrix<T> Append(Matrix<T> right)
	{
		if (right == null)
		{
			throw new ArgumentNullException("right");
		}
		if (right.RowCount != RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension);
		}
		Matrix<T> result = CreateMatrix(RowCount, ColumnCount + right.ColumnCount);
		Append(right, result);
		return result;
	}

	public virtual void Append(Matrix<T> right, Matrix<T> result)
	{
		if (right == null)
		{
			throw new ArgumentNullException("right");
		}
		if (right.RowCount != RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension);
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.ColumnCount != ColumnCount + right.ColumnCount || result.RowCount != RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension);
		}
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j));
			}
		}
		for (int k = 0; k < RowCount; k++)
		{
			for (int l = 0; l < right.ColumnCount; l++)
			{
				result.At(k, l + ColumnCount, right.At(k, l));
			}
		}
	}

	public virtual Matrix<T> Stack(Matrix<T> lower)
	{
		if (lower == null)
		{
			throw new ArgumentNullException("lower");
		}
		if (lower.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension, "lower");
		}
		Matrix<T> result = CreateMatrix(RowCount + lower.RowCount, ColumnCount);
		Stack(lower, result);
		return result;
	}

	public virtual void Stack(Matrix<T> lower, Matrix<T> result)
	{
		if (lower == null)
		{
			throw new ArgumentNullException("lower");
		}
		if (lower.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension, "lower");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount + lower.RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j));
			}
		}
		for (int k = 0; k < lower.RowCount; k++)
		{
			for (int l = 0; l < ColumnCount; l++)
			{
				result.At(k + RowCount, l, lower.At(k, l));
			}
		}
	}

	public virtual Matrix<T> DiagonalStack(Matrix<T> lower)
	{
		if (lower == null)
		{
			throw new ArgumentNullException("lower");
		}
		Matrix<T> result = CreateMatrix(RowCount + lower.RowCount, ColumnCount + lower.ColumnCount);
		DiagonalStack(lower, result);
		return result;
	}

	public virtual void DiagonalStack(Matrix<T> lower, Matrix<T> result)
	{
		if (lower == null)
		{
			throw new ArgumentNullException("lower");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount + lower.RowCount || result.ColumnCount != ColumnCount + lower.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		for (int i = 0; i < RowCount; i++)
		{
			for (int j = 0; j < ColumnCount; j++)
			{
				result.At(i, j, At(i, j));
			}
		}
		for (int k = 0; k < lower.RowCount; k++)
		{
			for (int l = 0; l < lower.ColumnCount; l++)
			{
				result.At(k + RowCount, l + ColumnCount, lower.At(k, l));
			}
		}
	}

	public abstract T L1Norm();

	public virtual T L2Norm()
	{
		return Svd<T>.Create(this, computeVectors: false).Norm2;
	}

	public abstract T FrobeniusNorm();

	public abstract T InfinityNorm();

	public virtual IEnumerable<Tuple<int, int, T>> IndexedEnumerator()
	{
		for (int row = 0; row < RowCount; row++)
		{
			for (int column = 0; column < ColumnCount; column++)
			{
				yield return new Tuple<int, int, T>(row, column, At(row, column));
			}
		}
	}

	public virtual Matrix<T> Add(Matrix<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (other.RowCount != RowCount || other.ColumnCount != ColumnCount)
		{
			throw new ArgumentOutOfRangeException(Resources.ArgumentMatrixDimensions);
		}
		Matrix<T> result = CreateMatrix(RowCount, ColumnCount);
		DoAdd(other, result);
		return result;
	}

	public virtual void Add(Matrix<T> other, Matrix<T> result)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (other.RowCount != RowCount || other.ColumnCount != ColumnCount)
		{
			throw new ArgumentOutOfRangeException("other", Resources.ArgumentMatrixDimensions);
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentOutOfRangeException("result", Resources.ArgumentMatrixDimensions);
		}
		DoAdd(other, result);
	}

	protected abstract void DoAdd(Matrix<T> other, Matrix<T> result);

	public virtual Matrix<T> Subtract(Matrix<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (other.RowCount != RowCount || other.ColumnCount != ColumnCount)
		{
			throw new ArgumentOutOfRangeException(Resources.ArgumentMatrixDimensions);
		}
		Matrix<T> result = CreateMatrix(RowCount, ColumnCount);
		DoSubtract(other, result);
		return result;
	}

	public virtual void Subtract(Matrix<T> other, Matrix<T> result)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (other.RowCount != RowCount || other.ColumnCount != ColumnCount)
		{
			throw new ArgumentOutOfRangeException(Resources.ArgumentMatrixDimensions);
		}
		DoSubtract(other, result);
	}

	protected abstract void DoSubtract(Matrix<T> other, Matrix<T> result);

	public virtual Matrix<T> Multiply(T scalar)
	{
		if (scalar.Equals(One))
		{
			return Clone();
		}
		if (scalar.Equals(Zero))
		{
			return CreateMatrix(RowCount, ColumnCount);
		}
		Matrix<T> result = CreateMatrix(RowCount, ColumnCount);
		DoMultiply(scalar, result);
		return result;
	}

	public virtual void Multiply(T scalar, Matrix<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension, "result");
		}
		if (result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension, "result");
		}
		if (scalar.Equals(One))
		{
			CopyTo(result);
		}
		else if (scalar.Equals(Zero))
		{
			result.Clear();
		}
		else
		{
			DoMultiply(scalar, result);
		}
	}

	public virtual Matrix<T> Divide(T scalar)
	{
		if (scalar.Equals(One))
		{
			return Clone();
		}
		if (scalar.Equals(Zero))
		{
			throw new DivideByZeroException();
		}
		Matrix<T> result = CreateMatrix(RowCount, ColumnCount);
		DoDivide(scalar, result);
		return result;
	}

	public virtual void Divide(T scalar, Matrix<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension, "result");
		}
		if (result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension, "result");
		}
		if (scalar.Equals(One))
		{
			CopyTo(result);
			return;
		}
		if (scalar.Equals(Zero))
		{
			throw new DivideByZeroException();
		}
		DoDivide(scalar, result);
	}

	protected abstract void DoDivide(T scalar, Matrix<T> result);

	protected abstract void DoMultiply(T scalar, Matrix<T> result);

	public virtual Vector<T> Multiply(Vector<T> rightSide)
	{
		Vector<T> result = CreateVector(RowCount);
		Multiply(rightSide, result);
		return result;
	}

	public virtual void Multiply(Vector<T> rightSide, Vector<T> result)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		if (ColumnCount != rightSide.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "rightSide");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (RowCount != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		if (object.ReferenceEquals(rightSide, result))
		{
			Vector<T> vector = result.CreateVector(result.Count);
			Multiply(rightSide, vector);
			vector.CopyTo(result);
		}
		else
		{
			DoMultiply(rightSide, result);
		}
	}

	protected abstract void DoMultiply(Vector<T> rightSide, Vector<T> result);

	public virtual Vector<T> LeftMultiply(Vector<T> leftSide)
	{
		Vector<T> result = CreateVector(ColumnCount);
		LeftMultiply(leftSide, result);
		return result;
	}

	public virtual void LeftMultiply(Vector<T> leftSide, Vector<T> result)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		if (RowCount != leftSide.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "leftSide");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (ColumnCount != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		if (object.ReferenceEquals(leftSide, result))
		{
			Vector<T> vector = result.CreateVector(result.Count);
			LeftMultiply(leftSide, vector);
			vector.CopyTo(result);
		}
		else
		{
			DoLeftMultiply(leftSide, result);
		}
	}

	protected abstract void DoLeftMultiply(Vector<T> leftSide, Vector<T> result);

	public virtual void Multiply(Matrix<T> other, Matrix<T> result)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (ColumnCount != other.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (result.RowCount != RowCount || result.ColumnCount != other.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (object.ReferenceEquals(this, result) || object.ReferenceEquals(other, result))
		{
			Matrix<T> matrix = result.CreateMatrix(result.RowCount, result.ColumnCount);
			Multiply(other, matrix);
			matrix.CopyTo(result);
		}
		else
		{
			DoMultiply(other, result);
		}
	}

	public virtual Matrix<T> Multiply(Matrix<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (ColumnCount != other.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		Matrix<T> result = CreateMatrix(RowCount, other.ColumnCount);
		Multiply(other, result);
		return result;
	}

	protected abstract void DoMultiply(Matrix<T> other, Matrix<T> result);

	public virtual void TransposeAndMultiply(Matrix<T> other, Matrix<T> result)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (ColumnCount != other.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (result.RowCount != RowCount || result.ColumnCount != other.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (object.ReferenceEquals(this, result) || object.ReferenceEquals(other, result))
		{
			Matrix<T> matrix = result.CreateMatrix(result.RowCount, result.ColumnCount);
			TransposeAndMultiply(other, matrix);
			matrix.CopyTo(result);
		}
		else
		{
			DoTransposeAndMultiply(other, result);
		}
	}

	public virtual Matrix<T> TransposeAndMultiply(Matrix<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (ColumnCount != other.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		Matrix<T> result = CreateMatrix(RowCount, other.RowCount);
		TransposeAndMultiply(other, result);
		return result;
	}

	protected abstract void DoTransposeAndMultiply(Matrix<T> other, Matrix<T> result);

	public virtual Vector<T> TransposeThisAndMultiply(Vector<T> rightSide)
	{
		Vector<T> result = CreateVector(RowCount);
		TransposeThisAndMultiply(rightSide, result);
		return result;
	}

	public virtual void TransposeThisAndMultiply(Vector<T> rightSide, Vector<T> result)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		if (RowCount != rightSide.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "rightSide");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (ColumnCount != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		if (object.ReferenceEquals(rightSide, result))
		{
			Vector<T> vector = result.CreateVector(result.Count);
			TransposeThisAndMultiply(rightSide, vector);
			vector.CopyTo(result);
		}
		else
		{
			DoTransposeThisAndMultiply(rightSide, result);
		}
	}

	protected abstract void DoTransposeThisAndMultiply(Vector<T> rightSide, Vector<T> result);

	public virtual void TransposeThisAndMultiply(Matrix<T> other, Matrix<T> result)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (RowCount != other.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (result.RowCount != ColumnCount || result.ColumnCount != other.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (object.ReferenceEquals(this, result) || object.ReferenceEquals(other, result))
		{
			Matrix<T> matrix = result.CreateMatrix(result.RowCount, result.ColumnCount);
			TransposeThisAndMultiply(other, matrix);
			matrix.CopyTo(result);
		}
		else
		{
			DoTransposeThisAndMultiply(other, result);
		}
	}

	public virtual Matrix<T> TransposeThisAndMultiply(Matrix<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (RowCount != other.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		Matrix<T> result = CreateMatrix(ColumnCount, other.ColumnCount);
		TransposeThisAndMultiply(other, result);
		return result;
	}

	protected abstract void DoTransposeThisAndMultiply(Matrix<T> other, Matrix<T> result);

	public virtual Matrix<T> Negate()
	{
		Matrix<T> result = CreateMatrix(RowCount, ColumnCount);
		DoNegate(result);
		return result;
	}

	public virtual void Negate(Matrix<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		DoNegate(result);
	}

	protected abstract void DoNegate(Matrix<T> result);

	public static Matrix<T> operator +(Matrix<T> leftSide, Matrix<T> rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		if (leftSide.RowCount != rightSide.RowCount || leftSide.ColumnCount != rightSide.ColumnCount)
		{
			throw new ArgumentOutOfRangeException(Resources.ArgumentMatrixDimensions);
		}
		return leftSide.Add(rightSide);
	}

	public static Matrix<T> operator +(Matrix<T> rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return rightSide.Clone();
	}

	public static Matrix<T> operator -(Matrix<T> leftSide, Matrix<T> rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		if (leftSide.RowCount != rightSide.RowCount || leftSide.ColumnCount != rightSide.ColumnCount)
		{
			throw new ArgumentOutOfRangeException(Resources.ArgumentMatrixDimensions);
		}
		return leftSide.Subtract(rightSide);
	}

	public static Matrix<T> operator -(Matrix<T> rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return rightSide.Negate();
	}

	public static Matrix<T> operator *(Matrix<T> leftSide, T rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return leftSide.Multiply(rightSide);
	}

	public static Matrix<T> operator *(T leftSide, Matrix<T> rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return rightSide.Multiply(leftSide);
	}

	public static Matrix<T> operator *(Matrix<T> leftSide, Matrix<T> rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		if (leftSide.ColumnCount != rightSide.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		return leftSide.Multiply(rightSide);
	}

	public static Vector<T> operator *(Matrix<T> leftSide, Vector<T> rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return leftSide.Multiply(rightSide);
	}

	public static Vector<T> operator *(Vector<T> leftSide, Matrix<T> rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return rightSide.LeftMultiply(leftSide);
	}

	public virtual Matrix<T> PointwiseMultiply(Matrix<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (ColumnCount != other.ColumnCount || RowCount != other.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "other");
		}
		Matrix<T> result = CreateMatrix(RowCount, ColumnCount);
		PointwiseMultiply(other, result);
		return result;
	}

	public virtual void PointwiseMultiply(Matrix<T> other, Matrix<T> result)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (ColumnCount != other.ColumnCount || RowCount != other.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		if (ColumnCount != result.ColumnCount || RowCount != result.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		DoPointwiseMultiply(other, result);
	}

	public virtual Matrix<T> PointwiseDivide(Matrix<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (ColumnCount != other.ColumnCount || RowCount != other.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "other");
		}
		Matrix<T> result = CreateMatrix(RowCount, ColumnCount);
		PointwiseDivide(other, result);
		return result;
	}

	protected abstract void DoPointwiseMultiply(Matrix<T> other, Matrix<T> result);

	public virtual void PointwiseDivide(Matrix<T> other, Matrix<T> result)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (ColumnCount != other.ColumnCount || RowCount != other.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		if (ColumnCount != result.ColumnCount || RowCount != result.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		DoPointwiseDivide(other, result);
	}

	protected abstract void DoPointwiseDivide(Matrix<T> other, Matrix<T> result);

	public Matrix<T> Modulus(T divisor)
	{
		Matrix<T> result = CreateMatrix(RowCount, ColumnCount);
		DoModulus(divisor, result);
		return result;
	}

	public void Modulus(T divisor, Matrix<T> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (ColumnCount != result.ColumnCount || RowCount != result.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		DoModulus(divisor, result);
	}

	protected abstract void DoModulus(T divisor, Matrix<T> result);

	public static Matrix<T> operator %(Matrix<T> leftSide, T rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return leftSide.Modulus(rightSide);
	}

	public virtual Matrix<T> Random(int numberOfRows, int numberOfColumns, IContinuousDistribution distribution)
	{
		if (numberOfRows < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "numberOfRows");
		}
		if (numberOfColumns < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "numberOfColumns");
		}
		Matrix<T> matrix = CreateMatrix(numberOfRows, numberOfColumns);
		DoRandom(matrix, distribution);
		return matrix;
	}

	protected abstract void DoRandom(Matrix<T> matrix, IContinuousDistribution distribution);

	public virtual Matrix<T> Random(int numberOfRows, int numberOfColumns, IDiscreteDistribution distribution)
	{
		if (numberOfRows < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "numberOfRows");
		}
		if (numberOfColumns < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "numberOfColumns");
		}
		Matrix<T> matrix = CreateMatrix(numberOfRows, numberOfColumns);
		DoRandom(matrix, distribution);
		return matrix;
	}

	protected abstract void DoRandom(Matrix<T> matrix, IDiscreteDistribution distribution);

	public abstract T Trace();

	public virtual int Rank()
	{
		return Svd<T>.Create(this, computeVectors: false).Rank;
	}

	public virtual T ConditionNumber()
	{
		return Svd<T>.Create(this, computeVectors: false).ConditionNumber;
	}

	public virtual T Determinant()
	{
		if (RowCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		return LU<T>.Create(this).Determinant;
	}

	public virtual Matrix<T> Inverse()
	{
		if (RowCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		return LU<T>.Create(this).Inverse();
	}

	public virtual Matrix<T> KroneckerProduct(Matrix<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		Matrix<T> result = CreateMatrix(RowCount * other.RowCount, ColumnCount * other.ColumnCount);
		KroneckerProduct(other, result);
		return result;
	}

	public virtual void KroneckerProduct(Matrix<T> other, Matrix<T> result)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount * other.RowCount || result.ColumnCount != ColumnCount * other.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				result.SetSubMatrix(j * other.RowCount, other.RowCount, i * other.ColumnCount, other.ColumnCount, At(j, i) * other);
			}
		}
	}

	public virtual Matrix<T> NormalizeColumns(int p)
	{
		if (p < 1)
		{
			throw new ArgumentOutOfRangeException("p", Resources.ArgumentMustBePositive);
		}
		Matrix<T> matrix = Clone();
		for (int i = 0; i < ColumnCount; i++)
		{
			matrix.SetColumn(i, Column(i).Normalize(p));
		}
		return matrix;
	}

	public virtual Matrix<T> NormalizeRows(int p)
	{
		if (p < 1)
		{
			throw new ArgumentOutOfRangeException("p", Resources.ArgumentMustBePositive);
		}
		Matrix<T> matrix = Clone();
		for (int i = 0; i < RowCount; i++)
		{
			matrix.SetRow(i, Row(i).Normalize(p));
		}
		return matrix;
	}
}
