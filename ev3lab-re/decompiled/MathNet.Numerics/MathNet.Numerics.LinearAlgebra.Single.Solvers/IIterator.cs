using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.LinearAlgebra.Single.Solvers.StopCriterium;

namespace MathNet.Numerics.LinearAlgebra.Single.Solvers;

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
