using System.Runtime.InteropServices;

namespace MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct CalculationDiverged : ICalculationStatus
{
	public bool TerminatesCalculation => true;
}
