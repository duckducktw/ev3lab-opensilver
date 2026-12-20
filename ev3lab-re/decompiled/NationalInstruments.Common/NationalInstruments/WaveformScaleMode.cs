using System;
using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public abstract class WaveformScaleMode
{
	private sealed class NoneImpl : WaveformScaleMode
	{
		protected override double[] TransformData(double[] data)
		{
			return data;
		}
	}

	private sealed class LinearModeImpl : WaveformScaleMode, ISerializable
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

		private double Transform(double value)
		{
			return value * _gain + _offset;
		}

		protected override double[] TransformData(double[] data)
		{
			if (data == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("data");
			}
			for (int i = 0; i < data.Length; i++)
			{
				data[i] = Transform(data[i]);
			}
			return data;
		}
	}

	private static readonly WaveformScaleMode NoneScaleMode = new NoneImpl();

	public static WaveformScaleMode None => NoneScaleMode;

	public double[] GetScaledData<TData>(AnalogWaveform<TData> waveform)
	{
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		return GetScaledData(waveform, 0, waveform.SampleCount);
	}

	public double[] GetScaledData<TData>(AnalogWaveform<TData> waveform, int sampleIndex, int count)
	{
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		TData[] rawData = waveform.GetRawData(sampleIndex, count);
		double[] data = DataConverter.Convert<double[]>(rawData);
		return TransformData(data);
	}

	public void GetScaledData<TData>(AnalogWaveform<TData> waveform, int sampleIndex, int count, double[] buffer, int arrayIndex)
	{
		if (buffer == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("buffer");
		}
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		double[] scaledData = GetScaledData(waveform, sampleIndex, count);
		Array.Copy(scaledData, 0, buffer, arrayIndex, count);
	}

	protected abstract double[] TransformData(double[] data);

	public static WaveformScaleMode CreateLinearMode(double gain, double offset)
	{
		return new LinearModeImpl(gain, offset);
	}
}
