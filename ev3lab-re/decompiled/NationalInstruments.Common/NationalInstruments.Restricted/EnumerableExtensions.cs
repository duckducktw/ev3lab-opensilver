using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class EnumerableExtensions
{
	public static bool IsEmpty<T>(this IEnumerable<T> collection)
	{
		return !collection.Any();
	}

	public static bool IsEmpty(this IEnumerable collection)
	{
		return collection.Cast<object>().IsEmpty();
	}

	public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T> collection) where T : class
	{
		return collection.Where((T element) => element != null);
	}

	public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
	{
		if (collection == null)
		{
			return;
		}
		foreach (T item in collection)
		{
			action(item);
		}
	}

	public static void ForEach<T>(this IEnumerable collection, Action<T> action)
	{
		if (collection != null)
		{
			collection.Cast<T>().ForEach(action);
		}
	}

	public static void ForEach(this IEnumerable collection, Action<object> action)
	{
		collection.ForEach<object>(action);
	}

	public static int IndexOf<T>(this IEnumerable<T> collection, Func<T, bool> condition)
	{
		int num = 0;
		foreach (T item in collection)
		{
			if (condition(item))
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public static int IndexOf<T>(this IEnumerable<T> collection, T value)
	{
		return collection.IndexOf((T item) => EqualityComparer<T>.Default.Equals(item, value));
	}

	public static int IndexOf(this IEnumerable collection, Func<object, bool> condition)
	{
		return collection.Cast<object>().IndexOf(condition);
	}

	public static int IndexOf(this IEnumerable collection, object value)
	{
		return collection.Cast<object>().IndexOf(value);
	}

	public static void UpdateItem<T>(this IList<T> list, int index, T newItem) where T : class
	{
		bool flag = newItem != null;
		bool flag2 = index < list.Count;
		if (flag && flag2)
		{
			list[index] = newItem;
		}
		else if (flag)
		{
			list.Add(newItem);
		}
		else if (flag2)
		{
			list.RemoveAt(index);
		}
	}

	public static int GetNextIndexValue(this IList<int> indices, ref int index, int minimumIndex = -1)
	{
		do
		{
			index++;
		}
		while (index < indices.Count && indices[index] < minimumIndex);
		if (index >= indices.Count)
		{
			return -1;
		}
		return indices[index];
	}

	public static void DisposeAll<T>(this IEnumerable<T> collection) where T : IDisposable
	{
		collection.ForEach((T d) =>
		{
			d.Dispose();
		});
	}

	public static void AddRange<T>(this ICollection<T> collection, IEnumerable<T> items)
	{
		items.ForEach((T item) =>
		{
			collection.Add(item);
		});
	}

	public static void RemoveRange(this IList list, int index, int count)
	{
		if (count == list.Count)
		{
			list.Clear();
			return;
		}
		for (int num = index + count; num > index; num--)
		{
			int index2 = num - 1;
			list.RemoveAt(index2);
		}
	}

	public static void RemoveAll<T>(this List<T> list, Predicate<T> match)
	{
		for (int num = list.Count - 1; num >= 0; num--)
		{
			T obj = list[num];
			if (match(obj))
			{
				list.RemoveAt(num);
			}
		}
	}

	public static IEnumerable<T> Generate<T>(T initial, Func<T, T> iterate, Func<T, bool> condition)
	{
		T item = initial;
		while (condition(item))
		{
			yield return item;
			item = iterate(item);
		}
	}

	public static IEnumerable<T> GenerateUntilNull<T>(T initial, Func<T, T> iterate) where T : class
	{
		return Generate(initial, iterate, (T item) => !object.ReferenceEquals(item, null));
	}

	public static IEnumerable<T> MakeEnumerable<T>(this T item)
	{
		yield return item;
	}

	public static IEnumerable<T> WrapEnumerable<T>(this IEnumerable<T> collection)
	{
		if (collection == null)
		{
			yield break;
		}
		foreach (T item in collection)
		{
			yield return item;
		}
	}

	public static ReadOnlyCollection<T> ToReadOnlyCollection<T>(this IList<T> list)
	{
		return (list as ReadOnlyCollection<T>) ?? new ReadOnlyCollection<T>(list);
	}
}
