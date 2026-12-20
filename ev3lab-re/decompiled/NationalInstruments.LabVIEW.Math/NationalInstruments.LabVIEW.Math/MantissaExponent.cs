using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Math;

public static class MantissaExponent
{
	[SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "1#", Justification = "TODO")]
	public static double FromDouble(double input, ref double exponent)
	{
		long num = BitConverter.ToInt64(BitConverter.GetBytes(input), 0);
		int num2 = (int)((num >> 52) & 0x7FF);
		double result;
		if (num2 == 0)
		{
			if ((num & 0xFFFFFFFFFFFFFL) != 0)
			{
				bool flag = num < 0;
				while ((num & 0x10000000000000L) == 0)
				{
					num <<= 1;
					num2--;
				}
				num &= -4611686018427387905L;
				num |= 0x3FF0000000000000L;
				num = ((!flag) ? (num & 0x7FFFFFFFFFFFFFFFL) : (num | long.MinValue));
				result = BitConverter.ToDouble(BitConverter.GetBytes(num), 0);
				exponent = num2 + 1 - 1023;
			}
			else
			{
				result = input;
				exponent = 0.0;
			}
		}
		else if ((long)num2 == 2047)
		{
			exponent = (double.IsNegativeInfinity(input) ? double.PositiveInfinity : input);
			result = input;
		}
		else
		{
			exponent = num2 - 1023;
			num &= -4611686018427387905L;
			num |= 0x3FF0000000000000L;
			result = BitConverter.ToDouble(BitConverter.GetBytes(num), 0);
		}
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "1#", Justification = "TODO")]
	public static float FromSingle(float input, ref float exponent)
	{
		int num = BitConverter.ToInt32(BitConverter.GetBytes(input), 0);
		int num2 = (num >> 23) & 0xFF;
		float result;
		switch (num2)
		{
		case 0:
			if ((num & 0x7FFFFF) != 0)
			{
				bool flag = num < 0;
				while ((num & 0x800000) == 0)
				{
					num <<= 1;
					num2--;
				}
				num &= -1073741825;
				num |= 0x3F800000;
				num = ((!flag) ? (num & 0x7FFFFFFF) : (num | int.MinValue));
				result = BitConverter.ToSingle(BitConverter.GetBytes(num), 0);
				exponent = num2 + 1 - 127;
			}
			else
			{
				result = input;
				exponent = 0f;
			}
			break;
		case 255:
			exponent = (float.IsNegativeInfinity(input) ? float.PositiveInfinity : input);
			result = input;
			break;
		default:
			exponent = num2 - 127;
			num &= -1073741825;
			num |= 0x3F800000;
			result = BitConverter.ToSingle(BitConverter.GetBytes(num), 0);
			break;
		}
		return result;
	}
}
