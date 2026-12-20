using System;
using System.Globalization;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public sealed class AnalogWaveformSample<TData>
{
	private AnalogWaveform<TData> _waveform;

	private int _sampleIndex;

	public AnalogWaveform<TData> Owner => _waveform;

	public TData Value
	{
		get
		{
			return _waveform.AnalogData[_sampleIndex];
		}
		set
		{
			if (!_waveform.AnalogData[_sampleIndex].Equals(value))
			{
				_waveform.AnalogData[_sampleIndex] = value;
				_waveform.OnChanged(new WaveformChangedEventArgs<TData>(_waveform, _sampleIndex));
			}
		}
	}

	public bool HasTimeStamp
	{
		get
		{
			if (!_waveform.Timing.HasTimeStamp || _waveform.Timing.SampleIntervalMode != WaveformSampleIntervalMode.Regular)
			{
				return _waveform.Timing.SampleIntervalMode == WaveformSampleIntervalMode.Irregular;
			}
			return true;
		}
	}

	public DateTime TimeStamp
	{
		get
		{
			if (!HasTimeStamp)
			{
				throw ExceptionBuilder.NoTimeStamp();
			}
			if (_waveform.Timing.SampleIntervalMode == WaveformSampleIntervalMode.Regular)
			{
				TimeSpan timeSpan = TimeSpan.FromTicks(_waveform.Timing.SampleInterval.Ticks * _sampleIndex);
				return _waveform.Timing.StartTime + timeSpan;
			}
			return _waveform.Timing.GetIrregularTimeStamp(_sampleIndex);
		}
	}

	public int Index => _sampleIndex;

	internal AnalogWaveformSample(AnalogWaveform<TData> waveform, int sampleIndex)
	{
		_waveform = waveform;
		_sampleIndex = sampleIndex;
	}

	public override string ToString()
	{
		string text = GetType().Name;
		string text2 = GetType().ToString();
		if (text2.Contains("["))
		{
			text += text2.Substring(text2.IndexOf("[", StringComparison.Ordinal));
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}: Index={1}, Value={2}", new object[3] { text, Index, Value });
	}
}
