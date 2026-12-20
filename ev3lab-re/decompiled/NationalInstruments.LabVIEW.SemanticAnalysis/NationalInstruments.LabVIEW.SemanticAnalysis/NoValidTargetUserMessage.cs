using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public class NoValidTargetUserMessage : SemanticUserMessage
{
	public NoValidTargetUserMessage(QualifiedName targetName)
		: base(SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "The target of this methodcall, " + targetName.Leaf + ", could not be found.  It may have been moved, deleted, or renamed.")
	{
	}
}
