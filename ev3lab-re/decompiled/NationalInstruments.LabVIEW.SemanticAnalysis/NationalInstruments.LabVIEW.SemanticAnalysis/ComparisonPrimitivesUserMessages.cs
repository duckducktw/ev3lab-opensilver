namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class ComparisonPrimitivesUserMessages
{
	public static readonly SemanticUserMessage NotComparableError = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "The inputs to this node are not comparable.");
}
