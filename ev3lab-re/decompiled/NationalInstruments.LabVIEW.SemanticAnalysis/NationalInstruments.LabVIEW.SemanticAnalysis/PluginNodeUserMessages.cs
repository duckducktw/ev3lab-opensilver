namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class PluginNodeUserMessages
{
	public static readonly SemanticUserMessage ScriptedNodeHasErrors = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "This node has a configuration problem and cannot be compiled.");

	public static readonly SemanticUserMessage ScriptedTypeError = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "One or more of the wired types on this node are incorrect.");
}
