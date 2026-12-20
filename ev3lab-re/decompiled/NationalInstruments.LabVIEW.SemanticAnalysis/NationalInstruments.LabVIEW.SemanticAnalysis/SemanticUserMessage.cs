using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public class SemanticUserMessage
{
	public static readonly SemanticUserMessage NoError;

	public SemanticUserMessageSeverity Severity { get; private set; }

	public SemanticUserMessageCategory Category { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public int ResourceID { get; private set; }

	public string Description { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public SemanticUserMessage(SemanticUserMessageSeverity severity, SemanticUserMessageCategory category, int resourceID, string description)
	{
		Severity = severity;
		Category = category;
		ResourceID = resourceID;
		Description = description;
	}

	public override string ToString()
	{
		return Description;
	}
}
