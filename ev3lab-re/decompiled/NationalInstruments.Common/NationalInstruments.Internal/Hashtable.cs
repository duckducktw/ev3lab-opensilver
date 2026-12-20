using System;
using System.Collections;
using System.Collections.Generic;

namespace NationalInstruments.Internal;

internal sealed class Hashtable : IDictionary, ICollection, IEnumerable, ICloneable
{
	private readonly Dictionary<object, object> _hashtable;

	private IDictionary Dictionary => _hashtable;

	public int Count => Dictionary.Count;

	public bool IsFixedSize => Dictionary.IsFixedSize;

	public bool IsReadOnly => Dictionary.IsReadOnly;

	public bool IsSynchronized => Dictionary.IsSynchronized;

	public ICollection Keys => Dictionary.Keys;

	public ICollection Values => Dictionary.Values;

	public object SyncRoot => Dictionary.SyncRoot;

	public object this[object key]
	{
		get
		{
			return Dictionary[key];
		}
		set
		{
			Dictionary[key] = value;
		}
	}

	public Hashtable()
	{
		_hashtable = new Dictionary<object, object>();
	}

	public void Add(object key, object value)
	{
		Dictionary.Add(key, value);
	}

	public void Clear()
	{
		Dictionary.Clear();
	}

	public bool Contains(object key)
	{
		return Dictionary.Contains(key);
	}

	public bool ContainsKey(object key)
	{
		return _hashtable.ContainsKey(key);
	}

	public void CopyTo(Array array, int index)
	{
		Dictionary.CopyTo(array, index);
	}

	public IDictionaryEnumerator GetEnumerator()
	{
		return Dictionary.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Dictionary.GetEnumerator();
	}

	public void Remove(object key)
	{
		Dictionary.Remove(key);
	}

	public object Clone()
	{
		Hashtable hashtable = new Hashtable();
		foreach (object key in Keys)
		{
			hashtable.Add(key, this[key]);
		}
		return hashtable;
	}
}
