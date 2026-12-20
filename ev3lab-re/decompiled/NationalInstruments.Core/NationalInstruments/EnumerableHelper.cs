using System;
using System.Collections.Generic;
using System.Linq;

namespace NationalInstruments;

public static class EnumerableHelper
{
	public static void ForEach<T>(this IEnumerable<T> items, Action<T> action)
	{
		items.VerifyArgumentIsNotNull("items");
		action.VerifyArgumentIsNotNull("action");
		foreach (T item in items)
		{
			action(item);
		}
	}

	public static TResult Inject<TResult, T>(this IEnumerable<T> list, TResult initial, Func<TResult, T, TResult> func)
	{
		list.VerifyArgumentIsNotNull("list");
		func.VerifyArgumentIsNotNull("func");
		TResult val = initial;
		foreach (T item in list)
		{
			val = func(val, item);
		}
		return val;
	}

	public static void AddRange<T>(this ICollection<T> collection, IEnumerable<T> enumeration)
	{
		collection.VerifyArgumentIsNotNull("collection");
		enumeration.VerifyArgumentIsNotNull("enumeration");
		foreach (T item in enumeration)
		{
			collection.Add(item);
		}
	}

	public static IEnumerable<T> Step<T>(this T[] array, int start, int end, int stepSize)
	{
		array.VerifyArgumentIsNotNull("array");
		if (start < 0)
		{
			throw new ArgumentOutOfRangeException("start", "Start index must be greater than or equal to 0.");
		}
		if (start >= array.Length)
		{
			throw new ArgumentOutOfRangeException("start", "Start index must less than then lenght of the array.");
		}
		if (end >= array.Length)
		{
			throw new ArgumentOutOfRangeException("end", "End index must be less than the length of the array.");
		}
		if (end < 0)
		{
			throw new ArgumentOutOfRangeException("end", "End index must be greater than or equal to 0.");
		}
		if (stepSize == 0)
		{
			throw new ArgumentOutOfRangeException("stepSize", "Step size must not be equal to 0.");
		}
		if (stepSize > 0 && end < start)
		{
			throw new ArgumentOutOfRangeException("start", "Start index must be <= end index for stepSize > 0.");
		}
		if (stepSize < 0 && end > start)
		{
			throw new ArgumentOutOfRangeException("end", "End index must be <= start index for stepSize < 0.");
		}
		if (stepSize > 0)
		{
			for (int i = start; i <= end; i += stepSize)
			{
				yield return array[i];
			}
		}
		else
		{
			for (int j = start; j >= end; j += stepSize)
			{
				yield return array[j];
			}
		}
	}

	public static IEnumerable<T> Step<T>(this T[] array, int stepSize)
	{
		if (stepSize > 0)
		{
			return array.Step(0, array.Length - 1, stepSize);
		}
		return array.Step(array.Length - 1, 0, stepSize);
	}

	public static IEnumerable<KeyValuePair<T0, T1>> Zip<T0, T1>(this IEnumerable<T0> first, IEnumerable<T1> second)
	{
		first.VerifyArgumentIsNotNull("first");
		second.VerifyArgumentIsNotNull("second");
		IEnumerator<T0> firstEnum = first.GetEnumerator();
		IEnumerator<T1> secondEnum = second.GetEnumerator();
		while (true)
		{
			bool firstStep = firstEnum.MoveNext();
			bool secondStep = secondEnum.MoveNext();
			if (firstStep && secondStep)
			{
				yield return new KeyValuePair<T0, T1>(firstEnum.Current, secondEnum.Current);
				continue;
			}
			break;
		}
	}

	public static void ReplaceKey<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey oldKey, TKey newKey)
	{
		dictionary.VerifyArgumentIsNotNull("dictionary");
		if (dictionary.TryGetValue(oldKey, out var value))
		{
			dictionary.Remove(oldKey);
			dictionary.Add(newKey, value);
		}
	}

	public static void RemoveKeysWhere<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, Func<TKey, bool> predicate)
	{
		dictionary.VerifyArgumentIsNotNull("dictionary");
		predicate.VerifyArgumentIsNotNull("predicate");
		List<TKey> list = dictionary.Keys.Where(predicate).ToList();
		foreach (TKey item in list)
		{
			dictionary.Remove(item);
		}
	}
}
