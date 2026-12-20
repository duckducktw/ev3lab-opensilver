using System;

namespace MathNet.Numerics.LinearAlgebra.Double.Solvers;

public interface IIterativeSolverSetup
{
	Type SolverType { get; }

	Type PreconditionerType { get; }

	double SolutionSpeed { get; }

	double Reliability { get; }

	IIterativeSolver CreateNew();
}
