using System;
using System.Linq;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Factorization;

public abstract class Svd : Svd<MathNet.Numerics.Complex32>
{
	public override int Rank => Enumerable.Count(VectorS, (MathNet.Numerics.Complex32 t) => !t.Magnitude.AlmostEqual(0f));

	public override MathNet.Numerics.Complex32 Norm2 => VectorS[0].Magnitude;

	public override MathNet.Numerics.Complex32 ConditionNumber
	{
		get
		{
			int index = Math.Min(MatrixU.RowCount, MatrixVT.ColumnCount) - 1;
			return VectorS[0].Magnitude / VectorS[index].Magnitude;
		}
	}

	public override MathNet.Numerics.Complex32 Determinant
	{
		get
		{
			if (MatrixU.RowCount != MatrixVT.ColumnCount)
			{
				throw new ArgumentException(Resources.ArgumentMatrixSquare);
			}
			MathNet.Numerics.Complex32 one = MathNet.Numerics.Complex32.One;
			foreach (MathNet.Numerics.Complex32 vector in VectorS)
			{
				one *= vector;
				if (vector.Magnitude.AlmostEqual(0f))
				{
					return 0;
				}
			}
			return one.Magnitude;
		}
	}
}
