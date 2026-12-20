using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[Flags]
public enum XamlGeneratingHints
{
	WriteInline = 1,
	WriteKey = 2,
	WriteDescendantNamespaces = 4,
	DesignTime = 8,
	CompileTime = 0x10,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Designtime", Justification = "TODO")]
	ForDesigntimeTemplate = 0x20
}
