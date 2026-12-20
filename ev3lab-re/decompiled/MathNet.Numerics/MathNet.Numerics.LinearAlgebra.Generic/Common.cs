using System;
using System.Numerics;

namespace MathNet.Numerics.LinearAlgebra.Generic;

internal static class Common
{
	public static float Max(float a, float b)
	{
		return Math.Max(a, b);
	}

	public static T SetOne<T>()
	{
		if ((object)typeof(T) == typeof(System.Numerics.Complex))
		{
			return (T)(object)System.Numerics.Complex.One;
		}
		if ((object)typeof(T) == typeof(MathNet.Numerics.Complex32))
		{
			return (T)(object)MathNet.Numerics.Complex32.One;
		}
		if ((object)typeof(T) == typeof(double))
		{
			return (T)(object)1.0;
		}
		if ((object)typeof(T) == typeof(float))
		{
			return (T)(object)1f;
		}
		throw new NotSupportedException();
	}
}
