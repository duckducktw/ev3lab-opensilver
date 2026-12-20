using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
[Flags]
public enum ModelParserBadWireHandling
{
	None = 0,
	FixMissingTerminals = 1,
	FixMissingJoints = 2,
	FixMissingWire = 4,
	FixAll = FixMissingTerminals | FixMissingJoints | FixMissingWire
}
