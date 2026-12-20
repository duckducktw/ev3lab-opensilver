using System;
using System.ComponentModel;

namespace Expression.Samples.Interactivity.DataHelpers;

public static class ConverterHelper
{
	public static object ConvertToType(object value, Type type)
	{
		if (value == null)
		{
			return null;
		}
		if (type.IsAssignableFrom(value.GetType()))
		{
			return value;
		}
		TypeConverter typeConverter = GetTypeConverter(type);
		if (typeConverter != null && typeConverter.CanConvertFrom(value.GetType()))
		{
			value = typeConverter.ConvertFrom(value);
			return value;
		}
		return null;
	}

	public static TypeConverter GetTypeConverter(Type type)
	{
		TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)Attribute.GetCustomAttribute(type, typeof(TypeConverterAttribute), inherit: false);
		if (typeConverterAttribute != null)
		{
			try
			{
				Type type2 = Type.GetType(typeConverterAttribute.ConverterTypeName, throwOnError: false);
				if ((object)type2 != null)
				{
					return Activator.CreateInstance(type2) as TypeConverter;
				}
			}
			catch
			{
			}
		}
		return new ConvertFromStringConverter(type);
	}
}
