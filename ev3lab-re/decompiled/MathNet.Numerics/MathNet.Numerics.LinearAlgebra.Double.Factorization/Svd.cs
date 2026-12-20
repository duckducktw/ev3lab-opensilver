using System;
using System.Linq;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Double.Factorization;

public abstract class Svd : Svd<double>
{
	public override int Rank => Enumerable.Count(VectorS, (double t) => !Math.Abs(t).AlmostEqual(0.0));

	public override double Norm2 => Math.Abs(VectorS[0]);

	public override double ConditionNumber
	{
		get
		{
			int index = Math.Min(MatrixU.RowCount, MatrixVT.ColumnCount) - 1;
			return Math.Abs(VectorS[0]) / Math.Abs(VectorS[index]);
		}
	}

	public override double Determinant
	{
		get
		{
			if (MatrixU.RowCount != MatrixVT.ColumnCount)
			{
				throw new ArgumentException(Resources.ArgumentMatrixSquare);
			}
			double num = 1.0;
			foreach (double vector in VectorS)
			{
				double num2 = vector;
				num *= num2;
				if (Math.Abs(num2).AlmostEqual(0.0))
				{
					return 0.0;
				}
			}
			return Math.Abs(num);
		}
	}
}
