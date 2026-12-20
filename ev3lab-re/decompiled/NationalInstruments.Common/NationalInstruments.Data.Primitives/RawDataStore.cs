using System;
using System.Collections.Generic;
using System.Threading;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

public abstract class RawDataStore
{
	private sealed class InvalidationListener
	{
		private readonly WeakReference _listener;

		public InvalidationListener(RawDataStore listener, RawDataStore dependency)
		{
			_listener = new WeakReference(listener);
			dependency._onInvalidated = (Action<RawDataStore>)Delegate.Combine(dependency._onInvalidated, new Action<RawDataStore>(OnDependencyInvalidated));
		}

		private void OnDependencyInvalidated(RawDataStore sender)
		{
			RawDataStore rawDataStore = (RawDataStore)_listener.Target;
			if (rawDataStore != null)
			{
				rawDataStore.Invalidate();
			}
			else
			{
				sender._onInvalidated = (Action<RawDataStore>)Delegate.Remove(sender._onInvalidated, new Action<RawDataStore>(OnDependencyInvalidated));
			}
		}
	}

	private Action<RawDataStore> _onInvalidated = delegate
	{
	};

	private int _verifier;

	public abstract Type DataType { get; }

	public abstract int Size { get; }

	public int GetVerifier()
	{
		int value = 0;
		int comparand = 0;
		return Interlocked.CompareExchange(ref _verifier, value, comparand);
	}

	public static void Dispose<TData>(ref RawDataStore<TData> dataStore, int expectedVerifier)
	{
		Dispose(ref dataStore, "The buffer has been disposed.", expectedVerifier);
	}

	public static bool Verify<TData>(ref RawDataStore<TData> dataStore, int expectedVerifier)
	{
		if (dataStore.GetVerifier() != expectedVerifier)
		{
			return Dispose(ref dataStore, "The data store was modified.", expectedVerifier);
		}
		return true;
	}

	protected void Invalidate()
	{
		Interlocked.Increment(ref _verifier);
		_onInvalidated(this);
	}

	public sealed override bool Equals(object obj)
	{
		return object.ReferenceEquals(this, obj);
	}

	public sealed override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override string ToString()
	{
		return "{0}: Size={1}".FormatWithCurrentCulture(GetType().GetDisplayName(), Size);
	}

	internal RawDataStore(IEnumerable<RawDataStore> dependencies)
	{
		if (dependencies == null)
		{
			return;
		}
		HashSet<RawDataStore> hashSet = new HashSet<RawDataStore>(dependencies);
		foreach (RawDataStore item in hashSet)
		{
			Listen(item);
		}
	}

	private static bool Dispose<TData>(ref RawDataStore<TData> dataStore, string message, int expectedVerifier)
	{
		dataStore.RemoveReference();
		dataStore = new DisposedRawDataStore<TData>(typeof(Buffer<TData>).GetDisplayName(), message)
		{
			_verifier = expectedVerifier
		};
		return false;
	}

	private void Listen(RawDataStore dependency)
	{
		if (dependency != null)
		{
			new InvalidationListener(this, dependency);
		}
	}
}
public abstract class RawDataStore<TData> : RawDataStore
{
	public abstract TData this[int index] { get; set; }

	public sealed override Type DataType => typeof(TData);

	public abstract BufferPool BufferPool { get; }

	protected RawDataStore()
		: base(null)
	{
	}

	protected RawDataStore(params RawDataStore[] dependencies)
		: base(dependencies)
	{
	}

	protected RawDataStore(IEnumerable<RawDataStore> dependencies)
		: base(dependencies)
	{
	}

	public static TData VerifiedRead(ref RawDataStore<TData> dataStore, int index, int expectedVerifier)
	{
		if (dataStore.GetVerifier() != expectedVerifier)
		{
			RawDataStore.Verify(ref dataStore, expectedVerifier);
		}
		return dataStore[index];
	}

	public abstract void AddReference();

	public abstract void RemoveReference();

	public virtual void Touch()
	{
	}

	public abstract RawDataStore<TData> Copy();

	public virtual void CopyTo(int sourceIndex, RawDataStore<TData> destination, int destinationIndex, int length)
	{
		for (int i = 0; i < length; i++)
		{
			destination[destinationIndex + i] = this[sourceIndex + i];
		}
	}

