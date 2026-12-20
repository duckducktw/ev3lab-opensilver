using System;

namespace NationalInstruments.Controls.Primitives;

[Flags]
public enum SearchDirections
{
	None = 0,
	Forward = 1,
	Reverse = 2,
	ForwardAndReverse = Forward | Reverse
}
