using System;
using System.Collections.Generic;

namespace Microsoft.Silverlight.Testing.Controls;

internal static class EnumerableExtensions
{
	public static IEnumerable<T> Iterate<T>(T value, Func<T, T> next)
	{
		while (true)
		{
			yield return value;
			value = next(value);
		}
	}

	public static IEnumerable<T> Prepend<T>(this IEnumerable<T> that, T value)
	{
		if (that == null)
		{
			throw new ArgumentNullException("that");
		}
		yield return value;
		foreach (T item in that)
		{
			yield return item;
		}
	}

	public static IEnumerable<R> Zip<T0, T1, R>(IEnumerable<T0> enumerable0, IEnumerable<T1> enumerable1, Func<T0, T1, R> func)
	{
		IEnumerator<T0> enumerator0 = enumerable0.GetEnumerator();
		IEnumerator<T1> enumerator1 = enumerable1.GetEnumerator();
		while (enumerator0.MoveNext() && enumerator1.MoveNext())
		{
			yield return func(enumerator0.Current, enumerator1.Current);
		}
	}
}
