using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

[Flags]
[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum ScaleInteractionMode
{
	None = 0,
	EditRange = 1
}
