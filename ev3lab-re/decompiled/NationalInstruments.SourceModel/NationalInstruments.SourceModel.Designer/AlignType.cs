using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
[Flags]
public enum AlignType
{
	None = 0,
	Top = 1,
	Bottom = 2,
	Left = 4,
	Right = 8
}
