using System;
using System.Collections.Generic;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

public class X3ImplicitNumberToString : IDFIRTransform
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
		foreach (Terminal terminal2 in wire.Terminals)
		{
			if (terminal2 == sourceTerminal || terminal2.ConnectedTerminal.DataType == terminal2.DataType)
			{
				continue;
			}
			Terminal terminal = terminal2;
			Terminal connectedTerminal = terminal.ConnectedTerminal;
			if (connectedTerminal.DataType.TypeCode == TypeCode.String)
			{
				if (terminal.DataType.TypeCode != TypeCode.Single)
				{
					ToSinglePrecisionFloatPrimitive toSinglePrecisionFloatPrimitive = ToSinglePrecisionFloatPrimitive.Create(wire.ParentDiagram);
					terminal.WireTo(toSinglePrecisionFloatPrimitive.NumberTerminal);
					terminal = toSinglePrecisionFloatPrimitive.SinglePrecisionFloatTerminal;
					toSinglePrecisionFloatPrimitive.SetAttribute(ModifiedNodesAttributeToken, value: true);
				}
				NumberToDecimalStringPrimitive numberToDecimalStringPrimitive = NumberToDecimalStringPrimitive.Create(wire.ParentDiagram);
				terminal.WireTo(numberToDecimalStringPrimitive.NumberTerminal);
				numberToDecimalStringPrimitive.DecimalIntegerStringTerminal.WireTo(connectedTerminal);
				Constant constant = Constant.Create(wire.ParentDiagram, -16);
				constant.OutputTerminal.WireTo(numberToDecimalStringPrimitive.WidthTerminal);
				constant.SetAttribute(ModifiedNodesAttributeToken, value: true);
				numberToDecimalStringPrimitive.SetAttribute(ModifiedNodesAttributeToken, value: true);
			}
			else if (connectedTerminal.DataType.IsArray && connectedTerminal.DataType.GetElementType() == terminal.DataType)
			{
				Constant constant2 = Constant.Create(wire.ParentDiagram, null, connectedTerminal.DataType);
				constant2.SetAttribute(ModifiedNodesAttributeToken, value: true);
				BuildArrayNode buildArrayNode = BuildArrayNode.Create(wire.ParentDiagram, 2, concatenateInputs: true);
				buildArrayNode.SetAttribute(ModifiedNodesAttributeToken, value: true);
				constant2.OutputTerminal.WireTo(buildArrayNode.GetInputTerminal(0));
				terminal.WireTo(buildArrayNode.GetInputTerminal(1));
				buildArrayNode.ArrayOutTerminal.WireTo(connectedTerminal);
			}
			wire.SetAttribute(ModifiedNodesAttributeToken, value: true);
			connectedTerminal.ParentNode.SetAttribute(ModifiedNodesAttributeToken, value: true);
			connectedTerminal.ConnectedTerminal.ParentNode.SetAttribute(ModifiedNodesAttributeToken, value: true);
		}
	}
}
