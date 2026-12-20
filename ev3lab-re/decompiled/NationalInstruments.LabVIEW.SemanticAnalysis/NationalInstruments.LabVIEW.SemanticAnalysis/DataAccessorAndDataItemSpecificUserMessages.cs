namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class DataAccessorAndDataItemSpecificUserMessages
{
	public static readonly SemanticUserMessage NoDataItemForAccessor = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "This data accessor has no bound data item!");

	public static readonly SemanticUserMessage UnwiredControl = new SemanticUserMessage(SemanticUserMessageSeverity.Warning, SemanticUserMessageCategory.TypeOrSemantic, 0, "This control is unwired; you may want to wire it.");

	public static readonly SemanticUserMessage UnwiredIndicator = new SemanticUserMessage(SemanticUserMessageSeverity.Warning, SemanticUserMessageCategory.TypeOrSemantic, 0, "This indicator is unwired; you may want to wire it.");

	public static readonly SemanticUserMessage TooManyBindingsOnLatchedDataItem = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "A latched boolean terminal cannot be bound to any other properties.");

	public static readonly SemanticUserMessage TooManyDataAccessorsOnLatchedDataItem = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "A latched boolean should have only one terminal bound to it.");

	public static readonly SemanticUserMessage LatchedDataItemAccessorMustBeReadOnly = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "A latched boolean terminal should be read only.");

	public static readonly SemanticUserMessage LatchedDataItemCannotBeOnTheConnectorPane = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "A latched boolean control cannot be on the connector pane.");
}
