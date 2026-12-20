using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Data;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

[DebuggerDisplay("Samples={SampleCount}")]
public sealed class AnalogWaveform<TData> : IServiceProvider, ICloneable, ISerializable
{
	private class InternalStorageService : IAnalogWaveformService<TData[]>
	{
		private AnalogWaveform<TData> _waveform;

		public InternalStorageService(AnalogWaveform<TData> waveform)
		{
			_waveform = waveform;
		}

		public void LoadData(TData[] data)
		{
			LoadData(data, 0, data.Length);
		}

		public void LoadData(TData[] data, int sampleIndex, int sampleCount)
		{
			if (data == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("sampleType");
			}
			if (sampleIndex < 0)
			{
				throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
			}
			if (sampleCount < 0)
			{
				throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
			}
			if (sampleIndex + sampleCount > data.Length)
			{
				throw ExceptionBuilder.ArrayCapacityOverflow("sampleIndex", "sampleCount", "samples", "data");
			}
			_waveform.AnalogData = new AnalogData<TData>(data, sampleIndex, sampleCount);
			_waveform.OnChanged(new WaveformChangedEventArgs<TData>(_waveform, 0, sampleCount));
		}
	}

	private class InternalStorageService2 : IAnalogWaveformService2<TData>
	{
		private AnalogWaveform<TData> _waveform;

		public int Capacity => _waveform._capacity;

		public event EventHandler<WaveformChangedEventArgs<TData>> Changed;

		public InternalStorageService2(AnalogWaveform<TData> waveform)
		{
			_waveform = waveform;
		}

		public void LoadData(TData[] data)
		{
			LoadData(data, 0, data.Length);
		}

		public void LoadData(TData[] data, int sampleIndex, int sampleCount)
		{
			if (data == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("sampleType");
			}
			if (sampleIndex < 0)
			{
				throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
			}
			if (sampleCount < 0)
			{
				throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
			}
			if (sampleIndex + sampleCount > data.Length)
			{
				throw ExceptionBuilder.ArrayCapacityOverflow("sampleIndex", "sampleCount", "samples", "data");
			}
			_waveform.AnalogData = new AnalogData<TData>(data, sampleIndex, sampleCount);
			_waveform._capacity = sampleCount;
			_waveform.OnChanged(new WaveformChangedEventArgs<TData>(_waveform, 0, sampleCount));
		}

		public ArraySegment<TData> RequestBuffer(int requestedSize)
		{
			if (_waveform._capacity < requestedSize)
			{
				_waveform._capacity = requestedSize;
				_waveform.AnalogData = new AnalogData<TData>(new TData[requestedSize], 0, requestedSize);
			}
			else if (requestedSize != _waveform.AnalogData.SampleCount)
			{
				_waveform.AnalogData = new AnalogData<TData>(_waveform.AnalogData.GetData(), _waveform.AnalogData.StartIndex, requestedSize);
			}
			return new ArraySegment<TData>(_waveform.AnalogData.GetData(), _waveform.AnalogData.StartIndex, _waveform.AnalogData.SampleCount);
		}

		public ArraySegment<TData> GetBuffer()
		{
			return new ArraySegment<TData>(_waveform.AnalogData.GetData(), _waveform.AnalogData.StartIndex, _waveform.AnalogData.SampleCount);
		}

		public void OnDataChanged(int sampleIndex, int sampleCount)
		{
			if (sampleIndex < 0)
			{
				throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
			}
			if (sampleCount < 0)
			{
				throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
			}
			if (sampleIndex >= _waveform.SampleCount)
			{
				throw ExceptionBuilderBase.ArgumentOutOfRange("sampleIndex");
			}
			if (sampleCount == 0 || sampleIndex + sampleCount > _waveform.SampleCount)
			{
				throw ExceptionBuilderBase.ArgumentOutOfRange("sampleCount");
			}
			_waveform.OnChanged(new WaveformChangedEventArgs<TData>(_waveform, sampleIndex, sampleCount));
		}

		public void OnChanged(WaveformChangedEventArgs<TData> e)
		{
			if (e == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("e");
			}
			if (Changed != null)
			{
				Changed(this, e);
			}
		}
	}

