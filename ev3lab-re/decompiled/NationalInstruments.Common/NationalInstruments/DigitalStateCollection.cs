using System;
using System.Collections;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public class DigitalStateCollection : ICollection, IEnumerable
{
	private class EnumeratorImpl : IEnumerator
	{
		private DigitalStateCollection _statesCollection;

		private int _currentState;

		public object Current
		{
			get
			{
				if (_currentState < _statesCollection.Count && _currentState >= 0)
				{
					return _statesCollection[_currentState];
				}
				throw ExceptionBuilderBase.InvalidOperation();
			}
		}

		public EnumeratorImpl(DigitalStateCollection statesCollection)
		{
			_currentState = -1;
			_statesCollection = statesCollection;
		}

		public void Reset()
		{
			_currentState = -1;
		}

		public bool MoveNext()
		{
			_currentState++;
			if (_currentState >= _statesCollection.Count)
			{
				_currentState = _statesCollection.Count;
				return false;
			}
			return true;
		}
	}

	private DigitalStatesBase _digitalStates;

	public DigitalState this[int stateIndex]
	{
		get
		{
			return _digitalStates[stateIndex];
		}
		set
		{
			_digitalStates[stateIndex] = value;
		}
	}

	public int Count => _digitalStates.Count;

	bool ICollection.IsSynchronized => _digitalStates.IsSynchronized;

	object ICollection.SyncRoot => _digitalStates.SyncRoot;

	internal DigitalStateCollection(DigitalStatesBase digitalStates)
	{
		_digitalStates = digitalStates;
	}

	public void CopyTo(DigitalState[] array, int index)
	{
		if (array == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("states");
		}
		if (index < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("index");
		}
		if (index >= array.Length && (index != 0 || array.Length != 0))
		{
			throw ExceptionBuilder.ArgumentGreaterThanLength("index");
		}
		if (Count > array.Length - index)
		{
			throw ExceptionBuilder.NotEnoughCapacity();
		}
		int num = 0;
		while (num < Count)
		{
			array[index] = this[num];
			num++;
			index++;
		}
	}

	void ICollection.CopyTo(Array array, int index)
	{
		if (array == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("array");
		}
		if (array.Rank != 1)
		{
			throw ExceptionBuilderBase.InvalidArgument("array");
		}
		if (!array.GetType().GetElementType().IsAssignableFrom(typeof(DigitalState)))
		{
			throw ExceptionBuilder.InvalidCast(array.GetType().GetElementType(), typeof(DigitalState));
		}
		CopyTo((DigitalState[])array, index);
	}

	public IEnumerator GetEnumerator()
	{
		return new EnumeratorImpl(this);
	}
}
