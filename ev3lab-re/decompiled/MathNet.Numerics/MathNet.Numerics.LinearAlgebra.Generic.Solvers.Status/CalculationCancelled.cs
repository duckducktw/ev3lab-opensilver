using System.Runtime.InteropServices;

namespace MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct CalculationCancelled : ICalculationStatus
{
	public bool TerminatesCalculation => true;
}
