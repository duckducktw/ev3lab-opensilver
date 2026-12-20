using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
[Flags]
public enum MovementDirection
{
	None = 0,
	UpDown = 1,
	LeftRight = 2,
	Any = UpDown | LeftRight
}
