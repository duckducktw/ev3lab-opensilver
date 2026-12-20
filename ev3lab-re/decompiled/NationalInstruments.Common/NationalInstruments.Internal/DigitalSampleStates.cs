using NationalInstruments.Restricted;

namespace NationalInstruments.Internal;

internal class DigitalSampleStates : DigitalStatesBase
{
	public override int Count => Waveform.DigitalData.SampleCount;

	public DigitalSampleStates(DigitalWaveform waveform, int referenceIndex)
		: base(waveform, referenceIndex)
	{
	}

	protected override DigitalState GetState(int stateIndex)
	{
		return Waveform.DigitalData[stateIndex, ReferenceIndex];
	}

	protected override void SetState(int stateIndex, DigitalState value)
	{
		if (GetState(stateIndex) != value)
		{
			Waveform.DigitalData[stateIndex, ReferenceIndex] = value;
			Waveform.OnChanged(new DigitalWaveformChangedEventArgs(Waveform, stateIndex, ReferenceIndex, DigitalChangeType.Data));
		}
	}
}
