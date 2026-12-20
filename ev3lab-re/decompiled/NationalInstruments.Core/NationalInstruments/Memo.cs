using System.Collections.Generic;

namespace NationalInstruments;

public abstract class Memo<TKey, TData>
{
	private Dictionary<TKey, TData> _cache = new Dictionary<TKey, TData>();

	public TData this[TKey key]
	{
		get
		{
			TData value;
			lock (_cache)
			{
				if (!_cache.TryGetValue(key, out value))
				{
					value = Compute(key);
					_cache.Add(key, value);
				}
			}
			return value;
		}
	}

	protected abstract TData Compute(TKey key);
}
