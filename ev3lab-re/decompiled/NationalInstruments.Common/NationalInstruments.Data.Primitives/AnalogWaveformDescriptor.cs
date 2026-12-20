using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct AnalogWaveformDescriptor<TData> : IOpObservable<AnalogWaveform<TData>>, IOpMultiSample<AnalogWaveform<TData>>, IDataTypeDescriptor<AnalogWaveform<TData>>
{
	private static readonly ReadOnlyCollection<Type> _nonPrecisionDimensionDataTypes = new Type[2]
	{
		typeof(DateTime),
		typeof(TData)
	}.ToReadOnlyCollection();

	public AnalogWaveform<TData> GetDefaultValue()
	{
		AnalogWaveform<TData> analogWaveform = AnalogWaveform<TData>.FromArray1D(new TData[0]);
		analogWaveform.Timing = WaveformTiming.CreateWithNoInterval(default(DateTime));
		return analogWaveform;
	}

	public ReadOnlyCollection<Type> GetDimensionDataTypes(AnalogWaveform<TData> value, Trait decomposeOption)
	{
		value.GuardParam("value").NotNull();
		return _nonPrecisionDimensionDataTypes;
	}

	public IList<IBuffer> Decompose(AnalogWaveform<TData> value, Trait decomposeOption)
	{
		value.GuardParam("value").NotNull();
		IBuffer buffer = value.Timing.GetBuffer(value.SampleCount);
		Buffer<TData> buffer2 = value.GetBuffer();
		return new IBuffer[2] { buffer, buffer2 };
	}

	public AnalogWaveform<TData> Compose(IList<IBuffer> dimensionValues, Trait composeOption)
	{
		dimensionValues.GuardParam("dimensionValues").NotNull().BufferTypesAndSizesMatch(_nonPrecisionDimensionDataTypes);
		Buffer<TData> source = dimensionValues[1].AssertType<Buffer<TData>>(new string[0]);
		AnalogWaveform<TData> analogWaveform = AnalogWaveform<TData>.FromArray1D(source.ToArray());
		Buffer<DateTime> source2 = dimensionValues[0].AssertType<Buffer<DateTime>>(new string[0]);
		analogWaveform.Timing = WaveformTiming.CreateWithIrregularInterval(source2.ToArray());
		return analogWaveform;
	}

	public IValueObserver<AnalogWaveform<TData>> GetValueObserver(AnalogWaveform<TData> value, Trait decomposeOption)
	{
		ValueObserver<AnalogWaveform<TData>> valueObserver = new ValueObserver<AnalogWaveform<TData>>(this, decomposeOption, Subscribe, Unsubscribe);
		valueObserver.ObservedValue = value;
		return valueObserver;
	}

	public override string ToString()
	{
		return GetType().GetDisplayName();
	}

	private static object Subscribe(AnalogWaveform<TData> waveform, EventHandler eventHandler)
	{
		EventHandler<WaveformChangedEventArgs<TData>> eventHandler2 = eventHandler.Invoke;
		IAnalogWaveformService2<TData> service = waveform.GetService<IAnalogWaveformService2<TData>>();
		service.Changed += eventHandler2;
		return eventHandler2;
	}

	private static void Unsubscribe(AnalogWaveform<TData> waveform, object token)
	{
		EventHandler<WaveformChangedEventArgs<TData>> value = token.AssertType<EventHandler<WaveformChangedEventArgs<TData>>>(new string[0]);
		IAnalogWaveformService2<TData> service = waveform.GetService<IAnalogWaveformService2<TData>>();
		service.Changed -= value;
	}
}
