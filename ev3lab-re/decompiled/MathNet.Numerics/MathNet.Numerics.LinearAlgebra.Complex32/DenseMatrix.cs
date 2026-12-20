using System;
using MathNet.Numerics.Algorithms.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32;

[Serializable]
public class DenseMatrix : Matrix
{
	private readonly int _rowCount;

	private readonly int _columnCount;

	public MathNet.Numerics.Complex32[] Data { get; private set; }

	public override MathNet.Numerics.Complex32 this[int row, int column]
	{
		get
		{
			if (row < 0 || row >= _rowCount)
			{
				throw new ArgumentOutOfRangeException("row");
			}
			if (column < 0 || column >= _columnCount)
			{
				throw new ArgumentOutOfRangeException("column");
			}
			return Data[column * _rowCount + row];
		}
		set
		{
			if (row < 0 || row >= _rowCount)
			{
				throw new ArgumentOutOfRangeException("row");
			}
			if (column < 0 || column >= _columnCount)
			{
				throw new ArgumentOutOfRangeException("column");
			}
			Data[column * _rowCount + row] = value;
		}
	}

	public DenseMatrix(int order)
		: base(order)
	{
		_rowCount = order;
		_columnCount = order;
		Data = new MathNet.Numerics.Complex32[order * order];
	}

	public DenseMatrix(int rows, int columns)
		: base(rows, columns)
	{
		_rowCount = rows;
		_columnCount = columns;
		Data = new MathNet.Numerics.Complex32[rows * columns];
	}

	public DenseMatrix(int rows, int columns, MathNet.Numerics.Complex32 value)
		: base(rows, columns)
	{
		_rowCount = rows;
		_columnCount = columns;
		Data = new MathNet.Numerics.Complex32[rows * columns];
		for (int i = 0; i < Data.Length; i++)
		{
			Data[i] = value;
		}
	}

	public DenseMatrix(int rows, int columns, MathNet.Numerics.Complex32[] array)
		: base(rows, columns)
	{
		_rowCount = rows;
		_columnCount = columns;
		Data = array;
	}

	public DenseMatrix(MathNet.Numerics.Complex32[,] array)
		: base(array.GetLength(0), array.GetLength(1))
	{
		_rowCount = array.GetLength(0);
		_columnCount = array.GetLength(1);
		Data = new MathNet.Numerics.Complex32[_rowCount * _columnCount];
		for (int i = 0; i < _rowCount; i++)
		{
			for (int j = 0; j < _columnCount; j++)
			{
				ref MathNet.Numerics.Complex32 reference = ref Data[j * _rowCount + i];
				reference = array[i, j];
			}
		}
	}

	public override Matrix<MathNet.Numerics.Complex32> CreateMatrix(int numberOfRows, int numberOfColumns)
	{
		return new DenseMatrix(numberOfRows, numberOfColumns);
	}

	public override Vector<MathNet.Numerics.Complex32> CreateVector(int size)
	{
		return new DenseVector(size);
	}

	public override MathNet.Numerics.Complex32 At(int row, int column)
	{
		return Data[column * _rowCount + row];
	}

	public override void At(int row, int column, MathNet.Numerics.Complex32 value)
	{
		Data[column * _rowCount + row] = value;
	}

	public override void Clear()
	{
		Array.Clear(Data, 0, Data.Length);
	}

	public override Matrix<MathNet.Numerics.Complex32> Transpose()
	{
		DenseMatrix denseMatrix = new DenseMatrix(ColumnCount, RowCount);
		for (int i = 0; i < ColumnCount; i++)
		{
			int num = i * RowCount;
			for (int j = 0; j < RowCount; j++)
			{
				ref MathNet.Numerics.Complex32 reference = ref denseMatrix.Data[j * ColumnCount + i];
				reference = Data[num + j];
			}
		}
		return denseMatrix;
	}

	public override MathNet.Numerics.Complex32 L1Norm()
	{
		return Control.LinearAlgebraProvider.MatrixNorm(Norm.OneNorm, RowCount, ColumnCount, Data);
	}

	public override MathNet.Numerics.Complex32 FrobeniusNorm()
	{
		return Control.LinearAlgebraProvider.MatrixNorm(Norm.FrobeniusNorm, RowCount, ColumnCount, Data);
	}

