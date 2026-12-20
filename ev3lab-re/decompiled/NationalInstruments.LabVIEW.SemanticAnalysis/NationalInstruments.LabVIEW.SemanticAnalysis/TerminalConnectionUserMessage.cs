using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public class TerminalConnectionUserMessage : SemanticUserMessage
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public TerminalConnectionUserMessage(SemanticUserMessageSeverity severity, SemanticUserMessageCategory category, int resourceID, string description)
		: base(severity, category, resourceID, description)
	{
	}

	public string GetErrorString(Direction terminalDirection)
	{
		return "This " + ((terminalDirection == Direction.Input) ? "input" : "output") + " " + ToString();
	}
}
