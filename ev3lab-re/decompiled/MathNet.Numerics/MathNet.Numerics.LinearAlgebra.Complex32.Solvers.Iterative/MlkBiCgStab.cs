using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra.Complex32.Factorization;
using MathNet.Numerics.LinearAlgebra.Complex32.Solvers.Preconditioners;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers.Iterative;

public sealed class MlkBiCgStab : IIterativeSolver
{
	private const int DefaultNumberOfStartingVectors = 50;

	private static readonly ICalculationStatus DefaultStatus = default(CalculationIndetermined);

	private IPreConditioner _preconditioner;

	private IIterator _iterator;

	private IList<Vector> _startingVectors;

	private int _numberOfStartingVectors = 50;

	private bool _hasBeenStopped;

	public int NumberOfStartingVectors
	{
		[DebuggerStepThrough]
		get
		{
			return _numberOfStartingVectors;
		}
		[DebuggerStepThrough]
		set
		{
			if (value <= 1)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_numberOfStartingVectors = value;
		}
	}

	public IList<Vector> StartingVectors
	{
		[DebuggerStepThrough]
		get
		{
			return _startingVectors;
		}
		[DebuggerStepThrough]
		set
		{
			if (value == null || value.Count == 0)
			{
				_startingVectors = null;
			}
			else
			{
				_startingVectors = value;
			}
		}
	}

	public ICalculationStatus IterationResult
	{
		[DebuggerStepThrough]
		get
		{
			if (_iterator == null)
			{
				return DefaultStatus;
			}
			return _iterator.Status;
		}
	}

	public MlkBiCgStab()
		: this(null, null)
	{
	}

	public MlkBiCgStab(IIterator iterator)
		: this(null, iterator)
	{
	}

	public MlkBiCgStab(IPreConditioner preconditioner)
		: this(preconditioner, null)
	{
	}

	public MlkBiCgStab(IPreConditioner preconditioner, IIterator iterator)
	{
		_iterator = iterator;
		_preconditioner = preconditioner;
	}

	public void ResetNumberOfStartingVectors()
	{
		_numberOfStartingVectors = 50;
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
		bool flag = false;
		if (_startingVectors != null && _startingVectors.Count <= NumberOfStartingVectorsToCreate(_numberOfStartingVectors, input.Count) && _startingVectors[0].Count == input.Count)
		{
			flag = true;
		}
		_startingVectors = (flag ? _startingVectors : CreateStartingVectors(_numberOfStartingVectors, input.Count));
		int count = _startingVectors.Count;
		Vector vector2 = new DenseVector(matrix.RowCount);
		CalculateTrueResidual(matrix, vector2, vector, input);
		MathNet.Numerics.Complex32[] array = new MathNet.Numerics.Complex32[count];
		Vector vector3 = new DenseVector(vector2.Count);
		Vector vector4 = new DenseVector(vector2.Count);
		Vector vector5 = new DenseVector(vector2.Count);
		Vector vector6 = new DenseVector(vector2.Count);
		Vector vector7 = new DenseVector(vector2.Count);
		Vector vector8 = new DenseVector(vector2.Count);
		Vector vector9 = new DenseVector(vector2.Count);
		Vector vector10 = new DenseVector(vector2.Count);
		Vector vector11 = new DenseVector(vector2.Count);
		Vector[] array2 = CreateVectorArray(_startingVectors.Count, vector2.Count);
		Vector[] array3 = CreateVectorArray(_startingVectors.Count, vector2.Count);
		vector2.CopyTo(array3[count - 1]);
		Vector[] array4 = CreateVectorArray(_startingVectors.Count, vector2.Count);
		for (int i = 0; ShouldContinue(i, vector, input, vector2); i++)
		{
			_preconditioner.Approximate(array3[count - 1], vector3);
			matrix.Multiply(vector3, array4[count - 1]);
			ref MathNet.Numerics.Complex32 reference = ref array[count - 1];
			reference = _startingVectors[0].DotProduct(array4[count - 1]);
			if (array[count - 1].Real.AlmostEqual(0f, 1) && array[count - 1].Imaginary.AlmostEqual(0f, 1))
			{
				throw new Exception("Iterative solver experience a numerical break down");
			}
			MathNet.Numerics.Complex32 complex = _startingVectors[0].DotProduct(vector2) / array[count - 1];
			array4[count - 1].Multiply(-complex, vector6);
			vector2.Add(vector6, vector4);
			_preconditioner.Approximate(vector4, vector7);
			vector7.CopyTo(vector5);
			matrix.Multiply(vector7, vector6);
			MathNet.Numerics.Complex32 complex2 = vector6.DotProduct(vector6);
			if (complex2.Real.AlmostEqual(0f, 1) && complex2.Imaginary.AlmostEqual(0f, 1))
			{
				complex2 = 1f;
			}
			complex2 = -vector4.DotProduct(vector6) / complex2;
			vector4.CopyTo(vector2);
			vector6.Multiply(complex2, vector6);
			vector2.Add(vector6, vector8);
			vector8.CopyTo(vector2);
			vector5.Multiply(-complex2, vector6);
			vector.Add(vector6, vector8);
			vector8.CopyTo(vector);
			vector3.Multiply(complex, vector3);
			vector.Add(vector3, vector8);
			vector8.CopyTo(vector);
			if (!ShouldContinue(i, vector, input, vector2))
			{
				CalculateTrueResidual(matrix, vector2, vector, input);
				if (!ShouldContinue(i, vector, input, vector2))
				{
					break;
				}
			}
			for (int j = 0; j < count; j++)
			{
				vector4.CopyTo(vector9);
				vector2.CopyTo(vector10);
				vector11.Clear();
				MathNet.Numerics.Complex32 scalar;
				if (i >= 1)
				{
					for (int k = j; k < count - 1; k++)
					{
						scalar = -_startingVectors[k + 1].DotProduct(vector9) / array[k];
						array2[k].Multiply(scalar, vector6);
						vector9.Add(vector6, vector8);
						vector8.CopyTo(vector9);
						array3[k].Multiply(scalar, vector6);
						vector10.Add(vector6, vector8);
						vector8.CopyTo(vector10);
						array4[k].Multiply(scalar, vector6);
						vector11.Add(vector6, vector8);
						vector8.CopyTo(vector11);
					}
				}
				scalar = complex2 * array[count - 1];
				if (scalar.Real.AlmostEqual(0f, 1) && scalar.Imaginary.AlmostEqual(0f, 1))
				{
					throw new Exception("Iterative solver experience a numerical break down");
				}
				vector11.Multiply(complex2, vector8);
				vector2.Add(vector8, vector6);
				scalar = -_startingVectors[0].DotProduct(vector6) / scalar;
				array3[count - 1].Multiply(scalar, vector6);
				vector10.Add(vector6, vector8);
				vector8.CopyTo(vector10);
				array4[count - 1].Multiply(scalar, vector6);
				vector11.Add(vector6, vector8);
				vector8.CopyTo(vector11);
				vector11.Multiply(complex2, vector11);
				vector2.Add(vector11, vector9);
				for (int l = 0; l < j - 1; l++)
				{
					scalar = -_startingVectors[l + 1].DotProduct(vector9) / array[l];
					array2[l].Multiply(scalar, vector6);
					vector9.Add(vector6, vector8);
					vector8.CopyTo(vector9);
					array3[l].Multiply(scalar, vector6);
					vector10.Add(vector6, vector8);
					vector8.CopyTo(vector10);
				}
				vector9.Subtract(vector4, array2[j]);
				vector10.Add(vector11, array3[j]);
				if (j < count - 1)
				{
					ref MathNet.Numerics.Complex32 reference2 = ref array[j];
					reference2 = _startingVectors[j + 1].DotProduct(array2[j]);
					if (array[j].Real.AlmostEqual(0f, 1) && array[j].Imaginary.AlmostEqual(0f, 1))
					{
						throw new Exception("Iterative solver experience a numerical break down");
					}
					complex = _startingVectors[j + 1].DotProduct(vector4) / array[j];
					array2[j].Multiply(-complex, vector6);
					vector4.Add(vector6, vector8);
					vector8.CopyTo(vector4);
					_preconditioner.Approximate(array3[j], vector3);
					vector3.Multiply(complex2 * complex, vector6);
					vector.Add(vector6, vector8);
					vector8.CopyTo(vector);
					matrix.Multiply(vector3, array4[j]);
					array4[j].Multiply(-complex2 * complex, vector6);
					vector2.Add(vector6, vector8);
					vector8.CopyTo(vector2);
					if (!ShouldContinue(i, vector, input, vector2))
					{
						CalculateTrueResidual(matrix, vector2, vector, input);
					}
				}
			}
		}
		vector.CopyTo(result);
	}

