using System;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Factorization;

public abstract class GramSchmidt : GramSchmidt<MathNet.Numerics.Complex32>
{
	public override MathNet.Numerics.Complex32 Determinant
	{
		get
		{
			if (MatrixR.RowCount != MatrixR.ColumnCount)
			{
				throw new ArgumentException(Resources.ArgumentMatrixSquare);
			}
			MathNet.Numerics.Complex32 one = MathNet.Numerics.Complex32.One;
			for (int i = 0; i < MatrixR.ColumnCount; i++)
			{
				one *= MatrixR.At(i, i);
				if (MatrixR.At(i, i).Magnitude.AlmostEqual(0f))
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
				if (MatrixR.At(i, i).Magnitude.AlmostEqual(0f))
				{
					return false;
				}
			}
			return true;
		}
	}
}
