using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public abstract class DataItemBindingsConflictUserMessage : SemanticUserMessage
{
	public QualifiedName ControlName { get; private set; }

	public string PropertyName { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	protected DataItemBindingsConflictUserMessage(int resourceID, QualifiedName controlName, string propertyName)
		: base(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, resourceID, string.Empty)
	{
		ControlName = controlName;
		PropertyName = propertyName;
	}
}
