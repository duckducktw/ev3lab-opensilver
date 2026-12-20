using System;
using System.Collections;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public class DigitalWaveformSampleCollection : ICollection, IEnumerable
{
	private class EnumeratorImpl : IEnumerator
	{
		private DigitalWaveformSampleCollection _sampleCollection;

		private int _currentSample;

		public object Current
		{
			get
			{
				if (_currentSample < _sampleCollection.Count && _currentSample >= 0)
				{
					return _sampleCollection[_currentSample];
				}
				throw ExceptionBuilderBase.InvalidOperation();
			}
		}

		public EnumeratorImpl(DigitalWaveformSampleCollection sampleCollection)
		{
			_currentSample = -1;
			_sampleCollection = sampleCollection;
		}

		public void Reset()
		{
			_currentSample = -1;
		}

		public bool MoveNext()
		{
			_currentSample++;
			if (_currentSample >= _sampleCollection.Count)
			{
				_currentSample = _sampleCollection.Count;
				return false;
			}
			return true;
		}
	}

	private DigitalWaveform _waveform;

	private DigitalWaveformSample[] _samples;

	public DigitalWaveformSample this[int sampleIndex]
	{
		get
		{
			if (sampleIndex >= Count || sampleIndex < 0)
			{
				throw ExceptionBuilder.WaveformSampleOutOfRange("sampleIndex");
			}
			if (_samples[sampleIndex] == null)
			{
				_samples[sampleIndex] = new DigitalWaveformSample(_waveform, sampleIndex);
			}
			return _samples[sampleIndex];
		}
	}

	public int Count => _waveform.DigitalData.SampleCount;

	bool ICollection.IsSynchronized => _waveform.DataCollection.IsSynchronized;

	object ICollection.SyncRoot => _waveform.DataCollection.SyncRoot;

	internal DigitalWaveformSampleCollection(DigitalWaveform waveform)
	{
		_waveform = waveform;
		_samples = new DigitalWaveformSample[waveform.DigitalData.SampleCount];
	}

	public int IndexOf(DigitalWaveformSample sample)
	{
		for (int i = 0; i < Count; i++)
		{
			if (this[i] == sample)
			{
				return i;
			}
		}
		return -1;
	}

	public void CopyTo(DigitalWaveformSample[] array, int index)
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
		if (!array.GetType().GetElementType().IsAssignableFrom(typeof(DigitalWaveformSample)))
		{
			throw ExceptionBuilder.InvalidCast(array.GetType().GetElementType(), typeof(DigitalWaveformSample));
		}
		CopyTo((DigitalWaveformSample[])array, index);
	}

	public IEnumerator GetEnumerator()
	{
		return new EnumeratorImpl(this);
	}
}
