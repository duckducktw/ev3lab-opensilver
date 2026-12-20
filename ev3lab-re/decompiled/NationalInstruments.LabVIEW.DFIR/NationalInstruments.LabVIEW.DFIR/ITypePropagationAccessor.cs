namespace NationalInstruments.LabVIEW.DFIR;

public interface ITypePropagationAccessor
{
	void AddErrorToNode(Node node, SemanticUserMessageSeverity severity, string message);

	bool PullInputType(Terminal terminal);

	bool PullInputTypes(Node node);

	bool TestRecommendedTerminalConnected(Terminal terminal);

	bool TestRequiredTerminalConnected(Terminal terminal);
}
