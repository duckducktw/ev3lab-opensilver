using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace NationalInstruments;

public static class TopologicalSortExtensions
{
	public static List<T> TopologicalSort<T>(this List<T> vertices, Func<T, T, bool> greaterThan)
	{
		Collection<KeyValuePair<T, T>> collection = new Collection<KeyValuePair<T, T>>();
		for (int i = 0; i < vertices.Count; i++)
		{
			for (int j = 0; j < vertices.Count; j++)
			{
				if (j != i && greaterThan(vertices[i], vertices[j]))
				{
					collection.Add(new KeyValuePair<T, T>(vertices[i], vertices[j]));
				}
			}
		}
		Collection<T> collection2 = new Collection<T>();
		int k;
		for (k = 0; k < vertices.Count; k++)
		{
			if (!collection.Any((KeyValuePair<T, T> pair) => pair.Value.Equals(vertices[k])))
			{
				collection2.Add(vertices[k]);
			}
		}
		List<T> list = new List<T>();
		while (collection2.Any())
		{
			T val = collection2.First();
			collection2.Remove(val);
			list.Insert(0, val);
			for (int num = 0; num < collection.Count; num++)
			{
				if (collection[num].Key.Equals(val))
				{
					T dest = collection[num].Value;
					collection.RemoveAt(num);
					num--;
					if (!collection.Any((KeyValuePair<T, T> pair) => pair.Value.Equals(dest)))
					{
						collection2.Add(dest);
					}
				}
			}
		}
		return list;
	}
}
