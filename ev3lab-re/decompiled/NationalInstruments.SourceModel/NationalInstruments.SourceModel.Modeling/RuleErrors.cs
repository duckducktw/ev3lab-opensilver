using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Naming", "CA1717:OnlyFlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum RuleErrors
{
	NodeWidthBelowMinimum,
	NodeHeightBelowMinimum,
	DiagramOverlapsChildNode
}
