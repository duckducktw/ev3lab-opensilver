using MathNet.Numerics.LinearAlgebra.Generic.Factorization;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Factorization;

public abstract class Cholesky : Cholesky<MathNet.Numerics.Complex32>
{
	public override MathNet.Numerics.Complex32 Determinant
	{
		get
		{
			MathNet.Numerics.Complex32 one = MathNet.Numerics.Complex32.One;
			for (int i = 0; i < CholeskyFactor.RowCount; i++)
			{
				one *= CholeskyFactor[i, i] * CholeskyFactor[i, i];
			}
			return one;
		}
	}

	public override MathNet.Numerics.Complex32 DeterminantLn
	{
		get
		{
			MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
			for (int i = 0; i < CholeskyFactor.RowCount; i++)
			{
				zero += 2f * CholeskyFactor[i, i].NaturalLogarithm();
			}
			return zero;
		}
	}
}