	public override MathNet.Numerics.Complex32 InfinityNorm()
	{
		return Control.LinearAlgebraProvider.MatrixNorm(Norm.InfinityNorm, RowCount, ColumnCount, Data);
	}

	public static DenseMatrix Identity(int order)
	{
		DenseMatrix denseMatrix = new DenseMatrix(order);
		for (int i = 0; i < order; i++)
		{
			ref MathNet.Numerics.Complex32 reference = ref denseMatrix.Data[i * order + i];
			reference = 1f;
		}
		return denseMatrix;
	}

	protected override void DoMultiply(MathNet.Numerics.Complex32 scalar, Matrix<MathNet.Numerics.Complex32> result)
	{
		if (!(result is DenseMatrix denseMatrix))
		{
			base.DoMultiply(scalar, result);
		}
		else
		{
			Control.LinearAlgebraProvider.ScaleArray(scalar, Data, denseMatrix.Data);
		}
	}

	protected override void DoMultiply(Vector<MathNet.Numerics.Complex32> rightSide, Vector<MathNet.Numerics.Complex32> result)
	{
		DenseVector denseVector = rightSide as DenseVector;
		DenseVector denseVector2 = result as DenseVector;
		if (denseVector == null || denseVector2 == null)
		{
			base.DoMultiply(rightSide, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, 1f, Data, RowCount, ColumnCount, denseVector.Data, denseVector.Count, 1, 0f, denseVector2.Data);
		}
	}

	protected override void DoLeftMultiply(Vector<MathNet.Numerics.Complex32> leftSide, Vector<MathNet.Numerics.Complex32> result)
	{
		DenseVector denseVector = leftSide as DenseVector;
		DenseVector denseVector2 = result as DenseVector;
		if (denseVector == null || denseVector2 == null)
		{
			base.DoLeftMultiply(leftSide, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, 1f, denseVector.Data, 1, denseVector.Count, Data, RowCount, ColumnCount, 0f, denseVector2.Data);
		}
	}

	protected override void DoMultiply(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		DenseMatrix denseMatrix = other as DenseMatrix;
		DenseMatrix denseMatrix2 = result as DenseMatrix;
		if (denseMatrix == null || denseMatrix2 == null)
		{
			base.DoMultiply(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, 1f, Data, RowCount, ColumnCount, denseMatrix.Data, denseMatrix.RowCount, denseMatrix.ColumnCount, 0f, denseMatrix2.Data);
		}
	}

	protected override void DoTransposeAndMultiply(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		DenseMatrix denseMatrix = other as DenseMatrix;
		DenseMatrix denseMatrix2 = result as DenseMatrix;
		if (denseMatrix == null || denseMatrix2 == null)
		{
			base.DoTransposeAndMultiply(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.Transpose, 1f, Data, RowCount, ColumnCount, denseMatrix.Data, denseMatrix.RowCount, denseMatrix.ColumnCount, 0f, denseMatrix2.Data);
		}
	}

	protected override void DoTransposeThisAndMultiply(Vector<MathNet.Numerics.Complex32> rightSide, Vector<MathNet.Numerics.Complex32> result)
	{
		DenseVector denseVector = rightSide as DenseVector;
		DenseVector denseVector2 = result as DenseVector;
		if (denseVector == null || denseVector2 == null)
		{
			base.DoTransposeThisAndMultiply(rightSide, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.Transpose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, 1f, Data, RowCount, ColumnCount, denseVector.Data, denseVector.Count, 1, 0f, denseVector2.Data);
		}
	}

	protected override void DoTransposeThisAndMultiply(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		DenseMatrix denseMatrix = other as DenseMatrix;
		DenseMatrix denseMatrix2 = result as DenseMatrix;
		if (denseMatrix == null || denseMatrix2 == null)
		{
			base.DoTransposeThisAndMultiply(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.Transpose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, 1f, Data, RowCount, ColumnCount, denseMatrix.Data, denseMatrix.RowCount, denseMatrix.ColumnCount, 0f, denseMatrix2.Data);
		}
	}

	protected override void DoNegate(Matrix<MathNet.Numerics.Complex32> result)
	{
		if (!(result is DenseMatrix denseMatrix))
		{
			base.DoNegate(result);
		}
		else
		{
			Control.LinearAlgebraProvider.ScaleArray(-1, Data, denseMatrix.Data);
		}
	}

