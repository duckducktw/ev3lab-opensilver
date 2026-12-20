using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace NationalInstruments.LabVIEW.Compiler;

public static class RotationalListHelper
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public static bool RotationallyEqual<T>(this List<T> list1, List<T> list2)
	{
		if (list1 == null)
		{
			return list2 == null;
		}
		if (list2 == null)
		{
			return false;
		}
		int count = list1.Count;
		if (list2.Count != count)
		{
			return false;
		}
		if (count == 0)
		{
			return true;
		}
		T item = list2[0];
		int num = list1.IndexOf(item);
		if (num < 0)
		{
			return false;
		}
		int num2 = num;
		int num3 = 0;
		while (num2 < count)
		{
			if (!list2[num3].Equals(list1[num2]))
			{
				return false;
			}
			num2++;
			num3++;
		}
		if (num > 0)
		{
			int num4 = num - 1;
			int num5 = count - 1;
			while (num4 >= 0)
			{
				if (!list2[num5].Equals(list1[num4]))
				{
					return false;
				}
				num4--;
				num5--;
			}
		}
		return true;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public static string RotationalToString<T>(this List<T> list, T firstElement)
	{
		int num = list?.IndexOf(firstElement) ?? (-1);
		if (num < 0)
		{
			throw new ArgumentOutOfRangeException("firstElement", "Element is not found in the given list.  Cannot ToString() the list from an invalid starting item.");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		int count = list.Count;
		for (int i = num; i < count; i++)
		{
			stringBuilder.Append(list[i].ToString());
			stringBuilder.Append(", ");
		}
		for (int j = 0; j < num; j++)
		{
			stringBuilder.Append(list[j].ToString());
			stringBuilder.Append(", ");
		}
		stringBuilder.Length -= 2;
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}
}
