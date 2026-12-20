using System;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
[CLSCompliant(false)]
public struct SByteDescriptor : IOpComparison<sbyte>, IOpFormatInBase<sbyte>, IOpFormat<sbyte>, IOpNumeric<sbyte>, IOpBounded<sbyte>, IOpDigitPosition<sbyte>, IOpSigned<sbyte>, IOpBitwise<sbyte>, IOpAddition<sbyte, sbyte>, IOpSubtraction<sbyte, sbyte>, IOpMultiplication<sbyte, sbyte>, IOpScalarMultiplication<sbyte>, IOpDivision<sbyte, sbyte>, IOpRatio<sbyte>, IOpPower<sbyte, double>, IDataTypeDescriptor<sbyte>, IOpConversion<sbyte, string>, IOpConversion<string, sbyte>, IOpLosslessConversion<sbyte, sbyte>, IOpConversion<sbyte, sbyte>, IOpLosslessConversion<sbyte, double>, IOpConversion<sbyte, double>, IOpConversion<double, sbyte>, IOpLosslessConversion<sbyte, float>, IOpConversion<sbyte, float>, IOpConversion<float, sbyte>, IOpLosslessConversion<sbyte, short>, IOpConversion<sbyte, short>, IOpConversion<short, sbyte>, IOpLosslessConversion<sbyte, int>, IOpConversion<sbyte, int>, IOpConversion<int, sbyte>, IOpLosslessConversion<sbyte, long>, IOpConversion<sbyte, long>, IOpConversion<long, sbyte>
{
	private const NumberStyles NumberStyle = NumberStyles.Any;

	private const int SByteBitCount = 8;

	private const sbyte SByteAllBits = -1;

	public string RoundTripFormat => "g";

	public sbyte Zero => 0;

	public sbyte One => 1;

	public sbyte SmallestPositiveValue => 1;

	public sbyte MaxValue => sbyte.MaxValue;

	public sbyte MinValue => sbyte.MinValue;

	public sbyte NegativeOne => -1;

	public int BitCount => 8;

	public sbyte AllBits => -1;

	public double Base2 => 2.0;

	public double BaseE => Math.E;

	public double Base10 => 10.0;

	public override string ToString()
	{
		return "SByteDescriptor";
	}

