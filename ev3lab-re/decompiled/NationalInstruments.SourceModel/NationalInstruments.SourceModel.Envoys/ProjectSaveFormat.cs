using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

[Flags]
[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum ProjectSaveFormat
{
	LooseFiles = 1,
	SingleFileZip = 2,
	Any = LooseFiles | SingleFileZip
}
