using System;

namespace NationalInstruments.Core.TestUtilities;

[Flags]
public enum Target
{
	None = 0,
	Tablet = 1,
	Desktop = 2,
	All = Tablet | Desktop
}
