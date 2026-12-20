using System;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Complex.Solvers.Preconditioners;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex.Solvers.Iterative;

public sealed class BiCgStab : IIterativeSolver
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

	public BiCgStab()
		: this(null, null)
	{
	}

	public BiCgStab(IIterator iterator)
		: this(null, iterator)
	{
	}

	public BiCgStab(IPreConditioner preconditioner)
		: this(preconditioner, null)
	{
	}

	public BiCgStab(IPreConditioner preconditioner, IIterator iterator)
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
		Vector vector = new DenseVector(matrix.RowCount);
		CalculateTrueResidual(matrix, vector, result, input);
		MathNet.Numerics.LinearAlgebra.Generic.Vector<System.Numerics.Complex> vector2 = vector.Clone();
		Vector vector3 = new DenseVector(vector.Count);
		Vector vector4 = new DenseVector(vector.Count);
		Vector vector5 = new DenseVector(vector.Count);
		Vector vector6 = new DenseVector(vector.Count);
		Vector vector7 = new DenseVector(vector.Count);
		Vector vector8 = new DenseVector(vector.Count);
		Vector vector9 = new DenseVector(vector.Count);
		System.Numerics.Complex complex = 0;
		System.Numerics.Complex complex2 = 0;
		System.Numerics.Complex complex3 = 0;
		int num = 0;
		while (ShouldContinue(num, result, input, vector))
		{
			System.Numerics.Complex complex4 = complex;
			complex = vector2.DotProduct(vector);
			if (complex.Real.AlmostEqual(0.0, 1L) && complex.Imaginary.AlmostEqual(0.0, 1L))
			{
				throw new Exception("Iterative solver experience a numerical break down");
			}
			if (num != 0)
			{
				System.Numerics.Complex scalar = complex / complex4 * (complex2 / complex3);
				vector5.Multiply(-complex3, vector8);
				vector3.Add(vector8, vector9);
				vector9.CopyTo(vector3);
				vector3.Multiply(scalar, vector3);
				vector3.Add(vector, vector9);
				vector9.CopyTo(vector3);
			}
			else
			{
				vector.CopyTo(vector3);
			}
			_preconditioner.Approximate(vector3, vector4);
			matrix.Multiply(vector4, vector5);
			complex2 = complex * 1 / vector2.DotProduct(vector5);
			vector5.Multiply(-complex2, vector8);
			vector.Add(vector8, vector6);
			vector4.Multiply(complex2, vector8);
			vector8.Add(vector7, vector9);
			vector9.CopyTo(vector8);
			vector8.Add(result, vector9);
			vector9.CopyTo(vector8);
			if (!ShouldContinue(num, vector8, input, vector6))
			{
				vector8.CopyTo(result);
				CalculateTrueResidual(matrix, vector, result, input);
				if (!ShouldContinue(num, result, input, vector))
				{
					break;
				}
				num++;
				continue;
			}
			_preconditioner.Approximate(vector6, vector7);
			matrix.Multiply(vector7, vector8);
			complex3 = vector8.DotProduct(vector6) / vector8.DotProduct(vector8);
			vector8.Multiply(-complex3, vector);
			vector.Add(vector6, vector9);
			vector9.CopyTo(vector);
			vector7.Multiply(complex3, vector8);
			result.Add(vector8, vector9);
			vector9.CopyTo(result);
			vector4.Multiply(complex2, vector8);
			result.Add(vector8, vector9);
			vector9.CopyTo(result);
			if (complex3.Real.AlmostEqual(0.0, 1L) && complex3.Imaginary.AlmostEqual(0.0, 1L))
			{
				throw new Exception("Iterative solver experience a numerical break down");
			}
			if (!ShouldContinue(num, result, input, vector))
			{
				CalculateTrueResidual(matrix, vector, result, input);
			}
			num++;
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
