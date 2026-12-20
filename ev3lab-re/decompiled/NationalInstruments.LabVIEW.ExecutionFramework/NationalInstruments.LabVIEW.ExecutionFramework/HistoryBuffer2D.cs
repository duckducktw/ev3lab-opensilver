using System;
using System.Collections;
using System.Collections.Generic;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

[DataTypeDescriptor(typeof(HistoryBuffer2DDescriptor<, >))]
public class HistoryBuffer2D<T> : I2DHistoryBuffer<T>, I2DHistoryBuffer, IHistoryBuffer, IEnumerable<T[]>, IEnumerable
{
	private T[,] _data;

	private int _insertIndex;

	private int _lastCopiedVerifier;

	public T this[int index1, int index2]
	{
		get
		{
			if (index1 < 0 || index1 >= Math.Min(TotalCount, Capacity))
			{
				throw new ArgumentOutOfRangeException("index1");
			}
			if (TotalCount < Capacity)
			{
				index1 += _insertIndex - TotalCount;
				if (index1 < 0)
				{
					index1 += Capacity;
				}
			}
			else
			{
				index1 += _insertIndex;
				if (index1 >= Capacity)
				{
					index1 -= Capacity;
				}
			}
			return _data[index1, index2];
		}
	}

	public int Width => _data.GetLength(1);

	public int Capacity { get; private set; }

	public int TotalCount { get; private set; }

	public int Verifier { get; private set; }

	public int Count => Math.Min(TotalCount, Capacity);

	public event EventHandler<HistoryBufferDataChangedEventArgs> DataChanged;

	public HistoryBuffer2D(int capacity)
		: this(capacity, (I2DHistoryBuffer<T>)null)
	{
	}

	public HistoryBuffer2D(int capacity, I2DHistoryBuffer<T> data)
	{
		int num = 0;
		int num2 = 0;
		if (data != null)
		{
			num = data.TotalCount;
			num2 = data.Count;
		}
		if (num != num2 && num2 < capacity)
		{
			throw new ArgumentException("not enough data provided for combination of capacity and totalCount");
		}
		Capacity = capacity;
		TotalCount = 0;
		_insertIndex = 0;
		_lastCopiedVerifier = 0;
		_data = AllocateBuffer(capacity, data?.Width ?? 0);
		UpdateFrom(data);
	}

	internal static HistoryBuffer2D<T> CloneVerifiers(HistoryBuffer2D<T> originalBuffer)
	{
		HistoryBuffer2D<T> historyBuffer2D = new HistoryBuffer2D<T>(originalBuffer.Capacity, null);
		historyBuffer2D.Verifier = originalBuffer.Verifier;
		historyBuffer2D._lastCopiedVerifier = originalBuffer._lastCopiedVerifier;
		return historyBuffer2D;
	}

	public void Append(T[,] values)
	{
		int num = 0;
		int length = values.GetLength(0);
		if (values.GetLength(0) >= Capacity)
		{
			_insertIndex = 0;
			num = values.GetLength(0) - Capacity;
		}
		if (_data.GetLength(1) != values.GetLength(1))
		{
			_insertIndex = 0;
			TotalCount = 0;
			Verifier = VerifierGenerator.Next();
			_data = AllocateBuffer(Capacity, values.GetLength(1));
		}
		for (int i = num; i < length; i++)
		{
			AppendValueCore(values, i);
		}
		TotalCount += values.GetLength(0);
		_lastCopiedVerifier = 0;
		if (DataChanged != null)
		{
			DataChanged(this, new HistoryBufferDataChangedEventArgs(length));
		}
	}

	public void Append1D(T[] value)
	{
		if (_data.GetLength(1) != value.Length)
		{
			_insertIndex = 0;
			TotalCount = 0;
			Verifier = VerifierGenerator.Next();
			_data = AllocateBuffer(Capacity, value.Length);
		}
		AppendValueCore(value);
		TotalCount++;
		_lastCopiedVerifier = 0;
		if (DataChanged != null)
		{
			DataChanged(this, new HistoryBufferDataChangedEventArgs(value.Length));
		}
	}

	private static T[,] AllocateBuffer(int capacity, int width)
	{
		return new T[capacity, width];
	}

	private void AppendValueCore(T[] value)
	{
		if (_insertIndex == Capacity)
		{
			_insertIndex = 0;
		}
		int length = value.GetLength(0);
		for (int i = 0; i < length; i++)
		{
			_data[_insertIndex, i] = value[i];
		}
		_insertIndex++;
	}

	private void AppendValueCore(T[,] value, int row)
	{
		if (_insertIndex == Capacity)
		{
			_insertIndex = 0;
		}
		int length = value.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			_data[_insertIndex, i] = value[row, i];
		}
		_insertIndex++;
	}

	private void AppendValueCore(I2DHistoryBuffer<T> value, int row)
	{
		if (_insertIndex == Capacity)
		{
			_insertIndex = 0;
		}
		int width = value.Width;
		for (int i = 0; i < width; i++)
		{
			_data[_insertIndex, i] = value[row, i];
		}
		_insertIndex++;
	}

	public void UpdateFrom(I2DHistoryBuffer<T> source)
	{
		int num;
		if (source == null)
		{
			Verifier = VerifierGenerator.Next();
			TotalCount = 0;
			_insertIndex = 0;
			_lastCopiedVerifier = 0;
			num = 0;
		}
		else if (_lastCopiedVerifier != 0 && _lastCopiedVerifier == source.Verifier)
		{
			num = source.TotalCount - TotalCount;
		}
		else
		{
			Verifier = VerifierGenerator.Next();
			TotalCount = 0;
			_insertIndex = 0;
			_lastCopiedVerifier = source.Verifier;
			num = source.TotalCount;
		}
		if (num > 0)
		{
			if (_data.GetLength(1) != source.Width)
			{
				_data = AllocateBuffer(Capacity, source.Width);
			}
			if (num > source.Capacity && source.Capacity < Capacity)
			{
				num = source.Capacity;
			}
			int num2 = Math.Min(num, Capacity);
			int num3 = Math.Min(source.TotalCount, source.Capacity) - num2;
			int num4 = 0;
			while (num4 < num2)
			{
				AppendValueCore(source, num3);
				num4++;
				num3++;
			}
			TotalCount += num;
		}
	}

	public object GetValue(int index1, int index2)
	{
		return this[index1, index2];
	}

	public IEnumerator<T[]> GetEnumerator()
	{
		int numVals = Count;
		int index = _insertIndex - numVals;
		if (index < 0)
		{
			index += Capacity;
		}
		int width = _data.GetLength(1);
		int i = 0;
		while (i < numVals)
		{
			T[] value = new T[width];
			if (index >= Capacity)
			{
				index -= Capacity;
			}
			for (int j = 0; j < width; j++)
			{
				value[j] = _data[index, j];
			}
			yield return value;
			i++;
			index++;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
