using System;
using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public class DigitalWaveformChangedEventArgs : EventArgs
{
	private DigitalWaveform _waveform;

	private int _sampleIndex;

	private int _signalIndex;

	private DigitalChangeType _changeType;

	public DigitalWaveform Waveform => _waveform;

	public int SampleIndex => _sampleIndex;

	public int SignalIndex => _signalIndex;

	public DigitalChangeType ChangeType => _changeType;

	public DigitalWaveformChangedEventArgs(DigitalWaveform waveform, DigitalChangeType changeType)
		: this(waveform, -1, -1, changeType)
	{
	}

	public DigitalWaveformChangedEventArgs(DigitalWaveform waveform, int sampleIndex, int signalIndex, DigitalChangeType changeType)
	{
		if (!Enum.IsDefined(typeof(DigitalChangeType), changeType))
		{
			throw ExceptionBuilderBase.InvalidEnumArgument("changeType", (int)changeType, typeof(DigitalChangeType));
		}
		if (waveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("waveform");
		}
		_waveform = waveform;
		_sampleIndex = sampleIndex;
		_signalIndex = signalIndex;
		_changeType = changeType;
	}
}
