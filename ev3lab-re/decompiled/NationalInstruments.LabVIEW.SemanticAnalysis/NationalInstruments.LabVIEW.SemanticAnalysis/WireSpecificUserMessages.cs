using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class WireSpecificUserMessages
{
	public static readonly SemanticUserMessage NoSource = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Direction, 0, "This wire has no source.");

	public static readonly SemanticUserMessage TooManySources = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Direction, 0, "This wire has too many sources.");

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Backedge", Justification = "TODO")]
	public static readonly SemanticUserMessage CycleBackedge = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Cycle, 0, "CycleBackedge");

	public static readonly SemanticUserMessage LooseEnds = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Direction, 0, "This wire has unconnected branches.");

	public static readonly SemanticUserMessage AsynchronousMismatch = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Direction, 0, "AsynchronousMismatch");

	public static readonly SemanticUserMessage DirectionConflictError = new SemanticUserMessage(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.Direction, 0, "This wire connects to an improperly directed tunnel.");
}
