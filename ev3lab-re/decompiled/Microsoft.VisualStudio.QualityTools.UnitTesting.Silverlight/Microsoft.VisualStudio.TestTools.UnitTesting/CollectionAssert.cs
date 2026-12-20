using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting.Resources;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

public static class CollectionAssert
{
	private class ObjectComparer : IComparer
	{
		int IComparer.Compare(object x, object y)
		{
			if (!object.Equals(x, y))
			{
				return -1;
			}
			return 0;
		}
	}

	public static void Contains(ICollection collection, object element)
	{
		Contains(collection, element, string.Empty, null);
	}

	public static void Contains(ICollection collection, object element, string message)
	{
		Contains(collection, element, message, null);
	}

	public static void Contains(ICollection collection, object element, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(collection, "CollectionAssert.Contains", "collection", string.Empty, new object[0]);
		foreach (object item in collection)
		{
			if (object.Equals(item, element))
			{
				return;
			}
		}
		Assert.HandleFail("CollectionAssert.Contains", message, parameters);
	}

	public static void DoesNotContain(ICollection collection, object element)
	{
		DoesNotContain(collection, element, string.Empty, null);
	}

	public static void DoesNotContain(ICollection collection, object element, string message)
	{
		DoesNotContain(collection, element, message, null);
	}

	public static void DoesNotContain(ICollection collection, object element, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(collection, "CollectionAssert.DoesNotContain", "collection", string.Empty, new object[0]);
		foreach (object item in collection)
		{
			if (object.Equals(item, element))
			{
				Assert.HandleFail("CollectionAssert.DoesNotContain", message, parameters);
			}
		}
	}

	public static void AllItemsAreNotNull(ICollection collection)
	{
		AllItemsAreNotNull(collection, string.Empty, null);
	}

	public static void AllItemsAreNotNull(ICollection collection, string message)
	{
		AllItemsAreNotNull(collection, message, null);
	}

	public static void AllItemsAreNotNull(ICollection collection, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(collection, "CollectionAssert.AllItemsAreNotNull", "collection", string.Empty, new object[0]);
		foreach (object item in collection)
		{
			if (item == null)
			{
				Assert.HandleFail("CollectionAssert.AllItemsAreNotNull", message, parameters);
			}
		}
	}

	public static void AllItemsAreUnique(ICollection collection)
	{
		AllItemsAreUnique(collection, string.Empty, null);
	}

	public static void AllItemsAreUnique(ICollection collection, string message)
	{
		AllItemsAreUnique(collection, message, null);
	}

	public static void AllItemsAreUnique(ICollection collection, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(collection, "CollectionAssert.AllItemsAreUnique", "collection", string.Empty, new object[0]);
		message = Assert.ReplaceNulls(message);
		bool flag = false;
		Dictionary<object, bool> dictionary = new Dictionary<object, bool>();
		foreach (object item in collection)
		{
			if (item == null)
			{
				if (!flag)
				{
					flag = true;
					continue;
				}
				string message2 = FrameworkMessages.AllItemsAreUniqueFailMsg((message == null) ? string.Empty : message, "(null)");
				Assert.HandleFail("CollectionAssert.AllItemsAreUnique", message2, parameters);
			}
			else if (dictionary.ContainsKey(item))
			{
				string message3 = FrameworkMessages.AllItemsAreUniqueFailMsg((message == null) ? string.Empty : message, Assert.ReplaceNulls(item));
				Assert.HandleFail("CollectionAssert.AllItemsAreUnique", message3, parameters);
			}
			else
			{
				dictionary.Add(item, value: true);
			}
		}
	}

	public static void IsSubsetOf(ICollection subset, ICollection superset)
	{
		IsSubsetOf(subset, superset, string.Empty, null);
	}

	public static void IsSubsetOf(ICollection subset, ICollection superset, string message)
	{
		IsSubsetOf(subset, superset, message, null);
	}

	public static void IsSubsetOf(ICollection subset, ICollection superset, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(subset, "CollectionAssert.IsSubsetOf", "subset", string.Empty, new object[0]);
		Assert.CheckParameterNotNull(superset, "CollectionAssert.IsSubsetOf", "superset", string.Empty, new object[0]);
		if (!IsSubsetOfHelper(subset, superset))
		{
			Assert.HandleFail("CollectionAssert.IsSubsetOf", message, parameters);
		}
	}

	public static void IsNotSubsetOf(ICollection subset, ICollection superset)
	{
		IsNotSubsetOf(subset, superset, string.Empty, null);
	}

	public static void IsNotSubsetOf(ICollection subset, ICollection superset, string message)
	{
		IsNotSubsetOf(subset, superset, message, null);
	}

	public static void IsNotSubsetOf(ICollection subset, ICollection superset, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(subset, "CollectionAssert.IsNotSubsetOf", "subset", string.Empty, new object[0]);
		Assert.CheckParameterNotNull(superset, "CollectionAssert.IsNotSubsetOf", "superset", string.Empty, new object[0]);
		if (IsSubsetOfHelper(subset, superset))
		{
			Assert.HandleFail("CollectionAssert.IsNotSubsetOf", message, parameters);
		}
	}

