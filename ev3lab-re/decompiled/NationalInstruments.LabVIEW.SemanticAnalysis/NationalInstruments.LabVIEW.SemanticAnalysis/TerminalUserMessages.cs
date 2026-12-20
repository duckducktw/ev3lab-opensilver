namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class TerminalUserMessages
{
	public static readonly SemanticUserMessage DirectionConflict = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Direction, 0, "This input terminal has a direction conflict.");

	public static readonly SemanticUserMessage MemberOfCycle = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Cycle, 0, "This terminal is part of a cycle of connections.");

	public static readonly SemanticUserMessage TypeConversion = new SemanticUserMessage(SemanticUserMessageSeverity.Warning, SemanticUserMessageCategory.TypeOrSemantic, 0, "This input terminal will convert the type wired to a compatible type.");

	public static readonly SemanticUserMessage RequiredTerminalUnconnected = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Connection, 0, "This required input terminal is unwired.");

	public static readonly SemanticUserMessage RecommendedTerminalUnconnected = new TerminalConnectionUserMessage(SemanticUserMessageSeverity.Warning, SemanticUserMessageCategory.Connection, 0, "terminal is unwired; you may want to wire it.");

	public static readonly SemanticUserMessage ClassConflict = new TerminalTypeConflictUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "Class conflict.");

	public static readonly SemanticUserMessage PossibleTypeConflict = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "This input terminal may have a type conflict.");

	public static readonly SemanticUserMessage TypeConflict = new TerminalTypeConflictUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "Type conflict");

	public static readonly SemanticUserMessage DimensionConflict = new TerminalTypeConflictUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "Dimension conflict");

	public static readonly SemanticUserMessage VoidType = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "This input terminal has no assigned type.");
}
