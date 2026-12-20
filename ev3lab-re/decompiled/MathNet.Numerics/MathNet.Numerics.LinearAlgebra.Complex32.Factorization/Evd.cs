using System;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Generic.Factorization;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Factorization;

public abstract class Evd : Evd<MathNet.Numerics.Complex32>
{
	public override MathNet.Numerics.Complex32 Determinant
	{
		get
		{
			System.Numerics.Complex one = System.Numerics.Complex.One;
			for (int i = 0; i < VectorEv.Count; i++)
			{
				one *= VectorEv[i];
				if (((MathNet.Numerics.Complex32)VectorEv[i]).AlmostEqual(MathNet.Numerics.Complex32.Zero))
				{
					return 0;
				}
			}
			return new MathNet.Numerics.Complex32(Convert.ToSingle(one.Magnitude), 0f);
		}
	}

	public override int Rank
	{
		get
		{
			int num = 0;
			for (int i = 0; i < VectorEv.Count; i++)
			{
				if (!((MathNet.Numerics.Complex32)VectorEv[i]).AlmostEqual(MathNet.Numerics.Complex32.Zero))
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
