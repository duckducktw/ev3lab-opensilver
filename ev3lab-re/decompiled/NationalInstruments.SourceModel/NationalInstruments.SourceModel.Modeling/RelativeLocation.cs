using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[Flags]
[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum RelativeLocation
{
	None = 0,
	Above = 1,
	Below = 2,
	Left = 4,
	Right = 8
}
