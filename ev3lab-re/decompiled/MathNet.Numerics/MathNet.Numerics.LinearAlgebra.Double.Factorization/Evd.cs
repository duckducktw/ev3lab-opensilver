using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;

namespace MathNet.Numerics.LinearAlgebra.Double.Factorization;

public abstract class Evd : Evd<double>
{
	public override double Determinant
	{
		get
		{
			System.Numerics.Complex one = System.Numerics.Complex.One;
			for (int i = 0; i < VectorEv.Count; i++)
			{
				one *= VectorEv[i];
				if (VectorEv[i].AlmostEqual(System.Numerics.Complex.Zero))
				{
					return 0.0;
				}
			}
			return one.Magnitude;
		}
	}

	public override int Rank
	{
		get
		{
			int num = 0;
			for (int i = 0; i < VectorEv.Count; i++)
			{
				if (!VectorEv[i].AlmostEqual(System.Numerics.Complex.Zero))
				{
					num++;
				}
			}
			return num;
		}
	}

	public override bool IsFullRank
	{
		get
		{
			for (int i = 0; i < VectorEv.Count; i++)
			{
				if (VectorEv[i].AlmostEqual(System.Numerics.Complex.Zero))
				{
					return false;
				}
			}
			return true;
		}
	}
}
