using System;
using System.Collections;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public class DigitalWaveformSignalCollection : ICollection, IEnumerable
{
	private class EnumeratorImpl : IEnumerator
	{
		private DigitalWaveformSignalCollection _signalCollection;

		private int _currentSignal;

		public object Current
		{
			get
			{
				if (_currentSignal < _signalCollection.Count && _currentSignal >= 0)
				{
					return _signalCollection[_currentSignal];
				}
				throw ExceptionBuilderBase.InvalidOperation();
			}
		}

		public EnumeratorImpl(DigitalWaveformSignalCollection signalCollection)
		{
			_currentSignal = -1;
			_signalCollection = signalCollection;
		}

		public void Reset()
		{
			_currentSignal = -1;
		}

		public bool MoveNext()
		{
			_currentSignal++;
			if (_currentSignal >= _signalCollection.Count)
			{
				_currentSignal = _signalCollection.Count;
				return false;
			}
			return true;
		}
	}

	private DigitalWaveform _waveform;

	private DigitalWaveformSignal[] _signals;

	public DigitalWaveformSignal this[int signalIndex]
	{
		get
		{
			if (signalIndex >= Count || signalIndex < 0)
			{
				throw ExceptionBuilder.WaveformSignalsOutOfRange("signalIndex");
			}
			if (_signals[signalIndex] == null)
			{
				_signals[signalIndex] = new DigitalWaveformSignal(_waveform, signalIndex);
			}
			return _signals[signalIndex];
		}
	}

	public DigitalWaveformSignal this[string signalName]
	{
		get
		{
			DigitalWaveformSignal digitalWaveformSignal = null;
			if (_waveform.ExtendedProperties["NI_LineNames"] is string)
			{
				string[] signalNames = _waveform.GetSignalNames();
				int num = IndexOf(signalNames, signalName);
				if (num != -1)
				{
					int signalIndex = _waveform.FlopSignalIndex(num);
					digitalWaveformSignal = this[signalIndex];
				}
			}
			if (digitalWaveformSignal == null)
			{
				throw ExceptionBuilder.SignalNotFound();
			}
			return digitalWaveformSignal;
		}
	}

	public int Count => _waveform.DigitalData.SignalCount;

	bool ICollection.IsSynchronized => _waveform.DataCollection.IsSynchronized;

	object ICollection.SyncRoot => _waveform.DataCollection.SyncRoot;

	internal DigitalWaveformSignalCollection(DigitalWaveform waveform)
	{
		_waveform = waveform;
		_signals = new DigitalWaveformSignal[waveform.DigitalData.SignalCount];
	}

	private int IndexOf(string[] signals, string signalName)
	{
		for (int num = signals.Length - 1; num >= 0; num--)
		{
			if (signals[num] == signalName)
			{
				return num;
			}
		}
		return -1;
	}

	public int IndexOf(DigitalWaveformSignal signal)
	{
		for (int i = 0; i < Count; i++)
		{
			if (this[i] == signal)
			{
				return i;
			}
		}
		return -1;
	}

	public void CopyTo(DigitalWaveformSignal[] array, int index)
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
		if (!array.GetType().GetElementType().IsAssignableFrom(typeof(DigitalWaveformSignal)))
		{
			throw ExceptionBuilder.InvalidCast(array.GetType().GetElementType(), typeof(DigitalWaveformSignal));
		}
		CopyTo((DigitalWaveformSignal[])array, index);
	}

	public IEnumerator GetEnumerator()
	{
		return new EnumeratorImpl(this);
	}
}
