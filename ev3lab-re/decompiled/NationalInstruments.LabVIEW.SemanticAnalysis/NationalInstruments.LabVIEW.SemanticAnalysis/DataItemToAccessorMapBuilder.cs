using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class DataItemToAccessorMapBuilder : NodeVisitor
{
	internal VirtualInstrument VI { get; private set; }

	internal Dictionary<DataItem, List<DataAccessor>> DataItemToAccessorMap { get; private set; }

	internal DataItemToAccessorMapBuilder(VirtualInstrument vi)
	{
		vi.VerifyArgumentIsNotNull("vi");
		VI = vi;
		DataItemToAccessorMap = new Dictionary<DataItem, List<DataAccessor>>(vi.DataItems.Count);
		foreach (DataItem dataItem in vi.DataItems)
		{
			DataItemToAccessorMap.Add(dataItem, new List<DataAccessor>());
		}
	}

	protected override void VisitDataAccessor(DataAccessor dataAccessor)
	{
		DataItemToAccessorMap[dataAccessor.DataItem].Add(dataAccessor);
	}

	protected override void VisitDiagram(Diagram diagram)
	{
		foreach (Node node in diagram.Nodes)
		{
			node.AcceptVisitor(this);
		}
	}

	protected override void VisitNode(Node node)
	{
	}

	protected override void VisitStructure(Structure structure)
	{
		foreach (Diagram diagram in structure.Diagrams)
		{
			diagram.AcceptVisitor(this);
		}
	}
}
