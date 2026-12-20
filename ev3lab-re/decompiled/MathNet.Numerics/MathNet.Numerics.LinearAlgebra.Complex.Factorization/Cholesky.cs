using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;

namespace MathNet.Numerics.LinearAlgebra.Complex.Factorization;

public abstract class Cholesky : Cholesky<System.Numerics.Complex>
{
	public override System.Numerics.Complex Determinant
	{
		get
		{
			System.Numerics.Complex one = System.Numerics.Complex.One;
			for (int i = 0; i < CholeskyFactor.RowCount; i++)
			{
				one *= CholeskyFactor[i, i] * CholeskyFactor[i, i];
			}
			return one;
		}
	}

	public override System.Numerics.Complex DeterminantLn
	{
		get
		{
			System.Numerics.Complex zero = System.Numerics.Complex.Zero;
			for (int i = 0; i < CholeskyFactor.RowCount; i++)
			{
				zero += 2.0 * CholeskyFactor[i, i].NaturalLogarithm();
			}
			return zero;
		}
	}
}
