using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class LazyMap<TKey, TValue>
{
	private readonly Func<TKey, TValue> _initialize;

	private ConcurrentDictionary<TKey, TValue> _cache;

	private Func<TKey, bool> _keyFilter = (TKey key) => true;

	public TValue this[TKey key]
	{
		get
		{
			ConcurrentDictionary<TKey, TValue> cache = _cache;
			return (cache == null || !KeyFilter(key)) ? _initialize(key) : cache.GetOrAdd(key, _initialize);
		}
		set
		{
			ConcurrentDictionary<TKey, TValue> cache = _cache;
			if (cache == null)
			{
				throw ExceptionBuilderBase.InvalidOperation("Values cannot be assigned when caching is disabled.");
			}
			if (!KeyFilter(key))
			{
				throw ExceptionBuilderBase.InvalidOperation("Values cannot be assigned to filtered keys.");
			}
			cache[key] = value;
		}
	}

	public bool IsCaching => _cache != null;

	public Func<TKey, bool> KeyFilter
	{
		get
		{
			return _keyFilter;
		}
		set
		{
			if (value == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("value");
			}
			_keyFilter = value;
		}
	}

	public int CurrentCount => _cache?.Count ?? 0;

	public IEnumerable<TKey> CurrentKeys
	{
		get
		{
			ConcurrentDictionary<TKey, TValue> cache = _cache;
			if (cache != null)
			{
				return cache.Keys;
			}
			return Enumerable.Empty<TKey>();
		}
	}

	public IEnumerable<TValue> CurrentValues
	{
		get
		{
			ConcurrentDictionary<TKey, TValue> cache = _cache;
			if (cache != null)
			{
				return cache.Values;
			}
			return Enumerable.Empty<TValue>();
		}
	}

	public IEnumerable<KeyValuePair<TKey, TValue>> CurrentItems
	{
		get
		{
			ConcurrentDictionary<TKey, TValue> cache = _cache;
			if (cache != null)
			{
				return cache.WrapEnumerable();
			}
			return Enumerable.Empty<KeyValuePair<TKey, TValue>>();
		}
	}

	public LazyMap(Func<TKey, TValue> initialize, bool enableCaching, IEqualityComparer<TKey> comparer)
	{
		if (initialize == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("initialize");
		}
		_initialize = initialize;
		if (enableCaching)
		{
			_cache = new ConcurrentDictionary<TKey, TValue>(comparer ?? EqualityComparer<TKey>.Default);
		}
	}

	public LazyMap(Func<TKey, TValue> initialize, bool enableCaching)
		: this(initialize, enableCaching, (IEqualityComparer<TKey>)null)
	{
	}

	public LazyMap(Func<TKey, TValue> initialize, IEqualityComparer<TKey> comparer)
		: this(initialize, true, comparer)
	{
	}

	public LazyMap(Func<TKey, TValue> initialize)
		: this(initialize, true, (IEqualityComparer<TKey>)null)
	{
	}

	public LazyMap()
		: this((Func<TKey, TValue>)DefaultInitializer, true, (IEqualityComparer<TKey>)null)
	{
	}

	public bool CurrentlyContainsKey(TKey key)
	{
		return _cache?.ContainsKey(key) ?? false;
	}

	public bool TryGetCurrent(TKey key, out TValue value)
	{
		ConcurrentDictionary<TKey, TValue> cache = _cache;
		bool result;
		if (cache == null)
		{
			result = false;
			value = default;
		}
		else
		{
			result = cache.TryGetValue(key, out value);
		}
		return result;
	}

	public bool TryRemoveCurrent(TKey key, out TValue value)
	{
		ConcurrentDictionary<TKey, TValue> cache = _cache;
		bool result;
		if (cache == null)
		{
			result = false;
			value = default;
		}
		else
		{
			result = cache.TryRemove(key, out value);
		}
		return result;
	}

	public TValue GetOrAdd(TKey key, Func<TKey, TValue> valueFactory)
	{
		ConcurrentDictionary<TKey, TValue> cache = _cache;
		if (cache != null)
		{
			return cache.GetOrAdd(key, valueFactory);
		}
		return valueFactory(key);
	}

	public void Clear()
	{
		_cache?.Clear();
	}

	public void DisableCaching()
	{
		_cache = null;
	}

	public override string ToString()
	{
		return "{0}: CurrentCount={1}".FormatWithCurrentCulture(GetType().GetDisplayName(), CurrentCount);
	}

	private static TValue DefaultInitializer(TKey key)
	{
		return default;
	}
}
