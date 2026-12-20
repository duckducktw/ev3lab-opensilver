using System;
using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Data;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Internal;

internal sealed class AnalogData<TData> : RawDataStore<TData>, ICloneable, ISerializable
{
	private const string DataKey = "Data";

	private TData[] _data;

	private int _startIndex;

	private int _sampleCount;

	private static readonly AnalogWaveformBufferPool WaveformBufferPool = new AnalogWaveformBufferPool();

	public override TData this[int sampleIndex]
	{
		get
		{
			if (sampleIndex < 0)
			{
				throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
			}
			if (sampleIndex >= _sampleCount)
			{
				throw ExceptionBuilderBase.ArgumentOutOfRange("sampleIndex");
			}
			return _data[_startIndex + sampleIndex];
		}
		set
		{
			if (sampleIndex < 0)
			{
				throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
			}
			if (sampleIndex >= _sampleCount)
			{
				throw ExceptionBuilderBase.ArgumentOutOfRange("sampleIndex");
			}
			_data[_startIndex + sampleIndex] = value;
			OnChanged();
		}
	}

	public int SampleCount => _sampleCount;

	public int StartIndex => _startIndex;

	public override int Size => SampleCount;

	public override BufferPool BufferPool => WaveformBufferPool;

	public AnalogData(int sampleCount)
	{
		_data = new TData[sampleCount];
		_startIndex = 0;
		_sampleCount = sampleCount;
	}

	public AnalogData(int sampleCount, int capacity)
	{
		_data = new TData[capacity];
		_startIndex = 0;
		_sampleCount = sampleCount;
	}

	public AnalogData(TData[] data, int startIndex, int sampleCount)
	{
		_data = data;
		_startIndex = startIndex;
		_sampleCount = sampleCount;
	}

	private AnalogData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_data = (TData[])info.GetValue("Data", typeof(TData[]));
		_startIndex = 0;
		_sampleCount = _data.Length;
	}

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		TData[] array = new TData[_sampleCount];
		Array.Copy(_data, _startIndex, array, 0, array.Length);
	}

	public override void AddReference()
	{
	}

	public override void RemoveReference()
	{
	}

	public Buffer<TData> CreateBuffer()
	{
		return WaveformBufferPool.CreateBuffer(this);
	}

	public WritableBuffer<TData> CreateWritableBuffer()
	{
		return WaveformBufferPool.CreateWritableBuffer(this);
	}

	public override RawDataStore<TData> Copy()
	{
		return Clone();
	}

	public static void Copy(AnalogData<TData> sourceData, AnalogData<TData> destinationData, int sampleCount)
	{
		Copy(sourceData, 0, destinationData, 0, sampleCount);
	}

	public static void Copy(AnalogData<TData> sourceData, int sourceSampleIndex, AnalogData<TData> destinationData, int destinationSampleIndex, int sampleCount)
	{
		Array.Copy(sourceData._data, sourceData._startIndex + sourceSampleIndex, destinationData._data, destinationData._startIndex + destinationSampleIndex, sampleCount);
	}

	public TData[] GetData()
	{
		return _data;
	}

	public void Append(TData[] data)
	{
		Array.Copy(data, 0, _data, _startIndex + _sampleCount, data.Length);
		_sampleCount += data.Length;
		OnChanged();
	}

	public AnalogData<TData> Clone()
	{
		AnalogData<TData> analogData = new AnalogData<TData>(_sampleCount);
		Copy(this, analogData, analogData._sampleCount);
		return analogData;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public void OnChanged()
	{
		Invalidate();
	}
}
internal sealed class AnalogData : ICloneable, ISerializable
{
	private const string DataKey = "Data";

	private Array _data;

	private int _sampleIndex;

	private int _sampleCount;

	public object this[int index]
	{
		get
		{
			return _data.GetValue(_sampleIndex + index);
		}
		set
		{
			_data.SetValue(value, _sampleIndex + index);
		}
	}

	public int SampleCount => _sampleCount;

	public Type SampleType => _data.GetType().GetElementType();

	public AnalogData(Type sampleType, int sampleCount)
	{
		_sampleIndex = 0;
		_sampleCount = sampleCount;
		_data = Array.CreateInstance(sampleType, sampleCount);
	}

	public AnalogData(Array data, int sampleIndex, int sampleCount)
	{
		_data = data;
		_sampleIndex = sampleIndex;
		_sampleCount = sampleCount;
	}

	private AnalogData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_data = (Array)info.GetValue("Data", typeof(Array));
		_sampleCount = _data.Length;
		_sampleIndex = 0;
	}

	public Array GetData()
	{
		return _data;
	}

	public static void Copy(AnalogData sourceData, AnalogData destinationData, int sampleCount)
	{
		Copy(sourceData, 0, destinationData, 0, sampleCount);
	}

	public static void Copy(AnalogData sourceData, int sourceSampleIndex, AnalogData destinationData, int destinationSampleIndex, int sampleCount)
	{
		Array.Copy(sourceData._data, sourceData._sampleIndex + sourceSampleIndex, destinationData._data, destinationData._sampleIndex + destinationSampleIndex, sampleCount);
	}

	public AnalogData Clone()
	{
		AnalogData analogData = new AnalogData(SampleType, SampleCount);
		Copy(this, analogData, analogData._sampleCount);
		return analogData;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		Array destinationArray = Array.CreateInstance(SampleType, _sampleCount);
		Array.Copy(_data, _sampleIndex, destinationArray, 0, _sampleCount);
	}
}
