using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls.Primitives.Regions;

[Flags]
[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue", Justification = "Normal is more meaningful than None in this context.")]
public enum CartesianLayoutMode
{
	Normal = 0,
	InvertOrientation = 1,
	InvertPositions = 2,
	InvertOrientationAndPositions = InvertOrientation | InvertPositions
}
