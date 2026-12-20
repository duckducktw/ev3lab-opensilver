using System;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct TimeDescriptor : IOpComparison<DateTime>, IOpComparison<TimeSpan>, IOpFormat<DateTime>, IOpFormat<TimeSpan>, IOpNumeric<DateTime>, IOpNumeric<TimeSpan>, IOpBounded<DateTime>, IOpBounded<TimeSpan>, IOpDigitPosition<DateTime>, IOpDigitPosition<TimeSpan>, IOpSigned<TimeSpan>, IOpContinuous<DateTime>, IOpContinuous<TimeSpan>, IOpAddition<DateTime, TimeSpan>, IOpAddition<TimeSpan, TimeSpan>, IOpSubtraction<DateTime, TimeSpan>, IOpSubtraction<TimeSpan, TimeSpan>, IOpDivision<DateTime, TimeSpan>, IOpDivision<TimeSpan, TimeSpan>, IOpRatio<TimeSpan>, IOpMultiplication<DateTime, TimeSpan>, IOpMultiplication<TimeSpan, TimeSpan>, IOpScalarMultiplication<TimeSpan>, IDataTypeDescriptor<TimeSpan>, IOpScalarMultiplication<DateTime>, IDataTypeDescriptor<DateTime>, IOpLosslessConversion<DateTime, DateTime>, IOpConversion<DateTime, DateTime>, IOpLosslessConversion<TimeSpan, TimeSpan>, IOpConversion<TimeSpan, TimeSpan>, IOpConversion<DateTime, string>, IOpConversion<string, DateTime>, IOpConversion<TimeSpan, string>, IOpConversion<string, TimeSpan>, IOpConversion<DateTime, TimeSpan>, IOpConversion<TimeSpan, DateTime>, IOpConversion<DateTime, double>, IOpConversion<double, DateTime>, IOpConversion<TimeSpan, double>, IOpConversion<double, TimeSpan>, IOpConversion<DateTime, long>, IOpConversion<long, DateTime>
{
	private const int Dimensions = 1;

	private const long MinDateTimeTicks = 0L;

	private const DateTimeStyles DateTimeStyle = DateTimeStyles.None;

	private static readonly long MaxDateTimeTicks;

	private static readonly TimeSpan OneTime;

	string IOpFormat<DateTime>.RoundTripFormat => "o";

	string IOpFormat<TimeSpan>.RoundTripFormat => "g";

	DateTime IOpNumeric<DateTime>.Zero => default;

	DateTime IOpNumeric<DateTime>.One => default(DateTime).Add(OneTime);

	DateTime IOpNumeric<DateTime>.SmallestPositiveValue => new DateTime(1L);

	TimeSpan IOpNumeric<TimeSpan>.Zero => default;

	TimeSpan IOpNumeric<TimeSpan>.One => OneTime;

	TimeSpan IOpNumeric<TimeSpan>.SmallestPositiveValue => new TimeSpan(1L);

	DateTime IOpBounded<DateTime>.MaxValue => DateTime.MaxValue;

	DateTime IOpBounded<DateTime>.MinValue => DateTime.MinValue;

	TimeSpan IOpBounded<TimeSpan>.MaxValue => TimeSpan.MaxValue;

	TimeSpan IOpBounded<TimeSpan>.MinValue => TimeSpan.MinValue;

	public TimeSpan NegativeOne
	{
		get
		{
			TimeSpan oneTime = OneTime;
			return oneTime.Negate();
		}
	}

	public int MaximumRoundDigits => 15;

	public override string ToString()
	{
		return "TimeDescriptor";
	}

	public int Compare(DateTime left, DateTime right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(DateTime value)
	{
		return true;
	}

	public bool IsInfinite(DateTime value)
	{
		return false;
	}

	public int Compare(TimeSpan left, TimeSpan right)
	{
		return left.CompareTo(right);
	}

	public bool IsDefined(TimeSpan value)
	{
		return true;
	}

	public bool IsInfinite(TimeSpan value)
	{
		return false;
	}

	public string ToString(DateTime value, string format, IFormatProvider formatProvider)
	{
		return value.ToString(format, formatProvider);
	}

	DateTime IOpFormat<DateTime>.Parse(string input, string format, IFormatProvider formatProvider)
	{
		if (format != null)
		{
			return DateTime.ParseExact(input, format, formatProvider);
		}
		return DateTime.Parse(input, formatProvider);
	}

	public bool TryParse(string input, string format, IFormatProvider formatProvider, out DateTime result)
	{
		if (format != null)
		{
			return DateTime.TryParseExact(input, format, formatProvider, DateTimeStyles.None, out result);
		}
		return DateTime.TryParse(input, formatProvider, DateTimeStyles.None, out result);
	}

	public string ToString(TimeSpan value, string format, IFormatProvider formatProvider)
	{
		return value.ToString(format, formatProvider);
	}

	TimeSpan IOpFormat<TimeSpan>.Parse(string input, string format, IFormatProvider formatProvider)
	{
		if (format != null)
		{
			return TimeSpan.ParseExact(input, format, formatProvider);
		}
		return TimeSpan.Parse(input, formatProvider);
	}

	public bool TryParse(string input, string format, IFormatProvider formatProvider, out TimeSpan result)
	{
		if (format != null)
		{
			return TimeSpan.TryParseExact(input, format, formatProvider, out result);
		}
		return TimeSpan.TryParse(input, formatProvider, out result);
	}

	private static double DateTimeTotalSeconds(DateTime value)
	{
		return (value - default(DateTime)).TotalSeconds;
	}

	public int GetLargestIntegralDigitPosition(DateTime value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition(value.Ticks / 10000000);
	}

	public int GetLargestFractionalDigitPosition(DateTime value)
	{
		return CommonDescriptorOperations.GetLargestFractionalDigitPosition(value.Ticks / 10000000);
	}

	public int GetLargestIntegralDigitPosition(TimeSpan value)
	{
		return CommonDescriptorOperations.GetLargestIntegralDigitPosition(value.TotalSeconds);
	}

	public int GetLargestFractionalDigitPosition(TimeSpan value)
	{
		return CommonDescriptorOperations.GetLargestFractionalDigitPosition(value.TotalSeconds);
	}

	public TimeSpan AbsoluteValue(TimeSpan value)
	{
		if (Sign(value) < 0)
		{
			return value.Negate();
		}
		return value;
	}

	public TimeSpan Negate(TimeSpan value)
	{
		return value.Negate();
	}

	public int Sign(TimeSpan value)
	{
		return value.CompareTo(default);
	}

	public DateTime Ceiling(DateTime value)
	{
		double a = DateTimeTotalSeconds(value);
		double value2 = Math.Ceiling(a);
		TryConvert(value2, out DateTime result);
		return DateTime.SpecifyKind(result, value.Kind);
	}

	public DateTime Floor(DateTime value)
	{
		double d = DateTimeTotalSeconds(value);
		double value2 = Math.Floor(d);
		TryConvert(value2, out DateTime result);
		return DateTime.SpecifyKind(result, value.Kind);
	}

	public DateTime Round(DateTime value)
	{
		double a = DateTimeTotalSeconds(value);
		double value2 = Math.Round(a);
		TryConvert(value2, out DateTime result);
		return DateTime.SpecifyKind(result, value.Kind);
	}

	public DateTime Round(DateTime value, int digits)
	{
		double value2 = DateTimeTotalSeconds(value);
		double value3 = Math.Round(value2, digits);
		TryConvert(value3, out DateTime result);
		return DateTime.SpecifyKind(result, value.Kind);
	}

	public DateTime Truncate(DateTime value)
	{
		double value2 = DateTimeTotalSeconds(value);
		double value3 = CommonDescriptorOperations.Truncate(value2);
		TryConvert(value3, out DateTime result);
		return DateTime.SpecifyKind(result, value.Kind);
	}

	public TimeSpan Ceiling(TimeSpan value)
	{
		double totalSeconds = value.TotalSeconds;
		double value2 = Math.Ceiling(totalSeconds);
		TryConvert(value2, out TimeSpan result);
		return result;
	}

	public TimeSpan Floor(TimeSpan value)
	{
		double totalSeconds = value.TotalSeconds;
		double value2 = Math.Floor(totalSeconds);
		TryConvert(value2, out TimeSpan result);
		return result;
	}

	public TimeSpan Round(TimeSpan value)
	{
		double totalSeconds = value.TotalSeconds;
		double value2 = Math.Round(totalSeconds);
		TryConvert(value2, out TimeSpan result);
		return result;
	}

	public TimeSpan Round(TimeSpan value, int digits)
	{
		double totalSeconds = value.TotalSeconds;
		double value2 = Math.Round(totalSeconds, digits);
		TryConvert(value2, out TimeSpan result);
		return result;
	}

	public TimeSpan Truncate(TimeSpan value)
	{
		double totalSeconds = value.TotalSeconds;
		double value2 = CommonDescriptorOperations.Truncate(totalSeconds);
		TryConvert(value2, out TimeSpan result);
		return result;
	}

	private static long WrapDateTimeTicks(long ticks)
	{
		if (ticks < 0)
		{
			return MaxDateTimeTicks + ticks % MaxDateTimeTicks;
		}
		if (ticks > MaxDateTimeTicks)
		{
			long num = ticks - MaxDateTimeTicks;
			return num % MaxDateTimeTicks;
		}
		return ticks;
	}

	public TimeSpan Add(TimeSpan value, TimeSpan offset)
	{
		return new TimeSpan(value.Ticks + offset.Ticks);
	}

	public DateTime Add(DateTime value, TimeSpan offset)
	{
		long ticks = WrapDateTimeTicks(value.Ticks + offset.Ticks);
		return new DateTime(ticks, value.Kind);
	}

	public TimeSpan Difference(DateTime left, DateTime right)
	{
		return left.Subtract(right);
	}

	public DateTime Subtract(DateTime value, TimeSpan offset)
	{
		long ticks = WrapDateTimeTicks(value.Ticks - offset.Ticks);
		return new DateTime(ticks, value.Kind);
	}

	public TimeSpan Difference(TimeSpan left, TimeSpan right)
	{
		return new TimeSpan(left.Ticks - right.Ticks);
	}

	public TimeSpan Subtract(TimeSpan value, TimeSpan offset)
	{
		return new TimeSpan(value.Ticks - offset.Ticks);
	}

	public TimeSpan Multiply(TimeSpan value, double factor)
	{
		TryMultiply(value, factor, out var product);
		return product;
	}

	public ConversionResult TryMultiply(TimeSpan value, double factor, out TimeSpan product)
	{
		ConversionResult conversionResult = default(Int64Descriptor).TryConvert(factor, out var result);
		switch (conversionResult)
		{
		case ConversionResult.LossOfIdentity:
			product = default;
			break;
		case ConversionResult.Lossless:
		{
			long ticks = result * value.Ticks;
			product = new TimeSpan(ticks);
			break;
		}
		default:
		{
			double value2 = factor * (double)value.Ticks / 10000000.0;
			conversionResult = TryConvert(value2, out product);
			break;
		}
		}
		return conversionResult;
	}

	public DateTime Multiply(DateTime value, double factor)
	{
		TryMultiply(value, factor, out var product);
		return product;
	}

	public ConversionResult TryMultiply(DateTime value, double factor, out DateTime product)
	{
		ConversionResult conversionResult = default(Int64Descriptor).TryConvert(factor, out var result);
		switch (conversionResult)
		{
		case ConversionResult.LossOfIdentity:
			product = default;
			return conversionResult;
		case ConversionResult.Lossless:
		{
			long value3 = result * value.Ticks;
			return TryConvert(value3, out product);
		}
		default:
		{
			double value2 = factor * (double)value.Ticks / 10000000.0;
			return TryConvert(value2, out product);
		}
		}
	}

	public DateTime Multiply(DateTime value, TimeSpan factor)
	{
		TryConvert(value, out double result);
		TryConvert(factor, out double result2);
		TryConvert(result * result2, out DateTime result3);
		return DateTime.SpecifyKind(result3, value.Kind);
	}

	public TimeSpan Multiply(TimeSpan value, TimeSpan factor)
	{
		TryConvert(value, out double result);
		TryConvert(factor, out double result2);
		TryConvert(result * result2, out TimeSpan result3);
		return result3;
	}

	public DateTime Divide(DateTime value, TimeSpan factor)
	{
		TryConvert(value, out double result);
		TryConvert(factor, out double result2);
		TryConvert(result / result2, out DateTime result3);
		return DateTime.SpecifyKind(result3, value.Kind);
	}

	public TimeSpan Divide(TimeSpan value, TimeSpan factor)
	{
		TryConvert(value, out double result);
		TryConvert(factor, out double result2);
		TryConvert(result / result2, out TimeSpan result3);
		return result3;
	}

	public TimeSpan Remainder(DateTime value, TimeSpan factor)
	{
		return new TimeSpan(value.Ticks % factor.Ticks);
	}

	public TimeSpan Remainder(TimeSpan value, TimeSpan factor)
	{
		return new TimeSpan(value.Ticks % factor.Ticks);
	}

	public double Ratio(TimeSpan left, TimeSpan right)
	{
		return CommonDescriptorOperations.Ratio(left.TotalSeconds, right.TotalSeconds);
	}

	public DateTime Convert(DateTime value)
	{
		return value;
	}

	public ConversionResult TryConvert(DateTime value, out DateTime result)
	{
		result = Convert(value);
		return ConversionResult.Lossless;
	}

	public TimeSpan Convert(TimeSpan value)
	{
		return value;
	}

	public ConversionResult TryConvert(TimeSpan value, out TimeSpan result)
	{
		result = Convert(value);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(DateTime value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(TimeSpan value, out string result)
	{
		result = ToString(value, null, null);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out DateTime result)
	{
		if (!DateTime.TryParse(value, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(string value, out TimeSpan result)
	{
		if (!TimeSpan.TryParse(value, out result))
		{
			return ConversionResult.LossOfIdentity;
		}
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(DateTime value, out TimeSpan result)
	{
		result = new TimeSpan(value.Ticks);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(TimeSpan value, out DateTime result)
	{
		if (value.Ticks < 0)
		{
			result = DateTime.MaxValue;
			return ConversionResult.LossOfRange;
		}
		if (value.Ticks > MaxDateTimeTicks)
		{
			result = DateTime.MaxValue;
			return ConversionResult.LossOfRange;
		}
		result = new DateTime(value.Ticks);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(double value, out DateTime result)
	{
		if (value.IsSpecialValue())
		{
			result = default;
			return ConversionResult.LossOfIdentity;
		}
		try
		{
			result = default(DateTime).AddSeconds(value);
			double num = DateTimeTotalSeconds(result);
			return (num != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
		}
		catch (ArgumentOutOfRangeException)
		{
			result = ((value > 0.0) ? DateTime.MaxValue : DateTime.MinValue);
			return ConversionResult.LossOfRange;
		}
	}

	public ConversionResult TryConvert(DateTime value, out double result)
	{
		result = DateTimeTotalSeconds(value);
		try
		{
			DateTime dateTime = default(DateTime).AddSeconds(result);
			return (!(value == dateTime)) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
		}
		catch (ArgumentOutOfRangeException)
		{
			return ConversionResult.LossOfPrecision;
		}
	}

	public ConversionResult TryConvert(double value, out TimeSpan result)
	{
		if (value.IsSpecialValue())
		{
			result = default;
			return ConversionResult.LossOfIdentity;
		}
		try
		{
			result = TimeSpan.FromSeconds(value);
			return (result.TotalSeconds != value) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
		}
		catch (OverflowException)
		{
			result = ((value > 0.0) ? TimeSpan.MaxValue : TimeSpan.MinValue);
			return ConversionResult.LossOfRange;
		}
	}

	public ConversionResult TryConvert(TimeSpan value, out double result)
	{
		result = value.TotalSeconds;
		try
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(result);
			return (!(timeSpan == value)) ? ConversionResult.LossOfPrecision : ConversionResult.Lossless;
		}
		catch (OverflowException)
		{
			return ConversionResult.LossOfRange;
		}
	}

	public ConversionResult TryConvert(long value, out DateTime result)
	{
		if (value < 0)
		{
			result = DateTime.MinValue;
			return ConversionResult.LossOfRange;
		}
		if (value > MaxDateTimeTicks)
		{
			result = DateTime.MaxValue;
			return ConversionResult.LossOfRange;
		}
		result = new DateTime(value);
		return ConversionResult.Lossless;
	}

	public ConversionResult TryConvert(DateTime value, out long result)
	{
		result = value.Ticks;
		return ConversionResult.Lossless;
	}

	static TimeDescriptor()
	{
		DateTime maxValue = DateTime.MaxValue;
		MaxDateTimeTicks = maxValue.Ticks;
		OneTime = TimeSpan.FromSeconds(1.0);
	}
}
