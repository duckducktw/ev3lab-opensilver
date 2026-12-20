using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Opcode", Justification = "TODO")]
public enum WireDescriptionOpcode
{
	None,
	RelativeMove,
	AbsoluteMove,
	RelativeHorizontalMove,
	AbsoluteHorizontalMove,
	RelativeVerticalMove,
	AbsoluteVerticalMove,
	Terminate,
	Branch
}
