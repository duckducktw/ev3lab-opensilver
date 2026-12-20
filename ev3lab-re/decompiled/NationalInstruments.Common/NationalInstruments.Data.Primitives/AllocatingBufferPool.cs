using System.Collections.Generic;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

public abstract class AllocatingBufferPool : BufferPool
{
	public Buffer<TData> GetBuffer<TData>(IEnumerable<TData> samples, Unit unit)
	{
		unit.GuardParam("unit").NotNull();
		RawDataStore<TData> rawDataStore = GetRawDataStore(samples);
		return CreateBuffer(rawDataStore, unit);
	}

	public WritableBuffer<TData> GetWritableBuffer<TData>(int size, Unit unit)
	{
		unit.GuardParam("unit").NotNull();
		RawDataStore<TData> rawDataStore = GetRawDataStore<TData>(size);
		return CreateWritableBuffer(rawDataStore, unit);
	}

	protected internal RawDataStore<TData> GetRawDataStore<TData>(int size)
	{
		size.GuardParam("size").NonNegative();
		if (size == 0)
		{
			return EmptyDataStore<TData>.Instance;
		}
		return VerifyDataStore(GetRawDataStoreCore<TData>(size));
	}

	protected internal RawDataStore<TData> GetRawDataStore<TData>(IEnumerable<TData> samples)
	{
		samples.GuardParam("samples").NotNull();
		return VerifyDataStore(GetRawDataStoreCore(samples));
	}

	protected abstract RawDataStore<TData> GetRawDataStoreCore<TData>(int size);

	protected abstract RawDataStore<TData> GetRawDataStoreCore<TData>(IEnumerable<TData> samples);

	private static RawDataStore<TData> VerifyDataStore<TData>(RawDataStore<TData> dataStore)
	{
		dataStore.GuardValue("GetRawDataStoreCore").Satisfies(dataStore != null, "The implementation of AllocatingBufferPool.GetRawDataStoreCore should not return a null data store.", new object[0]);
		return dataStore;
	}
}
