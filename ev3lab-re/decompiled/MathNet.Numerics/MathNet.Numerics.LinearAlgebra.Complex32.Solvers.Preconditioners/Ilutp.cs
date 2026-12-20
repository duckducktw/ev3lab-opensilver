using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers.Preconditioners;

public sealed class Ilutp : IPreConditioner
{
	public const double DefaultFillLevel = 200.0;

	public const double DefaultDropTolerance = 0.0001;

	private SparseMatrix _upper;

	private SparseMatrix _lower;

	private int[] _pivots;

	private double _fillLevel = 200.0;

	private double _dropTolerance = 0.0001;

	private double _pivotTolerance;

	public double FillLevel
	{
		get
		{
			return _fillLevel;
		}
		set
		{
			if (value < 0.0)
			{
				throw new ArgumentOutOfRangeException("Value");
			}
			_fillLevel = value;
		}
	}

	public double DropTolerance
	{
		get
		{
			return _dropTolerance;
		}
		set
		{
			if (value < 0.0)
			{
				throw new ArgumentOutOfRangeException("Value");
			}
			_dropTolerance = value;
		}
	}

	public double PivotTolerance
	{
		get
		{
			return _pivotTolerance;
		}
		set
		{
			if (value < 0.0)
			{
				throw new ArgumentOutOfRangeException("Value");
			}
			_pivotTolerance = value;
		}
	}

	public Ilutp()
	{
	}

	public Ilutp(double fillLevel, double dropTolerance, double pivotTolerance)
	{
		if (fillLevel < 0.0)
		{
			throw new ArgumentOutOfRangeException("fillLevel");
		}
		if (dropTolerance < 0.0)
		{
			throw new ArgumentOutOfRangeException("dropTolerance");
		}
		if (pivotTolerance < 0.0)
		{
			throw new ArgumentOutOfRangeException("pivotTolerance");
		}
		_fillLevel = fillLevel;
		_dropTolerance = dropTolerance;
		_pivotTolerance = pivotTolerance;
	}

	internal Matrix UpperTriangle()
	{
		return (Matrix)_upper.Clone();
	}

	internal Matrix LowerTriangle()
	{
		return (Matrix)_lower.Clone();
	}

	internal int[] Pivots()
	{
		int[] array = new int[_pivots.Length];
		for (int i = 0; i < _pivots.Length; i++)
		{
			array[i] = _pivots[i];
		}
		return array;
	}

