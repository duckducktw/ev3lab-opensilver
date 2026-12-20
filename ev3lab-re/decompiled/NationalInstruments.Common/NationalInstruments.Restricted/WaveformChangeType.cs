using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public enum WaveformChangeType
{
	Data,
	Timing,
	Label
}
