using System.Collections.Generic;
using System.Threading;

namespace System.Collections.Concurrent;

internal class BlockingCollection<T>
{
	private readonly object _lock = new object();

	private readonly AutoResetEvent _consumerSignal = new AutoResetEvent(initialState: false);

	private readonly T[] _collection;

	private int _nextIndex;

	private int _firstIndex;

	private bool _isAddingCompleted;

	public bool IsAddingCompleted
	{
		get
		{
			lock (_lock)
			{
				return _isAddingCompleted;
			}
		}
	}

	public BlockingCollection(int boundedCapacity)
	{
		_collection = new T[boundedCapacity + 1];
		_firstIndex = (_nextIndex = 0);
	}

	public void CompleteAdding()
	{
		lock (_lock)
		{
			_isAddingCompleted = true;
		}
		_consumerSignal.Set();
	}

	public bool TryAdd(T item)
	{
		lock (_lock)
		{
			if (_isAddingCompleted)
			{
				return false;
			}
			_collection[_nextIndex] = item;
			BoundedIncrement(ref _nextIndex);
			if (_nextIndex == _firstIndex)
			{
				_collection[_firstIndex] = default;
				BoundedIncrement(ref _firstIndex);
			}
		}
		_consumerSignal.Set();
		return true;
	}

	public IEnumerable<T> GetConsumingEnumerable()
	{
		while (!IsAddingCompleted)
		{
			_consumerSignal.WaitOne();
			T[] items;
			lock (_lock)
			{
				int count = GetCount();
				items = new T[count];
				int i = _firstIndex;
				int num = 0;
				while (i != _nextIndex)
				{
					items[num] = _collection[i];
					_collection[i] = default;
					BoundedIncrement(ref i);
					num++;
				}
				_firstIndex = _nextIndex;
			}
			try
			{
				T[] array = items;
				for (int j = 0; j < array.Length; j++)
				{
					yield return array[j];
				}
			}
			finally
			{
			}
		}
	}

	private void BoundedIncrement(ref int i)
	{
		i = (i + 1) % _collection.Length;
	}

	private int GetCount()
	{
		return (_nextIndex >= _firstIndex) ? (_nextIndex - _firstIndex) : (_collection.Length - _firstIndex + _nextIndex);
	}
}
