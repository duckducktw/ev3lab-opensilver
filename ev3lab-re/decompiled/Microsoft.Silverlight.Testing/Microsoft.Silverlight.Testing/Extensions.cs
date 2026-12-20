using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Silverlight.Testing;

internal static class Extensions
{
	public static bool TryGetAssemblyAttribute<T>(this Assembly assembly, out T attribute) where T : Attribute
	{
		Type typeFromHandle = typeof(T);
		attribute = null;
		object[] customAttributes = assembly.GetCustomAttributes(typeFromHandle, inherit: false);
		if (customAttributes.Length > 0)
		{
			attribute = customAttributes[0] as T;
			return attribute != null;
		}
		return false;
	}

	public static Dictionary<K, R> ToTransformedDictionary<T, K, R>(this IEnumerable<T> that, Func<T, K> keySelector, Func<T, R> itemSelector)
	{
		Dictionary<K, R> dictionary = new Dictionary<K, R>();
		foreach (T item in that)
		{
			dictionary[keySelector(item)] = itemSelector(item);
		}
		return dictionary;
	}
}
