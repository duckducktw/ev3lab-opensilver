using System;
using MathNet.Numerics.LinearAlgebra.Double.Solvers.Preconditioners;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Double.Solvers.Iterative;

public sealed class TFQMR : IIterativeSolver
{
	private static readonly ICalculationStatus DefaultStatus = default(CalculationIndetermined);

	private IPreConditioner _preconditioner;

	private IIterator _iterator;

	private bool _hasBeenStopped;

	public ICalculationStatus IterationResult
	{
		get
		{
			if (_iterator == null)
			{
				return DefaultStatus;
			}
			return _iterator.Status;
		}
	}

	public TFQMR()
		: this(null, null)
	{
	}

	public TFQMR(IIterator iterator)
		: this(null, iterator)
	{
	}

	public TFQMR(IPreConditioner preconditioner)
		: this(preconditioner, null)
	{
	}

	public TFQMR(IPreConditioner preconditioner, IIterator iterator)
	{
		_iterator = iterator;
		_preconditioner = preconditioner;
	}

	public void SetPreconditioner(IPreConditioner preconditioner)
	{
		_preconditioner = preconditioner;
	}

	public void SetIterator(IIterator iterator)
	{
		_iterator = iterator;
	}

	public void StopSolve()
	{
		_hasBeenStopped = true;
	}

	public Vector Solve(Matrix matrix, Vector vector)
	{
		if (vector == null)
		{
			throw new ArgumentNullException();
		}
		Vector result = new DenseVector(matrix.RowCount);
		Solve(matrix, vector, result);
		return result;
	}

	public void Solve(Matrix matrix, Vector input, Vector result)
	{
		_hasBeenStopped = false;
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (matrix.RowCount != matrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare, "matrix");
		}
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.Count != input.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (input.Count != matrix.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (_iterator == null)
		{
			_iterator = Iterator.CreateDefault();
		}
		if (_preconditioner == null)
		{
			_preconditioner = new UnitPreconditioner();
		}
		_preconditioner.Initialize(matrix);
		DenseVector denseVector = new DenseVector(input.Count);
		DenseVector other = new DenseVector(input);
		DenseVector denseVector2 = new DenseVector(input.Count);
		DenseVector denseVector3 = new DenseVector(input.Count);
		DenseVector denseVector4 = new DenseVector(input.Count);
		DenseVector denseVector5 = new DenseVector(input);
		DenseVector denseVector6 = new DenseVector(input.Count);
		DenseVector denseVector7 = new DenseVector(input.Count);
		DenseVector denseVector8 = new DenseVector(input);
		DenseVector denseVector9 = new DenseVector(input.Count);
		DenseVector denseVector10 = new DenseVector(input.Count);
		DenseVector denseVector11 = new DenseVector(input.Count);
		double num = input.Norm(2.0);
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = num;
		double num6 = num5 * num5;
		_preconditioner.Approximate(denseVector8, denseVector9);
		matrix.Multiply(denseVector9, denseVector4);
		denseVector4.CopyTo(denseVector3);
		for (int i = 0; ShouldContinue(i, result, input, denseVector5); i++)
		{
			if (IsEven(i))
			{
				double num7 = denseVector4.DotProduct(other);
				if (num7.AlmostEqual(0.0, 1L))
				{
					_iterator.IterationCancelled();
					break;
				}
				num2 = num6 / num7;
				denseVector4.Multiply(0.0 - num2, denseVector10);
				denseVector8.Add(denseVector10, denseVector7);
				_preconditioner.Approximate(denseVector7, denseVector9);
				matrix.Multiply(denseVector9, denseVector2);
			}
			DenseVector denseVector12 = (IsEven(i) ? denseVector3 : denseVector2);
			DenseVector denseVector13 = (IsEven(i) ? denseVector8 : denseVector7);
			denseVector12.Multiply(0.0 - num2, denseVector10);
			denseVector5.Add(denseVector10, denseVector11);
			denseVector11.CopyTo(denseVector5);
			denseVector.Multiply(num4 * num4 * num3 / num2, denseVector9);
			denseVector13.Add(denseVector9, denseVector);
			num4 = denseVector5.Norm(2.0) / num5;
			double num8 = 1.0 / Math.Sqrt(1.0 + num4 * num4);
			num5 *= num4 * num8;
			num3 = num8 * num8 * num2;
			denseVector.Multiply(num3, denseVector10);
			denseVector6.Add(denseVector10, denseVector11);
			denseVector11.CopyTo(denseVector6);
			if (!ShouldContinue(i, result, input, denseVector5))
			{
				_preconditioner.Approximate(denseVector6, result);
				CalculateTrueResidual(matrix, denseVector9, result, input);
				if (!ShouldContinue(i, result, input, denseVector9))
				{
					break;
				}
			}
			if (!IsEven(i))
			{
				if (num6.AlmostEqual(0.0, 1L))
				{
					_iterator.IterationCancelled();
					break;
				}
				double num9 = denseVector5.DotProduct(other);
				double scalar = num9 / num6;
				num6 = num9;
				denseVector7.Multiply(scalar, denseVector10);
				denseVector5.Add(denseVector10, denseVector8);
				_preconditioner.Approximate(denseVector8, denseVector9);
				matrix.Multiply(denseVector9, denseVector3);
				denseVector4.Multiply(scalar, denseVector10);
				denseVector2.Add(denseVector10, denseVector9);
				denseVector9.Multiply(scalar, denseVector10);
				denseVector3.Add(denseVector10, denseVector4);
			}
			_preconditioner.Approximate(denseVector6, result);
		}
	}

	private static void CalculateTrueResidual(Matrix matrix, Vector residual, Vector x, Vector b)
	{
		matrix.Multiply(x, residual);
		residual.Multiply(-1.0, residual);
		residual.Add(b, residual);
	}

	private bool ShouldContinue(int iterationNumber, Vector result, Vector source, Vector residuals)
	{
		if (_hasBeenStopped)
		{
			_iterator.IterationCancelled();
			return true;
		}
		_iterator.DetermineStatus(iterationNumber, result, source, residuals);
		ICalculationStatus status = _iterator.Status;
		if (!status.TerminatesCalculation)
		{
			return !_hasBeenStopped;
		}
		return false;
	}

	private static bool IsEven(int number)
	{
		return number % 2 == 0;
	}

	public Matrix Solve(Matrix matrix, Matrix input)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		Matrix result = (Matrix)matrix.CreateMatrix(input.RowCount, input.ColumnCount);
		Solve(matrix, input, result);
		return result;
	}

	public void Solve(Matrix matrix, Matrix input, Matrix result)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (matrix.RowCount != input.RowCount || input.RowCount != result.RowCount || input.ColumnCount != result.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		for (int i = 0; i < input.ColumnCount; i++)
		{
			Vector vector = Solve(matrix, (Vector)input.Column(i));
			foreach (Tuple<int, double> item in vector.GetIndexedEnumerator())
			{
				result.At(item.Item1, i, item.Item2);
			}
		}
	}
}
