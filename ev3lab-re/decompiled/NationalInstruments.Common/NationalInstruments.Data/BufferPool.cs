using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data.Internal;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public abstract class BufferPool
{
	public static readonly AllocatingBufferPool Default = new ArrayBufferPool();

	public static Buffer<TData> GetEmptyBuffer<TData>()
	{
		RawDataStore<TData> instance = EmptyDataStore<TData>.Instance;
		return Default.CreateBuffer(instance, Unit.None);
	}

	public static Buffer<TData> Join<TData>(IEnumerable<Buffer<TData>> buffers, Unit unit)
	{
		return Join(buffers, unit, null);
	}

	public static Buffer<TData> Join<TData>(IEnumerable<Buffer<TData>> buffers, Unit unit, Func<Trait, Trait> traitFilter)
	{
		buffers.GuardParam("buffers").NotNull();
		unit.GuardParam("unit").NotNull();
		Buffer<TData>[] array = buffers.ToArray();
		array.GuardParam("buffersArray").NoNullElements();
		return Buffer<TData>.Join(array, unit, traitFilter);
	}

	protected Buffer<TData> CreateBuffer<TData>(RawDataStore<TData> dataStore, Unit unit)
	{
		return new Buffer<TData>(dataStore, unit);
	}

	protected WritableBuffer<TData> CreateWritableBuffer<TData>(RawDataStore<TData> dataStore, Unit unit)
	{
		return new WritableBuffer<TData>(dataStore, unit);
	}
}
