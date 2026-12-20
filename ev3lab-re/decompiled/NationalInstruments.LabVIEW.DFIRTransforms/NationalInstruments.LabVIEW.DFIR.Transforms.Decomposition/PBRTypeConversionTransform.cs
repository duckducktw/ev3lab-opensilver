using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "PBR", Justification = "TODO")]
public class PBRTypeConversionTransform : IDFIRTransform
{
	private SparseAttributeToken<bool> ModifiedNodesAttributeToken { get; set; }

	public void Execute(VirtualInstrument dfirVI)
	{
		dfirVI.VerifyArgumentIsNotNull("dfirvi");
		if (dfirVI.HasNamedBaseAttributeToken("DFIRTransformSemanticAnalysisNodeMarkingToken"))
		{
			ModifiedNodesAttributeToken = dfirVI.GetNamedSparseAttributeToken<bool>("DFIRTransformSemanticAnalysisNodeMarkingToken");
		}
		else
		{
			ModifiedNodesAttributeToken = null;
		}
		ExplicitConvertDataTypes(dfirVI);
	}

	private void ExplicitConvertDataTypes(Structure structure)
	{
		foreach (Diagram diagram in structure.Diagrams)
		{
			ExplicitConvertDataTypes(diagram);
		}
	}

	private void ExplicitConvertDataTypes(Diagram diagram)
	{
		List<Wire> list = diagram.Nodes.OfType<Wire>().ToList();
		List<Structure> list2 = diagram.Nodes.OfType<Structure>().ToList();
		foreach (Wire item in list)
		{
			ConvertIfNeeded(item);
		}
		foreach (Structure item2 in list2)
		{
			ExplicitConvertDataTypes(item2);
		}
	}

	private void ConvertIfNeeded(Wire wire)
	{
		Terminal sourceTerminal = wire.SourceTerminal;
		_ = sourceTerminal.ConnectedTerminal;
		foreach (Terminal terminal in wire.Terminals)
		{
			if (terminal == sourceTerminal || terminal.ConnectedTerminal.DataType == terminal.DataType)
			{
				continue;
			}
			Primitive primitive = null;
			Terminal connectedTerminal = terminal.ConnectedTerminal;
			switch (terminal.ConnectedTerminal.DataType.TypeCode)
			{
			case TypeCode.SByte:
				if (terminal.DataType.TypeCode != TypeCode.Byte)
				{
					primitive = ToSigned8BitIntegerPrimitive.Create(wire.ParentDiagram);
				}
				break;
			case TypeCode.Byte:
				if (terminal.DataType.TypeCode != TypeCode.SByte)
				{
					primitive = ToUnsigned8BitIntegerPrimitive.Create(wire.ParentDiagram);
				}
				break;
			case TypeCode.Int16:
				if (terminal.DataType.TypeCode != TypeCode.UInt16)
				{
					primitive = ToSigned16BitIntegerPrimitive.Create(wire.ParentDiagram);
				}
				break;
			case TypeCode.UInt16:
				if (terminal.DataType.TypeCode != TypeCode.Int16)
				{
					primitive = ToUnsigned16BitIntegerPrimitive.Create(wire.ParentDiagram);
				}
				break;
			case TypeCode.Int32:
				if (terminal.DataType.TypeCode != TypeCode.UInt32)
				{
					primitive = ToSigned32BitIntegerPrimitive.Create(wire.ParentDiagram);
				}
				break;
			case TypeCode.UInt32:
				if (terminal.DataType.TypeCode != TypeCode.Int32)
				{
					primitive = ToUnsigned32BitIntegerPrimitive.Create(wire.ParentDiagram);
				}
				break;
			case TypeCode.Single:
				primitive = ToSinglePrecisionFloatPrimitive.Create(wire.ParentDiagram);
				break;
			case TypeCode.Double:
				primitive = ToDoublePrecisionFloatPrimitive.Create(wire.ParentDiagram);
				break;
			}
			if (primitive != null)
			{
				terminal.WireTo(primitive.Terminals.Single(Terminal.IsInput));
				primitive.Terminals.Single(Terminal.IsOutput).WireTo(connectedTerminal);
				primitive.SetAttribute(ModifiedNodesAttributeToken, value: true);
				terminal.ParentNode.SetAttribute(ModifiedNodesAttributeToken, value: true);
				connectedTerminal.ParentNode.SetAttribute(ModifiedNodesAttributeToken, value: true);
				connectedTerminal.ConnectedTerminal.ParentNode.SetAttribute(ModifiedNodesAttributeToken, value: true);
			}
		}
	}
}
