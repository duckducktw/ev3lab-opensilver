using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue", Justification = "Done by design")]
[Flags]
public enum BitSwitchInteractionModes
{
	ReadOnly = 0,
	ArrowKeys = 1,
	ScrollWheel = 2,
	MouseClicks = 4
}
