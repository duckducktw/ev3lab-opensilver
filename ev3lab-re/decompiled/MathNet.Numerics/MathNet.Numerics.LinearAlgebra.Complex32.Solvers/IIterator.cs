using MathNet.Numerics.LinearAlgebra.Complex32.Solvers.StopCriterium;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers;

public interface IIterator
{
	ICalculationStatus Status { get; }

	void Add(IIterationStopCriterium stopCriterium);

	void Remove(IIterationStopCriterium stopCriterium);

	bool Contains(IIterationStopCriterium stopCriterium);

	void IterationCancelled();

	void DetermineStatus(int iterationNumber, Vector solutionVector, Vector sourceVector, Vector residualVector);

	void ResetToPrecalculationState();

	IIterator Clone();
}
