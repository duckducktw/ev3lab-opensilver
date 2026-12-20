using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class CycleBreakingNodeSelector : INodeSelector
{
	private SemanticAnalyzer Analyzer { get; set; }

	public CycleBreakingNodeSelector(SemanticAnalyzer analyzer)
	{
		analyzer.VerifyArgumentIsNotNull("analyzer");
		Analyzer = analyzer;
	}

	public int Select(IList<Node> nodeList)
	{
		for (int i = 0; i < nodeList.Count; i++)
		{
			if (nodeList[i] is Wire node && node.GetSemanticUserMessages(Analyzer).IsThisMessageSet(WireSpecificUserMessages.CycleBackedge))
			{
				return i;
			}
		}
		return 0;
	}
}
