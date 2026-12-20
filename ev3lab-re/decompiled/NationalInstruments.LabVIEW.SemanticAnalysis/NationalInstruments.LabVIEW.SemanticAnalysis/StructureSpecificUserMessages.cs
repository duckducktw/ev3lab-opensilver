namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class StructureSpecificUserMessages
{
	public static readonly SemanticUserMessage NoLoopLimit = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Connection, 0, "The loop limit for this loop is not wired nor is there an input indexing tunnel.");

	public static readonly SemanticUserMessage RangeCaseSelectorTypeMismatch = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "A range has a type incompatible with the case selector type. ");

	public static readonly SemanticUserMessage CaseRangeOverlap = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "Some ranges overlap in value");

	public static readonly SemanticUserMessage CaseMissingRangeValueAndNoDefaultDiagram = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "No case for some possible values (and no default diagram)");

	public static readonly SemanticUserMessage CaseWithNoRange = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "Some case has no ranges");
}
