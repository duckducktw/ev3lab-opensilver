using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

public class ForLoopHandleZeroNTransform : IDFIRTransform
{
	public const string TokenName = "DFIRTransformForLoopHandleZeroN";

	internal SparseAttributeToken<bool> ModifiedNodesAttributeToken { get; set; }

	internal SparseAttributeToken<bool> ZeroNHandledForLoopsAttributeToken { get; set; }

	public void Execute(VirtualInstrument dfirVI)
	{
		dfirVI.VerifyArgumentIsNotNull("dfirVI");
		ModifiedNodesAttributeToken = dfirVI.GetOrCreateNamedSparseAttributeToken<bool>("DFIRTransformSemanticAnalysisNodeMarkingToken");
		ZeroNHandledForLoopsAttributeToken = dfirVI.GetOrCreateNamedSparseAttributeToken<bool>("DFIRTransformForLoopHandleZeroN");
		HandleZeroNForAllForLoops(dfirVI);
	}

	private void FindAllForLoopsToBeWrapped(Structure parentStructure, List<ForLoop> forLoopsToBeWrapped)
	{
		foreach (Diagram diagram in parentStructure.Diagrams)
		{
			foreach (Structure item in diagram.Nodes.OfType<Structure>())
			{
				FindAllForLoopsToBeWrapped(item, forLoopsToBeWrapped);
				if (item is ForLoop forLoop && IsWrappingInCaseStructureNeeded(forLoop))
				{
					forLoopsToBeWrapped.Add(forLoop);
				}
			}
		}
	}

	private void HandleZeroN(ForLoop forLoop)
	{
		forLoop.VerifyArgumentIsNotNull("forloop");
		if (IsForLoopAlreadyDecomposed(forLoop))
		{
			return;
		}
		Diagram parentDiagram = forLoop.ParentDiagram;
		MarkNodesAsModified(parentDiagram);
		CaseStructure caseStructure = CaseStructure.Create(parentDiagram);
		caseStructure.CreateDiagram();
		Diagram diagram = caseStructure.Diagrams[0];
		Diagram diagram2 = caseStructure.Diagrams[1];
		caseStructure.Selector.DefaultDiagramIndex = 0;
		caseStructure.Selector.CreateRange(1, DataRange.CreateNegativelyUnboundedRange(0));
		MarkNodesAsModified(caseStructure, diagram, diagram2, caseStructure.Selector);
		Terminal immediateSourceTerminal = Terminal.GetImmediateSourceTerminal(forLoop.LoopMax.GetOuterTerminal(0));
		Terminal outerTerminal = caseStructure.Selector.GetOuterTerminal(0);
		immediateSourceTerminal.WireTo(outerTerminal);
		MarkNodesAsModified(forLoop.LoopMax, forLoop.LoopMax.GetOuterTerminal(0).ConnectedTerminal.ParentNode);
		Dictionary<Terminal, Tunnel> dictionary = new Dictionary<Terminal, Tunnel>();
		foreach (Terminal terminal in forLoop.Terminals)
		{
			if (terminal.IsConnected)
			{
				Tunnel tunnel = caseStructure.CreateTunnel(terminal.Direction, TunnelIndexingMode.NonIndexing, terminal.DataType, terminal.DataType);
				MarkNodesAsModified(tunnel);
				dictionary.Add(terminal, tunnel);
			}
		}
		foreach (KeyValuePair<Terminal, Tunnel> item in dictionary)
		{
			item.Key.ConnectedTerminal.ConnectTo(item.Value.GetOuterTerminal(0));
		}
		foreach (Node item2 in forLoop.OrderDownstreamNodes.ToList())
		{
			Node.DestroyOrderConnection(forLoop, item2);
			Node.CreateOrderConnection(caseStructure, item2);
		}
		foreach (Node item3 in forLoop.OrderUpstreamNodes.ToList())
		{
			Node.DestroyOrderConnection(item3, forLoop);
			Node.CreateOrderConnection(item3, caseStructure);
		}
		caseStructure.Diagrams[0].DisconnectAndMove(forLoop);
		foreach (KeyValuePair<Terminal, Tunnel> item4 in dictionary)
		{
			item4.Key.WireTo(item4.Value.GetInnerTerminal(0, 0));
		}
		foreach (BorderNode borderNode in forLoop.BorderNodes)
		{
			if (borderNode is Tunnel tunnel2 && BorderNode.IsOutput(tunnel2) && tunnel2.GetOuterTerminal(0).IsConnected)
			{
				IDataType dataType = tunnel2.GetOuterTerminal(0).DataType;
				Constant constant = Constant.Create(caseStructure.Diagrams[1], dataType.CreateDefaultValue(), dataType);
				Tunnel tunnel3 = dictionary[tunnel2.GetOuterTerminal(0)];
				constant.OutputTerminal.WireTo(tunnel3.GetInnerTerminal(1, 0));
			}
			else if (borderNode is RightShiftRegister rightShiftRegister && rightShiftRegister.GetOuterTerminal(0).IsConnected)
			{
				Terminal immediateSourceTerminal2 = Terminal.GetImmediateSourceTerminal(rightShiftRegister.AssociatedLeftShiftRegister.GetOuterTerminal(0));
				if (immediateSourceTerminal2 != null)
				{
					Tunnel tunnel4 = immediateSourceTerminal2.ParentNode as Tunnel;
					Tunnel tunnel5 = dictionary[rightShiftRegister.GetOuterTerminal(0)];
					tunnel4.GetInnerTerminal(1, 0).WireTo(tunnel5.GetInnerTerminal(1, 0));
				}
			}
		}
		forLoop.SetAttribute(ZeroNHandledForLoopsAttributeToken, value: true);
	}

	private void HandleZeroNForAllForLoops(Structure structure)
	{
		List<ForLoop> list = new List<ForLoop>();
		FindAllForLoopsToBeWrapped(structure, list);
		foreach (ForLoop item in list)
		{
			HandleZeroN(item);
		}
	}

	private bool IsForLoopAlreadyDecomposed(ForLoop forLoop)
	{
		if (forLoop.HasAttribute(ZeroNHandledForLoopsAttributeToken))
		{
			return forLoop.GetAttribute(ZeroNHandledForLoopsAttributeToken);
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool IsWrappingInCaseStructureNeeded(ForLoop forLoop)
	{
		if (forLoop.LeftShiftRegisters.Any((LeftShiftRegister lsr) => !lsr.GetOuterTerminal(0).IsConnected))
		{
			return false;
		}
		return true;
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
}
