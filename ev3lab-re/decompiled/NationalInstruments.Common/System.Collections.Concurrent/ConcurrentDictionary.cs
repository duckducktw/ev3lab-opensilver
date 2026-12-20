using System.Collections.Generic;
using NationalInstruments.Restricted;

namespace System.Collections.Concurrent;

internal class ConcurrentDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private readonly object _lock = new object();

	private readonly Dictionary<TKey, TValue> _dictionary;

	public TValue this[TKey key]
	{
		set
		{
			lock (_lock)
			{
				_dictionary[key] = value;
			}
		}
	}

	public int Count
	{
		get
		{
			lock (_lock)
			{
				return _dictionary.Count;
			}
		}
	}

	public IEnumerable<TKey> Keys
	{
		get
		{
			lock (_lock)
			{
				return _dictionary.Keys;
			}
		}
	}

	public IEnumerable<TValue> Values
	{
		get
		{
			lock (_lock)
			{
				return _dictionary.Values;
			}
		}
	}

	public ConcurrentDictionary()
		: this((IEqualityComparer<TKey>)null)
	{
	}

	public ConcurrentDictionary(IEqualityComparer<TKey> comparer)
	{
		_dictionary = new Dictionary<TKey, TValue>(comparer);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		lock (_lock)
		{
			return _dictionary.TryGetValue(key, out value);
		}
	}

	public bool TryRemove(TKey key, out TValue value)
	{
		lock (_lock)
		{
			return _dictionary.TryGetValue(key, out value) && _dictionary.Remove(key);
		}
	}

	public TValue GetOrAdd(TKey key, Func<TKey, TValue> valueFactory)
	{
		lock (_lock)
		{
			if (!_dictionary.TryGetValue(key, out var value))
			{
				value = valueFactory(key);
				_dictionary[key] = value;
			}
			return value;
		}
	}

	public bool ContainsKey(TKey key)
	{
		lock (_lock)
		{
			return _dictionary.ContainsKey(key);
		}
	}

	public void Clear()
	{
		lock (_lock)
		{
			_dictionary.Clear();
		}
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		lock (_lock)
		{
			return _dictionary.GetEnumerator();
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerable<KeyValuePair<TKey, TValue>> WrapEnumerable()
	{
		return EnumerableExtensions.WrapEnumerable(this);
	}
}
