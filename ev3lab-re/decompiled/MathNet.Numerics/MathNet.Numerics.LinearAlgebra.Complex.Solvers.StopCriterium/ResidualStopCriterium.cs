using System;
using System.Diagnostics;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.StopCriterium;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex.Solvers.StopCriterium;

public sealed class ResidualStopCriterium : IIterationStopCriterium
{
	public const double DefaultMaximumResidual = 1E-12;

	public const int DefaultMinimumIterationsBelowMaximum = 0;

	private const int DefaultLastIterationNumber = -1;

	private static readonly ICalculationStatus DefaultStatus = default(CalculationIndetermined);

	private double _maximum;

	private int _minimumIterationsBelowMaximum;

	private ICalculationStatus _status = DefaultStatus;

	private int _iterationCount;

	private int _lastIteration = -1;

	public double Maximum
	{
		[DebuggerStepThrough]
		get
		{
			return _maximum;
		}
		[DebuggerStepThrough]
		set
		{
			if (value < 0.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_maximum = value;
		}
	}

	public int MinimumIterationsBelowMaximum
	{
		[DebuggerStepThrough]
		get
		{
			return _minimumIterationsBelowMaximum;
		}
		[DebuggerStepThrough]
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_minimumIterationsBelowMaximum = value;
		}
	}

	public ICalculationStatus Status
	{
		[DebuggerStepThrough]
		get
		{
			return _status;
		}
	}

	public StopLevel StopLevel
	{
		[DebuggerStepThrough]
		get
		{
			return StopLevel.Convergence;
		}
	}

	public ResidualStopCriterium()
		: this(1E-12, 0)
	{
	}

	public ResidualStopCriterium(double maximum)
		: this(maximum, 0)
	{
	}

	public ResidualStopCriterium(int minimumIterationsBelowMaximum)
		: this(1E-12, minimumIterationsBelowMaximum)
	{
	}

	public ResidualStopCriterium(double maximum, int minimumIterationsBelowMaximum)
	{
		if (maximum < 0.0)
		{
			throw new ArgumentOutOfRangeException("maximum");
		}
		if (minimumIterationsBelowMaximum < 0)
		{
			throw new ArgumentOutOfRangeException("minimumIterationsBelowMaximum");
		}
		_maximum = maximum;
		_minimumIterationsBelowMaximum = minimumIterationsBelowMaximum;
	}

	public void ResetMaximumResidualToDefault()
	{
		_maximum = 1E-12;
	}

	public void ResetMinimumIterationsBelowMaximumToDefault()
	{
		_minimumIterationsBelowMaximum = 0;
	}

	public void DetermineStatus(int iterationNumber, Vector solutionVector, Vector sourceVector, Vector residualVector)
	{
		if (iterationNumber < 0)
		{
			throw new ArgumentOutOfRangeException("iterationNumber");
		}
		if (solutionVector == null)
		{
			throw new ArgumentNullException("solutionVector");
		}
		if (sourceVector == null)
		{
			throw new ArgumentNullException("sourceVector");
		}
		if (residualVector == null)
		{
			throw new ArgumentNullException("residualVector");
		}
		if (solutionVector.Count != sourceVector.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "sourceVector");
		}
		if (solutionVector.Count != residualVector.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength, "residualVector");
		}
		System.Numerics.Complex complex = residualVector.Norm(double.PositiveInfinity);
		double num = ComputeStopCriterium(sourceVector.Norm(double.PositiveInfinity).Real);
		if (double.IsNaN(num) || double.IsNaN(complex.Real))
		{
			_iterationCount = 0;
			SetStatusToDiverged();
			return;
		}
		int decimalPlaces = Math.Abs(num.Magnitude()) + 1;
		if (complex.Real.IsSmallerWithDecimalPlaces(num, decimalPlaces))
		{
			if (_lastIteration <= iterationNumber)
			{
				_iterationCount = iterationNumber - _lastIteration;
				if (_iterationCount >= _minimumIterationsBelowMaximum)
				{
					SetStatusToConverged();
				}
				else
				{
					SetStatusToRunning();
				}
			}
		}
		else
		{
			_iterationCount = 0;
			SetStatusToRunning();
		}
		_lastIteration = iterationNumber;
	}

	private double ComputeStopCriterium(double solutionNorm)
	{
		return _maximum * Math.Abs(solutionNorm);
	}

	private void SetStatusToDiverged()
	{
		if (!(_status is CalculationDiverged))
		{
			_status = default(CalculationDiverged);
		}
	}

	private void SetStatusToConverged()
	{
		if (!(_status is CalculationConverged))
		{
			_status = default(CalculationConverged);
		}
	}

	private void SetStatusToRunning()
	{
		if (!(_status is CalculationRunning))
		{
			_status = default(CalculationRunning);
		}
	}

	public void ResetToPrecalculationState()
	{
		_status = DefaultStatus;
		_iterationCount = 0;
		_lastIteration = -1;
	}

	public IIterationStopCriterium Clone()
	{
		return new ResidualStopCriterium(_maximum, _minimumIterationsBelowMaximum);
	}
}
