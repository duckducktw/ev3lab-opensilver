using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public static class NodeSemanticUserMessagesHelper
{
	public static SemanticUserMessageCollection GetSemanticUserMessages(this Node node, SemanticAnalyzer typePropVisitor)
	{
		return typePropVisitor.GetNodeUserMessages(node);
	}

	public static SemanticUserMessageCollection GetSemanticUserMessages(this DataItem dataItem, SemanticAnalyzer typePropVisitor)
	{
		return typePropVisitor.GetDataItemUserMessages(dataItem);
	}

	public static SemanticUserMessageCollection GetSemanticUserMessages(this Terminal terminal, SemanticAnalyzer analyzer)
	{
		return analyzer.GetTerminalUserMessages(terminal);
	}
}
