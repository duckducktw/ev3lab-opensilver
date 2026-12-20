namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class ArrayNodeSpecificUserMessages
{
	public static readonly SemanticUserMessage InvalidIndexWired = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Connection, 0, "An index terminal for an invalid index is wired preventing the node from shrinking to the correct size.");

	public static readonly SemanticUserMessage MoreThanOneIndexIsWired = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Connection, 0, "No more than one index terminal can be wired on this node.");
}
