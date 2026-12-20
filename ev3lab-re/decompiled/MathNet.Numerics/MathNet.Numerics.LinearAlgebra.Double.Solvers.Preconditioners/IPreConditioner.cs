namespace MathNet.Numerics.LinearAlgebra.Double.Solvers.Preconditioners;

public interface IPreConditioner
{
	void Initialize(Matrix matrix);

	Vector Approximate(Vector rhs);

	void Approximate(Vector rhs, Vector lhs);
}
