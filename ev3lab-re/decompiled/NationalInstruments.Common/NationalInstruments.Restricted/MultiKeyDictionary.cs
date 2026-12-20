using System.Collections.Generic;
using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public class MultiKeyDictionary<TKey1, TKey2, TValue>
{
	private Dictionary<TKey1, Dictionary<TKey2, TValue>> _map;

	public TValue this[TKey1 key1, TKey2 key2]
	{
		get
		{
			Dictionary<TKey2, TValue> dictionary = _map[key1];
			return dictionary[key2];
		}
		set
		{
			if (!_map.ContainsKey(key1))
			{
				_map.Add(key1, new Dictionary<TKey2, TValue>());
			}
			Dictionary<TKey2, TValue> dictionary = _map[key1];
			dictionary[key2] = value;
		}
	}

	public MultiKeyDictionary()
	{
		_map = new Dictionary<TKey1, Dictionary<TKey2, TValue>>();
	}

	public void Add(TKey1 key1, TKey2 key2, TValue value)
	{
		if (!_map.ContainsKey(key1))
		{
			_map.Add(key1, new Dictionary<TKey2, TValue>());
		}
		Dictionary<TKey2, TValue> dictionary = _map[key1];
		dictionary.Add(key2, value);
	}

	public void Clear()
	{
		_map.Clear();
	}

	public bool ContainsKey(TKey1 key1, TKey2 key2)
	{
		bool result = false;
		if (_map.ContainsKey(key1))
		{
			Dictionary<TKey2, TValue> dictionary = _map[key1];
			result = dictionary.ContainsKey(key2);
		}
		return result;
	}

	public void Remove(TKey1 key1, TKey2 key2)
	{
		if (_map.ContainsKey(key1))
		{
			Dictionary<TKey2, TValue> dictionary = _map[key1];
			dictionary.Remove(key2);
			if (_map[key1].Count == 0)
			{
				_map.Remove(key1);
			}
		}
	}

	public bool TryGetValue(TKey1 key1, TKey2 key2, out TValue value)
	{
		value = default;
		bool result = false;
		if (_map.ContainsKey(key1))
		{
			Dictionary<TKey2, TValue> dictionary = _map[key1];
			result = dictionary.TryGetValue(key2, out value);
		}
		return result;
	}
}
