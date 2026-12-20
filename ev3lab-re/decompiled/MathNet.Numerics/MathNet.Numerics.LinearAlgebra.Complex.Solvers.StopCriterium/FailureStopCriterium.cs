using System;
using System.Diagnostics;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.StopCriterium;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex.Solvers.StopCriterium;

public sealed class FailureStopCriterium : IIterationStopCriterium
{
	private const int DefaultLastIterationNumber = -1;

	private static readonly ICalculationStatus DefaultStatus = default(CalculationIndetermined);

	private ICalculationStatus _status = DefaultStatus;

	private int _lastIteration = -1;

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
			return StopLevel.CalculationFailure;
		}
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
		if (residualVector == null)
		{
			throw new ArgumentNullException("residualVector");
		}
		if (solutionVector.Count != residualVector.Count)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength);
		}
		if (_lastIteration < iterationNumber)
		{
			System.Numerics.Complex complex = residualVector.Norm(double.PositiveInfinity);
			if (double.IsNaN(solutionVector.Norm(double.PositiveInfinity).Real) || double.IsNaN(complex.Real))
			{
				SetStatusToFailed();
			}
			else
			{
				SetStatusToRunning();
			}
			_lastIteration = iterationNumber;
		}
	}

	private void SetStatusToFailed()
	{
		if (!(_status is CalculationFailure))
		{
			_status = default(CalculationFailure);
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
	}

	public IIterationStopCriterium Clone()
	{
		return new FailureStopCriterium();
	}
}
