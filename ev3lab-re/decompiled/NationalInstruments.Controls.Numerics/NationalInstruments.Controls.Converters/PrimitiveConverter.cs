using System;
using System.ComponentModel;
using System.Globalization;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Converters;

public class PrimitiveConverter<TData> : TypeConverter
{
	private static readonly IOpFormat<TData> _formatter = Default<TData>.Formatter;

	public sealed override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if ((object)sourceType != typeof(string))
		{
			return base.CanConvertFrom(context, sourceType);
		}
		return true;
	}

	public sealed override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if ((object)destinationType != typeof(string))
		{
			return base.CanConvertTo(context, destinationType);
		}
		return true;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string input)
		{
			return _formatter.Parse(input, _formatter.RoundTripFormat, CultureInfo.InvariantCulture);
		}
		return base.ConvertFrom(context, culture, value);
	}

	public sealed override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if ((object)destinationType == typeof(string) && value is TData)
		{
			return _formatter.ToString((TData)value, _formatter.RoundTripFormat, CultureInfo.InvariantCulture);
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
