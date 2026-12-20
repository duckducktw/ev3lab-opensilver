using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public sealed class AnalogWaveformSampleCollection<TData> : ICollection, ICollection<AnalogWaveformSample<TData>>, IEnumerable<AnalogWaveformSample<TData>>, IEnumerable
{
	private AnalogWaveform<TData> _waveform;

	private AnalogWaveformSample<TData>[] _samples;

	private static readonly object SyncRoot = new object();

	public AnalogWaveformSample<TData> this[int sampleIndex]
	{
		get
		{
			if (sampleIndex >= Count || sampleIndex < 0)
			{
				throw ExceptionBuilder.WaveformSampleOutOfRange("sampleIndex");
			}
			if (_samples[sampleIndex] == null)
			{
				_samples[sampleIndex] = new AnalogWaveformSample<TData>(_waveform, sampleIndex);
			}
			return _samples[sampleIndex];
		}
	}

	public int Count => _waveform.AnalogData.SampleCount;

	object ICollection.SyncRoot => SyncRoot;

	bool ICollection.IsSynchronized => false;

	bool ICollection<AnalogWaveformSample<TData>>.IsReadOnly => true;

	internal AnalogWaveformSampleCollection(AnalogWaveform<TData> waveform)
	{
		_waveform = waveform;
		_samples = new AnalogWaveformSample<TData>[waveform.AnalogData.SampleCount];
	}

	public void CopyTo(AnalogWaveformSample<TData>[] array, int index)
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

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: Count={1}", new object[2]
		{
			GetType().Name,
			Count
		});
	}

	void ICollection.CopyTo(Array array, int index)
	{
		WaveformUtility.VerifyArray1DIsAssignable(array, typeof(AnalogWaveformSample<TData>));
		CopyTo((AnalogWaveformSample<TData>[])array, index);
	}

	void ICollection<AnalogWaveformSample<TData>>.CopyTo(AnalogWaveformSample<TData>[] array, int index)
	{
		WaveformUtility.VerifyArray1DIsAssignable(array, typeof(AnalogWaveformSample<TData>));
		CopyTo(array, index);
	}

	public int IndexOf(AnalogWaveformSample<TData> sample)
	{
		if (sample != null && _waveform == sample.Owner)
		{
			return sample.Index;
		}
		return -1;
	}

	bool ICollection<AnalogWaveformSample<TData>>.Contains(AnalogWaveformSample<TData> item)
	{
		if (item != null && _waveform == item.Owner)
		{
			return true;
		}
		return false;
	}

	bool ICollection<AnalogWaveformSample<TData>>.Remove(AnalogWaveformSample<TData> item)
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	void ICollection<AnalogWaveformSample<TData>>.Clear()
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	void ICollection<AnalogWaveformSample<TData>>.Add(AnalogWaveformSample<TData> item)
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	public IEnumerator<AnalogWaveformSample<TData>> GetEnumerator()
	{
		for (int x = 0; x < Count; x++)
		{
			yield return this[x];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		for (int x = 0; x < Count; x++)
		{
			yield return this[x];
		}
	}

	IEnumerator<AnalogWaveformSample<TData>> IEnumerable<AnalogWaveformSample<TData>>.GetEnumerator()
	{
		for (int x = 0; x < Count; x++)
		{
			yield return this[x];
		}
	}
}
