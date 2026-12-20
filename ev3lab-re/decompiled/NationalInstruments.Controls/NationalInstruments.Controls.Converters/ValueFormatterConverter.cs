using System;
using System.ComponentModel;
using System.Globalization;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Converters;

public sealed class ValueFormatterConverter : TypeConverter
{
	internal const string GeneralFormatterPrefix = "General:";

	internal const string LVFormatterPrefix = "LV:";

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if ((object)destinationType != typeof(string))
		{
			return base.CanConvertTo(context, destinationType);
		}
		return true;
	}

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if ((object)sourceType != typeof(string))
		{
			return base.CanConvertFrom(context, sourceType);
		}
		return true;
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (!(value is ValueFormatter valueFormatter))
		{
			return base.ConvertTo(context, culture, value, destinationType);
		}
		return ((object)valueFormatter).ToString();
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string text)
		{
			string trimmedValue = text.Trim();
			return ConvertFrom(trimmedValue);
		}
		return base.ConvertFrom(context, culture, value);
	}

	internal static ValueFormatter ConvertFrom(string trimmedValue)
	{
		if (trimmedValue.OrdinalStartsWith("General:"))
		{
			string format = trimmedValue.Substring("General:".Length).Trim();
			GeneralValueFormatter generalValueFormatter = new GeneralValueFormatter();
			generalValueFormatter.Format = format;
			return generalValueFormatter;
		}
		if (trimmedValue.OrdinalStartsWith("LV:"))
		{
			string format2 = trimmedValue.Substring("LV:".Length).Trim();
			LVValueFormatter lVValueFormatter = new LVValueFormatter();
			lVValueFormatter.Format = format2;
			return lVValueFormatter;
		}
		GeneralValueFormatter generalValueFormatter2 = new GeneralValueFormatter();
		generalValueFormatter2.Format = trimmedValue;
		return generalValueFormatter2;
	}
}
