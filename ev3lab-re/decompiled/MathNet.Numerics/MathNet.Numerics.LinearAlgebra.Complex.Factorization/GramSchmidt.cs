using System;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex.Factorization;

public abstract class GramSchmidt : GramSchmidt<System.Numerics.Complex>
{
	public override System.Numerics.Complex Determinant
	{
		get
		{
			if (MatrixR.RowCount != MatrixR.ColumnCount)
			{
				throw new ArgumentException(Resources.ArgumentMatrixSquare);
			}
			System.Numerics.Complex one = System.Numerics.Complex.One;
			for (int i = 0; i < MatrixR.ColumnCount; i++)
			{
				one *= MatrixR.At(i, i);
				if (MatrixR.At(i, i).Magnitude.AlmostEqual(0.0))
				{
					return 0;
				}
			}
			return one.Magnitude;
		}
	}

	public override bool IsFullRank
	{
		get
		{
			for (int i = 0; i < MatrixR.ColumnCount; i++)
			{
				if (MatrixR.At(i, i).Magnitude.AlmostEqual(0.0))
				{
					return false;
				}
			}
			return true;
		}
	}
}