	public virtual int IndexOf(TData item)
	{
		EqualityComparer<TData> equalityComparer = EqualityComparer<TData>.Default;
		int size = Size;
		int num = -1;
		int num2 = 0;
		while (num < 0 && num2 < size)
		{
			TData y = this[num2];
			if (equalityComparer.Equals(item, y))
			{
				num = num2;
			}
			num2++;
		}
		return num;
	}

	public RawDataStore<TData> Slice(int startIndex, int length)
	{
		int size = Size;
		if (startIndex == 0 && length == size)
		{
			AddReference();
			return this;
		}
		startIndex.GuardParam("startIndex").IndexInRange(size);
		if (length == 0)
		{
			return EmptyDataStore<TData>.Instance;
		}
		length.GuardParam("length").IsInRange(length > 0 && startIndex + length <= size, "Slice range must fall within the size of the buffer.", new object[0]);
		return SliceCore(startIndex, length);
	}

	protected virtual RawDataStore<TData> SliceCore(int startIndex, int length)
	{
		return new SlicedDataStore<TData>(this, startIndex, length);
	}

	public virtual RawDataStore<TResult> Transform<TResult>(Func<TData, TResult> transformer)
	{
		int size = Size;
		AllocatingBufferPool allocatingBufferPool = (BufferPool as AllocatingBufferPool) ?? BufferPool.Default;
		RawDataStore<TResult> rawDataStore = allocatingBufferPool.GetRawDataStore<TResult>(size);
		for (int i = 0; i < size; i++)
		{
			rawDataStore[i] = transformer(this[i]);
		}
		return rawDataStore;
	}

	public virtual RawDataStore<TResult> Transform<TResult>(Func<TData, int, TResult> transformer)
	{
		int size = Size;
		AllocatingBufferPool allocatingBufferPool = (BufferPool as AllocatingBufferPool) ?? BufferPool.Default;
		RawDataStore<TResult> rawDataStore = allocatingBufferPool.GetRawDataStore<TResult>(size);
		for (int i = 0; i < size; i++)
		{
			rawDataStore[i] = transformer(this[i], i);
		}
		return rawDataStore;
	}

	public virtual RawDataStore<TResult> TryTransform<TResult>(TryTransform<TData, TResult> transformer, TResult fallbackResult, IList<int> invalidSamples)
	{
		int size = Size;
		AllocatingBufferPool allocatingBufferPool = (BufferPool as AllocatingBufferPool) ?? BufferPool.Default;
		RawDataStore<TResult> rawDataStore = allocatingBufferPool.GetRawDataStore<TResult>(size);
		int index = -1;
		int nextIndexValue = invalidSamples.GetNextIndexValue(ref index);
		for (int i = 0; i < size; i++)
		{
			if (i != nextIndexValue && transformer(this[i], out var result))
			{
				rawDataStore[i] = result;
				continue;
			}
			rawDataStore[i] = fallbackResult;
			if (i != nextIndexValue)
			{
				invalidSamples.Insert(index, i);
			}
			nextIndexValue = invalidSamples.GetNextIndexValue(ref index);
		}
		return rawDataStore;
	}

	public virtual RawDataStore<TData> TryTransformInPlace(Func<TData, TData> transformer)
	{
		Invalidate();
		int size = Size;
		for (int i = 0; i < size; i++)
		{
			this[i] = transformer(this[i]);
		}
		return this;
	}

	public virtual RawDataStore<TData> TryTransformInPlace(Func<TData, int, TData> transformer)
	{
		Invalidate();
		int size = Size;
		for (int i = 0; i < size; i++)
		{
			this[i] = transformer(this[i], i);
		}
		return this;
	}

	internal void CopyTo(TData[] array, int arrayIndex)
	{
		ArrayDataStore<TData> destination = new ArrayDataStore<TData>(BufferPool.Default.AssertType<ArrayBufferPool>(new string[0]), array);
		CopyTo(0, destination, arrayIndex, Size);
	}

	internal void CopyFrom(TData[] array)
	{
		ArrayDataStore<TData> arrayDataStore = new ArrayDataStore<TData>(BufferPool.Default.AssertType<ArrayBufferPool>(new string[0]), array);
		arrayDataStore.CopyTo(0, this, 0, array.Length);
	}
}
