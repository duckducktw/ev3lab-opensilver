using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public sealed class AnalogWaveformCollection<TData> : IServiceProvider, ICollection, ICloneable, ISerializable, ICollection<AnalogWaveform<TData>>, IEnumerable<AnalogWaveform<TData>>, IEnumerable
{
	private class InternalCollectionService : IAnalogWaveformCollectionService<TData>
	{
		private AnalogWaveformCollection<TData> _collection;

		public InternalCollectionService(AnalogWaveformCollection<TData> collection)
		{
			_collection = collection;
		}

		public void LoadData(TData[] data, int channelCount, int recordCount, int sampleCount)
		{
			_collection._data = data;
			_collection._records = recordCount;
			_collection._channels = channelCount;
			_collection._count = channelCount * recordCount;
			_collection._waveforms = new AnalogWaveform<TData>[channelCount * recordCount];
			for (int i = 0; i < _collection.Count; i++)
			{
				_collection._waveforms[i] = new AnalogWaveform<TData>(0);
				IServiceProvider serviceProvider = _collection._waveforms[i];
				IAnalogWaveformService2<TData> analogWaveformService = serviceProvider.GetService(typeof(IAnalogWaveformService2<TData>)) as IAnalogWaveformService2<TData>;
				analogWaveformService.LoadData(_collection._data, i * sampleCount, sampleCount);
			}
		}

		public void LoadData(TData[] data, int channelCount, int recordCount, int[] indexes, int[] lengths)
		{
			_collection._data = data;
			_collection._records = recordCount;
			_collection._channels = channelCount;
			_collection._count = channelCount * recordCount;
			_collection._waveforms = new AnalogWaveform<TData>[channelCount * recordCount];
			for (int i = 0; i < _collection.Count; i++)
			{
				_collection._waveforms[i] = new AnalogWaveform<TData>(0);
				IServiceProvider serviceProvider = _collection._waveforms[i];
				IAnalogWaveformService2<TData> analogWaveformService = serviceProvider.GetService(typeof(IAnalogWaveformService2<TData>)) as IAnalogWaveformService2<TData>;
				analogWaveformService.LoadData(_collection._data, indexes[i], lengths[i]);
			}
		}

		public TData[] GetData()
		{
			return _collection._data;
		}
	}

	private const string DataKey = "Data";

	private const string WaveformsKey = "Waveforms";

	private const string CountKey = "Count";

	private const string RecordsKey = "Records";

	private const string ChannelsKey = "Channels";

	private const string RootKey = "Root";

	private TData[] _data;

	private AnalogWaveform<TData>[] _waveforms;

	private int _count;

	private int _records;

	private int _channels;

	private ServiceContainer _waveformService;

	private object _syncRoot = new object();

	public int Channels => _channels;

	public int Count => _count;

	public int Records => _records;

	public AnalogWaveform<TData> this[int index]
	{
		get
		{
			if (index >= Count || index < 0)
			{
				throw new IndexOutOfRangeException();
			}
			return _waveforms[index];
		}
	}

	public AnalogWaveform<TData> this[int recordIndex, int channelIndex]
	{
		get
		{
			if (recordIndex >= Records || recordIndex < 0)
			{
				throw new IndexOutOfRangeException();
			}
			if (channelIndex < 0 || channelIndex >= Channels)
			{
				throw new IndexOutOfRangeException();
			}
			return _waveforms[recordIndex * Channels + channelIndex];
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot => _syncRoot;

	bool ICollection<AnalogWaveform<TData>>.IsReadOnly => true;

	public AnalogWaveformCollection()
	{
		Initialize();
	}

	private AnalogWaveformCollection(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_data = (TData[])info.GetValue("Data", typeof(TData[]));
		_waveforms = (AnalogWaveform<TData>[])info.GetValue("Waveforms", typeof(AnalogWaveform<TData>[]));
		_count = (int)info.GetValue("Count", typeof(int));
		_records = (int)info.GetValue("Records", typeof(int));
		_channels = (int)info.GetValue("Channels", typeof(int));
		_syncRoot = info.GetValue("Root", typeof(object));
		Initialize();
	}

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
	}

	public AnalogWaveformCollection<TData> Clone()
	{
		TData[] array = new TData[_data.Length];
		Array.Copy(_data, array, array.Length);
		AnalogWaveformCollection<TData> analogWaveformCollection = new AnalogWaveformCollection<TData>();
		IServiceProvider serviceProvider = analogWaveformCollection;
		IAnalogWaveformCollectionService<TData> analogWaveformCollectionService = serviceProvider.GetService(typeof(IAnalogWaveformCollectionService<TData>)) as IAnalogWaveformCollectionService<TData>;
		int[] array2 = new int[Channels * Records];
		int[] array3 = new int[Channels * Records];
		int num = 0;
		for (int i = 0; i < Channels * Records; i++)
		{
			array2[i] = _waveforms[i].SampleCount;
			array3[i] = num;
			num += array2[i];
		}
		analogWaveformCollectionService.LoadData(array, Channels, Records, array3, array2);
		return analogWaveformCollection;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	private void Initialize()
	{
		_waveformService = new ServiceContainer();
		ServiceCreatorCallback callback = CreateCollectionService;
		_waveformService.AddService(typeof(InternalCollectionService), callback);
	}

	private object CreateCollectionService(IServiceContainer container, Type serviceType)
	{
		return new InternalCollectionService(this);
	}

	public void CopyTo(AnalogWaveform<TData>[] array, int index)
	{
		if (array == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("array");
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
		WaveformUtility.VerifyArray1DIsAssignable(array, typeof(AnalogWaveform<TData>));
		CopyTo((AnalogWaveform<TData>[])array, index);
	}

	public IEnumerator GetEnumerator()
	{
		for (int x = 0; x < Count; x++)
		{
			yield return this[x];
		}
	}

	IEnumerator<AnalogWaveform<TData>> IEnumerable<AnalogWaveform<TData>>.GetEnumerator()
	{
		for (int x = 0; x < Count; x++)
		{
			yield return this[x];
		}
	}

	bool ICollection<AnalogWaveform<TData>>.Remove(AnalogWaveform<TData> item)
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	bool ICollection<AnalogWaveform<TData>>.Contains(AnalogWaveform<TData> item)
	{
		if (item == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("item");
		}
		if (_waveforms == null)
		{
			return false;
		}
		AnalogWaveform<TData>[] waveforms = _waveforms;
		foreach (AnalogWaveform<TData> analogWaveform in waveforms)
		{
			if (analogWaveform == item)
			{
				return true;
			}
		}
		return false;
	}

	void ICollection<AnalogWaveform<TData>>.Clear()
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	void ICollection<AnalogWaveform<TData>>.Add(AnalogWaveform<TData> item)
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	object IServiceProvider.GetService(Type serviceType)
	{
		if ((object)serviceType == typeof(IAnalogWaveformCollectionService<TData>))
		{
			return _waveformService.GetService(typeof(InternalCollectionService));
		}
		return null;
	}
}
