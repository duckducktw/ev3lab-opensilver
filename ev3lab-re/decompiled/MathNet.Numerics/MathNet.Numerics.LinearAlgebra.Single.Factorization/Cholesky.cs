using System;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;

namespace MathNet.Numerics.LinearAlgebra.Single.Factorization;

public abstract class Cholesky : Cholesky<float>
{
	public override float Determinant
	{
		get
		{
			float num = 1f;
			for (int i = 0; i < CholeskyFactor.RowCount; i++)
			{
				num *= CholeskyFactor[i, i] * CholeskyFactor[i, i];
			}
			return num;
		}
	}

	public override float DeterminantLn
	{
		get
		{
			float num = 0f;
			for (int i = 0; i < CholeskyFactor.RowCount; i++)
			{
				num += 2f * Convert.ToSingle(Math.Log(CholeskyFactor[i, i]));
			}
			return num;
		}
	}
}
