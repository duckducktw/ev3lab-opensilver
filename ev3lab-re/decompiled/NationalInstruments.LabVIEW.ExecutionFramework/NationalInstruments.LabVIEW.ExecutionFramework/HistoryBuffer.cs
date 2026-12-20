using System;
using System.Collections;
using System.Collections.Generic;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

[DataTypeDescriptor(typeof(HistoryBuffer1DDescriptor<, >))]
public class HistoryBuffer<T> : IHistoryBuffer<T>, IHistoryBuffer, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private T[] _data;

	private int _insertIndex;

	private int _lastCopiedVerifier;

	public int Capacity { get; private set; }

	public int TotalCount { get; private set; }

	public int Verifier { get; private set; }

	public T this[int index]
	{
		get
		{
			if (index < 0 || index >= Math.Min(TotalCount, Capacity))
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (TotalCount < Capacity)
			{
				index += _insertIndex - TotalCount;
				if (index < 0)
				{
					index += Capacity;
				}
			}
			else
			{
				index += _insertIndex;
				if (index >= Capacity)
				{
					index -= Capacity;
				}
			}
			return _data[index];
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public int Count => Math.Min(TotalCount, Capacity);

	public bool IsReadOnly => true;

	public event EventHandler<HistoryBufferDataChangedEventArgs> DataChanged;

	public HistoryBuffer(int capacity)
		: this(capacity, 0, (IList<T>)null)
	{
	}

	public HistoryBuffer(int capacity, int totalCount, IList<T> data)
	{
		int num = data?.Count ?? 0;
		if (totalCount != num && (totalCount <= num || num < capacity))
		{
			throw new ArgumentException("not enough data provided for combination of capacity and totalCount");
		}
		Capacity = capacity;
		TotalCount = totalCount;
		Verifier = VerifierGenerator.Next();
		_lastCopiedVerifier = 0;
		_data = new T[capacity];
		int num2 = Math.Min(num, capacity);
		if (num2 != 0)
		{
			int num3 = num - num2;
			for (int i = 0; i < num2; i++)
			{
				_data[i] = data[num3];
				num3++;
			}
		}
		_insertIndex = num2;
	}

	internal static HistoryBuffer<T> CloneVerifiers(HistoryBuffer<T> originalBuffer)
	{
		HistoryBuffer<T> historyBuffer = new HistoryBuffer<T>(originalBuffer.Capacity, 0, null);
		historyBuffer.Verifier = originalBuffer.Verifier;
		historyBuffer._lastCopiedVerifier = originalBuffer._lastCopiedVerifier;
		return historyBuffer;
	}

	public void UpdateFrom(IHistoryBuffer<T> source)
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
			if (num > source.Capacity && source.Capacity < Capacity)
			{
				num = source.Capacity;
			}
			int num2 = Math.Min(num, Capacity);
			int num3 = Math.Min(source.TotalCount, source.Capacity) - num2;
			int num4 = 0;
			while (num4 < num2)
			{
				AppendValueCore(source[num3]);
				num4++;
				num3++;
			}
			TotalCount += num;
		}
	}

	public void Append(IEnumerable<T> values)
	{
		int num = 0;
		foreach (T value in values)
		{
			AppendValueCore(value);
			num++;
		}
		TotalCount += num;
		_lastCopiedVerifier = 0;
		if (DataChanged != null)
		{
			DataChanged(this, new HistoryBufferDataChangedEventArgs(num));
		}
	}

	public void Append(T value)
	{
		AppendValueCore(value);
		TotalCount++;
		_lastCopiedVerifier = 0;
		if (DataChanged != null)
		{
			DataChanged(this, new HistoryBufferDataChangedEventArgs(1));
		}
	}

	private void AppendValueCore(T value)
	{
		if (_insertIndex == Capacity)
		{
			_insertIndex = 0;
		}
		_data[_insertIndex] = value;
		_insertIndex++;
	}

	public int IndexOf(T item)
	{
		int num = 0;
		using (IEnumerator<T> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				if (object.Equals(current, item))
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}

	public void Insert(int index, T item)
	{
		throw new InvalidOperationException();
	}

	public void RemoveAt(int index)
	{
		throw new InvalidOperationException();
	}

	public void Add(T item)
	{
		throw new InvalidOperationException();
	}

	public void Clear()
	{
		throw new InvalidOperationException();
	}

	public bool Contains(T item)
	{
		using (IEnumerator<T> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				if (object.Equals(current, item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		using IEnumerator<T> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			T current = enumerator.Current;
			array[arrayIndex++] = current;
		}
	}

	public bool Remove(T item)
	{
		throw new InvalidOperationException();
	}

	public IEnumerator<T> GetEnumerator()
	{
		int numVals = Count;
		int index = _insertIndex - numVals;
		if (index < 0)
		{
			index += Capacity;
		}
		int i = 0;
		while (i < numVals)
		{
			if (index >= Capacity)
			{
				index -= Capacity;
			}
			yield return _data[index];
			i++;
			index++;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
