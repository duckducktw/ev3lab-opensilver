using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public enum PrecisionDateTimeEpoch
{
	DotNetEpoch,
	CTimeEpoch,
	LabViewEpoch,
	FileTimeEpoch
}
