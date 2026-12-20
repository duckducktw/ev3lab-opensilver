using System;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct Int16Descriptor : IOpComparison<short>, IOpFormatInBase<short>, IOpFormat<short>, IOpNumeric<short>, IOpBounded<short>, IOpDigitPosition<short>, IOpSigned<short>, IOpBitwise<short>, IOpAddition<short, short>, IOpSubtraction<short, short>, IOpMultiplication<short, short>, IOpScalarMultiplication<short>, IOpDivision<short, short>, IOpRatio<short>, IOpPower<short, double>, IDataTypeDescriptor<short>, IOpConversion<short, string>, IOpConversion<string, short>, IOpLosslessConversion<short, short>, IOpConversion<short, short>, IOpLosslessConversion<short, double>, IOpConversion<short, double>, IOpConversion<double, short>, IOpLosslessConversion<short, float>, IOpConversion<short, float>, IOpConversion<float, short>, IOpLosslessConversion<short, int>, IOpConversion<short, int>, IOpConversion<int, short>, IOpLosslessConversion<short, long>, IOpConversion<short, long>, IOpConversion<long, short>
{
	private const NumberStyles NumberStyle = NumberStyles.Any;

	private const int Int16BitCount = 16;

	private const short Int16AllBits = -1;

	public string RoundTripFormat => "g";

	public short Zero => 0;

	public short One => 1;

	public short SmallestPositiveValue => 1;

	public short MaxValue => short.MaxValue;

	public short MinValue => short.MinValue;

	public short NegativeOne => -1;

	public int BitCount => 16;

	public short AllBits => -1;

	public double Base2 => 2.0;

	public double BaseE => Math.E;

	public double Base10 => 10.0;

	public override string ToString()
	{
		return "Int16Descriptor";
	}

	public int Compare(short left, short right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(short value)
	{
		return true;
	}

	public bool IsInfinite(short value)
	{
		return false;
	}

	public string ToString(short value, string format, IFormatProvider provider)
	{
		return value.ToString(format, provider);
	}

	public bool TryParse(string source, string format, IFormatProvider provider, out short value)
	{
		return short.TryParse(source, NumberStyles.Any, provider, out value);
	}

	public short Parse(string source, string format, IFormatProvider provider)
	{
		return short.Parse(source, NumberStyles.Any, provider);
	}

	public string ToString(short value, int toBase, IFormatProvider formatProvider)
	{
		return Convert.ToString(value, toBase);
	}

	public bool TryParse(string input, int fromBase, IFormatProvider formatProvider, out short result)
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

	public short Parse(string input, int fromBase, IFormatProvider formatProvider)
	{
		return Convert.ToInt16(input, fromBase);
	}

	public int GetLargestIntegralDigitPosition(short value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition(value);
	}

	public int GetLargestFractionalDigitPosition(short value)
	{
		return 0;
	}

	public short Negate(short value)
	{
		return (short)(-value);
	}

	public int Sign(short value)
	{
		return Math.Sign(value);
	}

	public short AbsoluteValue(short value)
	{
		return Math.Abs(value);
	}

	public short ShiftLeft(short value, int amount)
	{
		return (short)(value << amount);
	}

	public short ShiftRight(short value, int amount)
	{
		return (short)(value >> amount);
	}

	public short Not(short value)
	{
		return (short)(~value);
	}

	public short And(short left, short right)
	{
		return (short)(left & right);
	}

	public short Or(short left, short right)
	{
		return (short)(left | right);
	}

	public short Xor(short left, short right)
	{
		return (short)(left ^ right);
	}

	public short Add(short value, short offset)
	{
		return (short)(value + offset);
	}

	public short Subtract(short value, short offset)
	{
		return (short)(value - offset);
	}

	public short Difference(short left, short right)
	{
		return (short)(left - right);
	}

	public short Multiply(short value, short factor)
	{
		return (short)(value * factor);
	}

	public short Multiply(short value, double factor)
	{
		TryMultiply(value, factor, out var result);
		return result;
	}

	public ConversionResult TryMultiply(short value, double factor, out short result)
	{
		double num = (double)value * factor;
		ConversionResult conversionResult = TryConvert(num, out result);
		if (conversionResult == ConversionResult.LossOfPrecision)
		{
			TryConvert(Math.Round(num), out result);
		}
		return conversionResult;
	}

	public short Divide(short value, short factor)
	{
		return (short)(value / factor);
	}

	public short Remainder(short value, short factor)
	{
		return (short)(value % factor);
	}

	public double Ratio(short value, short operand)
	{
		return CommonDescriptorOperations.Ratio(value, operand);
	}

	public double Logarithm(double logBase, short value)
	{
		return Math.Log(value, logBase);
	}

	public short Power(double logBase, double power)
	{
		double value = Math.Pow(logBase, power);
		TryConvert(value, out var result);
		return result;
	}

	public ConversionResult TryConvert(short value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out short result)
	{
		if (!TryParse(value, null, null, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	short IOpLosslessConversion<short, short>.Convert(short value)
	{
		return value;
	}

	public ConversionResult TryConvert(short value, out short result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	double IOpLosslessConversion<short, double>.Convert(short value)
	{
		return value;
	}

	public ConversionResult TryConvert(short value, out double result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(double value, out short result)
	{
		if (value.IsSpecialValue())
		{
			result = 0;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 32767.0)
		{
			result = short.MaxValue;
			return (value != 32767.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -32768.0)
		{
			result = short.MinValue;
			return (value != -32768.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (short)value;
		return ((double)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	float IOpLosslessConversion<short, float>.Convert(short value)
	{
		return value;
	}

	public ConversionResult TryConvert(short value, out float result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(float value, out short result)
	{
		if (value.IsSpecialValue())
		{
			result = 0;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 32767f)
		{
			result = short.MaxValue;
			return (value != 32767f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -32768f)
		{
			result = short.MinValue;
			return (value != -32768f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (short)value;
		return ((float)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	int IOpLosslessConversion<short, int>.Convert(short value)
	{
		return value;
	}

	public ConversionResult TryConvert(short value, out int result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(int value, out short result)
	{
		if (value >= 32767)
		{
			result = short.MaxValue;
			return (value != 32767) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -32768)
		{
			result = short.MinValue;
			return (value != -32768) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (short)value;
		return ConversionResult.Lossless;
	}

	long IOpLosslessConversion<short, long>.Convert(short value)
	{
		return value;
	}

	public ConversionResult TryConvert(short value, out long result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(long value, out short result)
	{
		if (value >= 32767)
		{
			result = short.MaxValue;
			return (value != 32767) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -32768)
		{
			result = short.MinValue;
			return (value != -32768) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (short)value;
		return ConversionResult.Lossless;
	}
}
