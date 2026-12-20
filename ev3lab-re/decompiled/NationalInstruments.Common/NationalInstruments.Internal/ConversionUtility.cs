using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;
using NationalInstruments.Restricted;

namespace NationalInstruments.Internal;

internal static class ConversionUtility
{
	private sealed class AggregateTypeConverter
	{
		private static readonly TypeConverter[] EmptyTypeConverters = new TypeConverter[0];

		private readonly Type _type;

		private readonly TypeConverter[] _converters;

		private readonly string _converterNames;

		public AggregateTypeConverter(Type type)
		{
			Log.Verbose("Conversion", "Searching for type converters defined on type {0}.", type);
			List<TypeConverter> list = new List<TypeConverter>();
			object[] customAttributes = type.GetCustomAttributes(typeof(TypeConverterAttribute), inherit: true);
			for (int i = 0; i < customAttributes.Length; i++)
			{
				TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)customAttributes[i];
				Type type2 = Type.GetType(typeConverterAttribute.ConverterTypeName, throwOnError: false);
				TypeConverter typeConverter = (((object)type2 == null) ? null : (Activator.CreateInstance(type2) as TypeConverter));
				if (typeConverter != null)
				{
					list.Add(typeConverter);
				}
			}
			_type = type;
			_converters = ((list.Count == 0) ? EmptyTypeConverters : list.ToArray());
			for (int j = 0; j < _converters.Length; j++)
			{
				if (j > 0)
				{
					_converterNames += ", ";
				}
				_converterNames += _converters[j].ToString();
			}
		}

		public object ConvertFrom(object source, Type sourceType)
		{
			Log.Verbose("Conversion", "Trying the following type converters to convert {0} value '{1}' to type {2}: {3}", sourceType, source, _type, _converterNames);
			object obj = null;
			int num = 0;
			while (obj == null && num < _converters.Length)
			{
				TypeConverter typeConverter = _converters[num];
				if (typeConverter.CanConvertFrom(sourceType))
				{
					obj = typeConverter.ConvertFrom(source);
				}
				num++;
			}
			return obj;
		}

		public override string ToString()
		{
			return _converterNames;
		}
	}

	private const string LogCategory = "Conversion";

	private static readonly LazyMap<Type, AggregateTypeConverter> TypeConverters = new LazyMap<Type, AggregateTypeConverter>((Type type) => new AggregateTypeConverter(type));

	public static Type GetType(object value)
	{
		return (value == null) ? typeof(object) : value.GetType();
	}

	public static string GetListSeparator(IFormatProvider formatProvider)
	{
		CultureInfo cultureInfo = (formatProvider as CultureInfo) ?? CultureInfo.CurrentCulture;
		return cultureInfo.TextInfo.ListSeparator;
	}

	public static string RemoveWhitespace(string input)
	{
		return Regex.Replace(input ?? "", "\\s+", "");
	}

	public static bool Separate(string input, string separator, out string beforeSeparator, out string afterSeparator)
	{
		if (input == null)
		{
			input = "";
		}
		if (separator == null)
		{
			separator = "!" + input;
		}
		int num = input.IndexOf(separator, StringComparison.CurrentCultureIgnoreCase);
		bool flag = num >= 0;
		if (flag)
		{
			beforeSeparator = input.Substring(0, num);
			afterSeparator = input.Substring(num + separator.Length);
		}
		else
		{
			beforeSeparator = input;
			afterSeparator = "";
		}
		return flag;
	}

	public static T[] ToArray<T>(IList<T> list)
	{
		T[] array = new T[list.Count];
		list.CopyTo(array, 0);
		return array;
	}

	public static T ConvertToType<T>(object source)
	{
		object obj = ConvertToType(source, typeof(T));
		return (T)obj;
	}

	public static object ConvertToType(object source, Type targetType)
	{
		Type type = GetType(source);
		string text = source as string;
		Log.Verbose("Conversion", "Converting {0} value '{1}' to type {2}.", type, source, targetType);
		object obj;
		if ((source == null && !targetType.IsValueType) || (source != null && targetType.IsAssignableFrom(type)))
		{
			Log.Verbose("Conversion", "{0} value '{1}' can be assigned directly to type {2}.", type, source, targetType);
			obj = source;
		}
		else if (text != null && targetType.IsEnum)
		{
			Log.Verbose("Conversion", "Parsing string value '{0}' into enum type {1}.", source, targetType);
			obj = Enum.Parse(targetType, text, ignoreCase: true);
		}
		else
		{
			object obj2 = null;
			if (obj2 == null)
			{
				AggregateTypeConverter aggregateTypeConverter = TypeConverters[targetType];
				obj2 = aggregateTypeConverter.ConvertFrom(source, type);
			}
			if (obj2 == null)
			{
				Log.Verbose("Conversion", "Calling {0}.ChangeType to convert {1} value '{2}' to type {3}.", typeof(Convert), type, source, targetType);
				obj2 = Convert.ChangeType(source, targetType, CultureInfo.CurrentCulture);
			}
			obj = obj2;
		}
		Log.Verbose("Conversion", "Successfully converted {0} value '{1}' to {2} result '{3}'.", type, source, targetType, obj);
		return obj;
	}
}
