using System;
using System.Runtime.InteropServices;
using NationalInstruments.Internal;

namespace NationalInstruments;

public class DigitalWaveformSample
{
	private static readonly int NumberBitsInLong = Marshal.SizeOf(typeof(long)) * 8;

	private DigitalStateCollection _states;

	private DigitalWaveform _waveform;

	private int _sampleIndex;

	public DigitalWaveform Owner => _waveform;

	public bool HasTimeStamp
	{
		get
		{
			if (_waveform.Timing.HasTimeStamp)
			{
				return _waveform.Timing.SampleIntervalMode == WaveformSampleIntervalMode.Regular;
			}
			return false;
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
			TimeSpan timeSpan = TimeSpan.FromTicks(_waveform.Timing.SampleInterval.Ticks * _sampleIndex);
			return _waveform.Timing.StartTime + timeSpan;
		}
	}

	public DigitalStateCollection States => _states;

	internal DigitalWaveformSample(DigitalWaveform waveform, int sampleIndex)
	{
		_waveform = waveform;
		_sampleIndex = sampleIndex;
		_states = new DigitalStateCollection(new DigitalSignalStates(_waveform, _sampleIndex));
	}

	private bool SamplesEqual(DigitalWaveformSample sample)
	{
		if (States.Count != sample.States.Count)
		{
			return false;
		}
		for (int i = 0; i < States.Count; i++)
		{
			if (States[i] != sample.States[i])
			{
				return false;
			}
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		if (obj is DigitalWaveformSample sample)
		{
			return Equals(sample);
		}
		return false;
	}

	public bool Equals(DigitalWaveformSample sample)
	{
		if (object.ReferenceEquals(sample, null))
		{
			return false;
		}
		return SamplesEqual(sample);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public bool TryConvert(out long busValue)
	{
		bool flag = true;
		busValue = 0L;
		if (States.Count > NumberBitsInLong)
		{
			return false;
		}
		for (int i = 0; i < States.Count; i++)
		{
			if (!flag)
			{
				break;
			}
			switch (States[i])
			{
			case DigitalState.ForceOff:
			case DigitalState.CompareUnknown:
			case DigitalState.CompareOff:
			case DigitalState.CompareValid:
				flag = false;
				busValue = 0L;
				break;
			case DigitalState.ForceUp:
			case DigitalState.CompareHigh:
				busValue |= 1L << i;
				break;
			}
		}
		return flag;
	}
}
