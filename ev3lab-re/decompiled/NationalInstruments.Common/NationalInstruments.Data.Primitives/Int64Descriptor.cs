using System;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct Int64Descriptor : IOpComparison<long>, IOpFormatInBase<long>, IOpFormat<long>, IOpNumeric<long>, IOpBounded<long>, IOpDigitPosition<long>, IOpSigned<long>, IOpBitwise<long>, IOpAddition<long, long>, IOpSubtraction<long, long>, IOpMultiplication<long, long>, IOpScalarMultiplication<long>, IOpDivision<long, long>, IOpRatio<long>, IOpPower<long, double>, IDataTypeDescriptor<long>, IOpConversion<long, string>, IOpConversion<string, long>, IOpLosslessConversion<long, long>, IOpConversion<long, long>, IOpConversion<long, double>, IOpConversion<double, long>, IOpConversion<long, float>, IOpConversion<float, long>
{
	private const NumberStyles NumberStyle = NumberStyles.Any;

	private const int Int64BitCount = 64;

	private const long Int64AllBits = -1L;

	public string RoundTripFormat => "g";

	public long Zero => 0L;

	public long One => 1L;

	public long SmallestPositiveValue => 1L;

	public long MaxValue => long.MaxValue;

	public long MinValue => long.MinValue;

	public long NegativeOne => -1L;

	public int BitCount => 64;

	public long AllBits => -1L;

	public double Base2 => 2.0;

	public double BaseE => Math.E;

	public double Base10 => 10.0;

	public override string ToString()
	{
		return "Int64Descriptor";
	}

	public int Compare(long left, long right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(long value)
	{
		return true;
	}

	public bool IsInfinite(long value)
	{
		return false;
	}

	public string ToString(long value, string format, IFormatProvider provider)
	{
		return value.ToString(format, provider);
	}

	public bool TryParse(string source, string format, IFormatProvider provider, out long value)
	{
		return long.TryParse(source, NumberStyles.Any, provider, out value);
	}

	public long Parse(string source, string format, IFormatProvider provider)
	{
		return long.Parse(source, NumberStyles.Any, provider);
	}

	public string ToString(long value, int toBase, IFormatProvider formatProvider)
	{
		return Convert.ToString(value, toBase);
	}

	public bool TryParse(string input, int fromBase, IFormatProvider formatProvider, out long result)
	{
		try
		{
			result = Parse(input, fromBase, formatProvider);
			return true;
		}
		catch
		{
			result = 0L;
			return false;
		}
	}

	public long Parse(string input, int fromBase, IFormatProvider formatProvider)
	{
		return Convert.ToInt64(input, fromBase);
	}

	public int GetLargestIntegralDigitPosition(long value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition(value);
	}

	public int GetLargestFractionalDigitPosition(long value)
	{
		return 0;
	}

	public long Negate(long value)
	{
		return -value;
	}

	public int Sign(long value)
	{
		return Math.Sign(value);
	}

	public long AbsoluteValue(long value)
	{
		return Math.Abs(value);
	}

	public long ShiftLeft(long value, int amount)
	{
		return value << amount;
	}

	public long ShiftRight(long value, int amount)
	{
		return value >> amount;
	}

	public long Not(long value)
	{
		return ~value;
	}

	public long And(long left, long right)
	{
		return left & right;
	}

	public long Or(long left, long right)
	{
		return left | right;
	}

	public long Xor(long left, long right)
	{
		return left ^ right;
	}

	public long Add(long value, long offset)
	{
		return value + offset;
	}

	public long Subtract(long value, long offset)
	{
		return value - offset;
	}

	public long Difference(long left, long right)
	{
		return left - right;
	}

	public long Multiply(long value, long factor)
	{
		return value * factor;
	}

	public long Multiply(long value, double factor)
	{
		TryMultiply(value, factor, out var result);
		return result;
	}

	public ConversionResult TryMultiply(long value, double factor, out long result)
	{
		double num = (double)value * factor;
		ConversionResult conversionResult = TryConvert(num, out result);
		if (conversionResult == ConversionResult.LossOfPrecision)
		{
			TryConvert(Math.Round(num), out result);
		}
		return conversionResult;
	}

	public long Divide(long value, long factor)
	{
		return value / factor;
	}

	public long Remainder(long value, long factor)
	{
		return value % factor;
	}

	public double Ratio(long value, long operand)
	{
		return CommonDescriptorOperations.Ratio(value, operand);
	}

	public double Logarithm(double logBase, long value)
	{
		return Math.Log(value, logBase);
	}

	public long Power(double logBase, double power)
	{
		double value = Math.Pow(logBase, power);
		TryConvert(value, out var result);
		return result;
	}

	public ConversionResult TryConvert(long value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out long result)
	{
		if (!TryParse(value, null, null, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	long IOpLosslessConversion<long, long>.Convert(long value)
	{
		return value;
	}

	public ConversionResult TryConvert(long value, out long result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(long value, out double result)
	{
		result = value;
		return (result != 9.223372036854776E+18 && (long)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(double value, out long result)
	{
		if (value.IsSpecialValue())
		{
			result = 0L;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 9.223372036854776E+18)
		{
			result = long.MaxValue;
			return (value != 9.223372036854776E+18) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -9.223372036854776E+18)
		{
			result = long.MinValue;
			return (value != -9.223372036854776E+18) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (long)value;
		return ((double)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(long value, out float result)
	{
		result = value;
		return (result != 9.223372E+18f && (long)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(float value, out long result)
	{
		if (value.IsSpecialValue())
		{
			result = 0L;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 9.223372E+18f)
		{
			result = long.MaxValue;
			return (value != 9.223372E+18f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -9.223372E+18f)
		{
			result = long.MinValue;
			return (value != -9.223372E+18f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (long)value;
		return ((float)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}
}
