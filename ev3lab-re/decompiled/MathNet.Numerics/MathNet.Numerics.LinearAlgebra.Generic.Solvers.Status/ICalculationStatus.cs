namespace MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;

public interface ICalculationStatus
{
	bool TerminatesCalculation { get; }
}
