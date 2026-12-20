using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public sealed class ComplexWaveformCollection<TData> : ICloneable, ISerializable, IServiceProvider, ICollection, ICollection<ComplexWaveform<TData>>, IEnumerable<ComplexWaveform<TData>>, IEnumerable
{
	private class InternalCollectionService : IComplexWaveformCollectionService<TData>
	{
		private ComplexWaveformCollection<TData> _collection;

		public InternalCollectionService(ComplexWaveformCollection<TData> collection)
		{
			_collection = collection;
		}

		public void LoadData(TData[] data, int channelCount, int recordCount, int sampleCount)
		{
			_collection._data = data;
			_collection._records = recordCount;
			_collection._channels = channelCount;
			_collection._count = channelCount * recordCount;
			_collection._waveforms = new ComplexWaveform<TData>[channelCount * recordCount];
			for (int i = 0; i < _collection.Count; i++)
			{
				_collection._waveforms[i] = new ComplexWaveform<TData>(0);
				IServiceProvider serviceProvider = _collection._waveforms[i];
				IComplexWaveformService2<TData> complexWaveformService = serviceProvider.GetService(typeof(IComplexWaveformService2<TData>)) as IComplexWaveformService2<TData>;
				complexWaveformService.LoadData(_collection._data, i * sampleCount, sampleCount);
			}
		}

		public void LoadData(TData[] data, int channelCount, int recordCount, int[] indexes, int[] lengths)
		{
			_collection._data = data;
			_collection._records = recordCount;
			_collection._channels = channelCount;
			_collection._count = channelCount * recordCount;
			_collection._waveforms = new ComplexWaveform<TData>[channelCount * recordCount];
			for (int i = 0; i < _collection.Count; i++)
			{
				_collection._waveforms[i] = new ComplexWaveform<TData>(0);
				IServiceProvider serviceProvider = _collection._waveforms[i];
				IComplexWaveformService2<TData> complexWaveformService = serviceProvider.GetService(typeof(IComplexWaveformService2<TData>)) as IComplexWaveformService2<TData>;
				complexWaveformService.LoadData(_collection._data, indexes[i], lengths[i]);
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

	private ComplexWaveform<TData>[] _waveforms;

	private int _count;

	private int _records;

	private int _channels;

	private ServiceContainer _waveformService;

	private object _syncRoot = new object();

	public int Channels => _channels;

	public int Count => _count;

	public int Records => _records;

	public ComplexWaveform<TData> this[int index]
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

	public ComplexWaveform<TData> this[int recordIndex, int channelIndex]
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

	bool ICollection<ComplexWaveform<TData>>.IsReadOnly => true;

	public ComplexWaveformCollection()
	{
		Initialize();
	}

	private ComplexWaveformCollection(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_data = (TData[])info.GetValue("Data", typeof(TData[]));
		_waveforms = (ComplexWaveform<TData>[])info.GetValue("Waveforms", typeof(ComplexWaveform<TData>[]));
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

	public ComplexWaveformCollection<TData> Clone()
	{
		TData[] array = new TData[_data.Length];
		Array.Copy(_data, array, array.Length);
		ComplexWaveformCollection<TData> complexWaveformCollection = new ComplexWaveformCollection<TData>();
		IServiceProvider serviceProvider = complexWaveformCollection;
		IComplexWaveformCollectionService<TData> complexWaveformCollectionService = serviceProvider.GetService(typeof(IComplexWaveformCollectionService<TData>)) as IComplexWaveformCollectionService<TData>;
		int[] array2 = new int[Channels * Records];
		int[] array3 = new int[Channels * Records];
		int num = 0;
		for (int i = 0; i < Channels * Records; i++)
		{
			array2[i] = _waveforms[i].SampleCount;
			array3[i] = num;
			num += array2[i];
		}
		complexWaveformCollectionService.LoadData(array, Channels, Records, array3, array2);
		return complexWaveformCollection;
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

	public void CopyTo(ComplexWaveform<TData>[] array, int index)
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
		WaveformUtility.VerifyArray1DIsAssignable(array, typeof(ComplexWaveform<TData>));
		CopyTo((ComplexWaveform<TData>[])array, index);
	}

	public IEnumerator GetEnumerator()
	{
		for (int x = 0; x < Count; x++)
		{
			yield return this[x];
		}
	}

	IEnumerator<ComplexWaveform<TData>> IEnumerable<ComplexWaveform<TData>>.GetEnumerator()
	{
		for (int x = 0; x < Count; x++)
		{
			yield return this[x];
		}
	}

	bool ICollection<ComplexWaveform<TData>>.Remove(ComplexWaveform<TData> item)
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	bool ICollection<ComplexWaveform<TData>>.Contains(ComplexWaveform<TData> item)
	{
		if (item == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("item");
		}
		if (_waveforms == null)
		{
			return false;
		}
		ComplexWaveform<TData>[] waveforms = _waveforms;
		foreach (ComplexWaveform<TData> complexWaveform in waveforms)
		{
			if (complexWaveform == item)
			{
				return true;
			}
		}
		return false;
	}

	void ICollection<ComplexWaveform<TData>>.Clear()
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	void ICollection<ComplexWaveform<TData>>.Add(ComplexWaveform<TData> item)
	{
		throw ExceptionBuilder.MethodNotSupported();
	}

	object IServiceProvider.GetService(Type serviceType)
	{
		if ((object)serviceType == typeof(IComplexWaveformCollectionService<TData>))
		{
			return _waveformService.GetService(typeof(InternalCollectionService));
		}
		return null;
	}
}
