using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.LauncherShared;

[Flags]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public enum ModifierKeys
{
	None = 0,
	Alt = 1,
	Control = 2,
	Shift = 4,
	Windows = 8,
	Command = 0x10,
	Function = 0x20
}