	public static void AreEquivalent(ICollection expected, ICollection actual)
	{
		AreEquivalent(expected, actual, string.Empty, null);
	}

	public static void AreEquivalent(ICollection expected, ICollection actual, string message)
	{
		AreEquivalent(expected, actual, message, null);
	}

	public static void AreEquivalent(ICollection expected, ICollection actual, string message, params object[] parameters)
	{
		if (expected == null != (actual == null))
		{
			Assert.HandleFail("CollectionAssert.AreEquivalent", message, parameters);
		}
		if (!object.ReferenceEquals(expected, actual) && expected != null)
		{
			if (expected.Count != actual.Count)
			{
				string message2 = FrameworkMessages.ElementNumbersDontMatch((message == null) ? string.Empty : Assert.ReplaceNulls(message), expected.Count, actual.Count);
				Assert.HandleFail("CollectionAssert.AreEquivalent", message2, parameters);
			}
			if (expected.Count != 0 && FindMismatchedElement(expected, actual, out var expectedCount, out var actualCount, out var mismatchedElement))
			{
				string message3 = FrameworkMessages.ActualHasMismatchedElements((message == null) ? string.Empty : Assert.ReplaceNulls(message), expectedCount.ToString(CultureInfo.CurrentCulture.NumberFormat), Assert.ReplaceNulls(mismatchedElement), actualCount.ToString(CultureInfo.CurrentCulture.NumberFormat));
				Assert.HandleFail("CollectionAssert.AreEquivalent", message3, parameters);
			}
		}
	}

	public static void AreNotEquivalent(ICollection expected, ICollection actual)
	{
		AreNotEquivalent(expected, actual, string.Empty, null);
	}

	public static void AreNotEquivalent(ICollection expected, ICollection actual, string message)
	{
		AreNotEquivalent(expected, actual, message, null);
	}

	public static void AreNotEquivalent(ICollection expected, ICollection actual, string message, params object[] parameters)
	{
		if (expected == null != (actual == null))
		{
			return;
		}
		if (object.ReferenceEquals(expected, actual))
		{
			string message2 = FrameworkMessages.BothCollectionsSameReference((message == null) ? string.Empty : Assert.ReplaceNulls(message));
			Assert.HandleFail("CollectionAssert.AreNotEquivalent", message2, parameters);
		}
		if (expected.Count == actual.Count)
		{
			if (expected.Count == 0)
			{
				string message3 = FrameworkMessages.BothCollectionsEmpty((message == null) ? string.Empty : Assert.ReplaceNulls(message));
				Assert.HandleFail("CollectionAssert.AreNotEquivalent", message3, parameters);
			}
			if (!FindMismatchedElement(expected, actual, out var _, out var _, out var _))
			{
				string message4 = FrameworkMessages.BothSameElements((message == null) ? string.Empty : Assert.ReplaceNulls(message));
				Assert.HandleFail("CollectionAssert.AreNotEquivalent", message4, parameters);
			}
		}
	}

	public static void AllItemsAreInstancesOfType(ICollection collection, Type expectedType)
	{
		AllItemsAreInstancesOfType(collection, expectedType, string.Empty, null);
	}

	public static void AllItemsAreInstancesOfType(ICollection collection, Type expectedType, string message)
	{
		AllItemsAreInstancesOfType(collection, expectedType, message, null);
	}

	public static void AllItemsAreInstancesOfType(ICollection collection, Type expectedType, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(collection, "CollectionAssert.AllItemsAreInstancesOfType", "collection", string.Empty, new object[0]);
		Assert.CheckParameterNotNull(expectedType, "CollectionAssert.AllItemsAreInstancesOfType", "expectedType", string.Empty, new object[0]);
		int num = 0;
		foreach (object item in collection)
		{
			if (!expectedType.IsInstanceOfType(item))
			{
				string message2 = ((item == null) ? FrameworkMessages.ElementTypesAtIndexDontMatch2((message == null) ? string.Empty : Assert.ReplaceNulls(message), num, expectedType.ToString()) : FrameworkMessages.ElementTypesAtIndexDontMatch((message == null) ? string.Empty : Assert.ReplaceNulls(message), num, expectedType.ToString(), item.GetType().ToString()));
				Assert.HandleFail("CollectionAssert.AllItemsAreInstancesOfType", message2, parameters);
			}
			num++;
		}
	}

	public static void AreEqual(ICollection expected, ICollection actual)
	{
		AreEqual(expected, actual, string.Empty, null);
	}

	public static void AreEqual(ICollection expected, ICollection actual, string message)
	{
		AreEqual(expected, actual, message, null);
	}

	public static void AreEqual(ICollection expected, ICollection actual, string message, params object[] parameters)
	{
		string reason = string.Empty;
		if (!AreCollectionsEqual(expected, actual, new ObjectComparer(), ref reason))
		{
			Assert.HandleFail("CollectionAssert.AreEqual", FrameworkMessages.CollectionEqualReason(message, reason), parameters);
		}
	}

