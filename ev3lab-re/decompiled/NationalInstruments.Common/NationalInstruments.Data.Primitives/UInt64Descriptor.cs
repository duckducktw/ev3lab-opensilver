using System;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
[CLSCompliant(false)]
public struct UInt64Descriptor : IOpComparison<ulong>, IOpFormatInBase<ulong>, IOpFormat<ulong>, IOpNumeric<ulong>, IOpBounded<ulong>, IOpDigitPosition<ulong>, IOpBitwise<ulong>, IOpAddition<ulong, ulong>, IOpSubtraction<ulong, ulong>, IOpMultiplication<ulong, ulong>, IOpScalarMultiplication<ulong>, IOpDivision<ulong, ulong>, IOpRatio<ulong>, IOpPower<ulong, double>, IDataTypeDescriptor<ulong>, IOpConversion<ulong, string>, IOpConversion<string, ulong>, IOpLosslessConversion<ulong, ulong>, IOpConversion<ulong, ulong>, IOpConversion<ulong, double>, IOpConversion<double, ulong>, IOpConversion<ulong, float>, IOpConversion<float, ulong>, IOpConversion<ulong, long>, IOpConversion<long, ulong>
{
	private const NumberStyles NumberStyle = NumberStyles.Any;

	private const int UInt64BitCount = 64;

	private const ulong UInt64AllBits = ulong.MaxValue;

	public string RoundTripFormat => "g";

	public ulong Zero => 0uL;

	public ulong One => 1uL;

	public ulong SmallestPositiveValue => 1uL;

	public ulong MaxValue => ulong.MaxValue;

	public ulong MinValue => 0uL;

	public int BitCount => 64;

	public ulong AllBits => ulong.MaxValue;

	public double Base2 => 2.0;

	public double BaseE => Math.E;

	public double Base10 => 10.0;

	public override string ToString()
	{
		return "UInt64Descriptor";
	}

	public int Compare(ulong left, ulong right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(ulong value)
	{
		return true;
	}

	public bool IsInfinite(ulong value)
	{
		return false;
	}

	public string ToString(ulong value, string format, IFormatProvider provider)
	{
		return value.ToString(format, provider);
	}

	public bool TryParse(string source, string format, IFormatProvider provider, out ulong value)
	{
		return ulong.TryParse(source, NumberStyles.Any, provider, out value);
	}

	public ulong Parse(string source, string format, IFormatProvider provider)
	{
		return ulong.Parse(source, NumberStyles.Any, provider);
	}

	public string ToString(ulong value, int toBase, IFormatProvider formatProvider)
	{
		if (toBase != 10)
		{
			return Convert.ToString((long)value, toBase);
		}
		return value.ToString(formatProvider);
	}

	public bool TryParse(string input, int fromBase, IFormatProvider formatProvider, out ulong result)
	{
		try
		{
			result = Parse(input, fromBase, formatProvider);
			return true;
		}
		catch
		{
			result = 0uL;
			return false;
		}
	}

	public ulong Parse(string input, int fromBase, IFormatProvider formatProvider)
	{
		return Convert.ToUInt64(input, fromBase);
	}

	public int GetLargestIntegralDigitPosition(ulong value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition(value);
	}

	public int GetLargestFractionalDigitPosition(ulong value)
	{
		return 0;
	}

	public ulong ShiftLeft(ulong value, int amount)
	{
		return value << amount;
	}

	public ulong ShiftRight(ulong value, int amount)
	{
		return value >> amount;
	}

	public ulong Not(ulong value)
	{
		return ~value;
	}

	public ulong And(ulong left, ulong right)
	{
		return left & right;
	}

	public ulong Or(ulong left, ulong right)
	{
		return left | right;
	}

	public ulong Xor(ulong left, ulong right)
	{
		return left ^ right;
	}

	public ulong Add(ulong value, ulong offset)
	{
		return value + offset;
	}

	public ulong Subtract(ulong value, ulong offset)
	{
		return value - offset;
	}

	public ulong Difference(ulong left, ulong right)
	{
		return left - right;
	}

	public ulong Multiply(ulong value, ulong factor)
	{
		return value * factor;
	}

	public ulong Multiply(ulong value, double factor)
	{
		TryMultiply(value, factor, out var result);
		return result;
	}

	public ConversionResult TryMultiply(ulong value, double factor, out ulong result)
	{
		double num = (double)value * factor;
		ConversionResult conversionResult = TryConvert(num, out result);
		if (conversionResult == ConversionResult.LossOfPrecision)
		{
			TryConvert(Math.Round(num), out result);
		}
		return conversionResult;
	}

	public ulong Divide(ulong value, ulong factor)
	{
		return value / factor;
	}

	public ulong Remainder(ulong value, ulong factor)
	{
		return value % factor;
	}

	public double Ratio(ulong value, ulong operand)
	{
		return CommonDescriptorOperations.Ratio(value, operand);
	}

	public double Logarithm(double logBase, ulong value)
	{
		return Math.Log(value, logBase);
	}

	public ulong Power(double logBase, double power)
	{
		double value = Math.Pow(logBase, power);
		TryConvert(value, out var result);
		return result;
	}

	public ConversionResult TryConvert(ulong value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out ulong result)
	{
		if (!TryParse(value, null, null, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	ulong IOpLosslessConversion<ulong, ulong>.Convert(ulong value)
	{
		return value;
	}

	public ConversionResult TryConvert(ulong value, out ulong result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(ulong value, out double result)
	{
		result = value;
		return (result != 1.8446744073709552E+19 && (ulong)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(double value, out ulong result)
	{
		if (value.IsSpecialValue())
		{
			result = 0uL;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 1.8446744073709552E+19)
		{
			result = ulong.MaxValue;
			return (value != 1.8446744073709552E+19) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= 0.0)
		{
			result = 0uL;
			return (value != 0.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (ulong)value;
		return ((double)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(ulong value, out float result)
	{
		result = value;
		return (result != 1.8446744E+19f && (ulong)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(float value, out ulong result)
	{
		if (value.IsSpecialValue())
		{
			result = 0uL;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 1.8446744E+19f)
		{
			result = ulong.MaxValue;
			return (value != 1.8446744E+19f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= 0f)
		{
			result = 0uL;
			return (value != 0f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (ulong)value;
		return ((float)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(ulong value, out long result)
	{
		if (value > long.MaxValue)
		{
			result = long.MaxValue;
			return ConversionResult.LossOfRange;
		}
		result = (long)value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(long value, out ulong result)
	{
		if (value < 0)
		{
			result = 0uL;
			return ConversionResult.LossOfRange;
		}
		result = (ulong)value;
		return ConversionResult.Lossless;
	}
}
