using System;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Complex.Solvers.Preconditioners;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex.Solvers.Iterative;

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
		DenseVector denseVector2 = new DenseVector(input);
		DenseVector denseVector3 = new DenseVector(input.Count);
		DenseVector denseVector4 = new DenseVector(input.Count);
		DenseVector denseVector5 = new DenseVector(input.Count);
		DenseVector denseVector6 = new DenseVector(input);
		DenseVector denseVector7 = new DenseVector(input.Count);
		DenseVector denseVector8 = new DenseVector(input.Count);
		DenseVector denseVector9 = new DenseVector(input);
		DenseVector denseVector10 = new DenseVector(input.Count);
		DenseVector denseVector11 = new DenseVector(input.Count);
		DenseVector denseVector12 = new DenseVector(input.Count);
		System.Numerics.Complex complex = input.Norm(2.0);
		System.Numerics.Complex complex2 = 0;
		System.Numerics.Complex complex3 = 0;
		double num = 0.0;
		double num2 = complex.Real;
		System.Numerics.Complex complex4 = num2 * num2;
		_preconditioner.Approximate(denseVector9, denseVector10);
		matrix.Multiply(denseVector10, denseVector5);
		denseVector5.CopyTo(denseVector4);
		for (int i = 0; ShouldContinue(i, result, input, denseVector6); i++)
		{
			if (IsEven(i))
			{
				System.Numerics.Complex complex5 = denseVector5.DotProduct(denseVector2.Conjugate());
				if (complex5.Real.AlmostEqual(0.0, 1L) && complex5.Imaginary.AlmostEqual(0.0, 1L))
				{
					_iterator.IterationCancelled();
					break;
				}
				complex2 = complex4 / complex5;
				denseVector5.Multiply(-complex2, denseVector11);
				denseVector9.Add(denseVector11, denseVector8);
				_preconditioner.Approximate(denseVector8, denseVector10);
				matrix.Multiply(denseVector10, denseVector3);
			}
			DenseVector denseVector13 = (IsEven(i) ? denseVector4 : denseVector3);
			DenseVector denseVector14 = (IsEven(i) ? denseVector9 : denseVector8);
			denseVector13.Multiply(-complex2, denseVector11);
			denseVector6.Add(denseVector11, denseVector12);
			denseVector12.CopyTo(denseVector6);
			denseVector.Multiply(num * num * complex3 / complex2, denseVector10);
			denseVector14.Add(denseVector10, denseVector);
			num = denseVector6.Norm(2.0).Real / num2;
			double num3 = 1.0 / Math.Sqrt(1.0 + num * num);
			num2 *= num * num3;
			complex3 = num3 * num3 * complex2;
			denseVector.Multiply(complex3, denseVector11);
			denseVector7.Add(denseVector11, denseVector12);
			denseVector12.CopyTo(denseVector7);
			if (!ShouldContinue(i, result, input, denseVector6))
			{
				_preconditioner.Approximate(denseVector7, result);
				CalculateTrueResidual(matrix, denseVector10, result, input);
				if (!ShouldContinue(i, result, input, denseVector10))
				{
					break;
				}
			}
			if (!IsEven(i))
			{
				if (complex4.Real.AlmostEqual(0.0, 1L) && complex4.Imaginary.AlmostEqual(0.0, 1L))
				{
					_iterator.IterationCancelled();
					break;
				}
				System.Numerics.Complex complex6 = denseVector6.DotProduct(denseVector2.Conjugate());
				System.Numerics.Complex scalar = complex6 / complex4;
				complex4 = complex6;
				denseVector8.Multiply(scalar, denseVector11);
				denseVector6.Add(denseVector11, denseVector9);
				_preconditioner.Approximate(denseVector9, denseVector10);
				matrix.Multiply(denseVector10, denseVector4);
				denseVector5.Multiply(scalar, denseVector11);
				denseVector3.Add(denseVector11, denseVector10);
				denseVector10.Multiply(scalar, denseVector11);
				denseVector4.Add(denseVector11, denseVector5);
			}
			_preconditioner.Approximate(denseVector7, result);
		}
	}

	private static void CalculateTrueResidual(Matrix matrix, Vector residual, Vector x, Vector b)
	{
		matrix.Multiply(x, residual);
		residual.Multiply(-1, residual);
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
			foreach (Tuple<int, System.Numerics.Complex> item in vector.GetIndexedEnumerator())
			{
				result.At(item.Item1, i, item.Item2);
			}
		}
	}
}