	public void Initialize(Matrix matrix)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (matrix.RowCount != matrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare, "matrix");
		}
		SparseMatrix sparseMatrix = ((matrix is SparseMatrix) ? (matrix as SparseMatrix) : new SparseMatrix(matrix));
		_lower = new SparseMatrix(sparseMatrix.RowCount);
		_upper = new SparseMatrix(sparseMatrix.RowCount);
		_pivots = new int[sparseMatrix.RowCount];
		for (int i = 0; i < _pivots.Length; i++)
		{
			_pivots[i] = i;
		}
		Vector vector = new DenseVector(sparseMatrix.RowCount);
		Vector vector2 = new DenseVector(sparseMatrix.ColumnCount);
		int[] array = new int[sparseMatrix.RowCount];
		int num = (int)_fillLevel * sparseMatrix.NonZerosCount;
		for (int j = 0; j < sparseMatrix.RowCount; j++)
		{
			sparseMatrix.Row(j, vector);
			PivotRow(vector);
			MathNet.Numerics.Complex32 complex = vector.Norm(double.PositiveInfinity);
			for (int k = 0; k < j; k++)
			{
				if (!(vector[k] != 0f))
				{
					continue;
				}
				vector[k] /= _upper[k, k];
				if ((double)vector[k].Magnitude < _dropTolerance)
				{
					vector[k] = 0f;
				}
				if (vector[k] != 0f)
				{
					_upper.Row(k, vector2);
					for (int l = 0; l <= k; l++)
					{
						vector2[l] = 0f;
					}
					vector2.Multiply(vector[k], vector2);
					vector.Subtract(vector2, vector);
				}
			}
			for (int m = j; m < sparseMatrix.RowCount; m++)
			{
				if ((double)vector[m].Magnitude <= _dropTolerance * (double)complex.Real)
				{
					vector[m] = 0f;
				}
			}
			int num2 = num / (sparseMatrix.RowCount - j + 1);
			int num3 = num2 / 2;
			FindLargestItems(0, j - 1, array, vector);
			int num4 = 0;
			int num5 = 0;
			for (int n = 0; n < j; n++)
			{
				if (num5 > num3)
				{
					break;
				}
				if (array[n] == -1)
				{
					break;
				}
				_lower[j, array[n]] = vector[array[n]];
				num5++;
				num4++;
			}
			FindLargestItems(j + 1, sparseMatrix.RowCount - 1, array, vector);
			num3 = num2 - num4;
			int num6 = 0;
			num5 = 0;
			for (int num7 = 0; num7 < sparseMatrix.RowCount - j; num7++)
			{
				if (num5 > num3 - 1)
				{
					break;
				}
				if (array[num7] == -1)
				{
					break;
				}
				_upper[j, array[num7]] = vector[array[num7]];
				num5++;
				num6++;
			}
			_upper[j, j] = vector[j];
			if (j + 1 < sparseMatrix.RowCount - 1 && (double)vector[j].Magnitude < _pivotTolerance * (double)vector[array[0]].Magnitude)
			{
				SwapColumns(_upper, j, array[0]);
				int num8 = _pivots[j];
				_pivots[j] = _pivots[array[0]];
				_pivots[array[0]] = num8;
			}
			num -= num4 + num6;
		}
		for (int num9 = 0; num9 < _lower.RowCount; num9++)
		{
			_lower[num9, num9] = 1f;
		}
	}

	private void PivotRow(Vector row)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < row.Count; i++)
		{
			if (_pivots[i] != i && !PivotMapFound(dictionary, i))
			{
				dictionary.Add(_pivots[i], i);
				MathNet.Numerics.Complex32 value = row[i];
				row[i] = row[_pivots[i]];
				row[_pivots[i]] = value;
			}
		}
	}

	private bool PivotMapFound(Dictionary<int, int> knownPivots, int currentItem)
	{
		if (knownPivots.ContainsKey(_pivots[currentItem]) && knownPivots[_pivots[currentItem]].Equals(currentItem))
		{
			return true;
		}
		if (knownPivots.ContainsKey(currentItem) && knownPivots[currentItem].Equals(_pivots[currentItem]))
		{
			return true;
		}
		return false;
	}

	private static void SwapColumns(Matrix matrix, int firstColumn, int secondColumn)
	{
		for (int i = 0; i < matrix.RowCount; i++)
		{
			MathNet.Numerics.Complex32 value = matrix[i, firstColumn];
			matrix[i, firstColumn] = matrix[i, secondColumn];
			matrix[i, secondColumn] = value;
		}
	}

	private static void FindLargestItems(int lowerBound, int upperBound, int[] sortedIndices, Vector values)
	{
		for (int i = 0; i < upperBound + 1 - lowerBound; i++)
		{
			sortedIndices[i] = lowerBound + i;
		}
		for (int j = upperBound + 1 - lowerBound; j < sortedIndices.Length; j++)
		{
			sortedIndices[j] = -1;
		}
		IlutpElementSorter.SortDoubleIndicesDecreasing(0, upperBound - lowerBound, sortedIndices, values);
	}

	public Vector Approximate(Vector rhs)
	{
		if (rhs == null)
		{
			throw new ArgumentNullException("rhs");
		}
		if (_upper == null)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDoesNotExist);
		}
		if (rhs.Count != _upper.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "rhs");
		}
		Vector vector = new DenseVector(rhs.Count);
		Approximate(rhs, vector);
		return vector;
	}

	public void Approximate(Vector rhs, Vector lhs)
	{
		if (rhs == null)
		{
			throw new ArgumentNullException("rhs");
		}
		if (lhs == null)
		{
			throw new ArgumentNullException("lhs");
		}
		if (_upper == null)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDoesNotExist);
		}
		if (lhs.Count != rhs.Count || lhs.Count != _upper.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "rhs");
		}
		Vector vector = new DenseVector(_lower.RowCount);
		for (int i = 0; i < _lower.RowCount; i++)
		{
			_lower.Row(i, vector);
			MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
			for (int j = 0; j < i; j++)
			{
				zero += vector[j] * lhs[j];
			}
			lhs[i] = rhs[i] - zero;
		}
		for (int num = _upper.RowCount - 1; num > -1; num--)
		{
			_upper.Row(num, vector);
			MathNet.Numerics.Complex32 zero2 = MathNet.Numerics.Complex32.Zero;
			for (int num2 = _upper.RowCount - 1; num2 > num; num2--)
			{
				zero2 += vector[num2] * lhs[num2];
			}
			lhs[num] = 1f / vector[num] * (lhs[num] - zero2);
		}
		Vector vector2 = (Vector)lhs.Clone();
		Pivot(vector2, lhs);
	}

	private void Pivot(Vector vector, Vector result)
	{
		for (int i = 0; i < _pivots.Length; i++)
		{
			result[i] = vector[_pivots[i]];
		}
	}
}
