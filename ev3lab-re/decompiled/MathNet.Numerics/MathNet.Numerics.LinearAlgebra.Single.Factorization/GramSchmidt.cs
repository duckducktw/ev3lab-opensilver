using System;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Single.Factorization;

public abstract class GramSchmidt : GramSchmidt<float>
{
	public override float Determinant
	{
		get
		{
			if (MatrixR.RowCount != MatrixR.ColumnCount)
			{
				throw new ArgumentException(Resources.ArgumentMatrixSquare);
			}
			double num = 1.0;
			for (int i = 0; i < MatrixR.ColumnCount; i++)
			{
				num *= (double)MatrixR.At(i, i);
				if (Math.Abs(MatrixR.At(i, i)).AlmostEqual(0f))
				{
					return 0f;
				}
			}
			return Convert.ToSingle(Math.Abs(num));
		}
	}

	public override bool IsFullRank
	{
		get
		{
			for (int i = 0; i < MatrixR.ColumnCount; i++)
			{
				if (Math.Abs(MatrixR.At(i, i)).AlmostEqual(0f))
				{
					return false;
				}
			}
			return true;
		}
	}
}
