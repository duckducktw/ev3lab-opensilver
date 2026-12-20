using System;
using System.Linq;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Double;

[Serializable]
public class DiagonalMatrix : Matrix
{
	internal double[] Data { get; private set; }

	public override bool IsSymmetric => true;

	public DiagonalMatrix(int order)
		: base(order)
	{
		Data = new double[order * order];
	}

	public DiagonalMatrix(int rows, int columns)
		: base(rows, columns)
	{
		Data = new double[Math.Min(rows, columns)];
	}

	public DiagonalMatrix(int rows, int columns, double value)
		: base(rows, columns)
	{
		Data = new double[Math.Min(rows, columns)];
		for (int i = 0; i < Data.Length; i++)
		{
			Data[i] = value;
		}
	}

	public DiagonalMatrix(int rows, int columns, double[] diagonalArray)
		: base(rows, columns)
	{
		Data = diagonalArray;
	}

	public DiagonalMatrix(double[,] array)
		: this(array.GetLength(0), array.GetLength(1))
	{
		int length = array.GetLength(0);
		int length2 = array.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				if (i == j)
				{
					Data[i] = array[i, j];
				}
				else if (array[i, j] != 0.0 && !double.IsNaN(array[i, j]))
				{
					throw new IndexOutOfRangeException("Cannot set an off-diagonal element in a diagonal matrix.");
				}
			}
		}
	}

	public override double At(int row, int column)
	{
		if (row != column)
		{
			return 0.0;
		}
		return Data[row];
	}

	public override void At(int row, int column, double value)
	{
		if (row == column)
		{
			Data[row] = value;
		}
		else if (value != 0.0 && !double.IsNaN(value))
		{
			throw new IndexOutOfRangeException("Cannot set an off-diagonal element in a diagonal matrix.");
		}
	}

	public override Matrix<double> CreateMatrix(int numberOfRows, int numberOfColumns)
	{
		return new DiagonalMatrix(numberOfRows, numberOfColumns);
	}

	public override Vector<double> CreateVector(int size)
	{
		return new SparseVector(size);
	}

	public override void Clear()
	{
		Array.Clear(Data, 0, Data.Length);
	}

	public override bool Equals(object obj)
	{
		DiagonalMatrix diagonalMatrix = obj as DiagonalMatrix;
		if (diagonalMatrix == null)
		{
			return base.Equals(obj);
		}
		if (object.ReferenceEquals(this, diagonalMatrix))
		{
			return true;
		}
		if (diagonalMatrix.Data.Length != Data.Length)
		{
			return false;
		}
		return !Data.Where((double t, int i) => t != diagonalMatrix.Data[i]).Any();
	}

	public override int GetHashCode()
	{
		int num = Math.Min(Data.Length, 25);
		long num2 = 0L;
		for (int i = 0; i < num; i++)
		{
			num2 ^= Precision.DoubleToInt64Bits(Data[i]);
		}
		return BitConverter.ToInt32(BitConverter.GetBytes(num2), 4);
	}

	public override Matrix<double> Add(Matrix<double> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (other.RowCount != RowCount || other.ColumnCount != ColumnCount)
		{
			throw new ArgumentOutOfRangeException("other", Resources.ArgumentMatrixDimensions);
		}
		Matrix<double> result = ((!(other is DiagonalMatrix)) ? ((Matrix)new DenseMatrix(RowCount, ColumnCount)) : ((Matrix)new DiagonalMatrix(RowCount, ColumnCount)));
		Add(other, result);
		return result;
	}

	public override void Add(Matrix<double> other, Matrix<double> result)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (other.RowCount != RowCount || other.ColumnCount != ColumnCount)
		{
			throw new ArgumentOutOfRangeException("other", Resources.ArgumentMatrixDimensions);
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentOutOfRangeException("result", Resources.ArgumentMatrixDimensions);
		}
		DiagonalMatrix diagonalMatrix = other as DiagonalMatrix;
		DiagonalMatrix diagonalMatrix2 = result as DiagonalMatrix;
		if (diagonalMatrix == null || diagonalMatrix2 == null)
		{
			base.Add(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.AddArrays(Data, diagonalMatrix.Data, diagonalMatrix2.Data);
		}
	}

	public override Matrix<double> Subtract(Matrix<double> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (other.RowCount != RowCount || other.ColumnCount != ColumnCount)
		{
			throw new ArgumentOutOfRangeException("other", Resources.ArgumentMatrixDimensions);
		}
		Matrix<double> result = ((!(other is DiagonalMatrix)) ? ((Matrix)new DenseMatrix(RowCount, ColumnCount)) : ((Matrix)new DiagonalMatrix(RowCount, ColumnCount)));
		Subtract(other, result);
		return result;
	}

	public override void Subtract(Matrix<double> other, Matrix<double> result)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (other.RowCount != RowCount || other.ColumnCount != ColumnCount)
		{
			throw new ArgumentOutOfRangeException("other", Resources.ArgumentMatrixDimensions);
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentOutOfRangeException("result", Resources.ArgumentMatrixDimensions);
		}
		DiagonalMatrix diagonalMatrix = other as DiagonalMatrix;
		DiagonalMatrix diagonalMatrix2 = result as DiagonalMatrix;
		if (diagonalMatrix == null || diagonalMatrix2 == null)
		{
			base.Subtract(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.SubtractArrays(Data, diagonalMatrix.Data, diagonalMatrix2.Data);
		}
	}

	public override void SetDiagonal(double[] source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (source.Length != Data.Length)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "source");
		}
		Buffer.BlockCopy(source, 0, Data, 0, source.Length * 8);
	}

	public override void SetDiagonal(Vector<double> source)
	{
		if (!(source is DenseVector denseVector))
		{
			base.SetDiagonal(source);
			return;
		}
		if (Data.Length != denseVector.Data.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "source");
		}
		Buffer.BlockCopy(denseVector.Data, 0, Data, 0, denseVector.Data.Length * 8);
	}

	protected override void DoMultiply(double scalar, Matrix<double> result)
	{
		if (scalar == 0.0)
		{
			result.Clear();
			return;
		}
		if (scalar == 1.0)
		{
			CopyTo(result);
			return;
		}
		if (!(result is DiagonalMatrix diagonalMatrix))
		{
			base.DoMultiply(scalar, result);
			return;
		}
		if (!object.ReferenceEquals(this, result))
		{
			CopyTo(diagonalMatrix);
		}
		Control.LinearAlgebraProvider.ScaleArray(scalar, Data, diagonalMatrix.Data);
	}

	public override void Multiply(Matrix<double> other, Matrix<double> result)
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
		DiagonalMatrix diagonalMatrix = other as DiagonalMatrix;
		DiagonalMatrix diagonalMatrix2 = result as DiagonalMatrix;
		if (diagonalMatrix == null || diagonalMatrix2 == null)
		{
			base.Multiply(other, result);
			return;
		}
		double[] array = new double[diagonalMatrix2.Data.Length];
		double[] array2 = new double[diagonalMatrix2.Data.Length];
		Buffer.BlockCopy(Data, 0, array, 0, (diagonalMatrix2.Data.Length > Data.Length) ? (Data.Length * 8) : (diagonalMatrix2.Data.Length * 8));
		Buffer.BlockCopy(diagonalMatrix.Data, 0, array2, 0, (diagonalMatrix2.Data.Length > diagonalMatrix.Data.Length) ? (diagonalMatrix.Data.Length * 8) : (diagonalMatrix2.Data.Length * 8));
		Control.LinearAlgebraProvider.PointWiseMultiplyArrays(array, array2, diagonalMatrix2.Data);
	}

	public override Matrix<double> Multiply(Matrix<double> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (ColumnCount != other.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (!(other is DiagonalMatrix))
		{
			return base.Multiply(other);
		}
		DiagonalMatrix result = (DiagonalMatrix)CreateMatrix(RowCount, other.ColumnCount);
		Multiply(other, result);
		return result;
	}

	public override void Multiply(Vector<double> rightSide, Vector<double> result)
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
			Vector<double> vector = result.CreateVector(result.Count);
			Multiply(rightSide, vector);
			vector.CopyTo(result);
			return;
		}
		result.Clear();
		for (int i = 0; i < Data.Length; i++)
		{
			result[i] = Data[i] * rightSide[i];
		}
	}

	public override void LeftMultiply(Vector<double> leftSide, Vector<double> result)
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
			Vector<double> vector = result.CreateVector(result.Count);
			LeftMultiply(leftSide, vector);
			vector.CopyTo(result);
			return;
		}
		result.Clear();
		for (int i = 0; i < Data.Length; i++)
		{
			result[i] = Data[i] * leftSide[i];
		}
	}

	public override double Determinant()
	{
		if (RowCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		return Data.Aggregate(1.0, (double current, double t) => current * t);
	}

	public override Vector<double> Diagonal()
	{
		return new DenseVector((double[])Data.Clone());
	}

	public override void TransposeAndMultiply(Matrix<double> other, Matrix<double> result)
	{
		DiagonalMatrix diagonalMatrix = other as DiagonalMatrix;
		DiagonalMatrix diagonalMatrix2 = result as DiagonalMatrix;
		if (diagonalMatrix == null || diagonalMatrix2 == null)
		{
			base.TransposeAndMultiply(other, result);
		}
		else
		{
			Multiply(diagonalMatrix.Transpose(), result);
		}
	}

	public override Matrix<double> TransposeAndMultiply(Matrix<double> other)
	{
		if (!(other is DiagonalMatrix diagonalMatrix))
		{
			return base.TransposeAndMultiply(other);
		}
		if (ColumnCount != diagonalMatrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		DiagonalMatrix result = (DiagonalMatrix)CreateMatrix(RowCount, other.RowCount);
		TransposeAndMultiply(other, result);
		return result;
	}

	public override void CopyTo(Matrix<double> target)
	{
		if (!(target is DiagonalMatrix diagonalMatrix))
		{
			base.CopyTo(target);
		}
		else if (!object.ReferenceEquals(this, target))
		{
			if (RowCount != target.RowCount || ColumnCount != target.ColumnCount)
			{
				throw new ArgumentException(Resources.ArgumentMatrixDimensions, "target");
			}
			Buffer.BlockCopy(Data, 0, diagonalMatrix.Data, 0, Data.Length * 8);
		}
	}

	public override Matrix<double> Transpose()
	{
		DiagonalMatrix diagonalMatrix = new DiagonalMatrix(ColumnCount, RowCount);
		Buffer.BlockCopy(Data, 0, diagonalMatrix.Data, 0, Data.Length * 8);
		return diagonalMatrix;
	}

	public override void Column(int columnIndex, int rowIndex, int length, Vector<double> result)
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
		result.Clear();
		if (columnIndex >= rowIndex && columnIndex < rowIndex + length && columnIndex < Data.Length)
		{
			result[columnIndex - rowIndex] = Data[columnIndex];
		}
	}

	public override void Row(int rowIndex, int columnIndex, int length, Vector<double> result)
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
		result.Clear();
		if (rowIndex >= columnIndex && rowIndex < columnIndex + length && rowIndex < Data.Length)
		{
			result[rowIndex - columnIndex] = Data[rowIndex];
		}
	}

	public override double L1Norm()
	{
		return Data.Aggregate(double.NegativeInfinity, (double current, double t) => Math.Max(current, Math.Abs(t)));
	}

	public override double L2Norm()
	{
		return Data.Aggregate(double.NegativeInfinity, (double current, double t) => Math.Max(current, Math.Abs(t)));
	}

	public override double FrobeniusNorm()
	{
		double d = Data.Sum((double t) => t * t);
		return Math.Sqrt(d);
	}

	public override double InfinityNorm()
	{
		return L1Norm();
	}

	public override double ConditionNumber()
	{
		double num = double.NegativeInfinity;
		double num2 = double.PositiveInfinity;
		double[] data = Data;
		foreach (double value in data)
		{
			num = Math.Max(num, Math.Abs(value));
			num2 = Math.Min(num2, Math.Abs(value));
		}
		return num / num2;
	}

	public override Matrix<double> Inverse()
	{
		if (RowCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		DiagonalMatrix diagonalMatrix = (DiagonalMatrix)Clone();
		for (int i = 0; i < Data.Length; i++)
		{
			if (Data[i] != 0.0)
			{
				diagonalMatrix.Data[i] = 1.0 / Data[i];
				continue;
			}
			throw new ArgumentException(Resources.ArgumentMatrixNotSingular);
		}
		return diagonalMatrix;
	}

	public override Matrix<double> LowerTriangle()
	{
		return Clone();
	}

	public override void LowerTriangle(Matrix<double> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		if (!object.ReferenceEquals(this, result))
		{
			result.Clear();
			for (int i = 0; i < Data.Length; i++)
			{
				result[i, i] = Data[i];
			}
		}
	}

	public override Matrix<double> StrictlyLowerTriangle()
	{
		return new DiagonalMatrix(RowCount, ColumnCount);
	}

	public override void StrictlyLowerTriangle(Matrix<double> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		result.Clear();
	}

	public override Matrix<double> UpperTriangle()
	{
		return Clone();
	}

	public override void UpperTriangle(Matrix<double> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		result.Clear();
		for (int i = 0; i < Data.Length; i++)
		{
			result[i, i] = Data[i];
		}
	}

	public override Matrix<double> StrictlyUpperTriangle()
	{
		return new DiagonalMatrix(RowCount, ColumnCount);
	}

	public override void StrictlyUpperTriangle(Matrix<double> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.RowCount != RowCount || result.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions, "result");
		}
		result.Clear();
	}

	public override Matrix<double> SubMatrix(int rowIndex, int rowLength, int columnIndex, int columnLength)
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
		SparseMatrix sparseMatrix = new SparseMatrix(rowLength, columnLength);
		if (rowIndex > columnIndex && columnIndex + columnLength > rowIndex)
		{
			for (int i = 0; rowIndex - columnIndex + i < Math.Min(columnLength, rowLength); i++)
			{
				sparseMatrix[i, rowIndex - columnIndex + i] = Data[rowIndex + i];
			}
		}
		else if (rowIndex < columnIndex && rowIndex + rowLength > columnIndex)
		{
			for (int j = 0; rowIndex - columnIndex + j < Math.Min(columnLength, rowLength); j++)
			{
				sparseMatrix[columnIndex - rowIndex + j, j] = Data[columnIndex + j];
			}
		}
		else
		{
			for (int k = 0; k < Math.Min(columnLength, rowLength); k++)
			{
				sparseMatrix[k, k] = Data[rowIndex + k];
			}
		}
		return sparseMatrix;
	}

	public override double[,] ToArray()
	{
		double[,] array = new double[RowCount, ColumnCount];
		for (int i = 0; i < Data.Length; i++)
		{
			array[i, i] = Data[i];
		}
		return array;
	}

	public override Matrix<double> InsertColumn(int columnIndex, Vector<double> column)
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
		SparseMatrix sparseMatrix = new SparseMatrix(RowCount, ColumnCount + 1);
		for (int i = 0; i < columnIndex; i++)
		{
			sparseMatrix.SetColumn(i, Column(i));
		}
		sparseMatrix.SetColumn(columnIndex, column);
		for (int j = columnIndex + 1; j < ColumnCount + 1; j++)
		{
			sparseMatrix.SetColumn(j, Column(j - 1));
		}
		return sparseMatrix;
	}

	public override Matrix<double> InsertRow(int rowIndex, Vector<double> row)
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
		SparseMatrix sparseMatrix = new SparseMatrix(RowCount + 1, ColumnCount);
		for (int i = 0; i < rowIndex; i++)
		{
			sparseMatrix.SetRow(i, Row(i));
		}
		sparseMatrix.SetRow(rowIndex, row);
		for (int j = rowIndex + 1; j < RowCount; j++)
		{
			sparseMatrix.SetRow(j, Row(j - 1));
		}
		return sparseMatrix;
	}

	public override Matrix<double> Stack(Matrix<double> lower)
	{
		if (lower == null)
		{
			throw new ArgumentNullException("lower");
		}
		if (lower.ColumnCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension, "lower");
		}
		SparseMatrix result = new SparseMatrix(RowCount + lower.RowCount, ColumnCount);
		Stack(lower, result);
		return result;
	}

	public override void Stack(Matrix<double> lower, Matrix<double> result)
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
		result.Clear();
		for (int i = 0; i < Data.Length; i++)
		{
			result[i, i] = Data[i];
		}
		for (int j = 0; j < lower.RowCount; j++)
		{
			for (int k = 0; k < lower.ColumnCount; k++)
			{
				result[j + RowCount, k] = lower[j, k];
			}
		}
	}

	public override Matrix<double> Append(Matrix<double> right)
	{
		if (right == null)
		{
			throw new ArgumentNullException("right");
		}
		if (right.RowCount != RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension);
		}
		SparseMatrix result = new SparseMatrix(RowCount, ColumnCount + right.ColumnCount);
		Append(right, result);
		return result;
	}

	public override void Append(Matrix<double> right, Matrix<double> result)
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
		result.Clear();
		for (int i = 0; i < Data.Length; i++)
		{
			result[i, i] = Data[i];
		}
		for (int j = 0; j < right.RowCount; j++)
		{
			for (int k = 0; k < right.ColumnCount; k++)
			{
				result[j, k + RowCount] = right[j, k];
			}
		}
	}

	public override Matrix<double> DiagonalStack(Matrix<double> lower)
	{
		if (lower == null)
		{
			throw new ArgumentNullException("lower");
		}
		SparseMatrix result = new SparseMatrix(RowCount + lower.RowCount, ColumnCount + lower.ColumnCount);
		DiagonalStack(lower, result);
		return result;
	}

	public override void DiagonalStack(Matrix<double> lower, Matrix<double> result)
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
		result.Clear();
		for (int i = 0; i < Data.Length; i++)
		{
			result[i, i] = Data[i];
		}
		CommonParallel.For(0, lower.RowCount, (int num) =>
		{
			CommonParallel.For(0, lower.ColumnCount, (int j) =>
			{
				result.At(num + RowCount, j + ColumnCount, lower.At(num, j));
			});
		});
	}

	public override void PermuteColumns(Permutation p)
	{
		throw new InvalidOperationException("Permutations in diagonal matrix are not allowed");
	}

	public override void PermuteRows(Permutation p)
	{
		throw new InvalidOperationException("Permutations in diagonal matrix are not allowed");
	}

	protected override void DoModulus(double divisor, Matrix<double> result)
	{
		if (!(result is DiagonalMatrix diagonalMatrix))
		{
			base.DoModulus(divisor, result);
			return;
		}
		if (!object.ReferenceEquals(this, result))
		{
			CopyTo(result);
		}
		for (int i = 0; i < Data.Length; i++)
		{
			diagonalMatrix.Data[i] %= divisor;
		}
	}

	public static DiagonalMatrix Identity(int order)
	{
		DiagonalMatrix diagonalMatrix = new DiagonalMatrix(order);
		for (int i = 0; i < order; i++)
		{
			diagonalMatrix.Data[i] = 1.0;
		}
		return diagonalMatrix;
	}
}
