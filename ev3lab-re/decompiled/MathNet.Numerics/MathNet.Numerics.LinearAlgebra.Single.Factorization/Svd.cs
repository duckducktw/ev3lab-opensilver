using System;
using System.Linq;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Single.Factorization;

public abstract class Svd : Svd<float>
{
	public override int Rank => Enumerable.Count(VectorS, (float t) => !Math.Abs(t).AlmostEqual(0f));

	public override float Norm2 => Math.Abs(VectorS[0]);

	public override float ConditionNumber
	{
		get
		{
			int index = Math.Min(MatrixU.RowCount, MatrixVT.ColumnCount) - 1;
			return Math.Abs(VectorS[0]) / Math.Abs(VectorS[index]);
		}
	}

	public override float Determinant
	{
		get
		{
			if (MatrixU.RowCount != MatrixVT.ColumnCount)
			{
				throw new ArgumentException(Resources.ArgumentMatrixSquare);
			}
			double num = 1.0;
			foreach (float vector in VectorS)
			{
				float num2 = vector;
				num *= (double)num2;
				if (Math.Abs(num2).AlmostEqual(0f))
				{
					return 0f;
				}
			}
			return Convert.ToSingle(Math.Abs(num));
		}
	}
}
