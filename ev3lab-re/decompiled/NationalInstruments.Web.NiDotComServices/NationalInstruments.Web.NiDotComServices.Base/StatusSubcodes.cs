using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Web.NiDotComServices.Base;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Subcodes", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1717:OnlyFlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum StatusSubcodes
{
	None,
	CompilationFailed,
	ExpiredSession,
	NoValidLicense
}
