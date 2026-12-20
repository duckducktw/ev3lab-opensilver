using System;
using System.Globalization;
using NationalInstruments.Restricted;

namespace NationalInstruments.Internal;

internal sealed class ExceptionBuilder : ExceptionBuilderBase
{
	private ExceptionBuilder()
	{
	}

	public static Exception HardwareBetaExpiredException()
	{
		string message = string.Format(CultureInfo.InvariantCulture, "The beta period has expired.", new object[0]);
		return ExceptionBuilderBase.InvalidOperation(message);
	}

	public static Exception InvalidCast(Type sourceType, Type targetType)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "Cannot convert an object of type {0} to an object of type {1}.", new object[2] { sourceType.FullName, targetType.FullName });
		return ExceptionBuilderBase.Trace(new InvalidCastException(message));
	}

	public static Exception DivideByZero()
	{
		return ExceptionBuilderBase.Trace(new DivideByZeroException());
	}

	public static Exception Overflow()
	{
		return ExceptionBuilderBase.Trace(new OverflowException());
	}

	public static Exception ArrayLengthsNotEqual()
	{
		string message = "The input arrays must have the same length.";
		return ExceptionBuilderBase.Trace(new ArgumentException(message));
	}

	public static Exception ArgumentLessThanZero(string argumentName)
	{
		return ExceptionBuilderBase.ArgumentOutOfRange(string.Format(CultureInfo.InvariantCulture, "{0} is less than zero.", new object[1] { argumentName }));
	}

	public static Exception ArrayCapacityOverflow(string startIndex, string count, string dimension, string waveform)
	{
		return ExceptionBuilderBase.ArgumentOutOfRange(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { waveform }), string.Format(CultureInfo.InvariantCulture, "{0} plus {1} is greater than the total number of {2} in {3}.", new object[4] { startIndex, count, dimension, waveform }));
	}

	public static Exception ArrayCapacityOverflow(string startIndex, string count, string dimension)
	{
		return ExceptionBuilderBase.ArgumentOutOfRange(string.Format(CultureInfo.InvariantCulture, "{0} plus {1} is greater than the total number of {2}.", new object[3] { startIndex, count, dimension }));
	}

	public static Exception BufferOverflow(string startIndex, string count, string buffer)
	{
		return ExceptionBuilderBase.ArgumentOutOfRange(string.Format(CultureInfo.InvariantCulture, "{0} plus {1} is greater than the {2} count.", new object[3] { startIndex, count, buffer }));
	}

	public static Exception ArgumentGreaterThanLength(string argumentName)
	{
		return ExceptionBuilderBase.InvalidArgument(string.Format(CultureInfo.InvariantCulture, "{0} is greater than array length.", new object[1] { argumentName }));
	}

	public static Exception SignalCountNotEqual()
	{
		return ExceptionBuilderBase.InvalidArgument(string.Format(CultureInfo.InvariantCulture, "The signal count of both digital waveforms must be equal.", new object[0]));
	}

	public static Exception WaveformMaskNotEqual()
	{
		return ExceptionBuilderBase.InvalidArgument(string.Format(CultureInfo.InvariantCulture, "Dimension 0 of the samples array must be equal to the length of the mask array.", new object[0]));
	}

	public static Exception WaveformSignalsOutOfRange(string argument)
	{
		return ExceptionBuilderBase.ArgumentOutOfRange(string.Format(CultureInfo.InvariantCulture, "{0} was outside the range of valid signals.", new object[1] { argument }));
	}

	public static Exception WaveformSampleOutOfRange(string argument)
	{
		return ExceptionBuilderBase.ArgumentOutOfRange(string.Format(CultureInfo.InvariantCulture, "{0} was outside the range of valid samples.", new object[1] { argument }));
	}

	public static Exception WaveformStatesOutOfRange(string argument)
	{
		return ExceptionBuilderBase.ArgumentOutOfRange(string.Format(CultureInfo.InvariantCulture, "{0} was outside the range of valid states.", new object[1] { argument }));
	}

	public static Exception SignalNotFound()
	{
		return ExceptionBuilderBase.InvalidArgument(string.Format(CultureInfo.InvariantCulture, "The signal name specified was not found.", new object[0]));
	}

	public static Exception NotEnoughCapacity()
	{
		return ExceptionBuilderBase.InvalidArgument(string.Format(CultureInfo.InvariantCulture, "The number of elements in the source array is greater than the space available in the destination array.", new object[0]));
	}

	public static Exception InvalidComplexDoubleFormat(string s)
	{
		return ExceptionBuilderBase.Format(string.Format(CultureInfo.InvariantCulture, "The format of ComplexDouble value '{0}' is unsupported.", new object[1] { s }));
	}

	public static Exception InvalidComplexDoubleRealFormat(string s)
	{
		return ExceptionBuilderBase.Format(string.Format(CultureInfo.InvariantCulture, "The format of ComplexDouble real value '{0}' is unsupported.", new object[1] { s }));
	}

	public static Exception InvalidComplexDoubleImaginaryFormat(string s)
	{
		return ExceptionBuilderBase.Format(string.Format(CultureInfo.InvariantCulture, "The format of ComplexDouble imaginary value '{0}' is unsupported.", new object[1] { s }));
	}

	public static Exception InvalidComplexInt16Format(string s)
	{
		return ExceptionBuilderBase.Format(string.Format(CultureInfo.InvariantCulture, "The format of ComplexInt16 value '{0}' is unsupported.", new object[1] { s }));
	}

	public static Exception InvalidComplexInt16RealFormat(string s)
	{
		return ExceptionBuilderBase.Format(string.Format(CultureInfo.InvariantCulture, "The format of ComplexInt16 real value '{0}' is unsupported.", new object[1] { s }));
	}

	public static Exception InvalidComplexInt16ImaginaryFormat(string s)
	{
		return ExceptionBuilderBase.Format(string.Format(CultureInfo.InvariantCulture, "The format of ComplexInt16 imaginary value '{0}' is unsupported.", new object[1] { s }));
	}

	public static Exception InvalidStartTime()
	{
		return ExceptionBuilderBase.ArgumentOutOfRange(string.Format(CultureInfo.InvariantCulture, "The timeStamp plus the timeOffset must be between DateTime.MinValue and DateTime.MaxValue.", new object[0]));
	}

	public static Exception NoTimeStamp()
	{
		return ExceptionBuilderBase.InvalidOperation(string.Format(CultureInfo.InvariantCulture, "The waveform timing does not have a time stamp.", new object[0]));
	}

	public static Exception NoSampleInterval()
	{
		return ExceptionBuilderBase.InvalidOperation(string.Format(CultureInfo.InvariantCulture, "The waveform timing does not have a sample interval.", new object[0]));
	}

	public static Exception CannotGenerateDigitalTimeStamps()
	{
		return ExceptionBuilderBase.InvalidOperation(string.Format(CultureInfo.InvariantCulture, "The waveform timing does not have valid time stamp information. To obtain time stamps, the waveform must be initialized with a valid time stamp and sample interval.", new object[0]));
	}

	public static Exception CannotGenerateTimeStamps()
	{
		return ExceptionBuilderBase.InvalidOperation(string.Format(CultureInfo.InvariantCulture, "The waveform timing does not have valid time stamp information. To obtain time stamps, the waveform must be irregular or must be initialized with a valid time stamp and sample interval.", new object[0]));
	}

	public static Exception IrregularTimingNotSupported()
	{
		return ExceptionBuilderBase.NotSupported(string.Format(CultureInfo.InvariantCulture, "The digital waveform does not support irregular timing.", new object[0]));
	}

	public static Exception NegativeSampleInterval(string argumentName)
	{
		return ExceptionBuilderBase.ArgumentOutOfRange(argumentName, string.Format(CultureInfo.InvariantCulture, "The {0} is negative.", new object[1] { argumentName }));
	}

	public static Exception SampleTimeStampOverflow()
	{
		return ExceptionBuilderBase.InvalidOperation(string.Format(CultureInfo.InvariantCulture, "The sample time stamps are greater than DateTime.MaxValue.", new object[0]));
	}

	public static Exception InvalidIrregularTimeStampLength()
	{
		return ExceptionBuilderBase.InvalidOperation(string.Format(CultureInfo.InvariantCulture, "The number of irregular time stamps is not equal to the number of samples in the waveform.", new object[0]));
	}

	public static Exception AscendingOrder(string argumentName)
	{
		return ExceptionBuilderBase.InvalidArgument(argumentName, string.Format(CultureInfo.InvariantCulture, "The {0} must be in ascending order.", new object[1] { argumentName }));
	}

	public static Exception CannotConvertDoubleToDateTime(string argumentName)
	{
		return ExceptionBuilderBase.ArgumentOutOfRange(argumentName, string.Format(CultureInfo.InvariantCulture, "Only double values within a range of 0, or DateTime.MinValue, to {0}, or DateTime.MaxValue, can be converted to DateTime.", new object[1] { DataConverter.MaxDoubleDateTimeValue }));
	}

	public static Exception TypeMustBeEnumObject(string argumentName)
	{
		return ExceptionBuilderBase.InvalidArgument(argumentName, "The specified type must be an EnumObject.");
	}

	public static Exception ObjectMustBeEnumObject(string argumentName)
	{
		return ExceptionBuilderBase.InvalidArgument(argumentName, "The specified object must be an EnumObject.");
	}

	public static Exception EnumObjectNotFound(string argumentName)
	{
		return ExceptionBuilderBase.InvalidArgument(argumentName, "Cannot find the requested value.");
	}

	public static Exception EngineeringFormatInfoReadOnly()
	{
		return ExceptionBuilderBase.InvalidOperation("The EngineeringFormatInfo object is read-only and cannot be changed.");
	}

	public static Exception InvalidAnalogWaveformType(string argumentName, string type)
	{
		return ExceptionBuilderBase.InvalidArgument(argumentName, string.Format(CultureInfo.InvariantCulture, "The analog waveform does not support objects of type {0}.", new object[1] { type }));
	}

	public static Exception InvalidComplexWaveformType(string argumentName, string type)
	{
		return ExceptionBuilderBase.InvalidArgument(argumentName, string.Format(CultureInfo.InvariantCulture, "The complex waveform does not support objects of type {0}.", new object[1] { type }));
	}

	public static Exception InvalidEngineeringFormatString()
	{
		return ExceptionBuilderBase.Format(string.Format(CultureInfo.InvariantCulture, "The format string specified is not a valid format.", new object[0]));
	}

	public static Exception InvalidEngineeringFormat(string argumentName)
	{
		return ExceptionBuilderBase.Format(string.Format(CultureInfo.InvariantCulture, "{0} has an invalid format.", new object[1] { argumentName }));
	}

	public static Exception FipsCompliance(Exception innerException)
	{
		return new InvalidOperationException("The component failed to license. This may be because the current version of Measurement Studio is not FIPS-compliant.  See http://digital.ni.com/express.nsf/bycode/rd86ki for more information.", innerException);
	}

	public static Exception MethodNotSupported()
	{
		return ExceptionBuilderBase.NotSupported("The method or operation is not supported.");
	}

	public static Exception NILMClientNotCreated()
	{
		return ExceptionBuilderBase.DllNotFound("The NI License Manager client DLL was not found.  Reinstall NI License Manager.");
	}

	public static Exception NILMError(int errorCode)
	{
		return ExceptionBuilderBase.Format(string.Format(CultureInfo.InvariantCulture, "NI License Manager error code: {0}", new object[1] { errorCode }));
	}

	public static Exception InvalidLicenseFeature()
	{
		return ExceptionBuilderBase.InvalidArgument("Unknown License Manager feature.");
	}

	public static Exception WaveformTimingDoesNotMatch(string argumentName)
	{
		return ExceptionBuilderBase.InvalidArgument("The timing of one or more waveforms does not match the timing of the current waveform.");
	}

	public static Exception CapacityLessThanNumberOfSamples()
	{
		return ExceptionBuilderBase.ArgumentOutOfRange("The capacity must be equal to or greater than the number of samples in the waveform.");
	}

	public static Exception NotEnoughWaveformCapacity()
	{
		return ExceptionBuilderBase.InvalidArgument("The total number of samples is greater than the maximum waveform capacity.");
	}

	public static Exception TimingMustBeRegularOrNoneForAppend()
	{
		return ExceptionBuilderBase.InvalidOperation("The sample interval mode of the timing of the waveform must be regular or none.");
	}

	public static Exception TimingMustBeIrregular()
	{
		return ExceptionBuilderBase.InvalidOperation("The sample interval mode of the timing of the waveform must be irregular.");
	}

	public static Exception BetaLicenseTypeMismatch()
	{
		return ExceptionBuilderBase.InvalidOperation("Beta assemblies must be used with a Beta license.  If you are using a Release license, update to Release assemblies.");
	}

	public static Exception ReleaseLicenseTypeMismatch()
	{
		return ExceptionBuilderBase.InvalidOperation("Evaluation and Release assemblies must be used with a Release license.  A Beta license is currently activated.");
	}

	public static Exception ComplexInt16PolarValuesNotSupported()
	{
		return ExceptionBuilderBase.NotSupported("Polar values are not supported for the ComplexInt16 data type.");
	}
}
