using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class SetNodeClumpStartVisitor : NodeVisitor, ISetNodeClumpStart
{
	private AttributeToken<bool> _nodeShouldStartClumpAttribute;

	public AttributeToken<bool> SetNodeClumpStartAttributes(VirtualInstrument vi)
	{
		vi.VerifyArgumentIsNotNull("vi");
		_nodeShouldStartClumpAttribute = vi.CreateAttributeToken<bool>();
		vi.AcceptVisitor(this);
		return _nodeShouldStartClumpAttribute;
	}

	protected override void VisitDiagram(Diagram diagram)
	{
		diagram.VerifyArgumentIsNotNull("diagram");
		base.VisitDiagram(diagram);
		bool value = diagram.GetAttribute(_nodeShouldStartClumpAttribute);
		foreach (Node node in diagram.Nodes)
		{
			node.AcceptVisitor(this);
			if (node.GetAttribute(_nodeShouldStartClumpAttribute))
			{
				value = true;
			}
		}
		diagram.SetAttribute(_nodeShouldStartClumpAttribute, value);
	}

	protected override void VisitLoop(Loop loop)
	{
		loop.VerifyArgumentIsNotNull("loop");
		base.VisitLoop(loop);
		loop.SetAttribute(_nodeShouldStartClumpAttribute, value: true);
	}

	protected override void VisitMethodCall(MethodCall methodCall)
	{
		methodCall.VerifyArgumentIsNotNull("methodCall");
		methodCall.SetAttribute(_nodeShouldStartClumpAttribute, value: true);
	}

	protected override void VisitNode(Node node)
	{
		node.VerifyArgumentIsNotNull("node");
		node.SetAttribute(_nodeShouldStartClumpAttribute, node.IsYielding);
	}

	protected override void VisitStructure(Structure structure)
	{
		structure.VerifyArgumentIsNotNull("structure");
		base.VisitStructure(structure);
		bool value = structure.GetAttribute(_nodeShouldStartClumpAttribute);
		foreach (BorderNode borderNode in structure.BorderNodes)
		{
			borderNode.AcceptVisitor(this);
			if (borderNode.GetAttribute(_nodeShouldStartClumpAttribute))
			{
				value = true;
			}
		}
		foreach (Diagram diagram in structure.Diagrams)
		{
			diagram.AcceptVisitor(this);
			if (diagram.GetAttribute(_nodeShouldStartClumpAttribute))
			{
				value = true;
			}
		}
		structure.SetAttribute(_nodeShouldStartClumpAttribute, value);
	}
}
