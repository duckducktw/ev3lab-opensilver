using System;
using System.Diagnostics;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.StopCriterium;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers.StopCriterium;

public sealed class DivergenceStopCriterium : IIterationStopCriterium
{
	public const double DefaultMaximumRelativeIncrease = 0.08;

	public const int DefaultMinimumNumberOfIterations = 10;

	private const int DefaultLastIterationNumber = -1;

	private static readonly ICalculationStatus DefaultStatus = default(CalculationIndetermined);

	private double _maximumRelativeIncrease;

	private int _minimumNumberOfIterations;

	private ICalculationStatus _status = DefaultStatus;

	private double[] _residualHistory;

	private int _lastIteration = -1;

	public double MaximumRelativeIncrease
	{
		[DebuggerStepThrough]
		get
		{
			return _maximumRelativeIncrease;
		}
		[DebuggerStepThrough]
		set
		{
			if (value <= 0.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_maximumRelativeIncrease = value;
		}
	}

	public int MinimumNumberOfIterations
	{
		[DebuggerStepThrough]
		get
		{
			return _minimumNumberOfIterations;
		}
		[DebuggerStepThrough]
		set
		{
			if (value < 3)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_minimumNumberOfIterations = value;
		}
	}

	private int RequiredHistoryLength
	{
		[DebuggerStepThrough]
		get
		{
			return _minimumNumberOfIterations + 1;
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
			return StopLevel.Divergence;
		}
	}

	public DivergenceStopCriterium()
		: this(0.08, 10)
	{
	}

	public DivergenceStopCriterium(double maximumRelativeIncrease)
		: this(maximumRelativeIncrease, 10)
	{
	}

	public DivergenceStopCriterium(int minimumIterations)
		: this(10.0, minimumIterations)
	{
	}

	public DivergenceStopCriterium(double maximumRelativeIncrease, int minimumIterations)
	{
		if (maximumRelativeIncrease <= 0.0)
		{
			throw new ArgumentOutOfRangeException("maximumRelativeIncrease");
		}
		if (minimumIterations < 3)
		{
			throw new ArgumentOutOfRangeException("minimumIterations");
		}
		_maximumRelativeIncrease = maximumRelativeIncrease;
		_minimumNumberOfIterations = minimumIterations;
	}

	public void ResetMaximumRelativeIncreaseToDefault()
	{
		_maximumRelativeIncrease = 0.08;
	}

	public void ResetNumberOfIterationsToDefault()
	{
		_minimumNumberOfIterations = 10;
	}

	public void DetermineStatus(int iterationNumber, Vector solutionVector, Vector sourceVector, Vector residualVector)
	{
		if (iterationNumber < 0)
		{
			throw new ArgumentOutOfRangeException("iterationNumber");
		}
		if (residualVector == null)
		{
			throw new ArgumentNullException("residualVector");
		}
		if (_lastIteration >= iterationNumber)
		{
			return;
		}
		if (_residualHistory == null || _residualHistory.Length != RequiredHistoryLength)
		{
			_residualHistory = new double[RequiredHistoryLength];
		}
		for (int i = 1; i < _residualHistory.Length; i++)
		{
			_residualHistory[i - 1] = _residualHistory[i];
		}
		_residualHistory[_residualHistory.Length - 1] = residualVector.Norm(double.PositiveInfinity).Real;
		if (double.IsNaN(_residualHistory[_residualHistory.Length - 1]))
		{
			SetStatusToDiverged();
			return;
		}
		if (IsDiverging())
		{
			SetStatusToDiverged();
		}
		else
		{
			SetStatusToRunning();
		}
		_lastIteration = iterationNumber;
	}

	private bool IsDiverging()
	{
		for (int i = 1; i < _residualHistory.Length; i++)
		{
			double num = _residualHistory[i] - _residualHistory[i - 1];
			if (num < 0.0 || _residualHistory[i - 1] * (1.0 + _maximumRelativeIncrease) >= _residualHistory[i])
			{
				return false;
			}
		}
		return true;
	}

	private void SetStatusToDiverged()
	{
		if (!(_status is CalculationDiverged))
		{
			_status = default(CalculationDiverged);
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
		_lastIteration = -1;
		_residualHistory = null;
	}

	public IIterationStopCriterium Clone()
	{
		return new DivergenceStopCriterium(_maximumRelativeIncrease, _minimumNumberOfIterations);
	}
}
