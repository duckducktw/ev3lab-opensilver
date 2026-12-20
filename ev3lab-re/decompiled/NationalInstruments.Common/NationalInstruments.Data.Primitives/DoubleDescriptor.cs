using System;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct DoubleDescriptor : IOpComparison<double>, IOpFormat<double>, IOpNumeric<double>, IOpBounded<double>, IOpDigitPosition<double>, IOpSigned<double>, IOpInfinity<double>, IOpContinuous<double>, IOpAddition<double, double>, IOpSubtraction<double, double>, IOpMultiplication<double, double>, IOpScalarMultiplication<double>, IOpDivision<double, double>, IOpRatio<double>, IOpPower<double, double>, IDataTypeDescriptor<double>, IOpConversion<double, string>, IOpConversion<string, double>, IOpLosslessConversion<double, double>, IOpConversion<double, double>
{
	private const NumberStyles NumberStyle = NumberStyles.Any;

	public string RoundTripFormat => "r";

	public double Zero => 0.0;

	public double One => 1.0;

	public double SmallestPositiveValue => double.Epsilon;

	public double MaxValue => double.MaxValue;

	public double MinValue => double.MinValue;

	public double NegativeOne => -1.0;

	public double Infinity => double.PositiveInfinity;

	public int MaximumRoundDigits => 15;

	public double Base2 => 2.0;

	public double BaseE => Math.E;

	public double Base10 => 10.0;

	public override string ToString()
	{
		return "DoubleDescriptor";
	}

	public int Compare(double left, double right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(double value)
	{
		return !double.IsNaN(value);
	}

	public bool IsInfinite(double value)
	{
		return double.IsInfinity(value);
	}

	public string ToString(double value, string format, IFormatProvider provider)
	{
		return value.ToString(format, provider);
	}

	public bool TryParse(string source, string format, IFormatProvider provider, out double value)
	{
		return double.TryParse(source, NumberStyles.Any, provider, out value);
	}

	public double Parse(string source, string format, IFormatProvider provider)
	{
		return double.Parse(source, NumberStyles.Any, provider);
	}

	public int GetLargestIntegralDigitPosition(double value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition(value);
	}

	public int GetLargestFractionalDigitPosition(double value)
	{
		return CommonDescriptorOperations.GetLargestFractionalDigitPosition(value);
	}

	public double Negate(double value)
	{
		return 0.0 - value;
	}

	public int Sign(double value)
	{
		return Math.Sign(value);
	}

	public double AbsoluteValue(double value)
	{
		return Math.Abs(value);
	}

	public double Ceiling(double value)
	{
		return Math.Ceiling(value);
	}

	public double Floor(double value)
	{
		return Math.Floor(value);
	}

	public double Round(double value)
	{
		return Math.Round(value);
	}

	public double Round(double value, int digits)
	{
		return Math.Round(value, digits);
	}

	public double Truncate(double value)
	{
		return CommonDescriptorOperations.Truncate(value);
	}

	public double Add(double value, double offset)
	{
		return value + offset;
	}

	public double Subtract(double value, double offset)
	{
		return value - offset;
	}

	public double Difference(double left, double right)
	{
		return left - right;
	}

	public double Multiply(double value, double factor)
	{
		return value * factor;
	}

	public ConversionResult TryMultiply(double value, double factor, out double result)
	{
		double value2 = value * factor;
		return TryConvert(value2, out result);
	}

	public double Divide(double value, double factor)
	{
		return value / factor;
	}

	public double Remainder(double value, double factor)
	{
		return value % factor;
	}

	public double Ratio(double value, double operand)
	{
		return CommonDescriptorOperations.Ratio(value, operand);
	}

	public double Logarithm(double logBase, double value)
	{
		return Math.Log(value, logBase);
	}

	public double Power(double logBase, double power)
	{
		return Math.Pow(logBase, power);
	}

	public ConversionResult TryConvert(double value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out double result)
	{
		if (!TryParse(value, null, null, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	double IOpLosslessConversion<double, double>.Convert(double value)
	{
		return value;
	}

	public ConversionResult TryConvert(double value, out double result)
	{
		result = value;
		return ConversionResult.Lossless;
	}
}
