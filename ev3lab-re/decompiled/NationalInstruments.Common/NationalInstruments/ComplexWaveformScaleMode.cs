using System;
using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public abstract class ComplexWaveformScaleMode
{
	private sealed class NoneImpl : ComplexWaveformScaleMode
	{
		protected override ComplexDouble[] TransformData(ComplexDouble[] data)
		{
			return data;
		}
	}

	private sealed class LinearModeImpl : ComplexWaveformScaleMode, ISerializable
	{
		private const string GainKey = "Gain";

		private const string OffsetKey = "Offset";

		private double _gain;

		private double _offset;

		public LinearModeImpl(double gain, double offset)
		{
			_gain = gain;
			_offset = offset;
		}

		private LinearModeImpl(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("info");
			}
			_gain = info.GetDouble("Gain");
			_offset = info.GetDouble("Offset");
		}

		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("info");
			}
		}

		protected override ComplexDouble[] TransformData(ComplexDouble[] data)
		{
			if (data == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("data");
			}
			for (int i = 0; i < data.Length; i++)
			{
				data[i].Real = data[i].Real * _gain + _offset;
				data[i].Imaginary = data[i].Imaginary * _gain + _offset;
			}
			return data;
		}
	}

	private static readonly ComplexWaveformScaleMode NoneScaleMode = new NoneImpl();

	public static ComplexWaveformScaleMode None => NoneScaleMode;

	public ComplexDouble[] GetScaledData<TData>(ComplexWaveform<TData> waveform)
	{
		return GetScaledData(waveform, 0, waveform.SampleCount);
	}

	public ComplexDouble[] GetScaledData<TData>(ComplexWaveform<TData> waveform, int sampleIndex, int count)
	{
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		TData[] rawData = waveform.GetRawData(sampleIndex, count);
		ComplexDouble[] data = DataConverter.Convert<ComplexDouble[]>(rawData);
		return TransformData(data);
	}

	public void GetScaledData<TData>(ComplexWaveform<TData> waveform, int sampleIndex, int count, ComplexDouble[] buffer, int arrayIndex)
	{
		if (buffer == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("buffer");
		}
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		ComplexDouble[] scaledData = GetScaledData(waveform, sampleIndex, count);
		Array.Copy(scaledData, 0, buffer, arrayIndex, count);
	}

	protected abstract ComplexDouble[] TransformData(ComplexDouble[] data);

	public static ComplexWaveformScaleMode CreateLinearMode(double gain, double offset)
	{
		return new LinearModeImpl(gain, offset);
	}
}
