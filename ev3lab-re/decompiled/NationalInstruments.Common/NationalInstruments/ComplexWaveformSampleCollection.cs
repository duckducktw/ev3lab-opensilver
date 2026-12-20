using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public sealed class ComplexWaveformSampleCollection<TData> : ICollection, ICollection<ComplexWaveformSample<TData>>, IEnumerable<ComplexWaveformSample<TData>>, IEnumerable
{
	private ComplexWaveform<TData> _waveform;

	private ComplexWaveformSample<TData>[] _samples;

	private static readonly object SyncRoot = new object();

	public ComplexWaveformSample<TData> this[int sampleIndex]
	{
		get
		{
			if (sampleIndex >= Count || sampleIndex < 0)
			{
				throw ExceptionBuilder.WaveformSampleOutOfRange("sampleIndex");
			}
			if (_samples[sampleIndex] == null)
			{
				_samples[sampleIndex] = new ComplexWaveformSample<TData>(_waveform, sampleIndex);
			}
			return _samples[sampleIndex];
		}
	}

	public int Count => _waveform.ComplexData.SampleCount;

	object ICollection.SyncRoot => SyncRoot;

	bool ICollection.IsSynchronized => false;

	bool ICollection<ComplexWaveformSample<TData>>.IsReadOnly => true;

	internal ComplexWaveformSampleCollection(ComplexWaveform<TData> waveform)
	{
		_waveform = waveform;
		_samples = new ComplexWaveformSample<TData>[waveform.ComplexData.SampleCount];
	}

	public void CopyTo(ComplexWaveformSample<TData>[] array, int index)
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
		WaveformUtility.VerifyArray1DIsAssignable(array, typeof(ComplexWaveformSample<TData>));
		CopyTo((ComplexWaveformSample<TData>[])array, index);
	}

	void ICollection<ComplexWaveformSample<TData>>.CopyTo(ComplexWaveformSample<TData>[] array, int index)
	{
		WaveformUtility.VerifyArray1DIsAssignable(array, typeof(ComplexWaveformSample<TData>));
		CopyTo(array, index);
	}

	public int IndexOf(ComplexWaveformSample<TData> sample)
	{
		if (sample != null && _waveform == sample.Owner)
		{
			return sample.Index;
		}
		return -1;
	}

	bool ICollection<ComplexWaveformSample<TData>>.Contains(ComplexWaveformSample<TData> item)
	{
		if (item != null && _waveform == item.Owner)
		{
			return true;
		}
		return false;
	}

	bool ICollection<ComplexWaveformSample<TData>>.Remove(ComplexWaveformSample<TData> item)
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	void ICollection<ComplexWaveformSample<TData>>.Clear()
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	void ICollection<ComplexWaveformSample<TData>>.Add(ComplexWaveformSample<TData> item)
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	public IEnumerator<ComplexWaveformSample<TData>> GetEnumerator()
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

	IEnumerator<ComplexWaveformSample<TData>> IEnumerable<ComplexWaveformSample<TData>>.GetEnumerator()
	{
		for (int x = 0; x < Count; x++)
		{
			yield return this[x];
		}
	}
}