	public static void AreNotEqual(ICollection notExpected, ICollection actual)
	{
		AreNotEqual(notExpected, actual, string.Empty, null);
	}

	public static void AreNotEqual(ICollection notExpected, ICollection actual, string message)
	{
		AreNotEqual(notExpected, actual, message, null);
	}

	public static void AreNotEqual(ICollection notExpected, ICollection actual, string message, params object[] parameters)
	{
		string reason = string.Empty;
		if (AreCollectionsEqual(notExpected, actual, new ObjectComparer(), ref reason))
		{
			Assert.HandleFail("CollectionAssert.AreNotEqual", FrameworkMessages.CollectionEqualReason(message, reason), parameters);
		}
	}

	public static void AreEqual(ICollection expected, ICollection actual, IComparer comparer)
	{
		AreEqual(expected, actual, comparer, string.Empty, null);
	}

	public static void AreEqual(ICollection expected, ICollection actual, IComparer comparer, string message)
	{
		AreEqual(expected, actual, comparer, message, null);
	}

	public static void AreEqual(ICollection expected, ICollection actual, IComparer comparer, string message, params object[] parameters)
	{
		string reason = string.Empty;
		if (!AreCollectionsEqual(expected, actual, comparer, ref reason))
		{
			Assert.HandleFail("CollectionAssert.AreEqual", FrameworkMessages.CollectionEqualReason(message, reason), parameters);
		}
	}

	public static void AreNotEqual(ICollection notExpected, ICollection actual, IComparer comparer)
	{
		AreNotEqual(notExpected, actual, comparer, string.Empty, null);
	}

	public static void AreNotEqual(ICollection notExpected, ICollection actual, IComparer comparer, string message)
	{
		AreNotEqual(notExpected, actual, comparer, message, null);
	}

	public static void AreNotEqual(ICollection notExpected, ICollection actual, IComparer comparer, string message, params object[] parameters)
	{
		string reason = string.Empty;
		if (AreCollectionsEqual(notExpected, actual, comparer, ref reason))
		{
			Assert.HandleFail("CollectionAssert.AreNotEqual", FrameworkMessages.CollectionEqualReason(message, reason), parameters);
		}
	}

	private static Dictionary<object, int> GetElementCounts(ICollection collection, out int nullCount)
	{
		Dictionary<object, int> dictionary = new Dictionary<object, int>();
		nullCount = 0;
		foreach (object item in collection)
		{
			if (item == null)
			{
				nullCount++;
				continue;
			}
			dictionary.TryGetValue(item, out var value);
			value = (dictionary[item] = value + 1);
		}
		return dictionary;
	}

	internal static bool IsSubsetOfHelper(ICollection subset, ICollection superset)
	{
		Dictionary<object, int> elementCounts = GetElementCounts(subset, out var nullCount);
		Dictionary<object, int> elementCounts2 = GetElementCounts(superset, out var nullCount2);
		if (nullCount > nullCount2)
		{
			return false;
		}
		foreach (object key in elementCounts.Keys)
		{
			elementCounts.TryGetValue(key, out var value);
			elementCounts2.TryGetValue(key, out var value2);
			if (value > value2)
			{
				return false;
			}
		}
		return true;
	}

	private static bool FindMismatchedElement(ICollection expected, ICollection actual, out int expectedCount, out int actualCount, out object mismatchedElement)
	{
		Dictionary<object, int> elementCounts = GetElementCounts(expected, out var nullCount);
		Dictionary<object, int> elementCounts2 = GetElementCounts(actual, out var nullCount2);
		if (nullCount2 != nullCount)
		{
			expectedCount = nullCount;
			actualCount = nullCount2;
			mismatchedElement = null;
			return true;
		}
		foreach (object key in elementCounts.Keys)
		{
			elementCounts.TryGetValue(key, out expectedCount);
			elementCounts2.TryGetValue(key, out actualCount);
			if (expectedCount != actualCount)
			{
				mismatchedElement = key;
				return true;
			}
		}
		expectedCount = 0;
		actualCount = 0;
		mismatchedElement = null;
		return false;
	}

	private static bool AreCollectionsEqual(ICollection expected, ICollection actual, IComparer comparer, ref string reason)
	{
		Assert.CheckParameterNotNull(comparer, "Assert.AreCollectionsEqual", "comparer", string.Empty, new object[0]);
		if (!object.ReferenceEquals(expected, actual))
		{
			if (expected == null || actual == null)
			{
				return false;
			}
			if (expected.Count != actual.Count)
			{
				reason = "Different number of elements.";
				return false;
			}
			IEnumerator enumerator = expected.GetEnumerator();
			IEnumerator enumerator2 = actual.GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext() && enumerator2.MoveNext())
			{
				if (0 != comparer.Compare(enumerator.Current, enumerator2.Current))
				{
					reason = FrameworkMessages.ElementsAtIndexDontMatch(num);
					return false;
				}
				num++;
			}
			reason = "Both collection contain same elements.";
			return true;
		}
		reason = FrameworkMessages.BothCollectionsSameReference(string.Empty);
		return true;
	}
}
