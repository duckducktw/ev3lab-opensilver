using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.StopCriterium;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers.StopCriterium;

public interface IIterationStopCriterium
{
	ICalculationStatus Status { get; }

	StopLevel StopLevel { get; }

	void DetermineStatus(int iterationNumber, Vector solutionVector, Vector sourceVector, Vector residualVector);

	void ResetToPrecalculationState();

	IIterationStopCriterium Clone();
}
