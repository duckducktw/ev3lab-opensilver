using System;
using System.Collections.Generic;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Internal;

internal sealed class ArrayDataStore<TData> : RawDataStore<TData>
{
	private readonly ArrayBufferPool _bufferPool;

	private readonly TData[] _array;

	public override TData this[int index]
	{
		get
		{
			return _array[index];
		}
		set
		{
			Invalidate();
			_array[index] = value;
		}
	}

	public override int Size => _array.Length;

	public override BufferPool BufferPool => _bufferPool;

	public ArrayDataStore(ArrayBufferPool bufferPool, TData[] samples)
	{
		_bufferPool = bufferPool;
		_array = samples;
		AddReference();
	}

	public override void AddReference()
	{
		_bufferPool.AddReference(this);
	}

	public override void RemoveReference()
	{
		_bufferPool.RemoveReference(this);
	}

	public override void CopyTo(int sourceIndex, RawDataStore<TData> destination, int destinationIndex, int length)
	{
		if (destination is ArrayDataStore<TData> arrayDataStore)
		{
			Array.Copy(_array, sourceIndex, arrayDataStore._array, destinationIndex, length);
		}
		else
		{
			base.CopyTo(sourceIndex, destination, destinationIndex, length);
		}
	}

	public override int IndexOf(TData item)
	{
		return Array.IndexOf(_array, item);
	}

	public override RawDataStore<TData> Copy()
	{
		TData[] array = new TData[_array.Length];
		Array.Copy(_array, 0, array, 0, _array.Length);
		return new ArrayDataStore<TData>(_bufferPool, array);
	}

	public override RawDataStore<TResult> Transform<TResult>(Func<TData, TResult> transformer)
	{
		ArrayDataStore<TResult> arrayDataStore = _bufferPool.GetRawDataStore<TResult>(_array.Length).AssertType<ArrayDataStore<TResult>>(new string[0]);
		for (int i = 0; i < _array.Length; i++)
		{
			arrayDataStore._array[i] = transformer(_array[i]);
		}
		return arrayDataStore;
	}

	public override RawDataStore<TResult> Transform<TResult>(Func<TData, int, TResult> transformer)
	{
		ArrayDataStore<TResult> arrayDataStore = _bufferPool.GetRawDataStore<TResult>(_array.Length).AssertType<ArrayDataStore<TResult>>(new string[0]);
		for (int i = 0; i < _array.Length; i++)
		{
			arrayDataStore._array[i] = transformer(_array[i], i);
		}
		return arrayDataStore;
	}

	public override RawDataStore<TResult> TryTransform<TResult>(TryTransform<TData, TResult> transformer, TResult fallbackResult, IList<int> invalidSamples)
	{
		ArrayDataStore<TResult> arrayDataStore = _bufferPool.GetRawDataStore<TResult>(_array.Length).AssertType<ArrayDataStore<TResult>>(new string[0]);
		int index = -1;
		int nextIndexValue = invalidSamples.GetNextIndexValue(ref index);
		for (int i = 0; i < _array.Length; i++)
		{
			if (i == nextIndexValue || !transformer(this[i], out arrayDataStore._array[i]))
			{
				arrayDataStore._array[i] = fallbackResult;
				if (i != nextIndexValue)
				{
					invalidSamples.Insert(index, i);
				}
				nextIndexValue = invalidSamples.GetNextIndexValue(ref index);
			}
		}
		return arrayDataStore;
	}

	public override RawDataStore<TData> TryTransformInPlace(Func<TData, TData> transformer)
	{
		Invalidate();
		for (int i = 0; i < _array.Length; i++)
		{
			_array[i] = transformer(_array[i]);
		}
		Invalidate();
		return this;
	}

	public override RawDataStore<TData> TryTransformInPlace(Func<TData, int, TData> transformer)
	{
		Invalidate();
		for (int i = 0; i < _array.Length; i++)
		{
			_array[i] = transformer(_array[i], i);
		}
		Invalidate();
		return this;
	}
}
