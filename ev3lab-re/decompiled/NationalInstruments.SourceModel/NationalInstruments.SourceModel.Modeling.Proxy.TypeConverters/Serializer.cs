using System;
using System.ComponentModel;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

public abstract class Serializer<T> : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		return (object)sourceType == typeof(T);
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		return (object)destinationType == typeof(string);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if ((object)value.GetType() == typeof(T))
		{
			return TypeToString(context, culture, (T)value);
		}
		return null;
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if ((object)value.GetType() == typeof(T) && (object)destinationType == typeof(string))
		{
			return TypeToString(context, culture, (T)value);
		}
		return null;
	}

	protected abstract string TypeToString(ITypeDescriptorContext context, CultureInfo culture, T input);
}