	protected override void DoPointwiseMultiply(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		DenseMatrix denseMatrix = other as DenseMatrix;
		DenseMatrix denseMatrix2 = result as DenseMatrix;
		if (denseMatrix == null || denseMatrix2 == null)
		{
			base.DoPointwiseMultiply(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.PointWiseMultiplyArrays(Data, denseMatrix.Data, denseMatrix2.Data);
		}
	}

	protected override void DoPointwiseDivide(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		DenseMatrix denseMatrix = other as DenseMatrix;
		DenseMatrix denseMatrix2 = result as DenseMatrix;
		if (denseMatrix == null || denseMatrix2 == null)
		{
			base.DoPointwiseDivide(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.PointWiseDivideArrays(Data, denseMatrix.Data, denseMatrix2.Data);
		}
	}

	protected override void DoAdd(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		DenseMatrix denseMatrix = other as DenseMatrix;
		DenseMatrix denseMatrix2 = result as DenseMatrix;
		if (denseMatrix == null || denseMatrix2 == null)
		{
			base.DoAdd(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.AddArrays(Data, denseMatrix.Data, denseMatrix2.Data);
		}
	}

	protected override void DoSubtract(Matrix<MathNet.Numerics.Complex32> other, Matrix<MathNet.Numerics.Complex32> result)
	{
		DenseMatrix denseMatrix = other as DenseMatrix;
		DenseMatrix denseMatrix2 = result as DenseMatrix;
		if (denseMatrix == null || denseMatrix2 == null)
		{
			base.DoSubtract(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.SubtractArrays(Data, denseMatrix.Data, denseMatrix2.Data);
		}
	}

	public override Matrix<MathNet.Numerics.Complex32> ConjugateTranspose()
	{
		DenseMatrix denseMatrix = new DenseMatrix(ColumnCount, RowCount);
		for (int i = 0; i < ColumnCount; i++)
		{
			int num = i * RowCount;
			for (int j = 0; j < RowCount; j++)
			{
				ref MathNet.Numerics.Complex32 reference = ref denseMatrix.Data[j * ColumnCount + i];
				reference = Data[num + j].Conjugate();
			}
		}
		return denseMatrix;
	}

	public override MathNet.Numerics.Complex32 Trace()
	{
		if (RowCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
		for (int i = 0; i < RowCount; i++)
		{
			zero += Data[i * RowCount + i];
		}
		return zero;
	}

	public static DenseMatrix operator +(DenseMatrix leftSide, DenseMatrix rightSide)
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
		return (DenseMatrix)leftSide.Add(rightSide);
	}

	public static DenseMatrix operator +(DenseMatrix rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (DenseMatrix)rightSide.Clone();
	}

	public static DenseMatrix operator -(DenseMatrix leftSide, DenseMatrix rightSide)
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
		return (DenseMatrix)leftSide.Subtract(rightSide);
	}

	public static DenseMatrix operator -(DenseMatrix rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (DenseMatrix)rightSide.Negate();
	}

	public static DenseMatrix operator *(DenseMatrix leftSide, MathNet.Numerics.Complex32 rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseMatrix)leftSide.Multiply(rightSide);
	}

	public static DenseMatrix operator *(MathNet.Numerics.Complex32 leftSide, DenseMatrix rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (DenseMatrix)rightSide.Multiply(leftSide);
	}

	public static DenseMatrix operator *(DenseMatrix leftSide, DenseMatrix rightSide)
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
		return (DenseMatrix)leftSide.Multiply(rightSide);
	}

	public static DenseVector operator *(DenseMatrix leftSide, DenseVector rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseVector)leftSide.Multiply(rightSide);
	}

	public static DenseVector operator *(DenseVector leftSide, DenseMatrix rightSide)
	{
		if (rightSide == null)
		{
			throw new ArgumentNullException("rightSide");
		}
		return (DenseVector)rightSide.LeftMultiply(leftSide);
	}

	public static DenseMatrix operator %(DenseMatrix leftSide, MathNet.Numerics.Complex32 rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseMatrix)leftSide.Modulus(rightSide);
	}
}
