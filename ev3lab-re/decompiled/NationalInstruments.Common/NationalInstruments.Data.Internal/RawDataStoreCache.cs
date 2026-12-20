using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data.Primitives;

namespace NationalInstruments.Data.Internal;

internal sealed class RawDataStoreCache
{
	private readonly object LockObject = new object();

	private readonly Dictionary<int, HashSet<RawDataStoreToken>> _unreferencedTokenLookup;

	private readonly Dictionary<int, HashSet<RawDataStoreToken>> _tokenLookup;

	public RawDataStoreCache()
	{
		_unreferencedTokenLookup = new Dictionary<int, HashSet<RawDataStoreToken>>();
		_tokenLookup = new Dictionary<int, HashSet<RawDataStoreToken>>();
	}

	public RawDataStore<TData> GetDataStore<TData>(int size, Func<int, RawDataStore<TData>> factory)
	{
		lock (LockObject)
		{
			PurgeDeadTokens();
			IEnumerable<RawDataStoreToken> liveUnreferencedTokens = GetLiveUnreferencedTokens(size, typeof(TData));
			RawDataStore<TData> rawDataStore = null;
			foreach (RawDataStoreToken item in liveUnreferencedTokens)
			{
				RawDataStore<TData> dataStore = item.GetDataStore<TData>();
				if (dataStore != null)
				{
					item.IncrementReferenceCount();
					rawDataStore = dataStore;
					break;
				}
			}
			if (rawDataStore == null)
			{
				RawDataStore<TData> rawDataStore2 = factory(size);
				AddReference(rawDataStore2);
				rawDataStore = rawDataStore2;
			}
			return rawDataStore;
		}
	}

	public void AddReference<TData>(RawDataStore<TData> dataStore)
	{
		lock (LockObject)
		{
			IEnumerable<RawDataStoreToken> liveTokens = GetLiveTokens(dataStore.Size, typeof(TData));
			foreach (RawDataStoreToken item in liveTokens)
			{
				RawDataStore<TData> dataStore2 = item.GetDataStore<TData>();
				if (object.ReferenceEquals(dataStore2, dataStore))
				{
					item.IncrementReferenceCount();
					return;
				}
			}
			RawDataStoreToken token = new RawDataStoreToken(dataStore);
			AddTokenToLookup(token);
		}
	}

	public void RemoveReference<TData>(RawDataStore<TData> dataStore)
	{
		lock (LockObject)
		{
			IEnumerable<RawDataStoreToken> liveTokens = GetLiveTokens(dataStore.Size, typeof(TData));
			foreach (RawDataStoreToken item in liveTokens)
			{
				RawDataStore<TData> dataStore2 = item.GetDataStore<TData>();
				if (object.ReferenceEquals(dataStore2, dataStore))
				{
					item.DecrementReferenceCount();
					if (item.IsUnreferenced)
					{
						AddUnreferencedTokenToLookup(item);
					}
					break;
				}
			}
		}
	}

	internal RawDataStoreToken FindToken<TData>(RawDataStore<TData> dataStore)
	{
		HashSet<RawDataStoreToken> source = _tokenLookup[dataStore.Size];
		IEnumerable<RawDataStoreToken> source2 = source.Where((RawDataStoreToken t) => object.ReferenceEquals(dataStore, t.GetDataStore<TData>()));
		return source2.FirstOrDefault();
	}

	internal void InsertToken(RawDataStoreToken token)
	{
		AddTokenToLookup(token);
	}

	private void AddTokenToLookup(RawDataStoreToken token)
	{
		lock (LockObject)
		{
			int size = token.Size;
			if (!_tokenLookup.ContainsKey(size))
			{
				_tokenLookup.Add(size, new HashSet<RawDataStoreToken>());
			}
			_tokenLookup[size].Add(token);
			if (token.IsUnreferenced)
			{
				AddUnreferencedTokenToLookup(token);
			}
		}
	}

	private void AddUnreferencedTokenToLookup(RawDataStoreToken token)
	{
		lock (LockObject)
		{
			if (token.IsUnreferenced)
			{
				int size = token.Size;
				if (!_unreferencedTokenLookup.ContainsKey(size))
				{
					_unreferencedTokenLookup[size] = new HashSet<RawDataStoreToken>();
				}
				_unreferencedTokenLookup[size].Add(token);
			}
		}
	}

	private IEnumerable<RawDataStoreToken> GetLiveTokens(int size, Type dataType)
	{
		return GetLiveTokens(_tokenLookup, size, dataType);
	}

	private IEnumerable<RawDataStoreToken> GetLiveUnreferencedTokens(int size, Type dataType)
	{
		return GetLiveTokens(_unreferencedTokenLookup, size, dataType);
	}

	private IEnumerable<RawDataStoreToken> GetLiveTokens(Dictionary<int, HashSet<RawDataStoreToken>> lookup, int size, Type dataType)
	{
		lock (LockObject)
		{
			if (!lookup.TryGetValue(size, out var sizedTokens))
			{
				yield break;
			}
			foreach (RawDataStoreToken token in sizedTokens)
			{
				if (token.IsAlive && (object)token.DataType == dataType)
				{
					yield return token;
				}
			}
		}
	}

	private void PurgeDeadTokens()
	{
		Dictionary<int, HashSet<RawDataStoreToken>>.ValueCollection values = _tokenLookup.Values;
		RawDataStoreToken[] array = (from rawDataStoreToken in values.SelectMany((HashSet<RawDataStoreToken> hash) => hash)
			where !rawDataStoreToken.IsAlive
			select rawDataStoreToken).ToArray();
		RawDataStoreToken[] array2 = array;
		foreach (RawDataStoreToken token in array2)
		{
			RemoveToken(token);
		}
	}

	private void RemoveToken(RawDataStoreToken token)
	{
		int size = token.Size;
		if (_unreferencedTokenLookup.ContainsKey(size))
		{
			_unreferencedTokenLookup[size].Remove(token);
		}
		if (_tokenLookup.ContainsKey(size))
		{
			_tokenLookup[size].Remove(token);
		}
	}
}
