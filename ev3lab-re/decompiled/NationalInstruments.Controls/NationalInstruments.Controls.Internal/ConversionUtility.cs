using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Windows;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal static class ConversionUtility
{
	private sealed class AggregateTypeConverter
	{
		private readonly Type _type;

		private readonly TypeConverter[] _converters;

		private readonly string _converterNames;

		public AggregateTypeConverter(Type type)
		{
			Log.Verbose("Conversion", "Searching for type converters defined on type {0}.", type);
			TypeConverter[] array = (from converterType in (from attribute in CommonExtensions.GetCustomAttributes<TypeConverterAttribute>(type, inherit: true)
					select Type.GetType(attribute.ConverterTypeName, throwOnError: false)).WhereNotNull()
				select Activator.CreateInstance(converterType)).OfType<TypeConverter>().ToArray();
			_type = type;
			_converters = ((array.Length == 0) ? Default<TypeConverter>.EmptyArray : array);
			_converterNames = string.Join(", ", (IEnumerable<TypeConverter>)array);
		}

		public object ConvertFrom(object source, Type sourceType)
		{
			Log.Verbose("Conversion", "Trying the following type converters to convert {0} value '{1}' to type {2}: {3}", sourceType, source, _type, _converterNames);
			IEnumerable<object> source2 = from typeConverter in _converters
				where typeConverter.CanConvertFrom(sourceType)
				select typeConverter.ConvertFrom(source);
			return source2.FirstOrDefault();
		}
	}

	private const string LogCategory = "Conversion";

	private const ConversionResult InvalidConversionResult = ConversionResult.LossOfIdentity;

	private static Dictionary<string, Type> _basicTypes;

	private static readonly LazyMap<Type, AggregateTypeConverter> _typeConverters = new LazyMap<Type, AggregateTypeConverter>((Type type) => new AggregateTypeConverter(type));

	private static readonly IGenericMaker<Func<object, Pair<object, ConversionResult>>> _descriptorConversionMaker = GenericMemberUtility.CreateMethodMaker<object, Pair<object, ConversionResult>>(new Expression<Func<Pair<object, ConversionResult>>>[1]
	{
		() => TryDescriptorConversion<double, double>(null)
	});

	public static Type GetType(object value)
	{
		return value.GetValueOrDefault((object source) => source.GetType()) ?? typeof(object);
	}

	public static Type GetNamedType(string typeName)
	{
		typeName = typeName.Trim();
		if (_basicTypes == null)
		{
			_basicTypes = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
			Type[] array = new Type[12]
			{
				typeof(byte),
				typeof(ushort),
				typeof(uint),
				typeof(ulong),
				typeof(sbyte),
				typeof(short),
				typeof(int),
				typeof(long),
				typeof(float),
				typeof(double),
				typeof(DateTime),
				typeof(TimeSpan)
			};
			Type[] array2 = array;
			foreach (Type type in array2)
			{
				_basicTypes.Add(type.Name, type);
				_basicTypes.Add(type.FullName, type);
			}
			_basicTypes.Add("Int8", typeof(sbyte));
			_basicTypes.Add("UInt8", typeof(byte));
		}
		if (!_basicTypes.TryGetValue(typeName, out var value))
		{
			return Type.GetType(typeName, throwOnError: false, ignoreCase: true);
		}
		return value;
	}

	public static string GetListSeparator(IFormatProvider formatProvider)
	{
		CultureInfo cultureInfo = (formatProvider as CultureInfo) ?? CultureInfo.CurrentCulture;
		return cultureInfo.TextInfo.ListSeparator;
	}

	public static string RemoveWhitespace(string input)
	{
		return Regex.Replace(input, "\\s+", string.Empty);
	}

	public static void Separate(string input, string separator, out string beforeSeparator, out string afterSeparator)
	{
		int num = input.IndexOf(separator, StringComparison.CurrentCultureIgnoreCase);
		if (num >= 0)
		{
			beforeSeparator = input.Substring(0, num);
			afterSeparator = input.Substring(num + separator.Length);
		}
		else
		{
			beforeSeparator = input;
			afterSeparator = string.Empty;
		}
	}

	public static T ConvertToType<T>(object source)
	{
		object obj = ConvertToType(source, typeof(T), out var _);
		return (T)obj;
	}

	public static object ConvertToType(object source, Type targetType)
	{
		ConversionResult conversionResult;
		return ConvertToType(source, targetType, out conversionResult);
	}

	public static object ConvertToType(object source, Type targetType, out ConversionResult conversionResult)
	{
		Type type = GetType(source);
		Type underlyingType = Nullable.GetUnderlyingType(targetType);
		string text = source as string;
		Log.Verbose("Conversion", "Converting {0} value '{1}' to type {2}.", type, source, targetType);
		object obj;
		if (object.ReferenceEquals(source, DependencyProperty.UnsetValue) || (source == null && (!targetType.IsValueType || (object)underlyingType != null)) || (source != null && CommonExtensions.IsAssignableTo(type, targetType)))
		{
			Log.Verbose("Conversion", "{0} value '{1}' can be assigned directly to type {2}.", type, object.ReferenceEquals(source, DependencyProperty.UnsetValue) ? "UnsetValue" : source, targetType);
			obj = source;
			conversionResult = ConversionResult.Lossless;
		}
		else if (text != null && targetType.IsEnum)
		{
			Log.Verbose("Conversion", "Parsing string value '{0}' into enum type {1}.", source, targetType);
			obj = Enum.Parse(targetType, text, ignoreCase: true);
			conversionResult = ConversionResult.Lossless;
		}
		else
		{
			object obj2 = null;
			conversionResult = ConversionResult.LossOfIdentity;
			Func<object, Pair<object, ConversionResult>> func = _descriptorConversionMaker.Make(type, targetType);
			if (func != null)
			{
				Pair<object, ConversionResult> pair = func(source);
				if (pair.Item2 != ConversionResult.LossOfIdentity)
				{
					conversionResult = pair.Item2;
					obj2 = pair.Item1;
				}
			}
			if (obj2 == null)
			{
				AggregateTypeConverter aggregateTypeConverter = _typeConverters[targetType];
				obj2 = aggregateTypeConverter.ConvertFrom(source, type);
			}
			if (obj2 == null && (object)underlyingType != null)
			{
				obj2 = ConvertToType(source, underlyingType, out conversionResult);
			}
			if (obj2 == null)
			{
				Log.Verbose("Conversion", "Calling {0}.ChangeType to convert {1} value '{2}' to type {3}.", typeof(Convert), type, source, targetType);
				obj2 = Convert.ChangeType(source, targetType, CultureInfo.InvariantCulture);
			}
			obj = obj2;
			if (conversionResult == ConversionResult.LossOfIdentity && obj != null)
			{
				conversionResult = ConversionResult.Lossless;
			}
		}
		Log.Verbose("Conversion", "Successfully converted {0} value '{1}' to {2} result '{3}'.", type, source, targetType, obj);
		return obj;
	}

	public static ConversionResult TryConvertToType(object source, Type targetType, out object result)
	{
		ConversionResult conversionResult;
		try
		{
			result = ConvertToType(source, targetType, out conversionResult);
		}
		catch (InvalidCastException)
		{
			result = null;
			return ConversionResult.LossOfIdentity;
		}
		catch (OverflowException)
		{
			result = null;
			return ConversionResult.LossOfRange;
		}
		return conversionResult;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Called through DescriptorConversionMaker.")]
	private static Pair<object, ConversionResult> TryDescriptorConversion<T, R>(object original)
	{
		IOpConversion<T, R> converter = DataTypeDescriptors.GetConverter<T, R>();
		if (converter == null)
		{
			return Pair.Create<object, ConversionResult>(null, ConversionResult.LossOfIdentity);
		}
		Log.Verbose("Conversion", "Converting {0} value '{1}' to type {2} using IOpConversion '{3}'.", typeof(T), original, typeof(R), converter);
		T value = original.AssertType<T>(new string[0]);
		ConversionResult conversionResult = converter.TryConvert(value, out var result);
		bool flag = conversionResult != ConversionResult.LossOfIdentity;
		Log.Verbose("Conversion", "IOpConversion '{0}' converted {1} value '{2}' to {3} value {4} with result {5} ({6}).", converter, typeof(T), original, typeof(R), result, conversionResult, flag ? "invalid" : "valid");
		return Pair.Create((object)result, conversionResult);
	}
}
