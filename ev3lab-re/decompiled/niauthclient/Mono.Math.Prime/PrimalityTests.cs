using System;

namespace Mono.Math.Prime;

public sealed class PrimalityTests
{
	private PrimalityTests()
	{
	}

	private static int GetSPPRounds(BigInteger bi, ConfidenceFactor confidence)
	{
		int num = bi.BitCount();
		int num2;
		if (num <= 100)
		{
			num2 = 27;
		}
		else if (num <= 150)
		{
			num2 = 18;
		}
		else if (num <= 200)
		{
			num2 = 15;
		}
		else if (num <= 250)
		{
			num2 = 12;
		}
		else if (num <= 300)
		{
			num2 = 9;
		}
		else if (num <= 350)
		{
			num2 = 8;
		}
		else if (num <= 400)
		{
			num2 = 7;
		}
		else if (num <= 500)
		{
			num2 = 6;
		}
		else if (num <= 600)
		{
			num2 = 5;
		}
		else if (num <= 800)
		{
			num2 = 4;
		}
		else
		{
			num2 = ((num > 1250) ? 2 : 3);
		}
		switch (confidence)
		{
		case ConfidenceFactor.ExtraLow:
			num2 >>= 2;
			return (num2 == 0) ? 1 : num2;
		case ConfidenceFactor.Low:
			num2 >>= 1;
			return (num2 == 0) ? 1 : num2;
		case ConfidenceFactor.Medium:
			return num2;
		case ConfidenceFactor.High:
			return num2 << 1;
		case ConfidenceFactor.ExtraHigh:
			return num2 << 2;
		case ConfidenceFactor.Provable:
			throw new Exception("The Rabin-Miller test can not be executed in a way such that its results are provable");
		default:
			throw new ArgumentOutOfRangeException("confidence");
		}
	}

	public static bool RabinMillerTest(BigInteger bi, ConfidenceFactor confidence)
	{
		int sPPRounds = GetSPPRounds(bi, confidence);
		BigInteger bigInteger = bi - 1;
		int num = bigInteger.LowestSetBit();
		BigInteger exp = bigInteger >> num;
		int bits = bi.BitCount();
		BigInteger bigInteger2 = null;
		BigInteger.ModulusRing modulusRing = new BigInteger.ModulusRing(bi);
		BigInteger bigInteger3 = modulusRing.Pow(2u, exp);
		if (bigInteger3 != 1u)
		{
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				if (bigInteger3 == bigInteger)
				{
					flag = true;
					break;
				}
				bigInteger3 = bigInteger3 * bigInteger3 % bi;
			}
			if (!flag)
			{
				return false;
			}
		}
		for (int j = 1; j < sPPRounds; j++)
		{
			do
			{
				bool flag2 = true;
				bigInteger2 = BigInteger.GenerateRandom(bits);
			}
			while (!(bigInteger2 > 2) || !(bigInteger2 < bi));
			if (bigInteger2.GCD(bi) != 1u)
			{
				return false;
			}
			bigInteger3 = modulusRing.Pow(bigInteger2, exp);
			if (bigInteger3 == 1u)
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				if (bigInteger3 == bigInteger)
				{
					flag = true;
					break;
				}
				bigInteger3 = bigInteger3 * bigInteger3 % bi;
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public static bool SmallPrimeSppTest(BigInteger bi, ConfidenceFactor confidence)
	{
		int sPPRounds = GetSPPRounds(bi, confidence);
		BigInteger bigInteger = bi - 1;
		int num = bigInteger.LowestSetBit();
		BigInteger exp = bigInteger >> num;
		BigInteger.ModulusRing modulusRing = new BigInteger.ModulusRing(bi);
		for (int i = 0; i < sPPRounds; i++)
		{
			BigInteger bigInteger2 = modulusRing.Pow(BigInteger.smallPrimes[i], exp);
			if (bigInteger2 == 1u)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < num; j++)
			{
				if (bigInteger2 == bigInteger)
				{
					flag = true;
					break;
				}
				bigInteger2 = bigInteger2 * bigInteger2 % bi;
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}
}
