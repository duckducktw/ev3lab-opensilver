using System;
using System.ComponentModel;
using NationalInstruments.Internal;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public class WaveformChangedEventArgs<TData> : EventArgs
{
	private AnalogWaveform<TData> _analogWaveform;

	private ComplexWaveform<TData> _complexWaveform;

	private int _sampleIndex;

	private int _sampleCount;

	private WaveformChangeType _changeType;

	private WaveformType _waveformType;

	public AnalogWaveform<TData> AnalogWaveform => _analogWaveform;

	public ComplexWaveform<TData> ComplexWaveform => _complexWaveform;

	public int SampleIndex => _sampleIndex;

	public int SampleCount => _sampleCount;

	public WaveformChangeType ChangeType => _changeType;

	public WaveformType WaveformType => _waveformType;

	public WaveformChangedEventArgs(AnalogWaveform<TData> waveform, WaveformChangeType changeType)
	{
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		if (!Enum.IsDefined(typeof(WaveformChangeType), changeType))
		{
			throw ExceptionBuilderBase.InvalidEnumArgument("changeType", (int)changeType, typeof(WaveformChangeType));
		}
		_analogWaveform = waveform;
		_complexWaveform = null;
		_waveformType = WaveformType.Analog;
		_sampleIndex = -1;
		_changeType = changeType;
	}

	public WaveformChangedEventArgs(ComplexWaveform<TData> waveform, WaveformChangeType changeType)
	{
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		if (!Enum.IsDefined(typeof(WaveformChangeType), changeType))
		{
			throw ExceptionBuilderBase.InvalidEnumArgument("changeType", (int)changeType, typeof(WaveformChangeType));
		}
		_complexWaveform = waveform;
		_analogWaveform = null;
		_waveformType = WaveformType.Complex;
		_sampleIndex = -1;
		_changeType = changeType;
	}

	public WaveformChangedEventArgs(AnalogWaveform<TData> waveform, int sampleIndex)
		: this(waveform, sampleIndex, 1)
	{
	}

	public WaveformChangedEventArgs(AnalogWaveform<TData> waveform, int sampleIndex, int sampleCount)
	{
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		if (sampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
		}
		if (sampleCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
		}
		if (sampleIndex >= waveform.SampleCount)
		{
			throw ExceptionBuilderBase.ArgumentOutOfRange("sampleIndex");
		}
		if (sampleCount == 0 || sampleIndex + sampleCount > waveform.SampleCount)
		{
			throw ExceptionBuilderBase.ArgumentOutOfRange("sampleCount");
		}
		_analogWaveform = waveform;
		_complexWaveform = null;
		_waveformType = WaveformType.Analog;
		_sampleIndex = sampleIndex;
		_sampleCount = sampleCount;
		_changeType = WaveformChangeType.Data;
	}

	public WaveformChangedEventArgs(ComplexWaveform<TData> waveform, int sampleIndex)
		: this(waveform, sampleIndex, 1)
	{
	}

	public WaveformChangedEventArgs(ComplexWaveform<TData> waveform, int sampleIndex, int sampleCount)
	{
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		if (sampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
		}
		if (sampleCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
		}
		if (sampleIndex >= waveform.SampleCount)
		{
			throw ExceptionBuilderBase.ArgumentOutOfRange("sampleIndex");
		}
		if (sampleCount == 0 || sampleIndex + sampleCount > waveform.SampleCount)
		{
			throw ExceptionBuilderBase.ArgumentOutOfRange("sampleCount");
		}
		_analogWaveform = null;
		_complexWaveform = waveform;
		_waveformType = WaveformType.Complex;
		_sampleIndex = sampleIndex;
		_sampleCount = sampleCount;
		_changeType = WaveformChangeType.Data;
	}
}
