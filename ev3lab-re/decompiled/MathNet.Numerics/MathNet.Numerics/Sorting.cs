using System;
using System.Collections.Generic;

namespace MathNet.Numerics;

public static class Sorting
{
	public static void Sort<T>(IList<T> keys)
	{
		Sort(keys, Comparer<T>.Default);
	}

	public static void Sort<TKey, TItem>(IList<TKey> keys, IList<TItem> items)
	{
		Sort(keys, items, Comparer<TKey>.Default);
	}

	public static void Sort<TKey, TItem1, TItem2>(IList<TKey> keys, IList<TItem1> items1, IList<TItem2> items2)
	{
		Sort(keys, items1, items2, Comparer<TKey>.Default);
	}

	public static void Sort<T>(IList<T> keys, int index, int count)
	{
		Sort(keys, index, count, Comparer<T>.Default);
	}

	public static void Sort<T>(IList<T> keys, IComparer<T> comparer)
	{
		if (keys == null)
		{
			throw new ArgumentNullException("keys");
		}
		if (comparer == null)
		{
			throw new ArgumentNullException("comparer");
		}
		if (keys.Count <= 1)
		{
			return;
		}
		if (keys.Count == 2)
		{
			if (comparer.Compare(keys[0], keys[1]) > 0)
			{
				Swap(keys, 0, 1);
			}
		}
		else if (keys is List<T> list)
		{
			list.Sort(comparer);
		}
		else if (keys is T[] array)
		{
			Array.Sort(array, comparer);
		}
		else
		{
			QuickSort(keys, comparer, 0, keys.Count - 1);
		}
	}

	public static void Sort<TKey, TItem>(IList<TKey> keys, IList<TItem> items, IComparer<TKey> comparer)
	{
		if (keys == null)
		{
			throw new ArgumentNullException("keys");
		}
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (comparer == null)
		{
			throw new ArgumentNullException("comparer");
		}
		TKey[] array = keys as TKey[];
		TItem[] array2 = items as TItem[];
		if (array != null && array2 != null)
		{
			Array.Sort(array, array2, comparer);
		}
		else
		{
			QuickSort(keys, items, comparer, 0, keys.Count - 1);
		}
	}

	public static void Sort<TKey, TItem1, TItem2>(IList<TKey> keys, IList<TItem1> items1, IList<TItem2> items2, IComparer<TKey> comparer)
	{
		if (keys == null)
		{
			throw new ArgumentNullException("keys");
		}
		if (items1 == null)
		{
			throw new ArgumentNullException("items1");
		}
		if (items2 == null)
		{
			throw new ArgumentNullException("items2");
		}
		if (comparer == null)
		{
			throw new ArgumentNullException("comparer");
		}
		QuickSort(keys, items1, items2, comparer, 0, keys.Count - 1);
	}

