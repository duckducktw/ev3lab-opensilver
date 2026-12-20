using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
[Flags]
public enum GraphInteractionTrigger
{
	None = 0,
	MouseDown = 2,
	MouseUp = 4,
	MouseMove = 8
}
