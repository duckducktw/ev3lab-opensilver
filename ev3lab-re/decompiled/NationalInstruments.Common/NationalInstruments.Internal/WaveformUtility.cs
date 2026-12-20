using System;
using NationalInstruments.Restricted;

namespace NationalInstruments.Internal;

internal class WaveformUtility
{
	private static readonly Type[] ValidSampleTypes = new Type[11]
	{
		typeof(byte),
		typeof(sbyte),
		typeof(decimal),
		typeof(float),
		typeof(double),
		typeof(short),
		typeof(ushort),
		typeof(int),
		typeof(uint),
		typeof(long),
		typeof(ulong)
	};

	private static readonly Type[] ValidComplexSampleTypes = new Type[2]
	{
		typeof(ComplexDouble),
		typeof(ComplexInt16)
	};

	private WaveformUtility()
	{
	}

	public static bool IsValidSampleType(Type sampleType)
	{
		return Array.IndexOf(ValidSampleTypes, sampleType) >= 0;
	}

	public static bool IsValidComplexSampleType(Type sampleComplexType)
	{
		return Array.IndexOf(ValidComplexSampleTypes, sampleComplexType) >= 0;
	}

	public static void VerifyArray1D(Array array)
	{
		if (array == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("array");
		}
		if (array.Rank != 1)
		{
			throw ExceptionBuilderBase.InvalidArgument("array");
		}
	}

	public static void VerifyArray1DIsAssignable(Array array, Type type)
	{
		VerifyArray1D(array);
		if (!array.GetType().GetElementType().IsAssignableFrom(type))
		{
			throw ExceptionBuilder.InvalidCast(array.GetType().GetElementType(), type);
		}
	}

	public static void VerifyArray2D(Array array)
	{
		if (array == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("array");
		}
		if (array.Rank != 2)
		{
			throw ExceptionBuilderBase.InvalidArgument("array");
		}
	}

	public static bool AllTimeStampsValid(WaveformTiming timing, int sampleCount)
	{
		if (timing.HasTimeStamp && timing.SampleIntervalMode == WaveformSampleIntervalMode.Regular)
		{
			try
			{
				long num = checked(timing.StartTime.Ticks + timing.SampleInterval.Ticks * sampleCount);
				DateTime maxValue = DateTime.MaxValue;
				if (num > maxValue.Ticks)
				{
					return false;
				}
			}
			catch (OverflowException)
			{
				return false;
			}
		}
		return true;
	}

	public static string GetExtendedStringProperty(ExtendedPropertyDictionary extendedProperties, string key)
	{
		string result = string.Empty;
		if (extendedProperties.Contains(key) && extendedProperties[key] is string)
		{
			result = extendedProperties[key] as string;
		}
		return result;
	}

	public static void SetExtendedStringProperty(ExtendedPropertyDictionary extendedProperties, string key, string newValue, string defaultValue)
	{
		if (!extendedProperties.Contains(key) || !(extendedProperties[key] is string))
		{
			extendedProperties[key] = defaultValue;
		}
		extendedProperties[key] = newValue;
	}
}
