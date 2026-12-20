using System.Collections.Generic;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

public class ForLoopWireNTransform : IDFIRTransform
{
	public const string TokenName = "DFIRTransformForLoopWireN";

	internal SparseAttributeToken<bool> ModifiedNodesAttributeToken { get; set; }

	internal SparseAttributeToken<bool> LoopMaxWiredForLoopsAttributeToken { get; set; }

	private Terminal CalculateActualN(ForLoop forLoop)
	{
		Terminal terminal = Terminal.GetImmediateSourceTerminal(forLoop.LoopMax.GetOuterTerminal(0));
		foreach (Tunnel tunnel in forLoop.Tunnels)
		{
			if (BorderNode.IsInput(tunnel) && tunnel.IsAutoIndexed)
			{
				Terminal immediateSourceTerminal = Terminal.GetImmediateSourceTerminal(tunnel.GetOuterTerminal(0));
				ArraySizePrimitive arraySizePrimitive = ArraySizePrimitive.Create(forLoop.ParentDiagram);
				immediateSourceTerminal.WireTo(arraySizePrimitive.ArrayTerminal);
				Terminal terminal2 = arraySizePrimitive.SizeTerminal;
				MarkNodesAsModified(arraySizePrimitive, arraySizePrimitive.ArrayTerminal.ConnectedTerminal.ParentNode);
				int arrayRank = immediateSourceTerminal.DataType.GetArrayRank();
				if (arrayRank > 1)
				{
					ArrayIndexNode arrayIndexNode = ArrayIndexNode.Create(forLoop.ParentDiagram, arrayRank, 1);
					terminal2.WireTo(arrayIndexNode.ArrayInTerminal);
					Constant constant = Constant.Create(forLoop.ParentDiagram, 0);
					constant.OutputTerminal.WireTo(arrayIndexNode.GetIndexTerminal(0, 0));
					terminal2 = arrayIndexNode.GetElementTerminal(0);
					MarkNodesAsModified(arrayIndexNode, constant, arrayIndexNode.ArrayInTerminal.ConnectedTerminal.ParentNode, constant.OutputTerminal.ConnectedTerminal.ParentNode);
				}
				if (terminal == null)
				{
					terminal = terminal2;
					continue;
				}
				MaxAndMinPrimitive maxAndMinPrimitive = MaxAndMinPrimitive.Create(forLoop.ParentDiagram);
				terminal2.WireTo(maxAndMinPrimitive.XTerminal);
				terminal.WireTo(maxAndMinPrimitive.YTerminal);
				terminal = maxAndMinPrimitive.MinTerminal;
				MarkNodesAsModified(maxAndMinPrimitive, maxAndMinPrimitive.XTerminal.ConnectedTerminal.ParentNode, maxAndMinPrimitive.YTerminal.ConnectedTerminal.ParentNode);
			}
		}
		return terminal;
	}

	public void Execute(VirtualInstrument dfirVI)
	{
		dfirVI.VerifyArgumentIsNotNull("dfirVI");
		ModifiedNodesAttributeToken = dfirVI.GetOrCreateNamedSparseAttributeToken<bool>("DFIRTransformSemanticAnalysisNodeMarkingToken");
		LoopMaxWiredForLoopsAttributeToken = dfirVI.GetOrCreateNamedSparseAttributeToken<bool>("DFIRTransformForLoopWireN");
		RewireLoopMaxForAllForLoops(dfirVI);
	}

	private void FindAllForLoopsToBeRewired(Structure parentStructure, List<ForLoop> forLoopsToBeRewired)
	{
		foreach (Diagram diagram in parentStructure.Diagrams)
		{
			foreach (Structure item2 in diagram.Nodes.OfType<Structure>())
			{
				FindAllForLoopsToBeRewired(item2, forLoopsToBeRewired);
				if (item2 is ForLoop item)
				{
					forLoopsToBeRewired.Add(item);
				}
			}
		}
	}

	private bool IsLoopMaxAlreadyRewired(ForLoop forLoop)
	{
		if (forLoop.HasAttribute(LoopMaxWiredForLoopsAttributeToken))
		{
			return forLoop.GetAttribute(LoopMaxWiredForLoopsAttributeToken);
		}
		return false;
	}

	private void MarkNodesAsModified(params Node[] nodesToBeMarked)
	{
		if (ModifiedNodesAttributeToken != null)
		{
			foreach (Node node in nodesToBeMarked)
			{
				node.SetAttribute(ModifiedNodesAttributeToken, value: true);
			}
		}
	}

	private void RewireLoopMax(ForLoop forLoop)
	{
		if (!IsLoopMaxAlreadyRewired(forLoop))
		{
			Terminal terminal = CalculateActualN(forLoop);
			terminal.WireTo(forLoop.LoopMax.GetOuterTerminal(0));
			MarkNodesAsModified(forLoop.ParentDiagram, forLoop.LoopMax, forLoop.LoopMax.GetOuterTerminal(0).ConnectedTerminal.ParentNode);
			forLoop.SetAttribute(LoopMaxWiredForLoopsAttributeToken, value: true);
		}
	}

	private void RewireLoopMaxForAllForLoops(Structure structure)
	{
		List<ForLoop> list = new List<ForLoop>();
		FindAllForLoopsToBeRewired(structure, list);
		foreach (ForLoop item in list)
		{
			RewireLoopMax(item);
		}
	}
}
