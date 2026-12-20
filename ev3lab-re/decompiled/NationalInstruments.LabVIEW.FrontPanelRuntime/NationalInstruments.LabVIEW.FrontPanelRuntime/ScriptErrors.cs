using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

[SuppressMessage("Microsoft.Naming", "CA1717:OnlyFlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum ScriptErrors
{
	NoError,
	MissingControlName,
	MissingPropertyName,
	ScriptError
}
