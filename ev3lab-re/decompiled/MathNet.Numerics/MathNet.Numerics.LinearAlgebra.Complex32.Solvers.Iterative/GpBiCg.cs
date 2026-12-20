using System;
using MathNet.Numerics.LinearAlgebra.Complex32.Solvers.Preconditioners;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers.Iterative;

public sealed class GpBiCg : IIterativeSolver
{
	private static readonly ICalculationStatus DefaultStatus = default(CalculationIndetermined);

	private IPreConditioner _preconditioner;

	private IIterator _iterator;

	private int _numberOfBiCgStabSteps = 1;

	private int _numberOfGpbiCgSteps = 4;

	private bool _hasBeenStopped;

	public int NumberOfBiCgStabSteps
	{
		get
		{
			return _numberOfBiCgStabSteps;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_numberOfBiCgStabSteps = value;
		}
	}

	public int NumberOfGpBiCgSteps
	{
		get
		{
			return _numberOfGpbiCgSteps;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_numberOfGpbiCgSteps = value;
		}
	}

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

	public GpBiCg()
		: this(null, null)
	{
	}

	public GpBiCg(IIterator iterator)
		: this(null, iterator)
	{
	}

	public GpBiCg(IPreConditioner preconditioner)
		: this(preconditioner, null)
	{
	}

	public GpBiCg(IPreConditioner preconditioner, IIterator iterator)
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
		Vector vector = new DenseVector(input.Count);
		Vector vector2 = new DenseVector(matrix.RowCount);
		CalculateTrueResidual(matrix, vector2, vector, input);
		MathNet.Numerics.Complex32 scalar = 0;
		Vector vector3 = new DenseVector(vector2);
		Vector vector4 = new DenseVector(vector2.Count);
		Vector vector5 = new DenseVector(vector2.Count);
		Vector vector6 = new DenseVector(vector2.Count);
		Vector vector7 = new DenseVector(vector2.Count);
		Vector vector8 = new DenseVector(vector2.Count);
		Vector vector9 = new DenseVector(vector2.Count);
		Vector vector10 = new DenseVector(vector2.Count);
		Vector vector11 = new DenseVector(vector2.Count);
		Vector vector12 = new DenseVector(vector2.Count);
		Vector vector13 = new DenseVector(vector2.Count);
		Vector vector14 = new DenseVector(vector2.Count);
		Vector vector15 = new DenseVector(vector2.Count);
		for (int i = 0; ShouldContinue(i, vector, input, vector2); i++)
		{
			vector8.Subtract(vector10, vector13);
			vector13.Multiply(scalar, vector14);
			vector2.Add(vector14, vector8);
			_preconditioner.Approximate(vector8, vector13);
			matrix.Multiply(vector13, vector9);
			MathNet.Numerics.Complex32 complex = vector3.DotProduct(vector2) / vector3.DotProduct(vector9);
			vector9.Subtract(vector6, vector13);
			vector4.Subtract(vector2, vector11);
			vector13.Multiply(complex, vector14);
			vector11.Add(vector14, vector15);
			vector15.CopyTo(vector11);
			vector4.CopyTo(vector5);
			vector9.Multiply(-complex, vector14);
			vector2.Add(vector14, vector4);
			_preconditioner.Approximate(vector4, vector13);
			matrix.Multiply(vector13, vector7);
			MathNet.Numerics.Complex32 complex2 = vector7.DotProduct(vector7);
			if (complex2.Real.AlmostEqual(0f, 1) && complex2.Imaginary.AlmostEqual(0f, 1))
			{
				complex2 = 1f;
			}
			MathNet.Numerics.Complex32 complex3 = vector7.DotProduct(vector4);
			MathNet.Numerics.Complex32 complex4;
			MathNet.Numerics.Complex32 complex5;
			if ((_numberOfBiCgStabSteps == 0 && i == 0) || ShouldRunBiCgStabSteps(i))
			{
				complex4 = complex3 / complex2;
				complex5 = 0;
			}
			else
			{
				MathNet.Numerics.Complex32 complex6 = vector11.DotProduct(vector11);
				if (complex6.Real.AlmostEqual(0f, 1) && complex6.Imaginary.AlmostEqual(0f, 1))
				{
					complex6 = 1f;
				}
				MathNet.Numerics.Complex32 complex7 = vector11.DotProduct(vector4);
				MathNet.Numerics.Complex32 complex8 = vector7.DotProduct(vector11);
				MathNet.Numerics.Complex32 complex9 = complex2 * complex6 - complex8 * complex8;
				complex4 = (complex6 * complex3 - complex7 * complex8) / complex9;
				complex5 = (complex2 * complex7 - complex8 * complex3) / complex9;
			}
			vector10.Multiply(scalar, vector14);
			vector5.Add(vector14, vector13);
			vector13.Subtract(vector2, vector15);
			vector15.CopyTo(vector13);
			vector13.Multiply(complex5, vector13);
			vector9.Multiply(complex4, vector14);
			vector13.Add(vector14, vector10);
			vector12.Multiply(complex5, vector12);
			vector10.Multiply(-complex, vector14);
			vector12.Add(vector14, vector15);
			vector15.CopyTo(vector12);
			vector2.Multiply(complex4, vector14);
			vector12.Add(vector14, vector15);
			vector15.CopyTo(vector12);
			vector8.Multiply(complex, vector14);
			vector.Add(vector14, vector15);
			vector15.CopyTo(vector);
			vector.Add(vector12, vector15);
			vector15.CopyTo(vector);
			vector2.CopyTo(vector5);
			vector11.Multiply(-complex5, vector14);
			vector4.Add(vector14, vector2);
			vector7.Multiply(-complex4, vector14);
			vector2.Add(vector14, vector15);
			vector15.CopyTo(vector2);
			scalar = ((!complex4.Real.AlmostEqual(0f, 1) || !complex4.Imaginary.AlmostEqual(0f, 1)) ? (complex / complex4 * vector3.DotProduct(vector2) / vector3.DotProduct(vector5)) : ((MathNet.Numerics.Complex32)0));
			vector9.Multiply(scalar, vector14);
			vector7.Add(vector14, vector6);
			_preconditioner.Approximate(vector, result);
			if (!ShouldContinue(i, result, input, vector2))
			{
				CalculateTrueResidual(matrix, vector2, result, input);
			}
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

	private bool ShouldRunBiCgStabSteps(int iterationNumber)
	{
		int num = iterationNumber % (_numberOfBiCgStabSteps + _numberOfGpbiCgSteps);
		if (num >= 0)
		{
			return num < _numberOfBiCgStabSteps;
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
			foreach (Tuple<int, MathNet.Numerics.Complex32> item in vector.GetIndexedEnumerator())
			{
				result.At(item.Item1, i, item.Item2);
			}
		}
	}
}
