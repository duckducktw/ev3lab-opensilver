using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;

namespace NationalInstruments.Controls.Converters;

public class RingDictionaryConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if ((object)sourceType == typeof(string))
		{
			return true;
		}
		if ((object)sourceType == typeof(Dictionary<string, object>))
		{
			return true;
		}
		return base.CanConvertFrom(context, sourceType);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string text)
		{
			RingDict ringDict = new RingDict();
			string[] array = text.Split(new char[1] { ',' });
			for (int i = 0; i < array.Length; i += 2)
			{
				string key = array[i];
				string value2 = string.Empty;
				if (i < array.Length - 1)
				{
					value2 = array[i + 1];
				}
				ringDict.Add(key, value2);
			}
			return ringDict;
		}
		if (value is Dictionary<string, object>)
		{
			return value;
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if ((object)destinationType == typeof(string))
		{
			return true;
		}
		if ((object)destinationType == typeof(Dictionary<string, object>))
		{
			return true;
		}
		return base.CanConvertTo(context, destinationType);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		RingDict ringDict = value as RingDict;
		if (ringDict != null && (object)destinationType == typeof(string))
		{
			return ringDict.ToString();
		}
		if (ringDict != null && (object)destinationType == typeof(Dictionary<string, object>))
		{
			return ringDict;
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
