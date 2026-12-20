using System;

namespace NationalInstruments.SourceModel.Modeling;

[Flags]
public enum WireRouteDirections
{
	None = 0,
	North = 1,
	South = 2,
	East = 4,
	West = 8,
	Horizontal = East | West,
	Vertical = North | South,
	Any = Horizontal | Vertical,
	Custom = 0x10
}
