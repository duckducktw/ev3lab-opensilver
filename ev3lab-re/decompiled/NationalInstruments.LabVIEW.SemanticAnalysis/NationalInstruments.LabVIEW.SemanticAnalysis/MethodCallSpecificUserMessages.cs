namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class MethodCallSpecificUserMessages
{
	public static readonly SemanticUserMessage NoChosenOverload = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "No single chosen overload to call");
}
