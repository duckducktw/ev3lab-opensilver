using System;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct SingleDescriptor : IOpComparison<float>, IOpFormat<float>, IOpNumeric<float>, IOpBounded<float>, IOpDigitPosition<float>, IOpSigned<float>, IOpInfinity<float>, IOpContinuous<float>, IOpAddition<float, float>, IOpSubtraction<float, float>, IOpMultiplication<float, float>, IOpScalarMultiplication<float>, IOpDivision<float, float>, IOpRatio<float>, IOpPower<float, double>, IDataTypeDescriptor<float>, IOpConversion<float, string>, IOpConversion<string, float>, IOpLosslessConversion<float, float>, IOpConversion<float, float>, IOpLosslessConversion<float, double>, IOpConversion<float, double>, IOpConversion<double, float>
{
	private const NumberStyles NumberStyle = NumberStyles.Any;

	public string RoundTripFormat => "r";

	public float Zero => 0f;

	public float One => 1f;

	public float SmallestPositiveValue => float.Epsilon;

	public float MaxValue => float.MaxValue;

	public float MinValue => float.MinValue;

	public float NegativeOne => -1f;

	public float Infinity => float.PositiveInfinity;

	public int MaximumRoundDigits => 15;

	public double Base2 => 2.0;

	public double BaseE => Math.E;

	public double Base10 => 10.0;

	public override string ToString()
	{
		return "SingleDescriptor";
	}

	public int Compare(float left, float right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(float value)
	{
		return !float.IsNaN(value);
	}

	public bool IsInfinite(float value)
	{
		return float.IsInfinity(value);
	}

	public string ToString(float value, string format, IFormatProvider provider)
	{
		return value.ToString(format, provider);
	}

	public bool TryParse(string source, string format, IFormatProvider provider, out float value)
	{
		return float.TryParse(source, NumberStyles.Any, provider, out value);
	}

	public float Parse(string source, string format, IFormatProvider provider)
	{
		return float.Parse(source, NumberStyles.Any, provider);
	}

	public int GetLargestIntegralDigitPosition(float value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition(value);
	}

	public int GetLargestFractionalDigitPosition(float value)
	{
		return CommonDescriptorOperations.GetLargestFractionalDigitPosition(value);
	}

	public float Negate(float value)
	{
		return 0f - value;
	}

	public int Sign(float value)
	{
		return Math.Sign(value);
	}

	public float AbsoluteValue(float value)
	{
		return Math.Abs(value);
	}

	public float Ceiling(float value)
	{
		return (float)Math.Ceiling(value);
	}

	public float Floor(float value)
	{
		return (float)Math.Floor(value);
	}

	public float Round(float value)
	{
		return (float)Math.Round(value);
	}

	public float Round(float value, int digits)
	{
		return (float)Math.Round(value, digits);
	}

	public float Truncate(float value)
	{
		return (float)CommonDescriptorOperations.Truncate(value);
	}

	public float Add(float value, float offset)
	{
		return value + offset;
	}

	public float Subtract(float value, float offset)
	{
		return value - offset;
	}

	public float Difference(float left, float right)
	{
		return left - right;
	}

	public float Multiply(float value, float factor)
	{
		return value * factor;
	}

	public float Multiply(float value, double factor)
	{
		TryMultiply(value, factor, out var result);
		return result;
	}

	public ConversionResult TryMultiply(float value, double factor, out float result)
	{
		double value2 = (double)value * factor;
		return TryConvert(value2, out result);
	}

	public float Divide(float value, float factor)
	{
		return value / factor;
	}

	public float Remainder(float value, float factor)
	{
		return value % factor;
	}

	public double Ratio(float value, float operand)
	{
		return CommonDescriptorOperations.Ratio(value, operand);
	}

	public double Logarithm(double logBase, float value)
	{
		return Math.Log(value, logBase);
	}

	public float Power(double logBase, double power)
	{
		double value = Math.Pow(logBase, power);
		TryConvert(value, out var result);
		return result;
	}

	public ConversionResult TryConvert(float value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out float result)
	{
		if (!TryParse(value, null, null, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	float IOpLosslessConversion<float, float>.Convert(float value)
	{
		return value;
	}

	public ConversionResult TryConvert(float value, out float result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	double IOpLosslessConversion<float, double>.Convert(float value)
	{
		return value;
	}

	public ConversionResult TryConvert(float value, out double result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(double value, out float result)
	{
		if (value.IsSpecialValue())
		{
			result = (float)value;
			return ConversionResult.Lossless;
		}
		if (value >= 3.4028234663852886E+38)
		{
			result = float.MaxValue;
			return (value != 3.4028234663852886E+38) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		if (value <= -3.4028234663852886E+38)
		{
			result = float.MinValue;
			return (value != -3.4028234663852886E+38) ? ConversionResult.LossOfRange : ConversionResult.Lossless;
		}
		result = (float)value;
		return ((double)result != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
	}
}