	private const string AnalogDataKey = "AnalogData";

	private const string PropertyManagerKey = "PropertyManager";

	private AnalogData<TData> _analogData;

	private int _capacity;

	private AnalogWaveformSampleCollection<TData> _samples;

	private ServiceContainer _waveformService;

	private InternalStorageService2 _waveformService2;

	private AnalogWaveformPropertyManager _propertyManager;

	internal AnalogData<TData> AnalogData
	{
		get
		{
			return _analogData;
		}
		set
		{
			if (value == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("value");
			}
			_analogData.OnChanged();
			_analogData = value;
			ResetCollections();
		}
	}

	public AnalogWaveformSampleCollection<TData> Samples
	{
		get
		{
			if (_samples == null)
			{
				_samples = new AnalogWaveformSampleCollection<TData>(this);
			}
			return _samples;
		}
	}

	public int SampleCount => _analogData.SampleCount;

	public WaveformScaleMode ScaleMode
	{
		get
		{
			return _propertyManager.ScaleMode;
		}
		set
		{
			if (value == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("value");
			}
			_propertyManager.ScaleMode = value;
		}
	}

	public Type DataType => typeof(TData);

	public string ChannelName
	{
		get
		{
			return _propertyManager.ChannelName;
		}
		set
		{
			if (value == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("value");
			}
			if (!_propertyManager.ChannelName.Equals(value))
			{
				_propertyManager.ChannelName = value;
				OnChanged(new WaveformChangedEventArgs<TData>(this, WaveformChangeType.Label));
			}
		}
	}

	public string UnitDescription
	{
		get
		{
			return _propertyManager.UnitDescription;
		}
		set
		{
			if (value == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("value");
			}
			_propertyManager.UnitDescription = value;
		}
	}

	public WaveformTiming Timing
	{
		get
		{
			return _propertyManager.Timing;
		}
		set
		{
			if (value == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("value");
			}
			if (!WaveformUtility.AllTimeStampsValid(value, SampleCount))
			{
				throw ExceptionBuilder.SampleTimeStampOverflow();
			}
			if (value.SampleIntervalMode == WaveformSampleIntervalMode.Irregular && value.TimeStamps.Length != SampleCount)
			{
				throw ExceptionBuilder.InvalidIrregularTimeStampLength();
			}
			if (!_propertyManager.Timing.Equals(value))
			{
				_propertyManager.Timing = value;
				OnChanged(new WaveformChangedEventArgs<TData>(this, WaveformChangeType.Timing));
			}
		}
	}

	public ExtendedPropertyDictionary ExtendedProperties => _propertyManager.ExtendedProperties;

	public int Capacity
	{
		get
		{
			return _capacity;
		}
		set
		{
			if (value < 0)
			{
				throw ExceptionBuilder.ArgumentLessThanZero("value");
			}
			if (value < SampleCount)
			{
				throw ExceptionBuilder.CapacityLessThanNumberOfSamples();
			}
			if (value != _capacity)
			{
				AnalogData<TData> analogData = new AnalogData<TData>(new TData[value], 0, _analogData.SampleCount);
				AnalogData<TData>.Copy(_analogData, _analogData.StartIndex, analogData, 0, _analogData.SampleCount);
				AnalogData = analogData;
				_capacity = value;
			}
		}
	}

	public AnalogWaveform(int sampleCount)
	{
		if (sampleCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
		}
		if (!WaveformUtility.IsValidSampleType(typeof(TData)))
		{
			throw ExceptionBuilder.InvalidAnalogWaveformType("sampleType", typeof(TData).ToString());
		}
		_analogData = new AnalogData<TData>(sampleCount);
		_capacity = sampleCount;
		Initialize();
	}

	public AnalogWaveform(int sampleCount, int capacity)
	{
		if (sampleCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
		}
		if (capacity < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
		}
		if (capacity < sampleCount)
		{
			throw ExceptionBuilder.CapacityLessThanNumberOfSamples();
		}
		if (!WaveformUtility.IsValidSampleType(typeof(TData)))
		{
			throw ExceptionBuilder.InvalidAnalogWaveformType("sampleType", typeof(TData).ToString());
		}
		_analogData = new AnalogData<TData>(sampleCount, capacity);
		_capacity = capacity;
		Initialize();
	}

