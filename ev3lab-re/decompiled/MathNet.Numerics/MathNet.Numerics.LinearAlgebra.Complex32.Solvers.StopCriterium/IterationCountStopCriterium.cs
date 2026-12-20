using System;
using System.Diagnostics;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.StopCriterium;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers.StopCriterium;

public sealed class IterationCountStopCriterium : IIterationStopCriterium
{
	public const int DefaultMaximumNumberOfIterations = 1000;

	private static readonly ICalculationStatus DefaultStatus = default(CalculationIndetermined);

	private int _maximumNumberOfIterations;

	private ICalculationStatus _status = DefaultStatus;

	public int MaximumNumberOfIterations
	{
		[DebuggerStepThrough]
		get
		{
			return _maximumNumberOfIterations;
		}
		[DebuggerStepThrough]
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_maximumNumberOfIterations = value;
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
			return StopLevel.StoppedWithoutConvergence;
		}
	}

	public IterationCountStopCriterium()
		: this(1000)
	{
	}

	public IterationCountStopCriterium(int maximumNumberOfIterations)
	{
		if (maximumNumberOfIterations < 1)
		{
			throw new ArgumentOutOfRangeException("maximumNumberOfIterations");
		}
		_maximumNumberOfIterations = maximumNumberOfIterations;
	}

	public void ResetMaximumNumberOfIterationsToDefault()
	{
		_maximumNumberOfIterations = 1000;
	}

	public void DetermineStatus(int iterationNumber, Vector solutionVector, Vector sourceVector, Vector residualVector)
	{
		if (iterationNumber < 0)
		{
			throw new ArgumentOutOfRangeException("iterationNumber");
		}
		if (iterationNumber >= _maximumNumberOfIterations)
		{
			SetStatusToFinished();
		}
		else
		{
			SetStatusToRunning();
		}
	}

	private void SetStatusToFinished()
	{
		if (!(_status is CalculationStoppedWithoutConvergence))
		{
			_status = default(CalculationStoppedWithoutConvergence);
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
	}

	public IIterationStopCriterium Clone()
	{
		return new IterationCountStopCriterium(_maximumNumberOfIterations);
	}
}
