using System.Globalization;
using NationalInstruments.Restricted;

namespace System.ComponentModel;

internal static class TypeDescriptor
{
	public static TypeConverter GetConverter(Type type)
	{
		throw new NotSupportedException();
	}

	public static object ConvertFromString(this TypeConverter converter, ITypeDescriptorContext context, CultureInfo culture, string value)
	{
		return converter.ConvertFrom(context, culture, value);
	}

	public static string ConvertToString(this TypeConverter converter, ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		return converter.ConvertTo(context, culture, value, typeof(string)).AssertType<string>(new string[0]);
	}
}
