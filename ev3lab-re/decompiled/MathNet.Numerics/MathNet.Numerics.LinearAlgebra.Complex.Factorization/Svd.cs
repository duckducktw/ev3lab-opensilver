using System;
using System.Linq;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex.Factorization;

public abstract class Svd : Svd<System.Numerics.Complex>
{
	public override int Rank => Enumerable.Count(VectorS, (System.Numerics.Complex t) => !t.Magnitude.AlmostEqual(0.0));

	public override System.Numerics.Complex Norm2 => VectorS[0].Magnitude;

	public override System.Numerics.Complex ConditionNumber
	{
		get
		{
			int index = Math.Min(MatrixU.RowCount, MatrixVT.ColumnCount) - 1;
			return VectorS[0].Magnitude / VectorS[index].Magnitude;
		}
	}

	public override System.Numerics.Complex Determinant
	{
		get
		{
			if (MatrixU.RowCount != MatrixVT.ColumnCount)
			{
				throw new ArgumentException(Resources.ArgumentMatrixSquare);
			}
			System.Numerics.Complex one = System.Numerics.Complex.One;
			foreach (System.Numerics.Complex vector in VectorS)
			{
				one *= vector;
				if (vector.Magnitude.AlmostEqual(0.0))
				{
					return 0;
				}
			}
			return one.Magnitude;
		}
	}
}
