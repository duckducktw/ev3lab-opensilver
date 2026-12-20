using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls.Rendering;

[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
[Flags]
public enum RenderInvalidatedReason
{
	VisualChange = 1,
	PositionalChange = 2,
	VisualAndPositionalChange = VisualChange | PositionalChange
}