	public int Compare(sbyte left, sbyte right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(sbyte value)
	{
		return true;
	}

	public bool IsInfinite(sbyte value)
	{
		return false;
	}

	public string ToString(sbyte value, string format, IFormatProvider provider)
	{
		return value.ToString(format, provider);
	}

	public bool TryParse(string source, string format, IFormatProvider provider, out sbyte value)
	{
		return sbyte.TryParse(source, NumberStyles.Any, provider, out value);
	}

	public sbyte Parse(string source, string format, IFormatProvider provider)
	{
		return sbyte.Parse(source, NumberStyles.Any, provider);
	}

	public string ToString(sbyte value, int toBase, IFormatProvider formatProvider)
	{
		if (toBase != 10)
		{
			return Convert.ToString((byte)value, toBase);
		}
		return value.ToString(formatProvider);
	}

	public bool TryParse(string input, int fromBase, IFormatProvider formatProvider, out sbyte result)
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

	public sbyte Parse(string input, int fromBase, IFormatProvider formatProvider)
	{
		return Convert.ToSByte(input, fromBase);
	}

	public int GetLargestIntegralDigitPosition(sbyte value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition(value);
	}

	public int GetLargestFractionalDigitPosition(sbyte value)
	{
		return 0;
	}

	public sbyte Negate(sbyte value)
	{
		return (sbyte)(-value);
	}

	public int Sign(sbyte value)
	{
		return Math.Sign(value);
	}

	public sbyte AbsoluteValue(sbyte value)
	{
		return Math.Abs(value);
	}

	public sbyte ShiftLeft(sbyte value, int amount)
	{
		return (sbyte)(value << amount);
	}

	public sbyte ShiftRight(sbyte value, int amount)
	{
		return (sbyte)(value >> amount);
	}

	public sbyte Not(sbyte value)
	{
		return (sbyte)(~value);
	}

	public sbyte And(sbyte left, sbyte right)
	{
		return (sbyte)(left & right);
	}

	public sbyte Or(sbyte left, sbyte right)
	{
		return (sbyte)(left | right);
	}

	public sbyte Xor(sbyte left, sbyte right)
	{
		return (sbyte)(left ^ right);
	}

	public sbyte Add(sbyte value, sbyte offset)
	{
		return (sbyte)(value + offset);
	}

	public sbyte Subtract(sbyte value, sbyte offset)
	{
		return (sbyte)(value - offset);
	}

	public sbyte Difference(sbyte left, sbyte right)
	{
		return (sbyte)(left - right);
	}

	public sbyte Multiply(sbyte value, sbyte factor)
	{
		return (sbyte)(value * factor);
	}

	public sbyte Multiply(sbyte value, double factor)
	{
		TryMultiply(value, factor, out var result);
		return result;
	}

	public ConversionResult TryMultiply(sbyte value, double factor, out sbyte result)
	{
		double num = (double)value * factor;
		ConversionResult conversionResult = TryConvert(num, out result);
		if (conversionResult == ConversionResult.LossOfPrecision)
		{
			TryConvert(Math.Round(num), out result);
		}
		return conversionResult;
	}

	public sbyte Divide(sbyte value, sbyte factor)
	{
		return (sbyte)(value / factor);
	}

	public sbyte Remainder(sbyte value, sbyte factor)
	{
		return (sbyte)(value % factor);
	}

	public double Ratio(sbyte value, sbyte operand)
	{
		return CommonDescriptorOperations.Ratio(value, operand);
	}

	public double Logarithm(double logBase, sbyte value)
	{
		return Math.Log(value, logBase);
	}

	public sbyte Power(double logBase, double power)
	{
		double value = Math.Pow(logBase, power);
		TryConvert(value, out var result);
		return result;
	}

	public ConversionResult TryConvert(sbyte value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out sbyte result)
	{
		if (!TryParse(value, null, null, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	sbyte IOpLosslessConversion<sbyte, sbyte>.Convert(sbyte value)
	{
		return value;
	}

	public ConversionResult TryConvert(sbyte value, out sbyte result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	double IOpLosslessConversion<sbyte, double>.Convert(sbyte value)
	{
		return value;
	}

	public ConversionResult TryConvert(sbyte value, out double result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(double value, out sbyte result)
	{
		if (value.IsSpecialValue())
		{
			result = 0;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 127.0)
		{
			result = sbyte.MaxValue;
			return (value != 127.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -128.0)
		{
			result = sbyte.MinValue;
			return (value != -128.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (sbyte)value;
		return ((double)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	float IOpLosslessConversion<sbyte, float>.Convert(sbyte value)
	{
		return value;
	}

	public ConversionResult TryConvert(sbyte value, out float result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(float value, out sbyte result)
	{
		if (value.IsSpecialValue())
		{
			result = 0;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 127f)
		{
			result = sbyte.MaxValue;
			return (value != 127f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -128f)
		{
			result = sbyte.MinValue;
			return (value != -128f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (sbyte)value;
		return ((float)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	short IOpLosslessConversion<sbyte, short>.Convert(sbyte value)
	{
		return value;
	}

	public ConversionResult TryConvert(sbyte value, out short result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(short value, out sbyte result)
	{
		if (value >= 127)
		{
			result = sbyte.MaxValue;
			return (value != 127) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -128)
		{
			result = sbyte.MinValue;
			return (value != -128) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (sbyte)value;
		return ConversionResult.Lossless;
	}

	int IOpLosslessConversion<sbyte, int>.Convert(sbyte value)
	{
		return value;
	}

	public ConversionResult TryConvert(sbyte value, out int result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(int value, out sbyte result)
	{
		if (value >= 127)
		{
			result = sbyte.MaxValue;
			return (value != 127) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -128)
		{
			result = sbyte.MinValue;
			return (value != -128) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (sbyte)value;
		return ConversionResult.Lossless;
	}

	long IOpLosslessConversion<sbyte, long>.Convert(sbyte value)
	{
		return value;
	}

	public ConversionResult TryConvert(sbyte value, out long result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(long value, out sbyte result)
	{
		if (value >= 127)
		{
			result = sbyte.MaxValue;
			return (value != 127) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -128)
		{
			result = sbyte.MinValue;
			return (value != -128) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (sbyte)value;
		return ConversionResult.Lossless;
	}
}
