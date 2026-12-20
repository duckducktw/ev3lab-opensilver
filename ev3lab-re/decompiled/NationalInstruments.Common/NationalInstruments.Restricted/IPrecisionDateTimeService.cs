using System;
using System.ComponentModel;

namespace NationalInstruments.Restricted;

[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IPrecisionDateTimeService
{
	long GetWholeSecondsByEpoch(PrecisionDateTimeEpoch epoch);

	ulong GetFractionalSecondTicksByEpoch(PrecisionDateTimeEpoch epoch);
}
