using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class CommonExtensions
{
	private static readonly LazyMap<Type, string> _typeDisplayNames = new LazyMap<Type, string>(BuildDisplayName);

	public static bool Is<T>(this object obj)
	{
		if (obj != null)
		{
			return obj.GetType().IsAssignableTo<T>();
		}
		return false;
	}

	public static bool IsAssignableTo<T>(this Type type)
	{
		return IsAssignableTo(type, typeof(T));
	}

	public static bool IsAssignableTo(this Type type, Type desired)
	{
		if ((object)type != null)
		{
			return desired.IsAssignableFrom(type);
		}
		return false;
	}

	public static TAttribute[] GetCustomAttributes<TAttribute>(this MemberInfo member, bool inherit) where TAttribute : Attribute
	{
		return (TAttribute[])member.GetCustomAttributes(typeof(TAttribute), inherit);
	}

	public static TAttribute[] GetCustomAttributes<TAttribute>(this Assembly assembly) where TAttribute : Attribute
	{
		return (TAttribute[])assembly.GetCustomAttributes(typeof(TAttribute), inherit: false);
	}

	public static TService GetService<TService>(this IServiceProvider serviceProvider) where TService : class
	{
		object service = serviceProvider.GetService(typeof(TService));
		return service.AssertTypeOrNull<TService>(new string[0]);
	}

	public static void IfNotNull<T>(this T item, Action<T> action) where T : class
	{
		if (item != null)
		{
			action(item);
		}
	}

	public static R GetValueOrDefault<T, R>(this T item, Func<T, R> operation) where T : class
	{
		if (item == null)
		{
			return default;
		}
		return operation(item);
	}

	public static R GetValueOrDefault<T, R>(this T item, Func<T, R> operation, R defaultValue) where T : class where R : struct
	{
		if (item == null)
		{
			return defaultValue;
		}
		return operation(item);
	}

	public static bool IsSpecialValue(this double value)
	{
		if (!double.IsInfinity(value))
		{
			return double.IsNaN(value);
		}
		return true;
	}

	public static bool IsSpecialValue(this float value)
	{
		if (!float.IsInfinity(value))
		{
			return float.IsNaN(value);
		}
		return true;
	}

	public static bool OrdinalEqual(this string value, string comparand, bool ignoreCase = true)
	{
		StringComparison ordinalComparison = GetOrdinalComparison(ignoreCase);
		return string.Compare(value, comparand, ordinalComparison) == 0;
	}

	public static bool OrdinalStartsWith(this string value, string start, bool ignoreCase = true)
	{
		StringComparison ordinalComparison = GetOrdinalComparison(ignoreCase);
		return value.StartsWith(start, ordinalComparison);
	}

	public static bool OrdinalEndsWith(this string value, string end, bool ignoreCase = true)
	{
		StringComparison ordinalComparison = GetOrdinalComparison(ignoreCase);
		return value.EndsWith(end, ordinalComparison);
	}

	public static string FormatWithCurrentCulture(this string format, params object[] args)
	{
		return string.Format(CultureInfo.CurrentCulture, format, args);
	}

	public static string GetDisplayName(this Type type)
	{
		if ((object)type != null)
		{
			return _typeDisplayNames[type];
		}
		return null;
	}

	private static StringComparison GetOrdinalComparison(bool ignoreCase)
	{
		if (!ignoreCase)
		{
			return StringComparison.Ordinal;
		}
		return StringComparison.OrdinalIgnoreCase;
	}

	private static string BuildDisplayName(Type type)
	{
		StringBuilder stringBuilder = new StringBuilder();
		AppendTypeName(stringBuilder, type, null);
		return stringBuilder.ToString();
	}

	internal static StringBuilder AppendTypeName(StringBuilder sb, Type type, IList<Type> typeArguments)
	{
		if (type.IsArray)
		{
			Type elementType = type.GetElementType();
			int arrayRank = type.GetArrayRank();
			AppendTypeName(sb, elementType, null);
			sb.Append('[');
			sb.Append(',', arrayRank - 1);
			sb.Append(']');
		}
		else
		{
			string name = type.Name;
			int num = name.LastIndexOf('`');
			int count = ((num < 0) ? name.Length : num);
			sb.Append(type.Name, 0, count);
			AppendTypeArguments(sb, typeArguments ?? ((IList<Type>)type.GetGenericArguments()));
		}
		return sb;
	}

	private static void AppendTypeArguments(StringBuilder sb, IList<Type> typeArguments)
	{
		if (typeArguments.Count <= 0)
		{
			return;
		}
		sb.Append('<');
		foreach (Type typeArgument in typeArguments)
		{
			AppendTypeName(sb, typeArgument, null).Append(',');
		}
		sb[sb.Length - 1] = '>';
	}
}
