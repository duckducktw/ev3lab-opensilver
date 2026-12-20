using System.Diagnostics.CodeAnalysis;

namespace VirtualMachine.TextCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class Token
{
	public string Value { get; set; }

	public TokenType TokenType { get; set; }

	public int Start { get; set; }

	public int End { get; set; }
}
