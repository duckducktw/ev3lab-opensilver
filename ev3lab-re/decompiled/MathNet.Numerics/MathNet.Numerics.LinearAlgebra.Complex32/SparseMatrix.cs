using System;
using System.Collections.Generic;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Complex32;

[Serializable]
public class SparseMatrix : Matrix
{
	private readonly int[] _rowIndex = new int[0];

	private MathNet.Numerics.Complex32[] _nonZeroValues = new MathNet.Numerics.Complex32[0];

	private int[] _columnIndices = new int[0];

	public int NonZerosCount { get; private set; }

	public override bool IsSymmetric
	{
		get
		{
			if (RowCount != ColumnCount)
			{
				return false;
			}
			for (int i = 0; i < RowCount - 1; i++)
			{
				int num = _rowIndex[i];
				int num2 = _rowIndex[i + 1];
				if (num != num2 && !CheckIfOppositesAreEqual(num, num2, i))
				{
					return false;
				}
			}
			int num3 = _rowIndex.Length - 1;
			if (_rowIndex[num3] < NonZerosCount && !CheckIfOppositesAreEqual(_rowIndex[num3], NonZerosCount, num3))
			{
				return false;
			}
			return true;
		}
	}

	public SparseMatrix(int rows, int columns)
		: base(rows, columns)
	{
		_rowIndex = new int[rows];
	}

	public SparseMatrix(int order)
		: this(order, order)
	{
	}

	public SparseMatrix(int rows, int columns, MathNet.Numerics.Complex32 value)
		: this(rows, columns)
	{
		if (value == 0f)
		{
			return;
		}
		NonZerosCount = rows * columns;
		_nonZeroValues = new MathNet.Numerics.Complex32[NonZerosCount];
		_columnIndices = new int[NonZerosCount];
		int num = 0;
		int num2 = 0;
		while (num < _nonZeroValues.Length)
		{
			if (num2 == columns)
			{
				num2 = 0;
			}
			_nonZeroValues[num] = value;
			_columnIndices[num] = num2;
			num++;
			num2++;
		}
		for (int i = 0; i < _rowIndex.Length; i++)
		{
			_rowIndex[i] = (i + 1) * columns - columns;
		}
	}

	public SparseMatrix(int rows, int columns, MathNet.Numerics.Complex32[] array)
		: this(rows, columns)
	{
		if (rows * columns > array.Length)
		{
			throw new ArgumentOutOfRangeException(Resources.ArgumentMatrixDimensions);
		}
		for (int i = 0; i < rows; i++)
		{
			for (int j = 0; j < columns; j++)
			{
				SetValueAt(i, j, array[i + j * rows]);
			}
		}
	}

