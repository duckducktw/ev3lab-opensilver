using System;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
[CLSCompliant(false)]
public struct UInt16Descriptor : IOpComparison<ushort>, IOpFormatInBase<ushort>, IOpFormat<ushort>, IOpNumeric<ushort>, IOpBounded<ushort>, IOpDigitPosition<ushort>, IOpBitwise<ushort>, IOpAddition<ushort, ushort>, IOpSubtraction<ushort, ushort>, IOpMultiplication<ushort, ushort>, IOpScalarMultiplication<ushort>, IOpDivision<ushort, ushort>, IOpRatio<ushort>, IOpPower<ushort, double>, IDataTypeDescriptor<ushort>, IOpConversion<ushort, string>, IOpConversion<string, ushort>, IOpLosslessConversion<ushort, ushort>, IOpConversion<ushort, ushort>, IOpLosslessConversion<ushort, double>, IOpConversion<ushort, double>, IOpConversion<double, ushort>, IOpLosslessConversion<ushort, float>, IOpConversion<ushort, float>, IOpConversion<float, ushort>, IOpConversion<ushort, short>, IOpConversion<short, ushort>, IOpLosslessConversion<ushort, uint>, IOpConversion<ushort, uint>, IOpConversion<uint, ushort>, IOpLosslessConversion<ushort, ulong>, IOpConversion<ushort, ulong>, IOpConversion<ulong, ushort>
{
	private const NumberStyles NumberStyle = NumberStyles.Any;

	private const int UInt16BitCount = 16;

	private const ushort UInt16AllBits = ushort.MaxValue;

	public string RoundTripFormat => "g";

	public ushort Zero => 0;

	public ushort One => 1;

	public ushort SmallestPositiveValue => 1;

	public ushort MaxValue => ushort.MaxValue;

	public ushort MinValue => 0;

	public int BitCount => 16;

	public ushort AllBits => ushort.MaxValue;

	public double Base2 => 2.0;

	public double BaseE => Math.E;

	public double Base10 => 10.0;

	public override string ToString()
	{
		return "UInt16Descriptor";
	}

