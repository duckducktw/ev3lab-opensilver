using System;

namespace MathNet.Numerics.Random;

public static class SystemRandomExtensions
{
	public static long NextInt64(this System.Random rnd)
	{
		byte[] array = new byte[8];
		rnd.NextBytes(array);
		long num = BitConverter.ToInt64(array, 0);
		num &= 0x7FFFFFFFFFFFFFFFL;
		if (num != long.MaxValue)
		{
			return num;
		}
		return NextInt64(rnd);
	}

	public static int NextFullRangeInt32(this System.Random rnd)
	{
		byte[] array = new byte[4];
		rnd.NextBytes(array);
		return BitConverter.ToInt32(array, 0);
	}

	public static long NextFullRangeInt64(this System.Random rnd)
	{
		byte[] array = new byte[8];
		rnd.NextBytes(array);
		return BitConverter.ToInt64(array, 0);
	}

	public static decimal NextDecimal(this System.Random rnd)
	{
		decimal num;
		do
		{
			num = new decimal(rnd.NextFullRangeInt32(), rnd.NextFullRangeInt32(), rnd.NextFullRangeInt32(), isNegative: false, 28);
		}
		while (num >= 1.0m);
		return num;
	}
}
