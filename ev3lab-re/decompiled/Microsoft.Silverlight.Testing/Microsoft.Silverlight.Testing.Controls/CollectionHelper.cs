using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Microsoft.Silverlight.Testing.Controls;

internal static class CollectionHelper
{
	public static bool IsReadOnly(this IEnumerable collection)
	{
		if (!collection.GetType().IsArray)
		{
			return EnumerableExtensions.Iterate(collection.GetType(), (Type type) => type.BaseType).TakeWhile((Type type) => (object)type != null).Any((Type type) => type.FullName.StartsWith("System.Collections.ObjectModel.ReadOnlyCollection`1", StringComparison.Ordinal));
		}
		return true;
	}

	public static bool CanInsert(this IEnumerable collection, object item)
	{
		ICollectionView val = (ICollectionView)((collection is ICollectionView) ? collection : null);
		if (val != null)
		{
			return val.SourceCollection.CanInsert(item);
		}
		if (collection.IsReadOnly())
		{
			return false;
		}
		Type type = (from interfaceType in collection.GetType().GetInterfaces()
			where interfaceType.FullName.StartsWith("System.Collections.Generic.IList`1", StringComparison.Ordinal)
			select interfaceType).FirstOrDefault();
		if ((object)type != null)
		{
			return (object)type.GetGenericArguments()[0] == item.GetType();
		}
		if (collection is IList)
		{
			return true;
		}
		return false;
	}

	public static void Insert(this IEnumerable collection, int index, object item)
	{
		ICollectionView val = (ICollectionView)((collection is ICollectionView) ? collection : null);
		if (val != null)
		{
			val.SourceCollection.Insert(index, item);
			return;
		}
		Type type = (from interfaceType in collection.GetType().GetInterfaces()
			where interfaceType.FullName.StartsWith("System.Collections.Generic.IList`1", StringComparison.Ordinal)
			select interfaceType).FirstOrDefault();
		if ((object)type != null)
		{
			type.GetMethod("Insert").Invoke(collection, new object[2] { index, item });
		}
		else
		{
			IList list = collection as IList;
			list.Insert(index, item);
		}
	}

	public static int Count(this IEnumerable collection)
	{
		ICollectionView val = (ICollectionView)((collection is ICollectionView) ? collection : null);
		if (val != null)
		{
			return val.SourceCollection.Count();
		}
		Type type = (from interfaceType in collection.GetType().GetInterfaces()
			where interfaceType.FullName.StartsWith("System.Collections.Generic.ICollection`1", StringComparison.Ordinal)
			select interfaceType).FirstOrDefault();
		if ((object)type != null)
		{
			return (int)type.GetProperty("Count").GetValue(collection, new object[0]);
		}
		if (collection is IList list)
		{
			return list.Count;
		}
		return Enumerable.Count(collection.OfType<object>());
	}

	public static void Add(this IEnumerable collection, object item)
	{
		ICollectionView val = (ICollectionView)((collection is ICollectionView) ? collection : null);
		if (val != null)
		{
			val.SourceCollection.Add(item);
			return;
		}
		PropertyInfo property = collection.GetType().GetProperty("Count");
		int index = (int)property.GetValue(collection, new object[0]);
		collection.Insert(index, item);
	}

	public static void Remove(this IEnumerable collection, object item)
	{
		ICollectionView val = (ICollectionView)((collection is ICollectionView) ? collection : null);
		if (val != null)
		{
			val.SourceCollection.Remove(item);
			return;
		}
		Type type = (from interfaceType in collection.GetType().GetInterfaces()
			where interfaceType.FullName.StartsWith("System.Collections.Generic.IList`1", StringComparison.Ordinal)
			select interfaceType).FirstOrDefault();
		if ((object)type != null)
		{
			int num = (int)type.GetMethod("IndexOf").Invoke(collection, new object[1] { item });
			if (num != -1)
			{
				type.GetMethod("RemoveAt").Invoke(collection, new object[1] { num });
			}
		}
		else
		{
			IList list = collection as IList;
			list.Remove(item);
		}
	}

	public static void RemoveAt(this IEnumerable collection, int index)
	{
		ICollectionView val = (ICollectionView)((collection is ICollectionView) ? collection : null);
		if (val != null)
		{
			val.SourceCollection.RemoveAt(index);
			return;
		}
		Type type = (from interfaceType in collection.GetType().GetInterfaces()
			where interfaceType.FullName.StartsWith("System.Collections.Generic.IList`1", StringComparison.Ordinal)
			select interfaceType).FirstOrDefault();
		if ((object)type != null)
		{
			type.GetMethod("RemoveAt").Invoke(collection, new object[1] { index });
		}
		else
		{
			IList list = collection as IList;
			list.RemoveAt(index);
		}
	}
}
