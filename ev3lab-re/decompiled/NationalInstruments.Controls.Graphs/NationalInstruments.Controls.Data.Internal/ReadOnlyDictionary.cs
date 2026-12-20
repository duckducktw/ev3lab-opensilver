using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls.Data.Internal;

internal sealed class ReadOnlyDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private readonly Dictionary<TKey, TValue> _dictionary = new Dictionary<TKey, TValue>();

	public ICollection<TKey> Keys => _dictionary.Keys;

	public ICollection<TValue> Values => _dictionary.Values;

	public TValue this[TKey key]
	{
		get
		{
			return _dictionary[key];
		}
		set
		{
			_dictionary[key] = value;
		}
	}

	public int Count => _dictionary.Count;

	public bool IsReadOnly => true;

	public ReadOnlyDictionary(IEnumerable<KeyValuePair<TKey, TValue>> items)
	{
		Action<KeyValuePair<TKey, TValue>> action = (KeyValuePair<TKey, TValue> item) =>
		{
			_dictionary.Add(item.Key, item.Value);
		};
		items.ForEach(action);
	}

	public bool ContainsKey(TKey key)
	{
		return _dictionary.ContainsKey(key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return _dictionary.TryGetValue(key, out value);
	}

	public void Add(TKey key, TValue value)
	{
		throw new NotSupportedException("Dictionary is read only.");
	}

	public bool Remove(TKey key)
	{
		throw new NotSupportedException("Dictionary is read only.");
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return _dictionary.Contains(item);
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		throw new NotSupportedException("Dictionary is read only.");
	}

	public void Clear()
	{
		throw new NotSupportedException("Dictionary is read only.");
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		_dictionary.AssertType<ICollection<KeyValuePair<TKey, TValue>>>(new string[0]).CopyTo(array, arrayIndex);
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		throw new NotSupportedException("Dictionary is read only.");
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _dictionary.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
