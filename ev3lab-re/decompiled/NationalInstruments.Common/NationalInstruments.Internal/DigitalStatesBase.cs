using System;
using NationalInstruments.Restricted;

namespace NationalInstruments.Internal;

internal abstract class DigitalStatesBase
{
	private DigitalWaveform _waveform;

	private int _referenceIndex;

	protected int ReferenceIndex => _referenceIndex;

	protected DigitalWaveform Waveform => _waveform;

	public abstract int Count { get; }

	public DigitalState this[int stateIndex]
	{
		get
		{
			if (stateIndex >= Count || stateIndex < 0)
			{
				throw ExceptionBuilder.WaveformStatesOutOfRange("stateIndex");
			}
			return GetState(stateIndex);
		}
		set
		{
			if (!Enum.IsDefined(typeof(DigitalState), value))
			{
				throw ExceptionBuilderBase.InvalidEnumArgument("value", (int)value, typeof(DigitalState));
			}
			if (stateIndex >= Count || stateIndex < 0)
			{
				throw ExceptionBuilder.WaveformStatesOutOfRange("stateIndex");
			}
			SetState(stateIndex, value);
		}
	}

	public bool IsSynchronized => Waveform.DataCollection.IsSynchronized;

	public object SyncRoot => Waveform.DataCollection.SyncRoot;

	public DigitalStatesBase(DigitalWaveform waveform, int referenceIndex)
	{
		_waveform = waveform;
		_referenceIndex = referenceIndex;
	}

	protected abstract DigitalState GetState(int stateIndex);

	protected abstract void SetState(int stateIndex, DigitalState value);
}
