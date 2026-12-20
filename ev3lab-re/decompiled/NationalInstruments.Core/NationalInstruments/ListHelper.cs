using System;
using System.Collections.Generic;

namespace NationalInstruments;

public static class ListHelper
{
	private class ReferenceEqualityComparer<T> : IEqualityComparer<T>
	{
		public bool Equals(T x, T y)
		{
			return object.ReferenceEquals(x, y);
		}

		public int GetHashCode(T obj)
		{
			return obj.GetHashCode();
		}
	}

	public static void DeleteWhere<T>(this List<T> list, Func<T, bool> predicate)
	{
		list.VerifyArgumentIsNotNull("list");
		predicate.VerifyArgumentIsNotNull("predicate");
		for (int i = 0; i < list.Count; i++)
		{
			if (predicate(list[i]))
			{
				list.RemoveAt(i);
				i--;
			}
		}
	}

	public static T Find<T>(this IList<T> list, Predicate<T> match)
	{
		list.VerifyArgumentIsNotNull("list");
		match.VerifyArgumentIsNotNull("match");
		foreach (T item in list)
		{
			if (match(item))
			{
				return item;
			}
		}
		return default;
	}

	public static int FindIndex<T>(this IList<T> list, Predicate<T> match)
	{
		list.VerifyArgumentIsNotNull("list");
		if (list.Count == 0)
		{
			return -1;
		}
		return list.FindIndex(0, match);
	}

	public static int FindIndex<T>(this IList<T> list, int startIndex, Predicate<T> match)
	{
		return list.FindIndex(startIndex, list.Count - startIndex, match);
	}

	public static int FindIndex<T>(this IList<T> list, int startIndex, int count, Predicate<T> match)
	{
		list.VerifyArgumentIsNotNull("list");
		match.VerifyArgumentIsNotNull("match");
		startIndex.Verify(startIndex < list.Count, ExceptionGenerator.ArgumentOutOfRange, "startIndex");
		count.Verify(count >= 0 && startIndex <= list.Count - count, ExceptionGenerator.ArgumentOutOfRange, "count");
		int num = startIndex + count;
		for (int i = startIndex; i < num; i++)
		{
			if (match(list[i]))
			{
				return i;
			}
		}
		return -1;
	}

	public static bool UnorderedReferenceEquals<T>(this IList<T> listA, IList<T> listB)
	{
		listA.VerifyArgumentIsNotNull("listA");
		listB.VerifyArgumentIsNotNull("listB");
		if (listA.Count != listB.Count)
		{
			return false;
		}
		Dictionary<T, int> dictionary = new Dictionary<T, int>(new ReferenceEqualityComparer<T>());
		foreach (T listum in listA)
		{
			if (dictionary.TryGetValue(listum, out var value))
			{
				dictionary[listum] = value + 1;
			}
			else
			{
				dictionary.Add(listum, 1);
			}
		}
		foreach (T item in listB)
		{
			if (dictionary.TryGetValue(item, out var value2))
			{
				if (value2 == 0)
				{
					return false;
				}
				dictionary[item] = value2 - 1;
				continue;
			}
			return false;
		}
		foreach (int value3 in dictionary.Values)
		{
			if (value3 != 0)
			{
				return false;
			}
		}
		return true;
	}
}
