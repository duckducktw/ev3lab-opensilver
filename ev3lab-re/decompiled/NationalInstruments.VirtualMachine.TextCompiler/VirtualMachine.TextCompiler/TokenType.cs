using System.Diagnostics.CodeAnalysis;

namespace VirtualMachine.TextCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public enum TokenType
{
	Space,
	Number,
	Name,
	Op,
	Separator,
	End,
	Bogus
}
