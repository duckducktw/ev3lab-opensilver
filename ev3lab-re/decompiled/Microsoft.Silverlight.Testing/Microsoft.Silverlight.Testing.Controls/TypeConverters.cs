using System;
using System.ComponentModel;

namespace Microsoft.Silverlight.Testing.Controls;

internal static class TypeConverters
{
	internal static bool CanConvertFrom<T>(Type sourceType)
	{
		if ((object)sourceType == null)
		{
			throw new ArgumentNullException("sourceType");
		}
		if ((object)sourceType != typeof(string))
		{
			return typeof(T).IsAssignableFrom(sourceType);
		}
		return true;
	}

	internal static object ConvertFrom<T>(TypeConverter converter, object value)
	{
		if (value is T)
		{
			return value;
		}
		throw new NotSupportedException();
	}

	internal static bool CanConvertTo<T>(Type destinationType)
	{
		if ((object)destinationType == null)
		{
			throw new ArgumentNullException("destinationType");
		}
		if ((object)destinationType != typeof(string))
		{
			return destinationType.IsAssignableFrom(typeof(T));
		}
		return true;
	}

	internal static object ConvertTo(TypeConverter converter, object value, Type destinationType)
	{
		if ((object)destinationType == null)
		{
			throw new ArgumentNullException("destinationType");
		}
		if (value == null && !destinationType.IsValueType)
		{
			return null;
		}
		if (value != null && destinationType.IsAssignableFrom(value.GetType()))
		{
			return value;
		}
		throw new NotSupportedException();
	}
}
