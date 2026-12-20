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
public sealed class ComplexWaveform<TData> : ICloneable, ISerializable, IServiceProvider
{
	private class InternalStorageService : IComplexWaveformService<TData[]>
	{
		private ComplexWaveform<TData> _waveform;

		public InternalStorageService(ComplexWaveform<TData> waveform)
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
			_waveform.ComplexData = new AnalogData<TData>(data, sampleIndex, sampleCount);
			_waveform.OnChanged(new WaveformChangedEventArgs<TData>(_waveform, 0, sampleCount));
		}
	}

	private class InternalStorageService2 : IComplexWaveformService2<TData>
	{
		private ComplexWaveform<TData> _waveform;

		public int Capacity => _waveform._capacity;

		public event EventHandler<WaveformChangedEventArgs<TData>> Changed;

		public InternalStorageService2(ComplexWaveform<TData> waveform)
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
			_waveform.ComplexData = new AnalogData<TData>(data, sampleIndex, sampleCount);
			_waveform._capacity = sampleCount;
			_waveform.OnChanged(new WaveformChangedEventArgs<TData>(_waveform, 0, sampleCount));
		}

		public ArraySegment<TData> RequestBuffer(int requestedSize)
		{
			if (_waveform._capacity < requestedSize)
			{
				_waveform._capacity = requestedSize;
				_waveform.ComplexData = new AnalogData<TData>(new TData[requestedSize], 0, requestedSize);
			}
			else if (requestedSize != _waveform.ComplexData.SampleCount)
			{
				_waveform.ComplexData = new AnalogData<TData>(_waveform.ComplexData.GetData(), _waveform.ComplexData.StartIndex, requestedSize);
			}
			return new ArraySegment<TData>(_waveform.ComplexData.GetData(), _waveform.ComplexData.StartIndex, _waveform.ComplexData.SampleCount);
		}

		public ArraySegment<TData> GetBuffer()
		{
			return new ArraySegment<TData>(_waveform.ComplexData.GetData(), _waveform.ComplexData.StartIndex, _waveform.ComplexData.SampleCount);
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

	private const string ComplexDataKey = "ComplexData";

	private const string PropertyManagerKey = "PropertyManager";

	private AnalogData<TData> _complexData;

	private int _capacity;

	private ComplexWaveformSampleCollection<TData> _samples;

	private ServiceContainer _waveformService;

	private InternalStorageService2 _waveformService2;

	private AnalogWaveformPropertyManager _propertyManager;

	internal AnalogData<TData> ComplexData
	{
		get
		{
			return _complexData;
		}
		set
		{
			if (value == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("value");
			}
			_complexData.OnChanged();
			_complexData = value;
			ResetCollections();
		}
	}

	public ComplexWaveformSampleCollection<TData> Samples
	{
		get
		{
			if (_samples == null)
			{
				_samples = new ComplexWaveformSampleCollection<TData>(this);
			}
			return _samples;
		}
	}

	public int SampleCount => _complexData.SampleCount;

	public ComplexWaveformScaleMode ScaleMode
	{
		get
		{
			return _propertyManager.ComplexScaleMode;
		}
		set
		{
			if (value == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("value");
			}
			_propertyManager.ComplexScaleMode = value;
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
				AnalogData<TData> analogData = new AnalogData<TData>(new TData[value], 0, _complexData.SampleCount);
				AnalogData<TData>.Copy(_complexData, _complexData.StartIndex, analogData, 0, _complexData.SampleCount);
				ComplexData = analogData;
				_capacity = value;
			}
		}
	}

	public ComplexWaveform(int sampleCount)
	{
		if (sampleCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
		}
		if (!WaveformUtility.IsValidComplexSampleType(typeof(TData)))
		{
			throw ExceptionBuilder.InvalidComplexWaveformType("sampleType", typeof(TData).ToString());
		}
		_complexData = new AnalogData<TData>(sampleCount);
		_capacity = sampleCount;
		Initialize();
	}

	public ComplexWaveform(int sampleCount, int capacity)
	{
		if (sampleCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
		}
		if (capacity < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("capacity");
		}
		if (capacity < sampleCount)
		{
			throw ExceptionBuilder.CapacityLessThanNumberOfSamples();
		}
		if (!WaveformUtility.IsValidComplexSampleType(typeof(TData)))
		{
			throw ExceptionBuilder.InvalidComplexWaveformType("sampleType", typeof(TData).ToString());
		}
		_complexData = new AnalogData<TData>(sampleCount, capacity);
		_capacity = capacity;
		Initialize();
	}

	internal ComplexWaveform(TData[] array)
	{
		if (!WaveformUtility.IsValidComplexSampleType(typeof(TData)))
		{
			throw ExceptionBuilder.InvalidComplexWaveformType("sampleType", typeof(TData).ToString());
		}
		WaveformUtility.VerifyArray1D(array);
		_complexData = new AnalogData<TData>(array, 0, array.Length);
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

	private ComplexWaveform(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_complexData = (AnalogData<TData>)info.GetValue("ComplexData", typeof(AnalogData<TData>));
		_capacity = _complexData.SampleCount;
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

	public static ComplexWaveform<TData> FromArray1D(TData[] array)
	{
		if (array == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("array");
		}
		TData[] array2 = new TData[array.Length];
		Array.Copy(array, array2, array.Length);
		return new ComplexWaveform<TData>(array2);
	}

	public static ComplexWaveform<TData>[] FromArray2D(TData[,] array)
	{
		if (array == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("array");
		}
		int length = array.GetLength(0);
		int length2 = array.GetLength(1);
		ComplexWaveform<TData>[] array2 = new ComplexWaveform<TData>[length];
		for (int i = 0; i < length; i++)
		{
			TData[] array3 = new TData[length2];
			for (int j = 0; j < length2; j++)
			{
				array3[j] = array[i, j];
			}
			array2[i] = new ComplexWaveform<TData>(array3);
		}
		return array2;
	}

	public static void CopySamples(ComplexWaveform<TData> sourceWaveform, ComplexWaveform<TData> destinationWaveform, int sampleCount)
	{
		CopySamples(sourceWaveform, 0, destinationWaveform, 0, sampleCount);
	}

	public static void CopySamples(ComplexWaveform<TData> sourceWaveform, int sourceSampleIndex, ComplexWaveform<TData> destinationWaveform, int destinationSampleIndex, int sampleCount)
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
		AnalogData<TData>.Copy(sourceWaveform._complexData, sourceSampleIndex, destinationWaveform._complexData, destinationSampleIndex, sampleCount);
	}

	public TData[] GetRawData()
	{
		return GetRawData(0, _complexData.SampleCount);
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
		AnalogData<TData>.Copy(_complexData, sampleIndex, analogData, 0, analogData.SampleCount);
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
		AnalogData<TData>.Copy(_complexData, sampleIndex, destinationData, arrayIndex, count);
	}

	public ComplexDouble[] GetScaledData()
	{
		return ScaleMode.GetScaledData(this);
	}

	public ComplexDouble[] GetScaledData(int sampleIndex, int count)
	{
		return ScaleMode.GetScaledData(this, sampleIndex, count);
	}

	public void GetScaledData(int sampleIndex, int count, ComplexDouble[] buffer, int arrayIndex)
	{
		ScaleMode.GetScaledData(this, sampleIndex, count, buffer, arrayIndex);
	}

	public ComplexWaveform<TData> Clone()
	{
		ComplexWaveform<TData> complexWaveform = new ComplexWaveform<TData>(SampleCount);
		complexWaveform._complexData = _complexData.Clone();
		complexWaveform._propertyManager = _propertyManager.Clone();
		complexWaveform._capacity = _capacity;
		return complexWaveform;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public Buffer<TData> GetBuffer()
	{
		return _complexData.CreateBuffer();
	}

	public WritableBuffer<TData> GetWritableBuffer()
	{
		return _complexData.CreateWritableBuffer();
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
		IncreaseCapacity(data.Length);
		AppendData(data);
	}

	private void AppendData(TData[] data)
	{
		_complexData.Append(data);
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

	public void Append(ComplexWaveform<TData> waveform)
	{
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		IncreaseCapacity(waveform.SampleCount);
		AppendData(waveform.ComplexData.GetData());
	}

	public void Append(ComplexWaveform<TData>[] waveforms)
	{
		if (waveforms == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveforms");
		}
		int num = SampleCount;
		foreach (ComplexWaveform<TData> complexWaveform in waveforms)
		{
			try
			{
				num = checked(num + complexWaveform.SampleCount);
			}
			catch (OverflowException)
			{
				throw ExceptionBuilder.NotEnoughWaveformCapacity();
			}
		}
		IncreaseCapacity(num);
		foreach (ComplexWaveform<TData> complexWaveform2 in waveforms)
		{
			AppendData(complexWaveform2.ComplexData.GetData());
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: SampleCount={1}", new object[2]
		{
			GetType().Name,
			SampleCount
		});
	}

	internal void OnChanged(WaveformChangedEventArgs<TData> e)
	{
		if (e.ChangeType == WaveformChangeType.Data)
		{
			_complexData.OnChanged();
		}
		if (_waveformService2 == null)
		{
			_waveformService2 = ((IServiceProvider)this).GetService(typeof(IComplexWaveformService2<TData>)) as InternalStorageService2;
		}
		_waveformService2.OnChanged(e);
	}

	object IServiceProvider.GetService(Type serviceType)
	{
		if ((object)serviceType == typeof(IComplexWaveformService<TData[]>))
		{
			return _waveformService.GetService(typeof(InternalStorageService));
		}
		if ((object)serviceType == typeof(IComplexWaveformService2<TData>))
		{
			return _waveformService.GetService(typeof(InternalStorageService2));
		}
		return null;
	}

	private AnalogWaveform<double> CreateAnalogWaveform(double[] data)
	{
		AnalogWaveform<double> analogWaveform = new AnalogWaveform<double>(data);
		analogWaveform.UnitDescription = UnitDescription;
		analogWaveform.ChannelName = ChannelName;
		return analogWaveform;
	}

	public double[] GetRealDataArray(bool applyScaling)
	{
		double[] array = null;
		if (applyScaling)
		{
			ComplexDouble[] scaledData = GetScaledData();
			array = new double[scaledData.Length];
			for (int i = 0; i < scaledData.Length; i++)
			{
				array[i] = scaledData[i].Real;
			}
		}
		else if ((object)typeof(TData) == typeof(ComplexDouble))
		{
			AnalogData<ComplexDouble> analogData = _complexData as AnalogData<ComplexDouble>;
			array = new double[analogData.SampleCount];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = analogData[j].Real;
			}
		}
		else if ((object)typeof(TData) == typeof(ComplexInt16))
		{
			AnalogData<ComplexInt16> analogData2 = _complexData as AnalogData<ComplexInt16>;
			array = new double[analogData2.SampleCount];
			for (int k = 0; k < array.Length; k++)
			{
				array[k] = analogData2[k].Real;
			}
		}
		return array;
	}

	public AnalogWaveform<double> GetRealDataWaveform(bool applyScaling)
	{
		double[] realDataArray = GetRealDataArray(applyScaling);
		return CreateAnalogWaveform(realDataArray);
	}

	public double[] GetImaginaryDataArray(bool applyScaling)
	{
		double[] array = null;
		if (applyScaling)
		{
			ComplexDouble[] scaledData = GetScaledData();
			array = new double[scaledData.Length];
			for (int i = 0; i < scaledData.Length; i++)
			{
				array[i] = scaledData[i].Imaginary;
			}
		}
		else if ((object)typeof(TData) == typeof(ComplexDouble))
		{
			AnalogData<ComplexDouble> analogData = _complexData as AnalogData<ComplexDouble>;
			array = new double[_complexData.SampleCount];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = analogData[j].Imaginary;
			}
		}
		else if ((object)typeof(TData) == typeof(ComplexInt16))
		{
			AnalogData<ComplexInt16> analogData2 = _complexData as AnalogData<ComplexInt16>;
			array = new double[_complexData.SampleCount];
			for (int k = 0; k < array.Length; k++)
			{
				array[k] = analogData2[k].Imaginary;
			}
		}
		return array;
	}

	public AnalogWaveform<double> GetImaginaryDataWaveform(bool applyScaling)
	{
		double[] imaginaryDataArray = GetImaginaryDataArray(applyScaling);
		return CreateAnalogWaveform(imaginaryDataArray);
	}

	public double[] GetMagnitudeDataArray(bool applyScaling)
	{
		if ((object)typeof(TData) == typeof(ComplexInt16))
		{
			throw ExceptionBuilder.ComplexInt16PolarValuesNotSupported();
		}
		double[] array = null;
		if (applyScaling)
		{
			ComplexDouble[] scaledData = GetScaledData();
			array = new double[scaledData.Length];
			for (int i = 0; i < scaledData.Length; i++)
			{
				array[i] = scaledData[i].Magnitude;
			}
		}
		else if ((object)typeof(TData) == typeof(ComplexDouble))
		{
			AnalogData<ComplexDouble> analogData = _complexData as AnalogData<ComplexDouble>;
			array = new double[_complexData.SampleCount];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = analogData[j].Magnitude;
			}
		}
		return array;
	}

	public AnalogWaveform<double> GetMagnitudeDataWaveform(bool applyScaling)
	{
		double[] magnitudeDataArray = GetMagnitudeDataArray(applyScaling);
		return CreateAnalogWaveform(magnitudeDataArray);
	}

	public double[] GetPhaseDataArray(bool applyScaling)
	{
		if ((object)typeof(TData) == typeof(ComplexInt16))
		{
			throw ExceptionBuilder.ComplexInt16PolarValuesNotSupported();
		}
		double[] array = null;
		if (applyScaling)
		{
			ComplexDouble[] scaledData = GetScaledData();
			array = new double[scaledData.Length];
			for (int i = 0; i < scaledData.Length; i++)
			{
				array[i] = scaledData[i].Phase;
			}
		}
		else if ((object)typeof(TData) == typeof(ComplexDouble))
		{
			AnalogData<ComplexDouble> analogData = _complexData as AnalogData<ComplexDouble>;
			array = new double[_complexData.SampleCount];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = analogData[j].Phase;
			}
		}
		return array;
	}

	public AnalogWaveform<double> GetPhaseDataWaveform(bool applyScaling)
	{
		double[] phaseDataArray = GetPhaseDataArray(applyScaling);
		return CreateAnalogWaveform(phaseDataArray);
	}
}