	public int Compare(ushort left, ushort right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(ushort value)
	{
		return true;
	}

	public bool IsInfinite(ushort value)
	{
		return false;
	}

	public string ToString(ushort value, string format, IFormatProvider provider)
	{
		return value.ToString(format, provider);
	}

	public bool TryParse(string source, string format, IFormatProvider provider, out ushort value)
	{
		return ushort.TryParse(source, NumberStyles.Any, provider, out value);
	}

	public ushort Parse(string source, string format, IFormatProvider provider)
	{
		return ushort.Parse(source, NumberStyles.Any, provider);
	}

	public string ToString(ushort value, int toBase, IFormatProvider formatProvider)
	{
		if (toBase != 10)
		{
			return Convert.ToString((short)value, toBase);
		}
		return value.ToString(formatProvider);
	}

	public bool TryParse(string input, int fromBase, IFormatProvider formatProvider, out ushort result)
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

	public ushort Parse(string input, int fromBase, IFormatProvider formatProvider)
	{
		return Convert.ToUInt16(input, fromBase);
	}

	public int GetLargestIntegralDigitPosition(ushort value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition((int)value);
	}

	public int GetLargestFractionalDigitPosition(ushort value)
	{
		return 0;
	}

	public ushort ShiftLeft(ushort value, int amount)
	{
		return (ushort)(value << amount);
	}

	public ushort ShiftRight(ushort value, int amount)
	{
		return (ushort)(value >> amount);
	}

	public ushort Not(ushort value)
	{
		return (ushort)(~value);
	}

	public ushort And(ushort left, ushort right)
	{
		return (ushort)(left & right);
	}

	public ushort Or(ushort left, ushort right)
	{
		return (ushort)(left | right);
	}

	public ushort Xor(ushort left, ushort right)
	{
		return (ushort)(left ^ right);
	}

	public ushort Add(ushort value, ushort offset)
	{
		return (ushort)(value + offset);
	}

	public ushort Subtract(ushort value, ushort offset)
	{
		return (ushort)(value - offset);
	}

	public ushort Difference(ushort left, ushort right)
	{
		return (ushort)(left - right);
	}

	public ushort Multiply(ushort value, ushort factor)
	{
		return (ushort)(value * factor);
	}

	public ushort Multiply(ushort value, double factor)
	{
		TryMultiply(value, factor, out var result);
		return result;
	}

	public ConversionResult TryMultiply(ushort value, double factor, out ushort result)
	{
		double num = (double)(int)value * factor;
		ConversionResult conversionResult = TryConvert(num, out result);
		if (conversionResult == ConversionResult.LossOfPrecision)
		{
			TryConvert(Math.Round(num), out result);
		}
		return conversionResult;
	}

	public ushort Divide(ushort value, ushort factor)
	{
		return (ushort)(value / factor);
	}

	public ushort Remainder(ushort value, ushort factor)
	{
		return (ushort)(value % factor);
	}

	public double Ratio(ushort value, ushort operand)
	{
		return CommonDescriptorOperations.Ratio((int)value, (int)operand);
	}

	public double Logarithm(double logBase, ushort value)
	{
		return Math.Log((int)value, logBase);
	}

	public ushort Power(double logBase, double power)
	{
		double value = Math.Pow(logBase, power);
		TryConvert(value, out var result);
		return result;
	}

	public ConversionResult TryConvert(ushort value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out ushort result)
	{
		if (!TryParse(value, null, null, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	ushort IOpLosslessConversion<ushort, ushort>.Convert(ushort value)
	{
		return value;
	}

	public ConversionResult TryConvert(ushort value, out ushort result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	double IOpLosslessConversion<ushort, double>.Convert(ushort value)
	{
		return (int)value;
	}

	public ConversionResult TryConvert(ushort value, out double result)
	{
		result = (int)value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(double value, out ushort result)
	{
		if (value.IsSpecialValue())
		{
			result = 0;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 65535.0)
		{
			result = ushort.MaxValue;
			return (value != 65535.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= 0.0)
		{
			result = 0;
			return (value != 0.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (ushort)value;
		return ((double)(int)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	float IOpLosslessConversion<ushort, float>.Convert(ushort value)
	{
		return (int)value;
	}

	public ConversionResult TryConvert(ushort value, out float result)
	{
		result = (int)value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(float value, out ushort result)
	{
		if (value.IsSpecialValue())
		{
			result = 0;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 65535f)
		{
			result = ushort.MaxValue;
			return (value != 65535f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= 0f)
		{
			result = 0;
			return (value != 0f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (ushort)value;
		return ((float)(int)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(ushort value, out short result)
	{
		if (value > 32767)
		{
			result = short.MaxValue;
			return ConversionResult.LossOfRange;
		}
		result = (short)value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(short value, out ushort result)
	{
		if (value < 0)
		{
			result = 0;
			return ConversionResult.LossOfRange;
		}
		result = (ushort)value;
		return ConversionResult.Lossless;
	}

	uint IOpLosslessConversion<ushort, uint>.Convert(ushort value)
	{
		return value;
	}

	public ConversionResult TryConvert(ushort value, out uint result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(uint value, out ushort result)
	{
		if (value >= 65535)
		{
			result = ushort.MaxValue;
			return (value != 65535) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value == 0)
		{
			result = 0;
			return (value != 0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (ushort)value;
		return ConversionResult.Lossless;
	}

	ulong IOpLosslessConversion<ushort, ulong>.Convert(ushort value)
	{
		return value;
	}

	public ConversionResult TryConvert(ushort value, out ulong result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(ulong value, out ushort result)
	{
		if (value >= 65535)
		{
			result = ushort.MaxValue;
			return (value != 65535) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value == 0)
		{
			result = 0;
			return (value != 0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (ushort)value;
		return ConversionResult.Lossless;
	}
}
