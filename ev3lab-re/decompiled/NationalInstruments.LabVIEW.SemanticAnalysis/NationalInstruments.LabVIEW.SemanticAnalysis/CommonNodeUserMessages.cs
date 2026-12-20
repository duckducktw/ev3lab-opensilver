namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class CommonNodeUserMessages
{
	public static readonly SemanticUserMessage LinkError = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "LinkError");

	public static readonly SemanticUserMessage MemberOfDataCycle = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Cycle, 0, "Member of a cycle of connections.");

	public static readonly SemanticUserMessage UnexpectedDirectionProblem = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Direction, 0, "There is an unexpected direction problem with this node.");

	public static readonly SemanticUserMessage SomeTerminalHasAnError = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "Some terminal has an error");

	public static readonly SemanticUserMessage SomeTerminalHasAWarning = new SemanticUserMessage(SemanticUserMessageSeverity.Warning, SemanticUserMessageCategory.TypeOrSemantic, 0, "Some terminal has a warning");

	public static readonly SemanticUserMessage UnsupportedNode = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "This node is currently not supported by our compiler.");
}
