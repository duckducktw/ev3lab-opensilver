using System;
using System.Numerics;
using MathNet.Numerics.Algorithms.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex;

[Serializable]
public class DenseMatrix : Matrix
{
	private readonly int _rowCount;

	private readonly int _columnCount;

	public System.Numerics.Complex[] Data { get; private set; }

	public override System.Numerics.Complex this[int row, int column]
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
		Data = new System.Numerics.Complex[order * order];
	}

	public DenseMatrix(int rows, int columns)
		: base(rows, columns)
	{
		_rowCount = rows;
		_columnCount = columns;
		Data = new System.Numerics.Complex[rows * columns];
	}

	public DenseMatrix(int rows, int columns, System.Numerics.Complex value)
		: base(rows, columns)
	{
		_rowCount = rows;
		_columnCount = columns;
		Data = new System.Numerics.Complex[rows * columns];
		for (int i = 0; i < Data.Length; i++)
		{
			Data[i] = value;
		}
	}

	public DenseMatrix(int rows, int columns, System.Numerics.Complex[] array)
		: base(rows, columns)
	{
		_rowCount = rows;
		_columnCount = columns;
		Data = array;
	}

	public DenseMatrix(System.Numerics.Complex[,] array)
		: base(array.GetLength(0), array.GetLength(1))
	{
		_rowCount = array.GetLength(0);
		_columnCount = array.GetLength(1);
		Data = new System.Numerics.Complex[_rowCount * _columnCount];
		for (int i = 0; i < _rowCount; i++)
		{
			for (int j = 0; j < _columnCount; j++)
			{
				ref System.Numerics.Complex reference = ref Data[j * _rowCount + i];
				reference = array[i, j];
			}
		}
	}

	public override Matrix<System.Numerics.Complex> CreateMatrix(int numberOfRows, int numberOfColumns)
	{
		return new DenseMatrix(numberOfRows, numberOfColumns);
	}

	public override MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> CreateVector(int size)
	{
		return new DenseVector(size);
	}

	public override System.Numerics.Complex At(int row, int column)
	{
		return Data[column * _rowCount + row];
	}

	public override void At(int row, int column, System.Numerics.Complex value)
	{
		Data[column * _rowCount + row] = value;
	}

	public override void Clear()
	{
		Array.Clear(Data, 0, Data.Length);
	}

	public override Matrix<System.Numerics.Complex> Transpose()
	{
		DenseMatrix denseMatrix = new DenseMatrix(ColumnCount, RowCount);
		for (int i = 0; i < ColumnCount; i++)
		{
			int num = i * RowCount;
			for (int j = 0; j < RowCount; j++)
			{
				ref System.Numerics.Complex reference = ref denseMatrix.Data[j * ColumnCount + i];
				reference = Data[num + j];
			}
		}
		return denseMatrix;
	}

	public override System.Numerics.Complex L1Norm()
	{
		return Control.LinearAlgebraProvider.MatrixNorm(Norm.OneNorm, RowCount, ColumnCount, Data);
	}

	public override System.Numerics.Complex FrobeniusNorm()
	{
		return Control.LinearAlgebraProvider.MatrixNorm(Norm.FrobeniusNorm, RowCount, ColumnCount, Data);
	}

	public override System.Numerics.Complex InfinityNorm()
	{
		return Control.LinearAlgebraProvider.MatrixNorm(Norm.InfinityNorm, RowCount, ColumnCount, Data);
	}

	public static DenseMatrix Identity(int order)
	{
		DenseMatrix denseMatrix = new DenseMatrix(order);
		for (int i = 0; i < order; i++)
		{
			ref System.Numerics.Complex reference = ref denseMatrix.Data[i * order + i];
			reference = 1.0;
		}
		return denseMatrix;
	}

	protected override void DoMultiply(System.Numerics.Complex scalar, Matrix<System.Numerics.Complex> result)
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

	protected override void DoMultiply(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> rightSide, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		DenseVector denseVector = rightSide as DenseVector;
		DenseVector denseVector2 = result as DenseVector;
		if (denseVector == null || denseVector2 == null)
		{
			base.DoMultiply(rightSide, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, 1.0, Data, RowCount, ColumnCount, denseVector.Data, denseVector.Count, 1, 0.0, denseVector2.Data);
		}
	}

	protected override void DoLeftMultiply(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> leftSide, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		DenseVector denseVector = leftSide as DenseVector;
		DenseVector denseVector2 = result as DenseVector;
		if (denseVector == null || denseVector2 == null)
		{
			base.DoLeftMultiply(leftSide, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, 1.0, denseVector.Data, 1, denseVector.Count, Data, RowCount, ColumnCount, 0.0, denseVector2.Data);
		}
	}

	protected override void DoMultiply(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
	{
		DenseMatrix denseMatrix = other as DenseMatrix;
		DenseMatrix denseMatrix2 = result as DenseMatrix;
		if (denseMatrix == null || denseMatrix2 == null)
		{
			base.DoMultiply(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, 1.0, Data, RowCount, ColumnCount, denseMatrix.Data, denseMatrix.RowCount, denseMatrix.ColumnCount, 0.0, denseMatrix2.Data);
		}
	}

	protected override void DoTransposeAndMultiply(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
	{
		DenseMatrix denseMatrix = other as DenseMatrix;
		DenseMatrix denseMatrix2 = result as DenseMatrix;
		if (denseMatrix == null || denseMatrix2 == null)
		{
			base.DoTransposeAndMultiply(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.Transpose, 1.0, Data, RowCount, ColumnCount, denseMatrix.Data, denseMatrix.RowCount, denseMatrix.ColumnCount, 0.0, denseMatrix2.Data);
		}
	}

	protected override void DoTransposeThisAndMultiply(MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> rightSide, MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> result)
	{
		DenseVector denseVector = rightSide as DenseVector;
		DenseVector denseVector2 = result as DenseVector;
		if (denseVector == null || denseVector2 == null)
		{
			base.DoTransposeThisAndMultiply(rightSide, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.Transpose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, 1.0, Data, RowCount, ColumnCount, denseVector.Data, denseVector.Count, 1, 0.0, denseVector2.Data);
		}
	}

	protected override void DoTransposeThisAndMultiply(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
	{
		DenseMatrix denseMatrix = other as DenseMatrix;
		DenseMatrix denseMatrix2 = result as DenseMatrix;
		if (denseMatrix == null || denseMatrix2 == null)
		{
			base.DoTransposeThisAndMultiply(other, result);
		}
		else
		{
			Control.LinearAlgebraProvider.MatrixMultiplyWithUpdate(MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.Transpose, MathNet.Numerics.Algorithms.LinearAlgebra.Transpose.DontTranspose, 1.0, Data, RowCount, ColumnCount, denseMatrix.Data, denseMatrix.RowCount, denseMatrix.ColumnCount, 0.0, denseMatrix2.Data);
		}
	}

	protected override void DoNegate(Matrix<System.Numerics.Complex> result)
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

	protected override void DoPointwiseMultiply(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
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

	protected override void DoPointwiseDivide(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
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

	protected override void DoAdd(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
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

	protected override void DoSubtract(Matrix<System.Numerics.Complex> other, Matrix<System.Numerics.Complex> result)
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

	public override Matrix<System.Numerics.Complex> ConjugateTranspose()
	{
		DenseMatrix denseMatrix = new DenseMatrix(ColumnCount, RowCount);
		for (int i = 0; i < ColumnCount; i++)
		{
			int num = i * RowCount;
			for (int j = 0; j < RowCount; j++)
			{
				ref System.Numerics.Complex reference = ref denseMatrix.Data[j * ColumnCount + i];
				reference = Data[num + j].Conjugate();
			}
		}
		return denseMatrix;
	}

	public override System.Numerics.Complex Trace()
	{
		if (RowCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		System.Numerics.Complex zero = System.Numerics.Complex.Zero;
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

	public static DenseMatrix operator *(DenseMatrix leftSide, System.Numerics.Complex rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseMatrix)leftSide.Multiply(rightSide);
	}

	public static DenseMatrix operator *(System.Numerics.Complex leftSide, DenseMatrix rightSide)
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

	public static DenseMatrix operator %(DenseMatrix leftSide, System.Numerics.Complex rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseMatrix)leftSide.Modulus(rightSide);
	}
}
