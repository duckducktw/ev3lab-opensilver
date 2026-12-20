using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NationalInstruments.Data.Internal;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

[DebuggerTypeProxy(typeof(BufferDebugView))]
public sealed class Buffer<TData> : IBuffer, IIndicateDisposed, IDisposable, IList<TData>, ICollection<TData>, IEnumerable<TData>, IEnumerable
{
	private readonly int _dataStoreVersion;

	private readonly Unit _unit;

	private readonly int _size;

	private RawDataStore<TData> _dataStore;

	private TraitSet _traits;

	public Type DataType => typeof(TData);

	public int Size => _size;

	public Unit Unit => _unit;

	public TraitSet Traits => _traits;

	public TData this[int index] => RawDataStore<TData>.VerifiedRead(ref _dataStore, index, _dataStoreVersion);

	public bool IsDisposed
	{
		get
		{
			lock (_dataStore)
			{
				return UnlockedIsDisposed();
			}
		}
	}

	int ICollection<TData>.Count => _size;

	bool ICollection<TData>.IsReadOnly => true;

	TData IList<TData>.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			throw ExceptionBuilderBase.NotSupported();
		}
	}

	[AccessibleAfterDispose]
	public override string ToString()
	{
		string format;
		if (IsDisposed)
		{
			format = "{0}: Size={1}, Disposed";
		}
		else
		{
			format = ((!(_unit != Unit.None)) ? "{0}: Size={1}" : "{0}: Size={1}, Unit={2}");
		}
		return format.FormatWithCurrentCulture(GetType().GetDisplayName(), _size, _unit);
	}

	public Buffer<TData> GetReadable()
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			_dataStore.AddReference();
			Buffer<TData> buffer = new Buffer<TData>(_dataStore, _unit);
			TraitSet traits = _traits.AssociateWithBuffer(buffer);
			buffer._traits = traits;
			return buffer;
		}
	}

	public WritableBuffer<TData> GetWritable()
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			TraitSetBuilder traits = new TraitSetBuilder(_traits);
			RawDataStore<TData> dataStore = _dataStore.Copy();
			return new WritableBuffer<TData>(dataStore, _unit, traits);
		}
	}

	public WritableBuffer<TData> MakeWritable()
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			using (this)
			{
				TraitSetBuilder traits = new TraitSetBuilder(_traits);
				RawDataStore<TData> dataStore = _dataStore.Copy();
				return new WritableBuffer<TData>(dataStore, _unit, traits);
			}
		}
	}

	public Buffer<TData> Slice(int startIndex, int length)
	{
		return Slice(startIndex, length, null);
	}

	public Buffer<TData> Slice(int startIndex, int length, Func<Trait, Trait> traitFilter)
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			TraitScope scope = new TraitScope(startIndex, length);
			IEnumerable<Trait> traits = Traits.Slice(scope, -startIndex, preserveGlobalTraits: true, traitFilter);
			RawDataStore<TData> dataStore = _dataStore.Slice(startIndex, length);
			return new Buffer<TData>(dataStore, Unit, traits);
		}
	}

	public Buffer<TData> Join(Buffer<TData> other, Unit unit)
	{
		return Join(other, unit, null);
	}

	public Buffer<TData> Join(Buffer<TData> other, Unit unit, Func<Trait, Trait> traitFilter)
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			other.GuardParam("other").NotNull();
			unit.GuardParam("unit").NotNull();
			return Join(new Buffer<TData>[2] { this, other }, unit, traitFilter);
		}
	}

	public Buffer<TResult> Transform<TResult>(Func<TData, TResult> transformer, Unit unit, IEnumerable<Trait> traits)
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			transformer.GuardParam("transformer").NotNull();
			unit.GuardParam("unit").NotNull();
			traits.GuardParam("traits").NotNull();
			RawDataStore<TResult> dataStore = _dataStore.Transform(transformer);
			return new Buffer<TResult>(dataStore, unit, traits);
		}
	}

	public Buffer<TResult> Transform<TResult>(Func<TData, TResult> transformer, Unit unit, Func<Trait, Trait> traitFilter)
	{
		traitFilter.GuardParam("traitFilter").NotNull();
		IEnumerable<Trait> traits = _traits.GetTraits<Trait>().Select(traitFilter).WhereNotNull();
		return Transform(transformer, unit, traits);
	}

	public Buffer<TResult> Transform<TResult>(Func<TData, int, TResult> transformer, Unit unit, IEnumerable<Trait> traits)
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			transformer.GuardParam("transformer").NotNull();
			unit.GuardParam("unit").NotNull();
			traits.GuardParam("traits").NotNull();
			RawDataStore<TResult> dataStore = _dataStore.Transform(transformer);
			return new Buffer<TResult>(dataStore, unit, traits);
		}
	}

	public Buffer<TResult> Transform<TResult>(Func<TData, int, TResult> transformer, Unit unit, Func<Trait, Trait> traitFilter)
	{
		traitFilter.GuardParam("traitFilter").NotNull();
		IEnumerable<Trait> traits = _traits.GetTraits<Trait>().Select(traitFilter).WhereNotNull();
		return Transform(transformer, unit, traits);
	}

	public Buffer<TResult> Transform<TResult>(TryTransform<TData, TResult> transformer, TResult fallbackResult, Unit unit, IEnumerable<Trait> traits)
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			transformer.GuardParam("transformer").NotNull();
			unit.GuardParam("unit").NotNull();
			traits.GuardParam("traits").NotNull();
			IList<int> allIndices = NamedIndicesTrait.GetAllIndices(_traits, "Invalid Samples");
			RawDataStore<TResult> dataStore = _dataStore.TryTransform(transformer, fallbackResult, allIndices);
			Buffer<TResult> buffer = new Buffer<TResult>(dataStore, unit, traits.Where(ExcludeInvalidSamplesTrait));
			if (allIndices.Count > 0)
			{
				buffer.Traits.Add(new NamedIndicesTrait(new TraitScope(0, _size), "Invalid Samples", allIndices));
			}
			return buffer;
		}
	}

	public Buffer<TResult> Transform<TResult>(TryTransform<TData, TResult> transformer, TResult fallbackResult, Unit unit, Func<Trait, Trait> traitFilter)
	{
		traitFilter.GuardParam("traitFilter").NotNull();
		IEnumerable<Trait> traits = _traits.GetTraits<Trait>().Select(traitFilter).WhereNotNull();
		return Transform(transformer, fallbackResult, unit, traits);
	}

	public IEnumerator<TData> GetEnumerator()
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
		}
		return YieldEnumerator();
	}

	public bool Contains(TData item)
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			return _dataStore.IndexOf(item) >= 0;
		}
	}

	public int IndexOf(TData item)
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			return _dataStore.IndexOf(item);
		}
	}

	public void CopyTo(TData[] array, int arrayIndex)
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			array.GuardParam("array").NotNull();
			arrayIndex.GuardParam("arrayIndex").NonNegative().CopyToSufficientSize(array.Length, _size);
			_dataStore.CopyTo(array, arrayIndex);
			UnlockedGuardNotDisposed();
		}
	}

	public void CopyTo(int sourceIndex, WritableBuffer<TData> destination, int destinationIndex, int length)
	{
		lock (_dataStore)
		{
			UnlockedGuardNotDisposed();
			destination.GuardParam("destination").NotNull();
			ValidationExtensions.CopyToValid(sourceIndex, _size, destinationIndex, destination.Size, length);
			_dataStore.CopyTo(sourceIndex, destination.GetDataStore(), destinationIndex, length);
			UnlockedGuardNotDisposed();
		}
	}

	public void Dispose()
	{
		lock (_dataStore)
		{
			if (!UnlockedIsDisposed())
			{
				RawDataStore.Dispose(ref _dataStore, _dataStoreVersion);
			}
		}
	}

	private bool UnlockedIsDisposed()
	{
		if (!(_dataStore is DisposedRawDataStore<TData>))
		{
			return !RawDataStore.Verify(ref _dataStore, _dataStoreVersion);
		}
		return true;
	}

	private void UnlockedGuardNotDisposed()
	{
		if (UnlockedIsDisposed())
		{
			_dataStore.Touch();
		}
	}

	IBuffer IBuffer.GetReadable()
	{
		return GetReadable();
	}

	IBuffer IBuffer.GetReadable(Func<Trait, Trait> traitFilter)
	{
		if (traitFilter != null)
		{
			return Slice(0, _size, traitFilter);
		}
		return GetReadable();
	}

	IBuffer IBuffer.Slice(int startIndex, int length)
	{
		return Slice(startIndex, length);
	}

	IBuffer IBuffer.Slice(int startIndex, int length, Func<Trait, Trait> traitFilter)
	{
		return Slice(startIndex, length, traitFilter);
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

	internal Buffer(RawDataStore<TData> dataStore, Unit unit)
		: this(dataStore, unit, Enumerable.Empty<Trait>())
	{
	}

	internal Buffer(RawDataStore<TData> dataStore, Unit unit, IEnumerable<Trait> traits)
	{
		dataStore.GuardParam("dataStore").NotNull();
		unit.GuardParam("unit").NotNull();
		traits.GuardParam("traits").NotNull();
		_dataStore = dataStore;
		_dataStoreVersion = dataStore.GetVerifier();
		_size = dataStore.Size;
		_unit = unit;
		_traits = TraitSet.Create(this, traits);
	}

	internal RawDataStore<TData> GetDataStore()
	{
		return _dataStore;
	}

	private IEnumerator<TData> YieldEnumerator()
	{
		for (int i = 0; i < _size; i++)
		{
			yield return this[i];
		}
	}

	private static bool ExcludeInvalidSamplesTrait(Trait trait)
	{
		NamedIndicesTrait namedIndicesTrait = trait as NamedIndicesTrait;
		if (!(namedIndicesTrait == null))
		{
			return !namedIndicesTrait.Name.OrdinalEqual("Invalid Samples");
		}
		return true;
	}

	internal static Buffer<TData> Join(Buffer<TData>[] buffers, Unit unit, Func<Trait, Trait> traitFilter)
	{
		int num = 0;
		List<Trait> list = new List<Trait>();
		RawDataStore<TData>[] array = new RawDataStore<TData>[buffers.Length];
		for (int i = 0; i < buffers.Length; i++)
		{
			Buffer<TData> buffer = buffers[i];
			TraitScope scope = new TraitScope(0, buffer.Size);
			IEnumerable<Trait> collection = buffer.Traits.Slice(scope, num, preserveGlobalTraits: false, traitFilter);
			list.AddRange(collection);
			RawDataStore<TData> dataStore = buffer._dataStore;
			lock (dataStore)
			{
				buffer.UnlockedGuardNotDisposed();
				array[i] = dataStore;
			}
			num += buffer.Size;
		}
		RawDataStore<TData> dataStore2 = JoinDataStore.Join(array, out var joinLocations);
		joinLocations.IfNotNull(list.Add);
		return new Buffer<TData>(dataStore2, unit, list);
	}
}
