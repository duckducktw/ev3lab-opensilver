using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class DiagramPath
{
	public Diagram Start { get; private set; }

	public Diagram End { get; private set; }

	public List<Diagram> PathFromStart { get; private set; }

	public List<Diagram> PathFromEnd { get; private set; }

	public DiagramPath(Diagram startDiagram, Diagram endDiagram)
	{
		Start = startDiagram;
		End = endDiagram;
		PathFromStart = startDiagram.GetPathToDiagram(endDiagram);
		PathFromEnd = endDiagram.GetPathToDiagram(startDiagram);
	}
}
