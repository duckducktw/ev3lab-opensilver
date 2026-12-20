namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class TunnelSpecificUserMessages
{
	public static readonly SemanticUserMessage NoSource = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Direction, 0, "There is no valid source wired to this tunnel.");

	public static readonly SemanticUserMessage TooManySources = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Direction, 0, "There are too many sources wired to this tunnel.");
}
