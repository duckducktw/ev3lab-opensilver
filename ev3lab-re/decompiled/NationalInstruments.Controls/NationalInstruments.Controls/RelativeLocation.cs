using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls;

[Flags]
[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "Singular form makes more sense here")]
public enum RelativeLocation
{
	None = 0,
	Near = 1,
	Far = 2,
	NearAndFar = Near | Far
}
