using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using NationalInstruments.Data.Internal;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

[DebuggerTypeProxy(typeof(CollectionDebugView))]
public sealed class WritableBuffer<TData> : IIndicateDisposed, IDisposable, IList<TData>, ICollection<TData>, IEnumerable<TData>, IEnumerable
{
	private readonly TraitSetBuilder _traits;

	private RawDataStore<TData> _dataStore;

	private Unit _unit;

	public Type DataType => typeof(TData);

	bool ICollection<TData>.IsReadOnly => false;

	public int Size => _dataStore.Size;

	public Unit Unit
	{
		get
		{
			return _unit;
		}
		set
		{
			value.GuardParam("value").NotNull();
			_unit = value;
		}
	}

	public TraitSetBuilder Traits => _traits;

	public TData this[int index]
	{
		get
		{
			return _dataStore[index];
		}
		set
		{
			_dataStore[index] = value;
		}
	}

	public bool IsDisposed => _dataStore is DisposedRawDataStore<TData>;

	int ICollection<TData>.Count => Size;

	public Buffer<TData> GetReadable()
	{
		RawDataStore<TData> dataStore = _dataStore.Copy();
		return new Buffer<TData>(dataStore, _unit, _traits);
	}

	public Buffer<TData> MakeReadable()
	{
		using (this)
		{
			_dataStore.AddReference();
			return new Buffer<TData>(_dataStore, _unit, _traits);
		}
	}

	public WritableBuffer<TData> GetWritable()
	{
		RawDataStore<TData> dataStore = _dataStore.Copy();
		TraitSetBuilder traits = new TraitSetBuilder(_traits);
		return new WritableBuffer<TData>(dataStore, _unit, traits);
	}

	public void TransformInline(Unit unit)
	{
		Guard<Unit> guard = unit.GuardParam("unit").NotNull();
		IUnitConverter<TData> converter = _unit.GetConverter<TData>(unit);
		guard.Satisfies(converter.CanConvert, "Cannot convert from unit '{0}' to '{1}'.", _unit, unit);
		Func<TData, TData> transformer = (TData value) =>
		{
			converter.TryConvert(value, out var result);
			return result;
		};
		TransformInline(transformer);
		_unit = unit;
	}

	public void TransformInline(Func<TData, TData> transformer)
	{
		transformer.GuardParam("transformer").NotNull();
		UpdateDataStore(_dataStore.TryTransformInPlace(transformer));
	}

	public void TransformInline(Func<TData, int, TData> transformer)
	{
		transformer.GuardParam("transformer").NotNull();
		UpdateDataStore(_dataStore.TryTransformInPlace(transformer));
	}

	public Buffer<TResult> Transform<TResult>(Func<TData, TResult> transformer, Unit unit, IEnumerable<Trait> traits)
	{
		transformer.GuardParam("transformer").NotNull();
		unit.GuardParam("unit").NotNull();
		traits.GuardParam("traits").NotNull();
		RawDataStore<TResult> dataStore = _dataStore.Transform(transformer);
		return new Buffer<TResult>(dataStore, unit, traits);
	}

	public Buffer<TResult> Transform<TResult>(Func<TData, int, TResult> transformer, Unit unit, IEnumerable<Trait> traits)
	{
		transformer.GuardParam("transformer").NotNull();
		unit.GuardParam("unit").NotNull();
		traits.GuardParam("traits").NotNull();
		RawDataStore<TResult> dataStore = _dataStore.Transform(transformer);
		return new Buffer<TResult>(dataStore, unit, traits);
	}

	public IEnumerator<TData> GetEnumerator()
	{
		int expectedVerifier = _dataStore.GetVerifier();
		for (int i = 0; i < _dataStore.Size; i++)
		{
			if (_dataStore.GetVerifier() != expectedVerifier)
			{
				throw ExceptionBuilderBase.InvalidOperation("The data store was modified while being enumerated.");
			}
			yield return _dataStore[i];
		}
	}

	public bool Contains(TData item)
	{
		return _dataStore.IndexOf(item) >= 0;
	}

	public int IndexOf(TData item)
	{
		return _dataStore.IndexOf(item);
	}

	public void CopyTo(TData[] array, int arrayIndex)
	{
		array.GuardParam("array").NotNull();
		arrayIndex.GuardParam("arrayIndex").NonNegative().CopyToSufficientSize(array.Length, Size);
		_dataStore.CopyTo(array, arrayIndex);
	}

	public void Dispose()
	{
		if (!IsDisposed)
		{
			RawDataStore.Dispose(ref _dataStore, 0);
		}
	}

	private void ThrowIfDisposed()
	{
		_dataStore.Touch();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	void ICollection<TData>.Add(TData item)
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	void ICollection<TData>.Clear()
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	bool ICollection<TData>.Remove(TData item)
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	void IList<TData>.Insert(int index, TData item)
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	void IList<TData>.RemoveAt(int index)
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	internal WritableBuffer(RawDataStore<TData> dataStore, Unit unit)
		: this(dataStore, unit, new TraitSetBuilder())
	{
	}

	internal WritableBuffer(RawDataStore<TData> dataStore, Unit unit, TraitSetBuilder traits)
	{
		dataStore.GuardParam("dataStore").NotNull();
		unit.GuardParam("unit").NotNull();
		traits.GuardParam("traits").NotNull();
		_dataStore = dataStore;
		_unit = unit;
		_traits = traits;
	}

	internal RawDataStore<TData> GetDataStore()
	{
		return _dataStore;
	}

	private void UpdateDataStore(RawDataStore<TData> dataStore)
	{
		dataStore = dataStore ?? _dataStore;
		if (!object.ReferenceEquals(_dataStore, dataStore))
		{
			_dataStore.RemoveReference();
			_dataStore = dataStore;
		}
	}
}
