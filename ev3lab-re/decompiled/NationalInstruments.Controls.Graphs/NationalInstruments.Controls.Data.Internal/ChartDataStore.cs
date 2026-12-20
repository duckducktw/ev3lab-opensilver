using System;
using System.Collections.Generic;
using NationalInstruments.Data;
using NationalInstruments.Data.Primitives;

namespace NationalInstruments.Controls.Data.Internal;

internal sealed class ChartDataStore<TData> : RawDataStore<TData>
{
	private TData[] _array;

	private int _beginIndex;

	private int _size;

	public override TData this[int index]
	{
		get
		{
			int num = (index + _beginIndex) % Capacity;
			return _array[num];
		}
		set
		{
			int num = (index + _beginIndex) % Capacity;
			_array[num] = value;
		}
	}

	public override int Size => _size;

	public override BufferPool BufferPool => null;

	public int Capacity => _array.Length;

	public ChartDataStore(int capacity)
	{
		_array = new TData[capacity];
	}

	public void Clear()
	{
		_beginIndex = 0;
		_size = 0;
		Invalidate();
	}

	public override void AddReference()
	{
	}

	public override void RemoveReference()
	{
	}

	public override RawDataStore<TData> Copy()
	{
		ChartDataStore<TData> chartDataStore = new ChartDataStore<TData>(Capacity);
		Array.Copy(_array, 0, chartDataStore._array, 0, Capacity);
		chartDataStore._beginIndex = _beginIndex;
		chartDataStore._size = _size;
		return chartDataStore;
	}

	public void Add(TData value)
	{
		this[_size] = value;
		if (_size < Capacity)
		{
			_size++;
			return;
		}
		int num = _beginIndex + 1;
		_beginIndex = num % Capacity;
	}

	public void AddValues(IList<TData> values)
	{
		int count = values.Count;
		int num = ((_size < Capacity) ? _size : _beginIndex);
		if (count >= Capacity)
		{
			_beginIndex = 0;
			int num2 = count - Capacity;
			for (int i = 0; i < Capacity; i++)
			{
				_array[i] = values[num2];
				num2++;
			}
			_size = Capacity;
		}
		else if (num + count > Capacity)
		{
			int num3 = 0;
			int j;
			for (j = num; j < Capacity; j++)
			{
				_array[j] = values[num3];
				num3++;
			}
			j = 0;
			while (num3 < count)
			{
				_array[j] = values[num3];
				num3++;
				j++;
			}
			_beginIndex = j;
			_size = Capacity;
		}
		else
		{
			int num4 = 0;
			int num5 = num;
			while (num4 < count)
			{
				_array[num5] = values[num4];
				num4++;
				num5++;
			}
			if (_size < Capacity)
			{
				_size += count;
			}
			else
			{
				_beginIndex = (_beginIndex + count) % Capacity;
			}
		}
	}

	public void UpdateCapacity(int newCapacity)
	{
		TData[] array = new TData[newCapacity];
		if (newCapacity < Capacity)
		{
			if (Size < newCapacity)
			{
				Array.Copy(_array, array, Size);
			}
			else
			{
				int num = (_beginIndex + _size - 1) % Capacity;
				for (int num2 = newCapacity - 1; num2 >= 0; num2--)
				{
					TData val = _array[num];
					array[num2] = val;
					num--;
					if (num < 0)
					{
						num = _size - 1;
					}
				}
				_size = newCapacity;
				_beginIndex = 0;
			}
		}
		else
		{
			CopyToNewBuffers(_array, array);
			_beginIndex = 0;
		}
		_array = array;
	}

	internal void InvalidateDataStore()
	{
		Invalidate();
	}

	private void CopyToNewBuffers(TData[] oldData, TData[] newData)
	{
		int num = Size - _beginIndex;
		Array.Copy(oldData, _beginIndex, newData, 0, num);
		Array.Copy(oldData, 0, newData, num, _beginIndex);
	}
}
