using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[Flags]
[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum ResizeDirection
{
	None = 0,
	Left = 1,
	Top = 2,
	Right = 4,
	Bottom = 8,
	TopLeft = 0x10,
	TopRight = 0x20,
	BottomRight = 0x40,
	BottomLeft = 0x80,
	Horizontal = Left | Right,
	Vertical = Top | Bottom,
	Edges = Horizontal | Vertical,
	Corners = TopLeft | TopRight | BottomRight | BottomLeft,
	All = Edges | Corners
}
