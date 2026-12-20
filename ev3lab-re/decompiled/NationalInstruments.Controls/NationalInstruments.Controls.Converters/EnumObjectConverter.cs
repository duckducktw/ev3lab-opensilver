using System;
using System.ComponentModel;
using System.Globalization;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Converters;

public class EnumObjectConverter<T> : TypeConverter where T : EnumObject
{
	private static readonly string _logCategory = typeof(T).Name + " " + typeof(TypeConverter).Name;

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

	public sealed override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		Type type = ConversionUtility.GetType(value);
		Log.Info(_logCategory, "Converting {0} value '{1}' to type {2}.", type, value, typeof(T));
		string text = value as string;
		object obj;
		if (text != null)
		{
			obj = ConvertStringToObject(context, culture, text);
			obj.GuardParam("value").ParseSuccessful(text, typeof(T));
		}
		else
		{
			obj = base.ConvertFrom(context, culture, value);
		}
		Log.Info(_logCategory, "Successfully converted {0} value '{1}' to {2} instance '{3}'.", type, text, typeof(T), obj);
		return obj;
	}

	public sealed override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		Type type = ConversionUtility.GetType(value);
		Log.Info(_logCategory, "Converting {0} instance '{1}' to type {2}.", type, value, destinationType);
		T val = value as T;
		object obj = (((object)destinationType != typeof(string) || val == null) ? base.ConvertTo(context, culture, value, destinationType) : ConvertToString(context, culture, val));
		obj.GuardParam("value").ConversionSuccessful(value, destinationType);
		Log.Info(_logCategory, "Successfully converted {0} instance '{1}' to {2} value '{3}'.", type, value, destinationType, obj);
		return obj;
	}

	protected virtual T ConvertStringToObject(ITypeDescriptorContext context, CultureInfo culture, string value)
	{
		T result;
		try
		{
			return EnumObject.Parse(typeof(T), value, ignoreCase: true).AssertType<T>(new string[0]);
		}
		catch (ArgumentException arg)
		{
			Log.Warning(_logCategory, typeof(EnumObject).Name + ".Parse failed to convert string value '{0}' to type '{1}': {2}", value, typeof(T), arg);
			result = null;
		}
		return result;
	}

	protected virtual string ConvertToString(ITypeDescriptorContext context, CultureInfo culture, T value)
	{
		return value.ToString();
	}
}
