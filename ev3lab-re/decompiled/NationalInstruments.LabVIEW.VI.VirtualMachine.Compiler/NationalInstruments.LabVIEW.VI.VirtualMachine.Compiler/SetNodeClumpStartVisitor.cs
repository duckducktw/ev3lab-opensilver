using System.Reflection;
using NationalInstruments.LabVIEW.Compiler;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler;

public class SetNodeClumpStartVisitor : NodeVisitor, ISetNodeClumpStart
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
		bool value = true;
		if (methodCall.ResolvedOverload >= 0)
		{
			IMethodBase methodBase = methodCall.Overloads[methodCall.ResolvedOverload];
			if (!methodBase.IsVirtualInstrument)
			{
				MethodBase compiledMethod = methodBase.CompiledMethod;
				object[] customAttributes = compiledMethod.GetCustomAttributes(inherit: true);
				object[] array = customAttributes;
				foreach (object obj in array)
				{
					if (obj.GetType().FullName.EndsWith("DontSetClumpStart"))
					{
						value = false;
						break;
					}
				}
			}
		}
		methodCall.SetAttribute(_nodeShouldStartClumpAttribute, value);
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
		bool attribute = structure.GetAttribute(_nodeShouldStartClumpAttribute);
		AttributeToken<bool> orCreateNamedAttributeToken = structure.VI.GetOrCreateNamedAttributeToken<bool>("X3ScriptedSequenceFrame");
		attribute |= structure.GetAttribute(orCreateNamedAttributeToken);
		foreach (BorderNode borderNode in structure.BorderNodes)
		{
			borderNode.AcceptVisitor(this);
			if (borderNode.GetAttribute(_nodeShouldStartClumpAttribute))
			{
				attribute = true;
			}
		}
		foreach (Diagram diagram in structure.Diagrams)
		{
			diagram.AcceptVisitor(this);
			if (diagram.GetAttribute(_nodeShouldStartClumpAttribute))
			{
				attribute = true;
			}
		}
		structure.SetAttribute(_nodeShouldStartClumpAttribute, attribute);
	}
}
