using System;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct Int32Descriptor : IOpComparison<int>, IOpFormatInBase<int>, IOpFormat<int>, IOpNumeric<int>, IOpBounded<int>, IOpDigitPosition<int>, IOpSigned<int>, IOpBitwise<int>, IOpAddition<int, int>, IOpSubtraction<int, int>, IOpMultiplication<int, int>, IOpScalarMultiplication<int>, IOpDivision<int, int>, IOpRatio<int>, IOpPower<int, double>, IDataTypeDescriptor<int>, IOpConversion<int, string>, IOpConversion<string, int>, IOpLosslessConversion<int, int>, IOpConversion<int, int>, IOpLosslessConversion<int, double>, IOpConversion<int, double>, IOpConversion<double, int>, IOpConversion<int, float>, IOpConversion<float, int>, IOpLosslessConversion<int, long>, IOpConversion<int, long>, IOpConversion<long, int>
{
	private const NumberStyles NumberStyle = NumberStyles.Any;

	private const int Int32BitCount = 32;

	private const int Int32AllBits = -1;

	public string RoundTripFormat => "g";

	public int Zero => 0;

	public int One => 1;

	public int SmallestPositiveValue => 1;

	public int MaxValue => int.MaxValue;

	public int MinValue => int.MinValue;

	public int NegativeOne => -1;

	public int BitCount => 32;

	public int AllBits => -1;

	public double Base2 => 2.0;

	public double BaseE => Math.E;

	public double Base10 => 10.0;

	public override string ToString()
	{
		return "Int32Descriptor";
	}

	public int Compare(int left, int right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(int value)
	{
		return true;
	}

	public bool IsInfinite(int value)
	{
		return false;
	}

	public string ToString(int value, string format, IFormatProvider provider)
	{
		return value.ToString(format, provider);
	}

	public bool TryParse(string source, string format, IFormatProvider provider, out int value)
	{
		return int.TryParse(source, NumberStyles.Any, provider, out value);
	}

	public int Parse(string source, string format, IFormatProvider provider)
	{
		return int.Parse(source, NumberStyles.Any, provider);
	}

	public string ToString(int value, int toBase, IFormatProvider formatProvider)
	{
		return Convert.ToString(value, toBase);
	}

	public bool TryParse(string input, int fromBase, IFormatProvider formatProvider, out int result)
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

	public int Parse(string input, int fromBase, IFormatProvider formatProvider)
	{
		return Convert.ToInt32(input, fromBase);
	}

	public int GetLargestIntegralDigitPosition(int value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition(value);
	}

	public int GetLargestFractionalDigitPosition(int value)
	{
		return 0;
	}

	public int Negate(int value)
	{
		return -value;
	}

	public int Sign(int value)
	{
		return Math.Sign(value);
	}

	public int AbsoluteValue(int value)
	{
		return Math.Abs(value);
	}

	public int ShiftLeft(int value, int amount)
	{
		return value << amount;
	}

	public int ShiftRight(int value, int amount)
	{
		return value >> amount;
	}

	public int Not(int value)
	{
		return ~value;
	}

	public int And(int left, int right)
	{
		return left & right;
	}

	public int Or(int left, int right)
	{
		return left | right;
	}

	public int Xor(int left, int right)
	{
		return left ^ right;
	}

	public int Add(int value, int offset)
	{
		return value + offset;
	}

	public int Subtract(int value, int offset)
	{
		return value - offset;
	}

	public int Difference(int left, int right)
	{
		return left - right;
	}

	public int Multiply(int value, int factor)
	{
		return value * factor;
	}

	public int Multiply(int value, double factor)
	{
		TryMultiply(value, factor, out var result);
		return result;
	}

	public ConversionResult TryMultiply(int value, double factor, out int result)
	{
		double num = (double)value * factor;
		ConversionResult conversionResult = TryConvert(num, out result);
		if (conversionResult == ConversionResult.LossOfPrecision)
		{
			TryConvert(Math.Round(num), out result);
		}
		return conversionResult;
	}

	public int Divide(int value, int factor)
	{
		return value / factor;
	}

	public int Remainder(int value, int factor)
	{
		return value % factor;
	}

	public double Ratio(int value, int operand)
	{
		return CommonDescriptorOperations.Ratio(value, operand);
	}

	public double Logarithm(double logBase, int value)
	{
		return Math.Log(value, logBase);
	}

	public int Power(double logBase, double power)
	{
		double value = Math.Pow(logBase, power);
		TryConvert(value, out var result);
		return result;
	}

	public ConversionResult TryConvert(int value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out int result)
	{
		if (!TryParse(value, null, null, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	int IOpLosslessConversion<int, int>.Convert(int value)
	{
		return value;
	}

	public ConversionResult TryConvert(int value, out int result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	double IOpLosslessConversion<int, double>.Convert(int value)
	{
		return value;
	}

	public ConversionResult TryConvert(int value, out double result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(double value, out int result)
	{
		if (value.IsSpecialValue())
		{
			result = 0;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 2147483647.0)
		{
			result = int.MaxValue;
			return (value != 2147483647.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -2147483648.0)
		{
			result = int.MinValue;
			return (value != -2147483648.0) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (int)value;
		return ((double)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(int value, out float result)
	{
		result = value;
		return (result != 2.1474836E+09f && (int)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(float value, out int result)
	{
		if (value.IsSpecialValue())
		{
			result = 0;
			return ConversionResult.LossOfIdentity;
		}
		if (value >= 2.1474836E+09f)
		{
			result = int.MaxValue;
			return (value != 2.1474836E+09f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -2.1474836E+09f)
		{
			result = int.MinValue;
			return (value != -2.1474836E+09f) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (int)value;
		return ((float)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}

	long IOpLosslessConversion<int, long>.Convert(int value)
	{
		return value;
	}

	public ConversionResult TryConvert(int value, out long result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(long value, out int result)
	{
		if (value >= int.MaxValue)
		{
			result = int.MaxValue;
			return (value != int.MaxValue) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= int.MinValue)
		{
			result = int.MinValue;
			return (value != int.MinValue) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (int)value;
		return ConversionResult.Lossless;
	}
}
