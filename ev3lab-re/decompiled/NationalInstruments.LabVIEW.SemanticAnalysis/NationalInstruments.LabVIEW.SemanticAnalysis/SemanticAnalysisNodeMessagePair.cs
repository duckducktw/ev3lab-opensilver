using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public class SemanticAnalysisNodeMessagePair
{
	public SemanticUserMessage Message { get; private set; }

	public Node Node { get; private set; }

	public SemanticAnalysisNodeMessagePair(Node node, SemanticUserMessage message)
	{
		Message = message;
		Node = node;
	}
}
