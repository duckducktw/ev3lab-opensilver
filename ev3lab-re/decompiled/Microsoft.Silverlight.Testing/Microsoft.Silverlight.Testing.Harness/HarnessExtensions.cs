using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Silverlight.Testing.Harness;

public static class HarnessExtensions
{
	public static void AddRange<TListType>(this IList<TListType> list, IEnumerable<TListType> collection)
	{
		if (list == null || collection == null)
		{
			return;
		}
		foreach (TListType item in collection)
		{
			list.Add(item);
		}
	}

	public static void Replace<TListType>(this IList<TListType> list, IEnumerable<TListType> sequence)
	{
		if (list != null)
		{
			if (sequence == null)
			{
				throw new ArgumentNullException("sequence");
			}
			List<TListType> collection = sequence.ToList();
			list.Clear();
			list.AddRange(collection);
		}
	}
}