	private static int NumberOfStartingVectorsToCreate(int maximumNumberOfStartingVectors, int numberOfVariables)
	{
		return Math.Min(maximumNumberOfStartingVectors, numberOfVariables - 1);
	}

	private static IList<Vector> CreateStartingVectors(int maximumNumberOfStartingVectors, int numberOfVariables)
	{
		int columns = NumberOfStartingVectorsToCreate(maximumNumberOfStartingVectors, numberOfVariables);
		Normal normal = new Normal();
		Matrix matrix = new DenseMatrix(numberOfVariables, columns);
		for (int i = 0; i < matrix.ColumnCount; i++)
		{
			MathNet.Numerics.Complex32[] array = new MathNet.Numerics.Complex32[matrix.RowCount];
			double[] array2 = normal.Samples().Take(matrix.RowCount).ToArray();
			double[] array3 = normal.Samples().Take(matrix.RowCount).ToArray();
			for (int j = 0; j < matrix.RowCount; j++)
			{
				ref MathNet.Numerics.Complex32 reference = ref array[j];
				reference = new MathNet.Numerics.Complex32((float)array2[j], (float)array3[j]);
			}
			matrix.SetColumn(i, array);
		}
		GramSchmidt gramSchmidt = matrix.GramSchmidt();
		Matrix<MathNet.Numerics.Complex32> q = gramSchmidt.Q;
		List<Vector> list = new List<Vector>();
		for (int k = 0; k < q.ColumnCount; k++)
		{
			list.Add((Vector)q.Column(k));
			list[k].Multiply(1f / list[k].Norm(2.0).Real, list[k]);
		}
		return list;
	}

	private static Vector[] CreateVectorArray(int arraySize, int vectorSize)
	{
		Vector[] array = new Vector[arraySize];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new DenseVector(vectorSize);
		}
		return array;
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
			foreach (Tuple<int, MathNet.Numerics.Complex32> item in vector.GetIndexedEnumerator())
			{
				result.At(item.Item1, i, item.Item2);
			}
		}
	}
}