	internal AnalogWaveform(TData[] array)
	{
		if (!WaveformUtility.IsValidSampleType(typeof(TData)))
		{
			throw ExceptionBuilder.InvalidAnalogWaveformType("sampleType", typeof(TData).ToString());
		}
		WaveformUtility.VerifyArray1D(array);
		_analogData = new AnalogData<TData>(array, 0, array.Length);
		_capacity = array.Length;
		Initialize();
	}

	private void Initialize()
	{
		_propertyManager = new AnalogWaveformPropertyManager();
		_waveformService = new ServiceContainer();
		ServiceCreatorCallback callback = CreateWaveformService;
		_waveformService.AddService(typeof(InternalStorageService), callback);
		ServiceCreatorCallback callback2 = CreateWaveformService2;
		_waveformService.AddService(typeof(InternalStorageService2), callback2);
	}

	private AnalogWaveform(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_analogData = (AnalogData<TData>)info.GetValue("AnalogData", typeof(AnalogData<TData>));
		_capacity = _analogData.SampleCount;
		_propertyManager = (AnalogWaveformPropertyManager)info.GetValue("PropertyManager", typeof(AnalogWaveformPropertyManager));
	}

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
	}

	private object CreateWaveformService(IServiceContainer container, Type serviceType)
	{
		return new InternalStorageService(this);
	}

	private object CreateWaveformService2(IServiceContainer container, Type serviceType)
	{
		return new InternalStorageService2(this);
	}

	private void ResetCollections()
	{
		_samples = null;
	}

	public static AnalogWaveform<TData> FromArray1D(TData[] array)
	{
		if (array == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("array");
		}
		TData[] array2 = new TData[array.Length];
		Array.Copy(array, array2, array.Length);
		return new AnalogWaveform<TData>(array2);
	}

	public static AnalogWaveform<TData>[] FromArray2D(TData[,] array)
	{
		if (array == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("array");
		}
		int length = array.GetLength(0);
		int length2 = array.GetLength(1);
		AnalogWaveform<TData>[] array2 = new AnalogWaveform<TData>[length];
		for (int i = 0; i < length; i++)
		{
			TData[] array3 = new TData[length2];
			for (int j = 0; j < length2; j++)
			{
				array3[j] = array[i, j];
			}
			array2[i] = new AnalogWaveform<TData>(array3);
		}
		return array2;
	}

	public static void CopySamples(AnalogWaveform<TData> sourceWaveform, AnalogWaveform<TData> destinationWaveform, int sampleCount)
	{
		CopySamples(sourceWaveform, 0, destinationWaveform, 0, sampleCount);
	}

	public static void CopySamples(AnalogWaveform<TData> sourceWaveform, int sourceSampleIndex, AnalogWaveform<TData> destinationWaveform, int destinationSampleIndex, int sampleCount)
	{
		if (sourceWaveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("sourceWaveform");
		}
		if (destinationWaveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("destinationWaveform");
		}
		if (sourceSampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sourceSampleIndex");
		}
		if (destinationSampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("destinationSampleIndex");
		}
		if (sampleCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
		}
		if (sourceSampleIndex + sampleCount > sourceWaveform.SampleCount)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("sourceSampleIndex", "sampleCount", "samples", "sourceWaveform");
		}
		if (destinationSampleIndex + sampleCount > destinationWaveform.SampleCount)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("destinationSampleIndex", "sampleCount", "samples", "destinationWaveform");
		}
		AnalogData<TData>.Copy(sourceWaveform._analogData, sourceSampleIndex, destinationWaveform._analogData, destinationSampleIndex, sampleCount);
	}

	public TData[] GetRawData()
	{
		AnalogData<TData> analogData = new AnalogData<TData>(_analogData.SampleCount);
		AnalogData<TData>.Copy(_analogData, analogData, analogData.SampleCount);
		return analogData.GetData();
	}

	public TData[] GetRawData(int sampleIndex, int count)
	{
		if (sampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
		}
		if (count < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("count");
		}
		if (sampleIndex + count > SampleCount)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("sampleIndex", "count", "samples");
		}
		AnalogData<TData> analogData = new AnalogData<TData>(count);
		AnalogData<TData>.Copy(_analogData, sampleIndex, analogData, 0, analogData.SampleCount);
		return analogData.GetData();
	}

	public void GetRawData(int sampleIndex, int count, TData[] buffer, int arrayIndex)
	{
		if (buffer == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("buffer");
		}
		if (sampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
		}
		if (count < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("count");
		}
		if (arrayIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("arrayIndex");
		}
		if (sampleIndex + count > SampleCount)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("sampleIndex", "count", "samples");
		}
		if (arrayIndex + count > buffer.Length)
		{
			throw ExceptionBuilder.BufferOverflow("arrayIndex", "count", "buffer");
		}
		AnalogData<TData> destinationData = new AnalogData<TData>(buffer, 0, buffer.Length);
		AnalogData<TData>.Copy(_analogData, sampleIndex, destinationData, arrayIndex, count);
	}

	public double[] GetScaledData()
	{
		return ScaleMode.GetScaledData(this);
	}

	public double[] GetScaledData(int sampleIndex, int count)
	{
		return ScaleMode.GetScaledData(this, sampleIndex, count);
	}

	public void GetScaledData(int sampleIndex, int count, double[] buffer, int arrayIndex)
	{
		ScaleMode.GetScaledData(this, sampleIndex, count, buffer, arrayIndex);
	}

	public AnalogWaveform<TData> Clone()
	{
		AnalogWaveform<TData> analogWaveform = new AnalogWaveform<TData>(SampleCount);
		analogWaveform._analogData = _analogData.Clone();
		analogWaveform._propertyManager = _propertyManager.Clone();
		analogWaveform._capacity = _capacity;
		return analogWaveform;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public DateTime[] GetTimeStamps()
	{
		return Timing.GetTimeStamps(SampleCount);
	}

	public DateTime[] GetTimeStamps(int sampleIndex, int count)
	{
		if (count < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("count");
		}
		if (sampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
		}
		if (sampleIndex + count > SampleCount)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("sampleIndex", "count", "samples", "this waveform");
		}
		return Timing.GetTimeStamps(sampleIndex, count);
	}

	public void GetTimeStamps(int sampleIndex, int count, DateTime[] buffer, int arrayIndex)
	{
		if (buffer == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("buffer");
		}
		if (count < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("count");
		}
		if (sampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
		}
		if (sampleIndex + count > SampleCount)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("sampleIndex", "count", "samples", "this waveform");
		}
		Timing.GetTimeStamps(sampleIndex, count, buffer, arrayIndex);
	}

	public Buffer<TData> GetBuffer()
	{
		return _analogData.CreateBuffer();
	}

	public WritableBuffer<TData> GetWritableBuffer()
	{
		return _analogData.CreateWritableBuffer();
	}

	public Buffer<DateTime> GetTimeStampBuffer()
	{
		return Timing.GetBuffer(SampleCount);
	}

	public void Append(TData[] data)
	{
		if (data == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("data");
		}
		if (data.Length == 0)
		{
			throw ExceptionBuilderBase.InvalidArgument("data");
		}
		if (Timing.SampleIntervalMode == WaveformSampleIntervalMode.Irregular)
		{
			throw ExceptionBuilder.TimingMustBeRegularOrNoneForAppend();
		}
		IncreaseCapacity(data.Length);
		AppendData(data);
	}

	private void AppendData(TData[] data)
	{
		_analogData.Append(data);
		_samples = null;
	}

	private void IncreaseCapacity(int amount)
	{
		try
		{
			if (checked(SampleCount + amount) > _capacity)
			{
				Capacity = SampleCount + amount;
			}
		}
		catch (OverflowException)
		{
			throw ExceptionBuilder.NotEnoughWaveformCapacity();
		}
	}

	public void Append(TData[] data, DateTime[] timeStamps)
	{
		if (data == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("data");
		}
		if (data.Length == 0)
		{
			throw ExceptionBuilderBase.InvalidArgument("data");
		}
		if (timeStamps == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("timeStamps");
		}
		if (data.Length != timeStamps.Length)
		{
			throw ExceptionBuilder.ArrayLengthsNotEqual();
		}
		if (Timing.SampleIntervalMode != WaveformSampleIntervalMode.Irregular)
		{
			throw ExceptionBuilder.TimingMustBeIrregular();
		}
		IncreaseCapacity(data.Length);
		Timing.AppendTiming(timeStamps);
		AppendData(data);
	}

	public void Append(AnalogWaveform<TData> waveform)
	{
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		IncreaseCapacity(waveform.SampleCount);
		VerifyWaveformTiming(waveform);
		if (Timing.SampleIntervalMode == WaveformSampleIntervalMode.Irregular)
		{
			Timing.AppendTiming(waveform.Timing.TimeStamps);
		}
		AppendData(waveform.AnalogData.GetData());
	}

	public void Append(AnalogWaveform<TData>[] waveforms)
	{
		if (waveforms == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveforms");
		}
		VerifyTimingWaveforms(waveforms);
		int num = SampleCount;
		foreach (AnalogWaveform<TData> analogWaveform in waveforms)
		{
			try
			{
				num = checked(num + analogWaveform.SampleCount);
			}
			catch (OverflowException)
			{
				throw ExceptionBuilder.NotEnoughWaveformCapacity();
			}
		}
		IncreaseCapacity(num);
		foreach (AnalogWaveform<TData> analogWaveform2 in waveforms)
		{
			if (analogWaveform2.Timing.SampleIntervalMode == WaveformSampleIntervalMode.Irregular)
			{
				Timing.AppendTiming(analogWaveform2.Timing.TimeStamps);
			}
			AppendData(analogWaveform2.AnalogData.GetData());
		}
	}

	private void VerifyTimingWaveforms(AnalogWaveform<TData>[] waveforms)
	{
		foreach (AnalogWaveform<TData> waveform in waveforms)
		{
			VerifyWaveformTiming(waveform);
		}
	}

	private void VerifyWaveformTiming(AnalogWaveform<TData> waveform)
	{
		if ((Timing.SampleIntervalMode == WaveformSampleIntervalMode.Irregular && waveform.Timing.SampleIntervalMode != WaveformSampleIntervalMode.Irregular) || (Timing.SampleIntervalMode != WaveformSampleIntervalMode.Irregular && waveform.Timing.SampleIntervalMode == WaveformSampleIntervalMode.Irregular))
		{
			throw ExceptionBuilder.WaveformTimingDoesNotMatch("waveform");
		}
		if (Timing.SampleIntervalMode == WaveformSampleIntervalMode.Irregular && SampleCount > 0 && waveform.SampleCount > 0 && waveform.Timing.TimeStamps[0] < Timing.TimeStamps[Timing.TimeStamps.Length - 1])
		{
			throw ExceptionBuilder.AscendingOrder("time stamps");
		}
	}

	public override string ToString()
	{
		string text = GetType().Name;
		string text2 = GetType().ToString();
		if (text2.Contains("["))
		{
			text += text2.Substring(text2.IndexOf("[", StringComparison.Ordinal));
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}: SampleCount={1}", new object[2] { text, SampleCount });
	}

	internal void OnChanged(WaveformChangedEventArgs<TData> e)
	{
		if (e.ChangeType == WaveformChangeType.Data)
		{
			_analogData.OnChanged();
		}
		if (_waveformService2 == null)
		{
			_waveformService2 = ((IServiceProvider)this).GetService(typeof(IAnalogWaveformService2<TData>)) as InternalStorageService2;
		}
		_waveformService2.OnChanged(e);
	}

	object IServiceProvider.GetService(Type serviceType)
	{
		if ((object)serviceType == typeof(IAnalogWaveformService<TData[]>))
		{
			return _waveformService.GetService(typeof(InternalStorageService));
		}
		if ((object)serviceType == typeof(IAnalogWaveformService2<TData>))
		{
			return _waveformService.GetService(typeof(InternalStorageService2));
		}
		return null;
	}
}
