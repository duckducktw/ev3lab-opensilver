namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers.Preconditioners;

public interface IPreConditioner
{
	void Initialize(Matrix matrix);

	Vector Approximate(Vector rhs);

	void Approximate(Vector rhs, Vector lhs);
}
