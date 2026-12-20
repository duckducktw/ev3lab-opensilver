using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data.Internal;

namespace NationalInstruments.Data.Primitives;

public class ArrayBufferPool : AllocatingBufferPool
{
	private readonly RawDataStoreCache _cache = new RawDataStoreCache();

	protected override RawDataStore<TData> GetRawDataStoreCore<TData>(int size)
	{
		return _cache.GetDataStore(size, DataStoreFactory<TData>);
	}

	protected override RawDataStore<TData> GetRawDataStoreCore<TData>(IEnumerable<TData> samples)
	{
		TData[] array = OptimizedToArray(samples);
		if (array.Length == 0)
		{
			return EmptyDataStore<TData>.Instance;
		}
		RawDataStore<TData> dataStore = _cache.GetDataStore(array.Length, DataStoreFactory<TData>);
		dataStore.CopyFrom(array);
		return dataStore;
	}

	private RawDataStore<TData> DataStoreFactory<TData>(int size)
	{
		TData[] samples = new TData[size];
		return new ArrayDataStore<TData>(this, samples);
	}

	internal virtual void AddReference<TData>(RawDataStore<TData> dataStore)
	{
		_cache.AddReference(dataStore);
	}

	internal virtual void RemoveReference<TData>(RawDataStore<TData> dataStore)
	{
		_cache.RemoveReference(dataStore);
	}

	internal static TData[] OptimizedToArray<TData>(IEnumerable<TData> samples)
	{
		TData[] array;
		if (samples is ICollection<TData> collection)
		{
			array = new TData[collection.Count];
			collection.CopyTo(array, 0);
		}
		else
		{
			array = samples.ToArray();
		}
		return array;
	}
}
