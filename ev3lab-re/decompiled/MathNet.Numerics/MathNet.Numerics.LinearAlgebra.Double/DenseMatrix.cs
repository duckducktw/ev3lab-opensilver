using System;
using MathNet.Numerics.Algorithms.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.LinearAlgebra.Double;

[Serializable]
public class DenseMatrix : Matrix
{
	private readonly int _rowCount;

	private readonly int _columnCount;

	public double[] Data { get; private set; }

	public override double this[int row, int column]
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
		Data = new double[order * order];
	}

	public DenseMatrix(int rows, int columns)
		: base(rows, columns)
	{
		_rowCount = rows;
		_columnCount = columns;
		Data = new double[rows * columns];
	}

	public DenseMatrix(int rows, int columns, double value)
		: base(rows, columns)
	{
		_rowCount = rows;
		_columnCount = columns;
		Data = new double[rows * columns];
		for (int i = 0; i < Data.Length; i++)
		{
			Data[i] = value;
		}
	}

	public DenseMatrix(int rows, int columns, double[] array)
		: base(rows, columns)
	{
		_rowCount = rows;
		_columnCount = columns;
		Data = array;
	}

	public DenseMatrix(double[,] array)
		: base(array.GetLength(0), array.GetLength(1))
	{
		_rowCount = array.GetLength(0);
		_columnCount = array.GetLength(1);
		Data = new double[_rowCount * _columnCount];
		for (int i = 0; i < _rowCount; i++)
		{
			for (int j = 0; j < _columnCount; j++)
			{
				Data[j * _rowCount + i] = array[i, j];
			}
		}
	}

	public override Matrix<double> CreateMatrix(int numberOfRows, int numberOfColumns)
	{
		return new DenseMatrix(numberOfRows, numberOfColumns);
	}

	public override Vector<double> CreateVector(int size)
	{
		return new DenseVector(size);
	}

	public override double At(int row, int column)
	{
		return Data[column * _rowCount + row];
	}

	public override void At(int row, int column, double value)
	{
		Data[column * _rowCount + row] = value;
	}

	public override void Clear()
	{
		Array.Clear(Data, 0, Data.Length);
	}

	public override Matrix<double> Transpose()
	{
		DenseMatrix denseMatrix = new DenseMatrix(ColumnCount, RowCount);
		for (int i = 0; i < ColumnCount; i++)
		{
			int num = i * RowCount;
			for (int j = 0; j < RowCount; j++)
			{
				denseMatrix.Data[j * ColumnCount + i] = Data[num + j];
			}
		}
		return denseMatrix;
	}

	public override double L1Norm()
	{
		return Control.LinearAlgebraProvider.MatrixNorm(Norm.OneNorm, RowCount, ColumnCount, Data);
	}

	public override double FrobeniusNorm()
	{
		return Control.LinearAlgebraProvider.MatrixNorm(Norm.FrobeniusNorm, RowCount, ColumnCount, Data);
	}

	public override double InfinityNorm()
	{
		return Control.LinearAlgebraProvider.MatrixNorm(Norm.InfinityNorm, RowCount, ColumnCount, Data);
	}

	public static DenseMatrix Identity(int order)
	{
		DenseMatrix denseMatrix = new DenseMatrix(order);
		for (int i = 0; i < order; i++)
		{
			denseMatrix.Data[i * order + i] = 1.0;
		}
		return denseMatrix;
	}

	protected override void DoAdd(Matrix<double> other, Matrix<double> result)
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

	protected override void DoSubtract(Matrix<double> other, Matrix<double> result)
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

	protected override void DoMultiply(double scalar, Matrix<double> result)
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

	protected override void DoMultiply(Vector<double> rightSide, Vector<double> result)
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

	protected override void DoLeftMultiply(Vector<double> leftSide, Vector<double> result)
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

	protected override void DoMultiply(Matrix<double> other, Matrix<double> result)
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

	protected override void DoTransposeAndMultiply(Matrix<double> other, Matrix<double> result)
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

	protected override void DoTransposeThisAndMultiply(Vector<double> rightSide, Vector<double> result)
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

	protected override void DoTransposeThisAndMultiply(Matrix<double> other, Matrix<double> result)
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

	protected override void DoNegate(Matrix<double> result)
	{
		if (!(result is DenseMatrix denseMatrix))
		{
			base.DoNegate(result);
		}
		else
		{
			Control.LinearAlgebraProvider.ScaleArray(-1.0, Data, denseMatrix.Data);
		}
	}

	protected override void DoPointwiseMultiply(Matrix<double> other, Matrix<double> result)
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

	protected override void DoPointwiseDivide(Matrix<double> other, Matrix<double> result)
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

	protected override void DoModulus(double divisor, Matrix<double> result)
	{
		DenseMatrix denseResult = result as DenseMatrix;
		if (denseResult == null)
		{
			base.DoModulus(divisor, result);
			return;
		}
		if (!object.ReferenceEquals(this, result))
		{
			CopyTo(result);
		}
		CommonParallel.For(0, Data.Length, (int index) =>
		{
			denseResult.Data[index] %= divisor;
		});
	}

	public override Matrix<double> ConjugateTranspose()
	{
		return Transpose();
	}

	public override double Trace()
	{
		if (RowCount != ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		double num = 0.0;
		for (int i = 0; i < RowCount; i++)
		{
			num += Data[i * RowCount + i];
		}
		return num;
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

	public static DenseMatrix operator *(DenseMatrix leftSide, double rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseMatrix)leftSide.Multiply(rightSide);
	}

	public static DenseMatrix operator *(double leftSide, DenseMatrix rightSide)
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

	public static DenseMatrix operator %(DenseMatrix leftSide, double rightSide)
	{
		if (leftSide == null)
		{
			throw new ArgumentNullException("leftSide");
		}
		return (DenseMatrix)leftSide.Modulus(rightSide);
	}
}
