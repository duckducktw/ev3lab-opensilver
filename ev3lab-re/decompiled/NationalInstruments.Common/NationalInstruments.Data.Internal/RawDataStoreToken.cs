using System;
using System.Threading;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Internal;

internal class RawDataStoreToken
{
	private readonly object LockObject = new object();

	private readonly WeakReference _dataStoreReference;

	private readonly Type _dataType;

	private readonly int _size;

	private int _referenceCount;

	public Type DataType => _dataType;

	public virtual bool IsAlive => _dataStoreReference.IsAlive;

	public bool IsUnreferenced => _referenceCount == 0;

	public int Size => _size;

	protected int ReferenceCount => _referenceCount;

	public RawDataStoreToken(RawDataStore dataStore)
	{
		dataStore.GuardParam("dataStore").NotNull();
		_dataStoreReference = new WeakReference(dataStore);
		_size = dataStore.Size;
		_dataType = dataStore.DataType;
		_referenceCount = 1;
	}

	public virtual RawDataStore<TData> GetDataStore<TData>()
	{
		object target = _dataStoreReference.Target;
		return (RawDataStore<TData>)target;
	}

	public void IncrementReferenceCount()
	{
		Interlocked.Increment(ref _referenceCount);
	}

	public void DecrementReferenceCount()
	{
		lock (LockObject)
		{
			if (_referenceCount > 0)
			{
				_referenceCount--;
			}
		}
	}

	internal int GetReferenceCount()
	{
		return _referenceCount;
	}
}
