namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class VirtualInstrumentSpecificUserMessages
{
	public static readonly SemanticUserMessage BadSubVILink = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "BadSubVILink");

	public static readonly SemanticUserMessage UnknownDirectionProblem = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Direction, 0, "There is an unknown direction problem");

	public static readonly SemanticUserMessage TypePropCouldNotConverge = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "Type Prop could not converge all of the types for this vi.  Perhaps there are some inconsistencies in shift registers or bound data items.");
}
