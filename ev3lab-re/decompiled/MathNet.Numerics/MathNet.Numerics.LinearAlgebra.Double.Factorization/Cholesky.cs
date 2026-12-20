using System;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;

namespace MathNet.Numerics.LinearAlgebra.Double.Factorization;

public abstract class Cholesky : Cholesky<double>
{
	public override double Determinant
	{
		get
		{
			double num = 1.0;
			for (int i = 0; i < CholeskyFactor.RowCount; i++)
			{
				num *= CholeskyFactor[i, i] * CholeskyFactor[i, i];
			}
			return num;
		}
	}

	public override double DeterminantLn
	{
		get
		{
			double num = 0.0;
			for (int i = 0; i < CholeskyFactor.RowCount; i++)
			{
				num += 2.0 * Math.Log(CholeskyFactor[i, i]);
			}
			return num;
		}
	}
}
