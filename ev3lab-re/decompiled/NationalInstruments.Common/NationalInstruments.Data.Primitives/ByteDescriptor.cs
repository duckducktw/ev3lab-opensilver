using System;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct ByteDescriptor : IOpComparison<byte>, IOpFormatInBase<byte>, IOpFormat<byte>, IOpNumeric<byte>, IOpBounded<byte>, IOpDigitPosition<byte>, IOpBitwise<byte>, IOpAddition<byte, byte>, IOpSubtraction<byte, byte>, IOpMultiplication<byte, byte>, IOpScalarMultiplication<byte>, IOpDivision<byte, byte>, IOpRatio<byte>, IOpPower<byte, double>, IDataTypeDescriptor<byte>, IOpConversion<byte, string>, IOpConversion<string, byte>, IOpLosslessConversion<byte, byte>, IOpConversion<byte, byte>, IOpLosslessConversion<byte, double>, IOpConversion<byte, double>, IOpConversion<double, byte>, IOpLosslessConversion<byte, float>, IOpConversion<byte, float>, IOpConversion<float, byte>, IOpConversion<byte, sbyte>, IOpConversion<sbyte, byte>, IOpLosslessConversion<byte, ushort>, IOpConversion<byte, ushort>, IOpConversion<ushort, byte>, IOpLosslessConversion<byte, uint>, IOpConversion<byte, uint>, IOpConversion<uint, byte>, IOpLosslessConversion<byte, ulong>, IOpConversion<byte, ulong>, IOpConversion<ulong, byte>
{
	private const NumberStyles NumberStyle = NumberStyles.Any;

	private const int ByteBitCount = 8;

	private const byte ByteAllBits = byte.MaxValue;

	public string RoundTripFormat => "g";

	public byte Zero => 0;

	public byte One => 1;

	public byte SmallestPositiveValue => 1;

	public byte MaxValue => byte.MaxValue;

	public byte MinValue => 0;

	public int BitCount => 8;

	public byte AllBits => byte.MaxValue;

	public double Base2 => 2.0;

	public double BaseE => Math.E;

	public double Base10 => 10.0;

	public override string ToString()
	{
		return "ByteDescriptor";
	}

	public int Compare(byte left, byte right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(byte value)
	{
		return true;
	}

	public bool IsInfinite(byte value)
	{
		return false;
	}

	public string ToString(byte value, string format, IFormatProvider provider)
	{
		return value.ToString(format, provider);
	}

	public bool TryParse(string source, string format, IFormatProvider provider, out byte value)
	{
		return byte.TryParse(source, NumberStyles.Any, provider, out value);
	}

	public byte Parse(string source, string format, IFormatProvider provider)
	{
		return byte.Parse(source, NumberStyles.Any, provider);
	}

	public string ToString(byte value, int toBase, IFormatProvider formatProvider)
	{
		if (toBase != 10)
		{
			return Convert.ToString(value, toBase);
		}
		return value.ToString(formatProvider);
	}

	public bool TryParse(string input, int fromBase, IFormatProvider formatProvider, out byte result)
	{
		try
		{
			result = Parse(input, fromBase, formatProvider);
			return true;
		}
		catch
		{
			result = 0;
			return false;
		}
	}

	public byte Parse(string input, int fromBase, IFormatProvider formatProvider)
	{
		return Convert.ToByte(input, fromBase);
	}

	public int GetLargestIntegralDigitPosition(byte value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition((int)value);
	}

	public int GetLargestFractionalDigitPosition(byte value)
	{
		return 0;
	}

	public byte ShiftLeft(byte value, int amount)
	{
		return (byte)(value << amount);
	}

	public byte ShiftRight(byte value, int amount)
	{
		return (byte)(value >> amount);
	}

	public byte Not(byte value)
	{
		return (byte)(~value);
	}

	public byte And(byte left, byte right)
	{
		return (byte)(left & right);
	}

	public byte Or(byte left, byte right)
	{
		return (byte)(left | right);
	}

	public byte Xor(byte left, byte right)
	{
		return (byte)(left ^ right);
	}

	public byte Add(byte value, byte offset)
	{
		return (byte)(value + offset);
	}

	public byte Subtract(byte value, byte offset)
	{
		return (byte)(value - offset);
	}

	public byte Difference(byte left, byte right)
	{
		return (byte)(left - right);
	}

	public byte Multiply(byte value, byte factor)
	{
		return (byte)(value * factor);
	}

	public byte Multiply(byte value, double factor)
	{
		TryMultiply(value, factor, out var result);
		return result;
	}

	public ConversionResult TryMultiply(byte value, double factor, out byte result)
	{
		double num = (double)(int)value * factor;
		ConversionResult conversionResult = TryConvert(num, out result);
		if (conversionResult == ConversionResult.LossOfPrecision)
		{
			TryConvert(Math.Round(num), out result);
		}
		return conversionResult;
	}

	public byte Divide(byte value, byte factor)
	{
		return (byte)(value / factor);
	}

	public byte Remainder(byte value, byte factor)
	{
		return (byte)(value % factor);
	}

	public double Ratio(byte value, byte operand)
	{
		return CommonDescriptorOperations.Ratio((int)value, (int)operand);
	}

	public double Logarithm(double logBase, byte value)
	{
		return Math.Log((int)value, logBase);
	}

	public byte Power(double logBase, double power)
	{
		double value = Math.Pow(logBase, power);
		TryConvert(value, out var result);
		return result;
	}

	public ConversionResult TryConvert(byte value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out byte result)
	{
		if (!TryParse(value, null, null, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	byte IOpLosslessConversion<byte, byte>.Convert(byte value)
	{
		return value;
	}

	public ConversionResult TryConvert(byte value, out byte result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	double IOpLosslessConversion<byte, double>.Convert(byte value)
	{
		return (int)value;
	}

	public ConversionResult TryConvert(byte value, out double result)
	{
		result = (int)value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(double value, out byte result)
	{
		if (value.IsSpecialValue())
		{
			result = 0;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 255.0)
		{
			result = byte.MaxValue;
			return (value != 255.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= 0.0)
		{
			result = 0;
			return (value != 0.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (byte)value;
		return ((double)(int)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	float IOpLosslessConversion<byte, float>.Convert(byte value)
	{
		return (int)value;
	}

	public ConversionResult TryConvert(byte value, out float result)
	{
		result = (int)value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(float value, out byte result)
	{
		if (value.IsSpecialValue())
		{
			result = 0;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 255f)
		{
			result = byte.MaxValue;
			return (value != 255f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= 0f)
		{
			result = 0;
			return (value != 0f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (byte)value;
		return ((float)(int)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	[CLSCompliant(false)]
	public ConversionResult TryConvert(byte value, out sbyte result)
	{
		if (value > 127)
		{
			result = sbyte.MaxValue;
			return ConversionResult.LossOfRange;
		}
		result = (sbyte)value;
		return ConversionResult.Lossless;
	}

	[CLSCompliant(false)]
	public ConversionResult TryConvert(sbyte value, out byte result)
	{
		if (value < 0)
		{
			result = 0;
			return ConversionResult.LossOfRange;
		}
		result = (byte)value;
		return ConversionResult.Lossless;
	}

	ushort IOpLosslessConversion<byte, ushort>.Convert(byte value)
	{
		return value;
	}

	[CLSCompliant(false)]
	public ConversionResult TryConvert(byte value, out ushort result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	[CLSCompliant(false)]
	public ConversionResult TryConvert(ushort value, out byte result)
	{
		if (value >= 255)
		{
			result = byte.MaxValue;
			return (value != 255) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= 0)
		{
			result = 0;
			return (value != 0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (byte)value;
		return ConversionResult.Lossless;
	}

	uint IOpLosslessConversion<byte, uint>.Convert(byte value)
	{
		return value;
	}

	[CLSCompliant(false)]
	public ConversionResult TryConvert(byte value, out uint result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	[CLSCompliant(false)]
	public ConversionResult TryConvert(uint value, out byte result)
	{
		if (value >= 255)
		{
			result = byte.MaxValue;
			return (value != 255) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value == 0)
		{
			result = 0;
			return (value != 0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (byte)value;
		return ConversionResult.Lossless;
	}

	ulong IOpLosslessConversion<byte, ulong>.Convert(byte value)
	{
		return value;
	}

	[CLSCompliant(false)]
	public ConversionResult TryConvert(byte value, out ulong result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	[CLSCompliant(false)]
	public ConversionResult TryConvert(ulong value, out byte result)
	{
		if (value >= 255)
		{
			result = byte.MaxValue;
			return (value != 255) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value == 0)
		{
			result = 0;
			return (value != 0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (byte)value;
		return ConversionResult.Lossless;
	}
}
