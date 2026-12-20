using System;

namespace NationalInstruments.Controls.Primitives;

[Flags]
public enum SearchDimensions
{
	None = 0,
	Horizontal = 1,
	Vertical = 2,
	HorizontalAndVertical = Horizontal | Vertical
}
