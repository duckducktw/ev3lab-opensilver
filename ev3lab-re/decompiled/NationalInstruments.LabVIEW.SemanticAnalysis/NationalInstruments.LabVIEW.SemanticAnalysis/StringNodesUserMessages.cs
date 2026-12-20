namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class StringNodesUserMessages
{
	public static readonly SemanticUserMessage TooFewFormatSpecifiers = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "Too few format specifiers for the number of elements.");

	public static readonly SemanticUserMessage InvalidElementWired = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Connection, 0, "Too many element terminals wired for the given format specifiers.");
}
