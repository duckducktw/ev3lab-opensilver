using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;

namespace NationalInstruments.Internal;

internal class WaveformTimingConverter : TypeConverter
{
	private const string RegularPrefix = "Regular";

	private const string NonePrefix = "None";

	private string GetListSeparator(CultureInfo culture)
	{
		if (culture == null)
		{
			culture = Thread.CurrentThread.CurrentCulture;
		}
		return culture.TextInfo.ListSeparator;
	}

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if ((object)sourceType == typeof(string))
		{
			return true;
		}
		return base.CanConvertFrom(context, sourceType);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value != null && CanConvertFrom(context, value.GetType()) && value is string)
		{
			string value2 = value as string;
			return ConvertValueFromString(context, culture, value2);
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if ((object)destinationType == typeof(InstanceDescriptor) || (object)destinationType == typeof(string))
		{
			return true;
		}
		return base.CanConvertTo(context, destinationType);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (CanConvertTo(context, destinationType) && value != null)
		{
			WaveformTiming timing = (WaveformTiming)value;
			if ((object)destinationType == typeof(string))
			{
				return ConvertValueToString(context, culture, timing);
			}
			if ((object)destinationType == typeof(InstanceDescriptor))
			{
				return GetInstanceDescriptor(timing);
			}
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}

	protected InstanceDescriptor CreateStaticMethodDescriptor(string methodName, Type[] parameterTypes, object[] parameters)
	{
		MethodInfo method = typeof(WaveformTiming).GetMethod(methodName, BindingFlags.Static | BindingFlags.Public, null, parameterTypes, null);
		return new InstanceDescriptor(method, parameters, b: true);
	}

	private InstanceDescriptor GetInstanceDescriptor(WaveformTiming timing)
	{
		InstanceDescriptor result = null;
		if (timing.SampleIntervalMode == WaveformSampleIntervalMode.Regular)
		{
			if (timing.HasTimeStamp)
			{
				if (timing.TimeOffset != TimeSpan.Zero)
				{
					Type[] parameterTypes = new Type[3]
					{
						typeof(TimeSpan),
						typeof(DateTime),
						typeof(TimeSpan)
					};
					object[] parameters = new object[3] { timing.SampleInterval, timing.TimeStamp, timing.TimeOffset };
					result = CreateStaticMethodDescriptor("CreateWithRegularInterval", parameterTypes, parameters);
				}
				else
				{
					Type[] parameterTypes = new Type[2]
					{
						typeof(TimeSpan),
						typeof(DateTime)
					};
					object[] parameters = new object[2] { timing.SampleInterval, timing.TimeStamp };
					result = CreateStaticMethodDescriptor("CreateWithRegularInterval", parameterTypes, parameters);
				}
			}
			else if (timing.TimeOffset != TimeSpan.Zero)
			{
				Type[] parameterTypes = new Type[2]
				{
					typeof(TimeSpan),
					typeof(TimeSpan)
				};
				object[] parameters = new object[2] { timing.SampleInterval, timing.TimeOffset };
				result = CreateStaticMethodDescriptor("CreateWithRegularInterval", parameterTypes, parameters);
			}
			else
			{
				Type[] parameterTypes = new Type[1] { typeof(TimeSpan) };
				object[] parameters = new object[1] { timing.SampleInterval };
				result = CreateStaticMethodDescriptor("CreateWithRegularInterval", parameterTypes, parameters);
			}
		}
		else if (timing.SampleIntervalMode == WaveformSampleIntervalMode.None)
		{
			if (timing.HasTimeStamp)
			{
				if (timing.TimeOffset != TimeSpan.Zero)
				{
					Type[] parameterTypes = new Type[2]
					{
						typeof(DateTime),
						typeof(TimeSpan)
					};
					object[] parameters = new object[2] { timing.TimeStamp, timing.TimeOffset };
					result = CreateStaticMethodDescriptor("CreateWithNoInterval", parameterTypes, parameters);
				}
				else
				{
					Type[] parameterTypes = new Type[1] { typeof(DateTime) };
					object[] parameters = new object[1] { timing.TimeStamp };
					result = CreateStaticMethodDescriptor("CreateWithNoInterval", parameterTypes, parameters);
				}
			}
			else
			{
				Type[] parameterTypes = new Type[1] { typeof(TimeSpan) };
				object[] parameters = new object[1] { timing.TimeOffset };
				result = CreateStaticMethodDescriptor("CreateWithNoInterval", parameterTypes, parameters);
			}
		}
		return result;
	}

	private WaveformTiming ConvertValueFromString(ITypeDescriptorContext context, CultureInfo culture, string value)
	{
		TypeConverter converter = TypeDescriptor.GetConverter(typeof(TimeSpan));
		TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(DateTime));
		WaveformTiming waveformTiming = null;
		Match match = Regex.Match(value, "^(\\w+):\\s*(.*)");
		if (match.Success && match.Groups.Count == 3)
		{
			string value2 = match.Groups[1].Value;
			string value3 = match.Groups[2].Value;
			string listSeparator = GetListSeparator(culture);
			string[] array = Regex.Split(value3, listSeparator + "\\s*");
			if (value2 == "Regular" && array.Length > 0)
			{
				TimeSpan sampleInterval = (TimeSpan)TypeDescriptor.ConvertFromString(converter, context, culture, array[0]);
				if (array.Length == 3)
				{
					DateTime timeStamp = (DateTime)TypeDescriptor.ConvertFromString(converter2, context, culture, array[1]);
					TimeSpan timeOffset = (TimeSpan)TypeDescriptor.ConvertFromString(converter, context, culture, array[2]);
					waveformTiming = WaveformTiming.CreateWithRegularInterval(sampleInterval, timeStamp, timeOffset);
				}
				else if (array.Length == 2)
				{
					TimeSpan timeOffset2;
					try
					{
						timeOffset2 = (TimeSpan)TypeDescriptor.ConvertFromString(converter, context, culture, array[1]);
					}
					catch
					{
						DateTime timeStamp2 = (DateTime)TypeDescriptor.ConvertFromString(converter2, context, culture, array[1]);
						return WaveformTiming.CreateWithRegularInterval(sampleInterval, timeStamp2);
					}
					waveformTiming = WaveformTiming.CreateWithRegularInterval(sampleInterval, timeOffset2);
				}
				else if (array.Length == 1)
				{
					waveformTiming = WaveformTiming.CreateWithRegularInterval(sampleInterval);
				}
			}
			else if (value2 == "None" && array.Length > 0)
			{
				if (array.Length == 2)
				{
					DateTime timeStamp3 = (DateTime)TypeDescriptor.ConvertFromString(converter2, context, culture, array[0]);
					TimeSpan timeOffset3 = (TimeSpan)TypeDescriptor.ConvertFromString(converter, context, culture, array[1]);
					waveformTiming = WaveformTiming.CreateWithNoInterval(timeStamp3, timeOffset3);
				}
				if (array.Length == 1)
				{
					TimeSpan timeOffset4;
					try
					{
						timeOffset4 = (TimeSpan)TypeDescriptor.ConvertFromString(converter, context, culture, array[0]);
					}
					catch
					{
						DateTime timeStamp4 = (DateTime)TypeDescriptor.ConvertFromString(converter2, context, culture, array[0]);
						return WaveformTiming.CreateWithNoInterval(timeStamp4);
					}
					waveformTiming = WaveformTiming.CreateWithNoInterval(timeOffset4);
				}
			}
		}
		if (waveformTiming == null)
		{
			GetConvertFromException(value);
		}
		return waveformTiming;
	}

	private new static void GetConvertFromException(object value)
	{
		throw new NotSupportedException();
	}

	private string ConvertValueToString(ITypeDescriptorContext context, CultureInfo culture, WaveformTiming timing)
	{
		TypeConverter converter = TypeDescriptor.GetConverter(typeof(TimeSpan));
		TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(DateTime));
		string result = null;
		string listSeparator = GetListSeparator(culture);
		string text = TypeDescriptor.ConvertToString(converter, context, culture, timing.TimeOffset);
		if (timing.SampleIntervalMode == WaveformSampleIntervalMode.Regular)
		{
			string text2 = TypeDescriptor.ConvertToString(converter, context, culture, timing.SampleInterval);
			if (!timing.HasTimeStamp)
			{
				result = ((!(timing.TimeOffset != TimeSpan.Zero)) ? string.Format(culture, "{0}: {1}", new object[2] { "Regular", text2 }) : string.Format(culture, "{0}: {1}{2} {3}", new object[4] { "Regular", text2, listSeparator, text }));
			}
			else
			{
				string text3 = TypeDescriptor.ConvertToString(converter2, context, culture, timing.TimeStamp);
				result = ((!(timing.TimeOffset != TimeSpan.Zero)) ? string.Format(culture, "{0}: {1}{2} {3}", new object[4] { "Regular", text2, listSeparator, text3 }) : string.Format(culture, "{0}: {1}{2} {3}{4} {5}", new object[6] { "Regular", text2, listSeparator, text3, listSeparator, text }));
			}
		}
		else if (timing.SampleIntervalMode == WaveformSampleIntervalMode.None)
		{
			if (timing.HasTimeStamp)
			{
				string text4 = TypeDescriptor.ConvertToString(converter2, context, culture, timing.TimeStamp);
				result = ((!(timing.TimeOffset != TimeSpan.Zero)) ? string.Format(culture, "{0}: {1}", new object[2] { "None", text4 }) : string.Format(culture, "{0}: {1}{2} {3}", new object[4] { "None", text4, listSeparator, text }));
			}
			else
			{
				result = string.Format(culture, "{0}: {1}", new object[2] { "None", text });
			}
		}
		return result;
	}
}
