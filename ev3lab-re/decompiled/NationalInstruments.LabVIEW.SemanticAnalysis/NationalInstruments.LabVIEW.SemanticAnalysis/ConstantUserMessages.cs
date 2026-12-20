namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class ConstantUserMessages
{
	public static readonly SemanticUserMessage UnwiredConstant = new SemanticUserMessage(SemanticUserMessageSeverity.Warning, SemanticUserMessageCategory.TypeOrSemantic, 0, "This constant is unwired; you may want to wire it.");
}