	public SparseMatrix(MathNet.Numerics.Complex32[,] array)
		: this(array.GetLength(0), array.GetLength(1))
	{
		int length = array.GetLength(0);
		int length2 = array.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				SetValueAt(i, j, array[i, j]);
			}
		}
	}

	public SparseMatrix(Matrix<MathNet.Numerics.Complex32> matrix)
		: this(matrix.RowCount, matrix.ColumnCount)
	{
		SparseMatrix sparseMatrix = matrix as SparseMatrix;
		int rowCount = matrix.RowCount;
		int columnCount = matrix.ColumnCount;
		if (sparseMatrix == null)
		{
			for (int i = 0; i < rowCount; i++)
			{
				for (int j = 0; j < columnCount; j++)
				{
					SetValueAt(i, j, matrix.At(i, j));
				}
			}
		}
		else
		{
			NonZerosCount = sparseMatrix.NonZerosCount;
			_rowIndex = new int[rowCount];
			_columnIndices = new int[NonZerosCount];
			_nonZeroValues = new MathNet.Numerics.Complex32[NonZerosCount];
			Array.Copy(sparseMatrix._nonZeroValues, _nonZeroValues, NonZerosCount);
			Array.Copy(sparseMatrix._columnIndices, _columnIndices, NonZerosCount);
			Array.Copy(sparseMatrix._rowIndex, _rowIndex, rowCount);
		}
	}

	public override Matrix<MathNet.Numerics.Complex32> CreateMatrix(int numberOfRows, int numberOfColumns)
	{
		return new SparseMatrix(numberOfRows, numberOfColumns);
	}

	public override Vector<MathNet.Numerics.Complex32> CreateVector(int size)
	{
		return new SparseVector(size);
	}

	public override Matrix<MathNet.Numerics.Complex32> LowerTriangle()
	{
		Matrix<MathNet.Numerics.Complex32> result = CreateMatrix(RowCount, ColumnCount);
		LowerTriangleImpl(result);
		return result;
	}

	public override void LowerTriangle(Matrix<MathNet.Numerics.Complex32> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		if (object.ReferenceEquals(this, result))
		{
			Matrix<MathNet.Numerics.Complex32> matrix = result.CreateMatrix(result.RowCount, result.ColumnCount);
			LowerTriangle(matrix);
			matrix.CopyTo(result);
		}
		else
		{
			result.Clear();
			LowerTriangleImpl(result);
		}
	}

	private void LowerTriangleImpl(Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < result.RowCount; i++)
		{
			int num = _rowIndex[i];
			int num2 = ((i < _rowIndex.Length - 1) ? _rowIndex[i + 1] : NonZerosCount);
			for (int j = num; j < num2; j++)
			{
				if (i >= _columnIndices[j])
				{
					result.At(i, _columnIndices[j], _nonZeroValues[j]);
				}
			}
		}
	}

	public override Matrix<MathNet.Numerics.Complex32> UpperTriangle()
	{
		Matrix<MathNet.Numerics.Complex32> result = CreateMatrix(RowCount, ColumnCount);
		UpperTriangleImpl(result);
		return result;
	}

	public override void UpperTriangle(Matrix<MathNet.Numerics.Complex32> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		if (object.ReferenceEquals(this, result))
		{
			Matrix<MathNet.Numerics.Complex32> matrix = result.CreateMatrix(result.RowCount, result.ColumnCount);
			UpperTriangle(matrix);
			matrix.CopyTo(result);
		}
		else
		{
			result.Clear();
			UpperTriangleImpl(result);
		}
	}

	private void UpperTriangleImpl(Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < result.RowCount; i++)
		{
			int num = _rowIndex[i];
			int num2 = ((i < _rowIndex.Length - 1) ? _rowIndex[i + 1] : NonZerosCount);
			for (int j = num; j < num2; j++)
			{
				if (i <= _columnIndices[j])
				{
					result.At(i, _columnIndices[j], _nonZeroValues[j]);
				}
			}
		}
	}

	public override Matrix<MathNet.Numerics.Complex32> SubMatrix(int rowIndex, int rowLength, int columnIndex, int columnLength)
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
		SparseMatrix sparseMatrix = (SparseMatrix)CreateMatrix(rowLength, columnLength);
		int num3 = rowIndex;
		int num4 = 0;
		while (num3 < num2)
		{
			int num5 = _rowIndex[num3];
			int num6 = ((num3 < _rowIndex.Length - 1) ? _rowIndex[num3 + 1] : NonZerosCount);
			for (int i = num5; i < num6; i++)
			{
				if (_columnIndices[i] >= columnIndex && _columnIndices[i] < columnIndex + columnLength)
				{
					int column = _columnIndices[i] - columnIndex;
					sparseMatrix.SetValueAt(num4, column, _nonZeroValues[i]);
				}
			}
			num3++;
			num4++;
		}
		return sparseMatrix;
	}

	public override Matrix<MathNet.Numerics.Complex32> StrictlyLowerTriangle()
	{
		Matrix<MathNet.Numerics.Complex32> result = CreateMatrix(RowCount, ColumnCount);
		StrictlyLowerTriangleImpl(result);
		return result;
	}

	public override void StrictlyLowerTriangle(Matrix<MathNet.Numerics.Complex32> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		if (object.ReferenceEquals(this, result))
		{
			Matrix<MathNet.Numerics.Complex32> matrix = result.CreateMatrix(result.RowCount, result.ColumnCount);
			StrictlyLowerTriangle(matrix);
			matrix.CopyTo(result);
		}
		else
		{
			result.Clear();
			StrictlyLowerTriangleImpl(result);
		}
	}

	private void StrictlyLowerTriangleImpl(Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < result.RowCount; i++)
		{
			int num = _rowIndex[i];
			int num2 = ((i < _rowIndex.Length - 1) ? _rowIndex[i + 1] : NonZerosCount);
			for (int j = num; j < num2; j++)
			{
				if (i > _columnIndices[j])
				{
					result.At(i, _columnIndices[j], _nonZeroValues[j]);
				}
			}
		}
	}

	public override Matrix<MathNet.Numerics.Complex32> StrictlyUpperTriangle()
	{
		Matrix<MathNet.Numerics.Complex32> result = CreateMatrix(RowCount, ColumnCount);
		StrictlyUpperTriangleImpl(result);
		return result;
	}

	public override void StrictlyUpperTriangle(Matrix<MathNet.Numerics.Complex32> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		if (object.ReferenceEquals(this, result))
		{
			Matrix<MathNet.Numerics.Complex32> matrix = result.CreateMatrix(result.RowCount, result.ColumnCount);
			StrictlyUpperTriangle(matrix);
			matrix.CopyTo(result);
		}
		else
		{
			result.Clear();
			StrictlyUpperTriangleImpl(result);
		}
	}

	private void StrictlyUpperTriangleImpl(Matrix<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < result.RowCount; i++)
		{
			int num = _rowIndex[i];
			int num2 = ((i < _rowIndex.Length - 1) ? _rowIndex[i + 1] : NonZerosCount);
			for (int j = num; j < num2; j++)
			{
				if (i < _columnIndices[j])
				{
					result.At(i, _columnIndices[j], _nonZeroValues[j]);
				}
			}
		}
	}

	public override MathNet.Numerics.Complex32[] ToColumnWiseArray()
	{
		MathNet.Numerics.Complex32[] array = new MathNet.Numerics.Complex32[RowCount * ColumnCount];
		for (int i = 0; i < ColumnCount; i++)
		{
			for (int j = 0; j < RowCount; j++)
			{
				int num = FindItem(j, i);
				ref MathNet.Numerics.Complex32 reference = ref array[i * RowCount + j];
				reference = ((num >= 0) ? _nonZeroValues[num] : ((MathNet.Numerics.Complex32)0f));
			}
		}
		return array;
	}

	public override MathNet.Numerics.Complex32 At(int row, int column)
	{
		int num = FindItem(row, column);
		if (num < 0)
		{
			return 0f;
		}
		return _nonZeroValues[num];
	}

	public override void At(int row, int column, MathNet.Numerics.Complex32 value)
	{
		SetValueAt(row, column, value);
	}

	private void SetValueAt(int row, int column, MathNet.Numerics.Complex32 value)
	{
		int num = FindItem(row, column);
		if (num >= 0)
		{
			if (value == 0f)
			{
				DeleteItemByIndex(num, row);
			}
			else
			{
				_nonZeroValues[num] = value;
			}
		}
		else if (!(value == 0f))
		{
			num = ~num;
			if (NonZerosCount == _nonZeroValues.Length && NonZerosCount < RowCount * ColumnCount)
			{
				int newSize = Math.Min(_nonZeroValues.Length + GrowthSize(), RowCount * ColumnCount);
				Array.Resize(ref _nonZeroValues, newSize);
				Array.Resize(ref _columnIndices, newSize);
			}
			for (int num2 = NonZerosCount - 1; num2 > num - 1; num2--)
			{
				ref MathNet.Numerics.Complex32 reference = ref _nonZeroValues[num2 + 1];
				reference = _nonZeroValues[num2];
				_columnIndices[num2 + 1] = _columnIndices[num2];
			}
			_nonZeroValues[num] = value;
			_columnIndices[num] = column;
			NonZerosCount++;
			for (int i = row + 1; i < _rowIndex.Length; i++)
			{
				_rowIndex[i]++;
			}
		}
	}

	private void DeleteItemByIndex(int itemIndex, int row)
	{
		for (int i = itemIndex + 1; i < NonZerosCount; i++)
		{
			ref MathNet.Numerics.Complex32 reference = ref _nonZeroValues[i - 1];
			reference = _nonZeroValues[i];
			_columnIndices[i - 1] = _columnIndices[i];
		}
		for (int j = row + 1; j < _rowIndex.Length; j++)
		{
			_rowIndex[j]--;
		}
		NonZerosCount--;
		if (NonZerosCount > 1024 && NonZerosCount < _nonZeroValues.Length / 2)
		{
			Array.Resize(ref _nonZeroValues, NonZerosCount);
			Array.Resize(ref _columnIndices, NonZerosCount);
		}
	}

	private int FindItem(int row, int column)
	{
		int num = _rowIndex[row];
		int num2 = ((row < _rowIndex.Length - 1) ? _rowIndex[row + 1] : NonZerosCount);
		return Array.BinarySearch(_columnIndices, num, num2 - num, column);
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

	public override void Clear()
	{
		NonZerosCount = 0;
		Array.Clear(_rowIndex, 0, _rowIndex.Length);
	}

	public override void CopyTo(Matrix<MathNet.Numerics.Complex32> target)
	{
		if (!(target is SparseMatrix sparseMatrix))
		{
			base.CopyTo(target);
		}
		else if (!object.ReferenceEquals(this, target))
		{
			if (RowCount != target.RowCount || ColumnCount != target.ColumnCount)
			{
				throw new ArgumentException(Resources.ArgumentMatrixDimensions, "target");
			}
			sparseMatrix._nonZeroValues = new MathNet.Numerics.Complex32[NonZerosCount];
			sparseMatrix._columnIndices = new int[NonZerosCount];
			sparseMatrix.NonZerosCount = NonZerosCount;
			Array.Copy(_nonZeroValues, sparseMatrix._nonZeroValues, NonZerosCount);
			Array.Copy(_columnIndices, sparseMatrix._columnIndices, NonZerosCount);
			Array.Copy(_rowIndex, sparseMatrix._rowIndex, RowCount);
		}
	}

	public override int GetHashCode()
	{
		int num = Math.Min(NonZerosCount, 25);
		long num2 = 0L;
		for (int i = 0; i < num; i++)
		{
			num2 ^= Precision.DoubleToInt64Bits(_nonZeroValues[i].Magnitude);
		}
		return BitConverter.ToInt32(BitConverter.GetBytes(num2), 4);
	}

	public override Matrix<MathNet.Numerics.Complex32> Transpose()
	{
		SparseMatrix sparseMatrix = new SparseMatrix(ColumnCount, RowCount);
		sparseMatrix._columnIndices = new int[NonZerosCount];
		sparseMatrix._nonZeroValues = new MathNet.Numerics.Complex32[NonZerosCount];
		SparseMatrix sparseMatrix2 = sparseMatrix;
		for (int i = 0; i < _rowIndex.Length; i++)
		{
			int num = _rowIndex[i];
			int num2 = ((i < _rowIndex.Length - 1) ? _rowIndex[i + 1] : NonZerosCount);
			if (num != num2)
			{
				for (int j = num; j < num2; j++)
				{
					sparseMatrix2.SetValueAt(_columnIndices[j], i, _nonZeroValues[j]);
				}
			}
		}
		return sparseMatrix2;
	}

	public override MathNet.Numerics.Complex32 FrobeniusNorm()
	{
		SparseMatrix sparseMatrix = (SparseMatrix)Transpose();
		SparseMatrix sparseMatrix2 = this * sparseMatrix;
		float num = 0f;
		for (int i = 0; i < sparseMatrix2._rowIndex.Length; i++)
		{
			int num2 = sparseMatrix2._rowIndex[i];
			int num3 = ((i < sparseMatrix2._rowIndex.Length - 1) ? sparseMatrix2._rowIndex[i + 1] : sparseMatrix2.NonZerosCount);
			if (num2 == num3)
			{
				continue;
			}
			for (int j = num2; j < num3; j++)
			{
				if (i == sparseMatrix2._columnIndices[j])
				{
					num += sparseMatrix2._nonZeroValues[j].Magnitude;
				}
			}
		}
		num = Convert.ToSingle(Math.Sqrt(num));
		return num;
	}

	public override MathNet.Numerics.Complex32 InfinityNorm()
	{
		float num = 0f;
		for (int i = 0; i < _rowIndex.Length; i++)
		{
			int num2 = _rowIndex[i];
			int num3 = ((i < _rowIndex.Length - 1) ? _rowIndex[i + 1] : NonZerosCount);
			if (num2 != num3)
			{
				float num4 = 0f;
				for (int j = num2; j < num3; j++)
				{
					num4 += _nonZeroValues[j].Magnitude;
				}
				num = Math.Max(num, num4);
			}
		}
		return num;
	}

	public override void Row(int rowIndex, int columnIndex, int length, Vector<MathNet.Numerics.Complex32> result)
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
		int num = _rowIndex[rowIndex];
		int num2 = ((rowIndex < _rowIndex.Length - 1) ? _rowIndex[rowIndex + 1] : NonZerosCount);
		if (num == num2)
		{
			result.Clear();
			return;
		}
		int num3 = columnIndex;
		int num4 = 0;
		while (num3 < columnIndex + length)
		{
			int num5 = FindItem(rowIndex, num3);
			result[num4] = ((num5 >= 0) ? _nonZeroValues[num5] : ((MathNet.Numerics.Complex32)0f));
			num3++;
			num4++;
		}
	}

	public override void DiagonalStack(Matrix<MathNet.Numerics.Complex32> lower, Matrix<MathNet.Numerics.Complex32> result)
	{
		SparseMatrix sparseMatrix = lower as SparseMatrix;
		SparseMatrix sparseMatrix2 = result as SparseMatrix;
		if (sparseMatrix == null || sparseMatrix2 == null)
		{
			base.DiagonalStack(lower, result);
			return;
		}
		if (sparseMatrix2.RowCount != RowCount + sparseMatrix.RowCount || sparseMatrix2.ColumnCount != ColumnCount + sparseMatrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		sparseMatrix2.NonZerosCount = NonZerosCount + sparseMatrix.NonZerosCount;
		sparseMatrix2._nonZeroValues = new MathNet.Numerics.Complex32[sparseMatrix2.NonZerosCount];
		sparseMatrix2._columnIndices = new int[sparseMatrix2.NonZerosCount];
		Array.Copy(_nonZeroValues, 0, sparseMatrix2._nonZeroValues, 0, NonZerosCount);
		Array.Copy(sparseMatrix._nonZeroValues, 0, sparseMatrix2._nonZeroValues, NonZerosCount, sparseMatrix.NonZerosCount);
		Array.Copy(_columnIndices, 0, sparseMatrix2._columnIndices, 0, NonZerosCount);
		Array.Copy(_rowIndex, 0, sparseMatrix2._rowIndex, 0, RowCount);
		int num = NonZerosCount;
		int num2 = 0;
		while (num < sparseMatrix2.NonZerosCount)
		{
			sparseMatrix2._columnIndices[num] = sparseMatrix._columnIndices[num2] + ColumnCount;
			num++;
			num2++;
		}
		int num3 = RowCount;
		int num4 = 0;
		while (num3 < sparseMatrix2.RowCount)
		{
			sparseMatrix2._rowIndex[num3] = sparseMatrix._rowIndex[num4] + NonZerosCount;
			num3++;
			num4++;
		}
	}

	public static SparseMatrix Identity(int order)
	{
		SparseMatrix sparseMatrix = new SparseMatrix(order);
		sparseMatrix.NonZerosCount = order;
		sparseMatrix._nonZeroValues = new MathNet.Numerics.Complex32[order];
		sparseMatrix._columnIndices = new int[order];
		SparseMatrix sparseMatrix2 = sparseMatrix;
		for (int i = 0; i < order; i++)
		{
			ref MathNet.Numerics.Complex32 reference = ref sparseMatrix2._nonZeroValues[i];
			reference = 1f;
			sparseMatrix2._columnIndices[i] = i;
			sparseMatrix2._rowIndex[i] = i;
		}
		return sparseMatrix2;
	}

	public override bool Equals(Matrix<MathNet.Numerics.Complex32> other)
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
		if (!(other is SparseMatrix sparseMatrix))
		{
			return base.Equals(other);
		}
		if (NonZerosCount != sparseMatrix.NonZerosCount)
		{
			return false;
		}
		for (int i = 0; i < NonZerosCount; i++)
		{
			if (!_nonZeroValues[i].AlmostEqual(sparseMatrix._nonZeroValues[i]) || _columnIndices[i] != sparseMatrix._columnIndices[i])
			{
				return false;
			}
		}
		return true;
	}

	protected override void DoAdd(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		SparseMatrix sparseMatrix = other as SparseMatrix;
		SparseMatrix sparseMatrix2 = result as SparseMatrix;
		if (sparseMatrix == null || sparseMatrix2 == null)
		{
			base.DoAdd(other, result);
			return;
		}
		if (object.ReferenceEquals(this, other))
		{
			if (!object.ReferenceEquals(this, result))
			{
				CopyTo(result);
			}
			Control.LinearAlgebraProvider.ScaleArray(2f, _nonZeroValues, _nonZeroValues);
			return;
		}
		SparseMatrix sparseMatrix3;
		if (object.ReferenceEquals(sparseMatrix, sparseMatrix2))
		{
			sparseMatrix3 = this;
		}
		else if (object.ReferenceEquals(this, sparseMatrix2))
		{
			sparseMatrix3 = sparseMatrix;
		}
		else
		{
			CopyTo(sparseMatrix2);
			sparseMatrix3 = sparseMatrix;
		}
		for (int i = 0; i < sparseMatrix3.RowCount; i++)
		{
			int num = sparseMatrix3._rowIndex[i];
			int num2 = ((i < sparseMatrix3._rowIndex.Length - 1) ? sparseMatrix3._rowIndex[i + 1] : sparseMatrix3.NonZerosCount);
			for (int j = num; j < num2; j++)
			{
				int column = sparseMatrix3._columnIndices[j];
				MathNet.Numerics.Complex32 value = sparseMatrix3._nonZeroValues[j] + result.At(i, column);
				result.At(i, column, value);
			}
		}
	}

	protected override void DoSubtract(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		SparseMatrix sparseMatrix = other as SparseMatrix;
		SparseMatrix sparseMatrix2 = result as SparseMatrix;
		if (sparseMatrix == null || sparseMatrix2 == null)
		{
			base.DoSubtract(other, result);
			return;
		}
		if (object.ReferenceEquals(this, other))
		{
			result.Clear();
			return;
		}
		if (object.ReferenceEquals(this, sparseMatrix2))
		{
			for (int i = 0; i < sparseMatrix.RowCount; i++)
			{
				int num = sparseMatrix._rowIndex[i];
				int num2 = ((i < sparseMatrix._rowIndex.Length - 1) ? sparseMatrix._rowIndex[i + 1] : sparseMatrix.NonZerosCount);
				for (int j = num; j < num2; j++)
				{
					int column = sparseMatrix._columnIndices[j];
					MathNet.Numerics.Complex32 value = sparseMatrix2.At(i, column) - sparseMatrix._nonZeroValues[j];
					result.At(i, column, value);
				}
			}
			return;
		}
		if (!object.ReferenceEquals(sparseMatrix, sparseMatrix2))
		{
			sparseMatrix.CopyTo(sparseMatrix2);
		}
		sparseMatrix2.Negate(sparseMatrix2);
		for (int k = 0; k < RowCount; k++)
		{
			int num3 = _rowIndex[k];
			int num4 = ((k < _rowIndex.Length - 1) ? _rowIndex[k + 1] : NonZerosCount);
			for (int l = num3; l < num4; l++)
			{
				int column2 = _columnIndices[l];
				MathNet.Numerics.Complex32 value2 = sparseMatrix2.At(k, column2) + _nonZeroValues[l];
				result.At(k, column2, value2);
			}
		}
	}

	protected override void DoMultiply(MathNet.Numerics.Complex32 scalar, Matrix<MathNet.Numerics.Complex32> result)
	{
		if (scalar == 1f)
		{
			CopyTo(result);
			return;
		}
		if (scalar == 0f || NonZerosCount == 0)
		{
			result.Clear();
			return;
		}
		SparseMatrix sparseResult = result as SparseMatrix;
		if (sparseResult == null)
		{
			result.Clear();
			for (int i = 0; i < RowCount; i++)
			{
				int num = _rowIndex[i];
				int num2 = _rowIndex[i + 1];
				if (num != num2)
				{
					for (int j = num; j < num2; j++)
					{
						int column = _columnIndices[j];
						result.At(i, column, _nonZeroValues[j] * scalar);
					}
				}
			}
		}
		else
		{
			if (!object.ReferenceEquals(this, result))
			{
				CopyTo(sparseResult);
			}
			CommonParallel.For(0, NonZerosCount, (int index) =>
			{
				sparseResult._nonZeroValues[index] *= scalar;
			});
		}
	}

	protected override void DoMultiply(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		result.Clear();
		DenseVector denseVector = new DenseVector(other.RowCount);
		for (int i = 0; i < RowCount; i++)
		{
			int num = _rowIndex[i];
			int num2 = ((i < _rowIndex.Length - 1) ? _rowIndex[i + 1] : NonZerosCount);
			if (num == num2)
			{
				continue;
			}
			for (int j = 0; j < other.ColumnCount; j++)
			{
				other.Column(j, denseVector);
				MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
				for (int k = num; k < num2; k++)
				{
					zero += _nonZeroValues[k] * denseVector[_columnIndices[k]];
				}
				result.At(i, j, zero);
			}
		}
	}

	protected override void DoMultiply(Vector<MathNet.Numerics.Complex32> rightSide, Vector<MathNet.Numerics.Complex32> result)
	{
		for (int i = 0; i < RowCount; i++)
		{
			int num = _rowIndex[i];
			int num2 = ((i < _rowIndex.Length - 1) ? _rowIndex[i + 1] : NonZerosCount);
			if (num != num2)
			{
				MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
				for (int j = num; j < num2; j++)
				{
					zero += _nonZeroValues[j] * rightSide[_columnIndices[j]];
				}
				result[i] = zero;
			}
		}
	}

	protected override void DoTransposeAndMultiply(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		SparseMatrix sparseMatrix = other as SparseMatrix;
		SparseMatrix sparseMatrix2 = result as SparseMatrix;
		if (sparseMatrix == null || sparseMatrix2 == null)
		{
			base.DoTransposeAndMultiply(other, result);
			return;
		}
		sparseMatrix2.Clear();
		for (int i = 0; i < RowCount; i++)
		{
			int num = sparseMatrix._rowIndex[i];
			int num2 = ((i < sparseMatrix._rowIndex.Length - 1) ? sparseMatrix._rowIndex[i + 1] : sparseMatrix.NonZerosCount);
			if (num == num2)
			{
				continue;
			}
			for (int j = 0; j < RowCount; j++)
			{
				int num3 = _rowIndex[j];
				int num4 = ((j < _rowIndex.Length - 1) ? _rowIndex[j + 1] : NonZerosCount);
				if (num3 == num4)
				{
					continue;
				}
				MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
				for (int k = num; k < num2; k++)
				{
					int num5 = FindItem(j, sparseMatrix._columnIndices[k]);
					if (num5 >= 0)
					{
						zero += sparseMatrix._nonZeroValues[k] * _nonZeroValues[num5];
					}
				}
				sparseMatrix2.SetValueAt(j, i, zero + result.At(j, i));
			}
		}
	}

	protected override void DoNegate(Matrix<MathNet.Numerics.Complex32> result)
	{
		CopyTo(result);
		DoMultiply(-1, result);
	}

	protected override void DoPointwiseMultiply(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		result.Clear();
		for (int i = 0; i < other.RowCount; i++)
		{
			int num = _rowIndex[i];
			int num2 = ((i < _rowIndex.Length - 1) ? _rowIndex[i + 1] : NonZerosCount);
			for (int j = num; j < num2; j++)
			{
				MathNet.Numerics.Complex32 complex = _nonZeroValues[j] * other.At(i, _columnIndices[j]);
				if (complex != 0f)
				{
					result.At(i, _columnIndices[j], complex);
				}
			}
		}
	}

	protected override void DoPointwiseDivide(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		result.Clear();
		for (int i = 0; i < other.RowCount; i++)
		{
			int num = _rowIndex[i];
			int num2 = ((i < _rowIndex.Length - 1) ? _rowIndex[i + 1] : NonZerosCount);
			for (int j = num; j < num2; j++)
			{
				MathNet.Numerics.Complex32 complex = _nonZeroValues[j] / other.At(i, _columnIndices[j]);
				if (complex != 0f)
				{
					result.At(i, _columnIndices[j], complex);
				}
			}
		}
	}

	public override IEnumerable<Tuple<int, int, MathNet.Numerics.Complex32>> IndexedEnumerator()
	{
		for (int row = 0; row < RowCount - 1; row++)
		{
			int start = _rowIndex[row];
			int end = _rowIndex[row + 1];
			if (start != end)
			{
				for (int index = start; index < end; index++)
				{
					yield return new Tuple<int, int, MathNet.Numerics.Complex32>(row, _columnIndices[index], _nonZeroValues[index]);
				}
			}
		}
		int lastRow = _rowIndex.Length - 1;
		if (_rowIndex[lastRow] < NonZerosCount)
		{
			for (int i = _rowIndex[lastRow]; i < NonZerosCount; i++)
			{
				yield return new Tuple<int, int, MathNet.Numerics.Complex32>(lastRow, _columnIndices[i], _nonZeroValues[i]);
			}
		}
	}

	private bool CheckIfOppositesAreEqual(int start, int end, int row)
	{
		for (int i = start; i < end; i++)
		{
			int row2 = _columnIndices[i];
			MathNet.Numerics.Complex32 other = At(row2, row);
			if (!_nonZeroValues[i].Equals(other))
			{
				return false;
			}
		}
		return true;
	}

	public static SparseMatrix operator +(SparseMatrix leftSide, SparseMatrix rightSide)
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
		return (SparseMatrix)leftSide.Add(rightSide);
	}

	public static SparseMatrix operator +(SparseMatrix rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (SparseMatrix)rightSide.Clone();
	}

	public static SparseMatrix operator -(SparseMatrix leftSide, SparseMatrix rightSide)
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
		return (SparseMatrix)leftSide.Subtract(rightSide);
	}

	public static SparseMatrix operator -(SparseMatrix rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (SparseMatrix)rightSide.Negate();
	}

	public static SparseMatrix operator *(SparseMatrix leftSide, MathNet.Numerics.Complex32 rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (SparseMatrix)leftSide.Multiply(rightSide);
	}

	public static SparseMatrix operator *(MathNet.Numerics.Complex32 leftSide, SparseMatrix rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (SparseMatrix)rightSide.Multiply(leftSide);
	}

	public static SparseMatrix operator *(SparseMatrix leftSide, SparseMatrix rightSide)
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
		return (SparseMatrix)leftSide.Multiply(rightSide);
	}

	public static SparseVector operator *(SparseMatrix leftSide, SparseVector rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (SparseVector)leftSide.Multiply(rightSide);
	}

	public static SparseVector operator *(SparseVector leftSide, SparseMatrix rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (SparseVector)rightSide.LeftMultiply(leftSide);
	}

	public static SparseMatrix operator %(SparseMatrix leftSide, MathNet.Numerics.Complex32 rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (SparseMatrix)leftSide.Modulus(rightSide);
	}
}
