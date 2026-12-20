using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers;

public interface IIterativeSolver
{
	ICalculationStatus IterationResult { get; }

	void StopSolve();

	void SetIterator(IIterator iterator);

	Vector Solve(Matrix matrix, Vector vector);

	void Solve(Matrix matrix, Vector input, Vector result);

	Matrix Solve(Matrix matrix, Matrix input);

	void Solve(Matrix matrix, Matrix input, Matrix result);
}
