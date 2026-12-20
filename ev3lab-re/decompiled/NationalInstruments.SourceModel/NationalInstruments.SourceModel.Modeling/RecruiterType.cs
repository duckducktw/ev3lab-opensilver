using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[Flags]
[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum RecruiterType
{
	None = 0,
	Rooted = 1,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unrooted", Justification = "TODO")]
	Unrooted = 2,
	Null = Rooted | Unrooted
}
