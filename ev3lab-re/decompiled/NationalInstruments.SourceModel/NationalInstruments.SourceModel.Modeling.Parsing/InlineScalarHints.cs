using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

[SuppressMessage("Microsoft.Naming", "CA1717:OnlyFlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum InlineScalarHints
{
	None,
	Single,
	Double,
	Hex,
	Long,
	True,
	False,
	String
}
