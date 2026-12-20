using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public class DigitalWaveformSignal
{
	private DigitalStateCollection _states;

	private DigitalWaveform _waveform;

	private int _signalIndex;

	public DigitalWaveform Owner => _waveform;

	public DigitalStateCollection States => _states;

	public string Name
	{
		get
		{
			string result = string.Empty;
			int num = Owner.FlopSignalIndex(_signalIndex);
			if (Owner.ExtendedProperties["NI_LineNames"] is string)
			{
				string[] signalNames = Owner.GetSignalNames();
				if (num < signalNames.Length)
				{
					result = ((signalNames[num] == null) ? string.Empty : signalNames[num]);
				}
			}
			return result;
		}
		set
		{
			if (value == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("value");
			}
			int num = Owner.FlopSignalIndex(_signalIndex);
			if (Owner.ExtendedProperties["NI_LineNames"] is string)
			{
				string[] signalNames = Owner.GetSignalNames();
				if (num >= signalNames.Length)
				{
					Owner.PopulateSignalsExtendedProperties(Owner.Signals.Count);
					signalNames = Owner.GetSignalNames();
				}
				if (signalNames[num] != value)
				{
					signalNames[num] = value;
					Owner.ExtendedProperties["NI_LineNames"] = Owner.JoinSignals(signalNames);
				}
			}
			else
			{
				Owner.PopulateSignalsExtendedProperties(Owner.Signals.Count);
				string[] signalNames2 = Owner.GetSignalNames();
				if (signalNames2[num] != value)
				{
					signalNames2[num] = value;
					Owner.ExtendedProperties["NI_LineNames"] = Owner.JoinSignals(signalNames2);
				}
			}
		}
	}

	internal DigitalWaveformSignal(DigitalWaveform waveform, int signalIndex)
	{
		_waveform = waveform;
		_signalIndex = signalIndex;
		_states = new DigitalStateCollection(new DigitalSampleStates(_waveform, _signalIndex));
	}

	private bool SignalsEqual(DigitalWaveformSignal signal)
	{
		if (States.Count != signal.States.Count)
		{
			return false;
		}
		for (int i = 0; i < States.Count; i++)
		{
			if (States[i] != signal.States[i])
			{
				return false;
			}
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		if (obj is DigitalWaveformSignal signal)
		{
			return Equals(signal);
		}
		return false;
	}

	public bool Equals(DigitalWaveformSignal signal)
	{
		if (object.ReferenceEquals(signal, null))
		{
			return false;
		}
		return SignalsEqual(signal);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