	public static void Sort<T>(IList<T> keys, int index, int count, IComparer<T> comparer)
	{
		if (keys == null)
		{
			throw new ArgumentNullException("keys");
		}
		if (comparer == null)
		{
			throw new ArgumentNullException("comparer");
		}
		if (index < 0 || index >= keys.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (count < 0 || index + count > keys.Count)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (count <= 1)
		{
			return;
		}
		if (count == 2)
		{
			if (comparer.Compare(keys[index], keys[index + 1]) > 0)
			{
				Swap(keys, index, index + 1);
			}
		}
		else if (keys is List<T> list)
		{
			list.Sort(index, count, comparer);
		}
		else if (keys is T[] array)
		{
			Array.Sort(array, index, count, comparer);
		}
		else
		{
			QuickSort(keys, comparer, index, count - 1);
		}
	}

	private static void QuickSort<T>(IList<T> keys, IComparer<T> comparer, int left, int right)
	{
		do
		{
			int num = left;
			int num2 = right;
			int num3 = num + (num2 - num >> 1);
			if (comparer.Compare(keys[num], keys[num3]) > 0)
			{
				Swap(keys, num, num3);
			}
			if (comparer.Compare(keys[num], keys[num2]) > 0)
			{
				Swap(keys, num, num2);
			}
			if (comparer.Compare(keys[num3], keys[num2]) > 0)
			{
				Swap(keys, num3, num2);
			}
			T val = keys[num3];
			while (true)
			{
				if (comparer.Compare(keys[num], val) < 0)
				{
					num++;
					continue;
				}
				while (comparer.Compare(val, keys[num2]) < 0)
				{
					num2--;
				}
				if (num > num2)
				{
					break;
				}
				if (num < num2)
				{
					Swap(keys, num, num2);
				}
				num++;
				num2--;
				if (num > num2)
				{
					break;
				}
			}
			if (num2 - left <= right - num)
			{
				if (left < num2)
				{
					QuickSort(keys, comparer, left, num2);
				}
				left = num;
			}
			else
			{
				if (num < right)
				{
					QuickSort(keys, comparer, num, right);
				}
				right = num2;
			}
		}
		while (left < right);
	}

	private static void QuickSort<T, TItems>(IList<T> keys, IList<TItems> items, IComparer<T> comparer, int left, int right)
	{
		do
		{
			int num = left;
			int num2 = right;
			int num3 = num + (num2 - num >> 1);
			if (comparer.Compare(keys[num], keys[num3]) > 0)
			{
				Swap(keys, num, num3);
				Swap(items, num, num3);
			}
			if (comparer.Compare(keys[num], keys[num2]) > 0)
			{
				Swap(keys, num, num2);
				Swap(items, num, num2);
			}
			if (comparer.Compare(keys[num3], keys[num2]) > 0)
			{
				Swap(keys, num3, num2);
				Swap(items, num3, num2);
			}
			T val = keys[num3];
			while (true)
			{
				if (comparer.Compare(keys[num], val) < 0)
				{
					num++;
					continue;
				}
				while (comparer.Compare(val, keys[num2]) < 0)
				{
					num2--;
				}
				if (num > num2)
				{
					break;
				}
				if (num < num2)
				{
					Swap(keys, num, num2);
					Swap(items, num, num2);
				}
				num++;
				num2--;
				if (num > num2)
				{
					break;
				}
			}
			if (num2 - left <= right - num)
			{
				if (left < num2)
				{
					QuickSort(keys, items, comparer, left, num2);
				}
				left = num;
			}
			else
			{
				if (num < right)
				{
					QuickSort(keys, items, comparer, num, right);
				}
				right = num2;
			}
		}
		while (left < right);
	}

	private static void QuickSort<T, TItems1, TItems2>(IList<T> keys, IList<TItems1> items1, IList<TItems2> items2, IComparer<T> comparer, int left, int right)
	{
		do
		{
			int num = left;
			int num2 = right;
			int num3 = num + (num2 - num >> 1);
			if (comparer.Compare(keys[num], keys[num3]) > 0)
			{
				Swap(keys, num, num3);
				Swap(items1, num, num3);
				Swap(items2, num, num3);
			}
			if (comparer.Compare(keys[num], keys[num2]) > 0)
			{
				Swap(keys, num, num2);
				Swap(items1, num, num2);
				Swap(items2, num, num2);
			}
			if (comparer.Compare(keys[num3], keys[num2]) > 0)
			{
				Swap(keys, num3, num2);
				Swap(items1, num3, num2);
				Swap(items2, num3, num2);
			}
			T val = keys[num3];
			while (true)
			{
				if (comparer.Compare(keys[num], val) < 0)
				{
					num++;
					continue;
				}
				while (comparer.Compare(val, keys[num2]) < 0)
				{
					num2--;
				}
				if (num > num2)
				{
					break;
				}
				if (num < num2)
				{
					Swap(keys, num, num2);
					Swap(items1, num, num2);
					Swap(items2, num, num2);
				}
				num++;
				num2--;
				if (num > num2)
				{
					break;
				}
			}
			if (num2 - left <= right - num)
			{
				if (left < num2)
				{
					QuickSort(keys, items1, items2, comparer, left, num2);
				}
				left = num;
			}
			else
			{
				if (num < right)
				{
					QuickSort(keys, items1, items2, comparer, num, right);
				}
				right = num2;
			}
		}
		while (left < right);
	}

	internal static void Swap<T>(IList<T> keys, int a, int b)
	{
		if (a != b)
		{
			T value = keys[a];
			keys[a] = keys[b];
			keys[b] = value;
		}
	}
}
