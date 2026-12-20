using System;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
[CLSCompliant(false)]
public struct UInt32Descriptor : IOpComparison<uint>, IOpFormatInBase<uint>, IOpFormat<uint>, IOpNumeric<uint>, IOpBounded<uint>, IOpDigitPosition<uint>, IOpBitwise<uint>, IOpAddition<uint, uint>, IOpSubtraction<uint, uint>, IOpMultiplication<uint, uint>, IOpScalarMultiplication<uint>, IOpDivision<uint, uint>, IOpRatio<uint>, IOpPower<uint, double>, IDataTypeDescriptor<uint>, IOpConversion<uint, string>, IOpConversion<string, uint>, IOpLosslessConversion<uint, uint>, IOpConversion<uint, uint>, IOpLosslessConversion<uint, double>, IOpConversion<uint, double>, IOpConversion<double, uint>, IOpConversion<uint, float>, IOpConversion<float, uint>, IOpConversion<uint, int>, IOpConversion<int, uint>, IOpLosslessConversion<uint, ulong>, IOpConversion<uint, ulong>, IOpConversion<ulong, uint>
{
	private const NumberStyles NumberStyle = NumberStyles.Any;

	private const int UInt32BitCount = 32;

	private const uint UInt32AllBits = uint.MaxValue;

	public string RoundTripFormat => "g";

	public uint Zero => 0u;

	public uint One => 1u;

	public uint SmallestPositiveValue => 1u;

	public uint MaxValue => uint.MaxValue;

	public uint MinValue => 0u;

	public int BitCount => 32;

	public uint AllBits => uint.MaxValue;

	public double Base2 => 2.0;

	public double BaseE => Math.E;

	public double Base10 => 10.0;

	public override string ToString()
	{
		return "UInt32Descriptor";
	}

	public int Compare(uint left, uint right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(uint value)
	{
		return true;
	}

	public bool IsInfinite(uint value)
	{
		return false;
	}

	public string ToString(uint value, string format, IFormatProvider provider)
	{
		return value.ToString(format, provider);
	}

	public bool TryParse(string source, string format, IFormatProvider provider, out uint value)
	{
		return uint.TryParse(source, NumberStyles.Any, provider, out value);
	}

	public uint Parse(string source, string format, IFormatProvider provider)
	{
		return uint.Parse(source, NumberStyles.Any, provider);
	}

	public string ToString(uint value, int toBase, IFormatProvider formatProvider)
	{
		if (toBase != 10)
		{
			return Convert.ToString((int)value, toBase);
		}
		return value.ToString(formatProvider);
	}

	public bool TryParse(string input, int fromBase, IFormatProvider formatProvider, out uint result)
	{
		try
		{
			result = Parse(input, fromBase, formatProvider);
			return true;
		}
		catch
		{
			result = 0u;
			return false;
		}
	}

	public uint Parse(string input, int fromBase, IFormatProvider formatProvider)
	{
		return Convert.ToUInt32(input, fromBase);
	}

	public int GetLargestIntegralDigitPosition(uint value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition(value);
	}

	public int GetLargestFractionalDigitPosition(uint value)
	{
		return 0;
	}

	public uint ShiftLeft(uint value, int amount)
	{
		return value << amount;
	}

	public uint ShiftRight(uint value, int amount)
	{
		return value >> amount;
	}

	public uint Not(uint value)
	{
		return ~value;
	}

	public uint And(uint left, uint right)
	{
		return left & right;
	}

	public uint Or(uint left, uint right)
	{
		return left | right;
	}

	public uint Xor(uint left, uint right)
	{
		return left ^ right;
	}

	public uint Add(uint value, uint offset)
	{
		return value + offset;
	}

	public uint Subtract(uint value, uint offset)
	{
		return value - offset;
	}

	public uint Difference(uint left, uint right)
	{
		return left - right;
	}

	public uint Multiply(uint value, uint factor)
	{
		return value * factor;
	}

	public uint Multiply(uint value, double factor)
	{
		TryMultiply(value, factor, out var result);
		return result;
	}

	public ConversionResult TryMultiply(uint value, double factor, out uint result)
	{
		double num = (double)value * factor;
		ConversionResult conversionResult = TryConvert(num, out result);
		if (conversionResult == ConversionResult.LossOfPrecision)
		{
			TryConvert(Math.Round(num), out result);
		}
		return conversionResult;
	}

	public uint Divide(uint value, uint factor)
	{
		return value / factor;
	}

	public uint Remainder(uint value, uint factor)
	{
		return value % factor;
	}

	public double Ratio(uint value, uint operand)
	{
		return CommonDescriptorOperations.Ratio(value, operand);
	}

	public double Logarithm(double logBase, uint value)
	{
		return Math.Log(value, logBase);
	}

	public uint Power(double logBase, double power)
	{
		double value = Math.Pow(logBase, power);
		TryConvert(value, out var result);
		return result;
	}

	public ConversionResult TryConvert(uint value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out uint result)
	{
		if (!TryParse(value, null, null, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	uint IOpLosslessConversion<uint, uint>.Convert(uint value)
	{
		return value;
	}

	public ConversionResult TryConvert(uint value, out uint result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	double IOpLosslessConversion<uint, double>.Convert(uint value)
	{
		return value;
	}

	public ConversionResult TryConvert(uint value, out double result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(double value, out uint result)
	{
		if (value.IsSpecialValue())
		{
			result = 0u;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 4294967295.0)
		{
			result = uint.MaxValue;
			return (value != 4294967295.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= 0.0)
		{
			result = 0u;
			return (value != 0.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (uint)value;
		return ((double)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(uint value, out float result)
	{
		result = value;
		return (result != 4.2949673E+09f && (uint)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(float value, out uint result)
	{
		if (value.IsSpecialValue())
		{
			result = 0u;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 4.2949673E+09f)
		{
			result = uint.MaxValue;
			return (value != 4.2949673E+09f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= 0f)
		{
			result = 0u;
			return (value != 0f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (uint)value;
		return ((float)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(uint value, out int result)
	{
		if (value > int.MaxValue)
		{
			result = int.MaxValue;
			return ConversionResult.LossOfRange;
		}
		result = (int)value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(int value, out uint result)
	{
		if (value < 0)
		{
			result = 0u;
			return ConversionResult.LossOfRange;
		}
		result = (uint)value;
		return ConversionResult.Lossless;
	}

	ulong IOpLosslessConversion<uint, ulong>.Convert(uint value)
	{
		return value;
	}

	public ConversionResult TryConvert(uint value, out ulong result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(ulong value, out uint result)
	{
		if (value >= uint.MaxValue)
		{
			result = uint.MaxValue;
			return (value != uint.MaxValue) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value == 0)
		{
			result = 0u;
			return (value != 0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (uint)value;
		return ConversionResult.Lossless;
	}
}
