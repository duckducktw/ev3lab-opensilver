using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

[Flags]
[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue", Justification = "Done by design")]
public enum OdometerInteractionModes
{
	ReadOnly = 0,
	ArrowKeys = 1,
	ScrollWheel = 2,
	MouseClicks = 4
}
