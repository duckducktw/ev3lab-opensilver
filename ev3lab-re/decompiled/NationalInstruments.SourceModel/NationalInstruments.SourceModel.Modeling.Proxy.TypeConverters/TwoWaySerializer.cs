using System;
using System.ComponentModel;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

public abstract class TwoWaySerializer<T> : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if ((object)sourceType != typeof(string))
		{
			return (object)sourceType == typeof(T);
		}
		return true;
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		return CanConvertFrom(context, destinationType);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if ((object)value.GetType() == typeof(string))
		{
			return StringToType(context, culture, (string)value);
		}
		if ((object)value.GetType() == typeof(T))
		{
			return value;
		}
		throw new NotSupportedException();
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if ((object)value.GetType() == typeof(string) && (object)destinationType == typeof(T))
		{
			return StringToType(context, culture, (string)value);
		}
		if ((object)value.GetType() == typeof(T) && (object)destinationType == typeof(string))
		{
			return TypeToString(context, culture, (T)value);
		}
		return null;
	}

	protected abstract T StringToType(ITypeDescriptorContext context, CultureInfo culture, string input);

	protected abstract string TypeToString(ITypeDescriptorContext context, CultureInfo culture, T input);
}
