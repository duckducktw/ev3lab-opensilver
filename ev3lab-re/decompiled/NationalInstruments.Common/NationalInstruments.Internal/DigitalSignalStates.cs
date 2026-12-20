using NationalInstruments.Restricted;

namespace NationalInstruments.Internal;

internal class DigitalSignalStates : DigitalStatesBase
{
	public override int Count => Waveform.DigitalData.SignalCount;

	public DigitalSignalStates(DigitalWaveform waveform, int referenceIndex)
		: base(waveform, referenceIndex)
	{
	}

	protected override DigitalState GetState(int stateIndex)
	{
		return Waveform.DigitalData[ReferenceIndex, stateIndex];
	}

	protected override void SetState(int stateIndex, DigitalState value)
	{
		if (GetState(stateIndex) != value)
		{
			Waveform.DigitalData[ReferenceIndex, stateIndex] = value;
			Waveform.OnChanged(new DigitalWaveformChangedEventArgs(Waveform, ReferenceIndex, stateIndex, DigitalChangeType.Data));
		}
	}
}
