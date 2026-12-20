using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Optimization;

public class LoopInvariantCodeMotion : IDFIRTransform
{
	private readonly Func<IList<Node>, Node> _loopInvariantNodeSelector = (IList<Node> readyVector) =>
	{
		foreach (Node item in readyVector)
		{
			if (!item.ReliesOnRuntimeState && !item.CausesRuntimeSideEffects)
			{
				return item;
			}
		}
		return (Node)null;
	};

	internal SparseAttributeToken<bool> ModifiedNodesAttributeToken { get; set; }

	public void Execute(VirtualInstrument dfirVI)
	{
		ModifiedNodesAttributeToken = dfirVI.GetOrCreateNamedSparseAttributeToken<bool>("DFIRTransformSemanticAnalysisNodeMarkingToken");
		MoveLoopInvariantCode(dfirVI);
	}

	private void MoveLoopInvariantCode(Structure structure)
	{
		List<Structure> list = new List<Structure>();
		GetPermeableStructuresInnerToOuter(structure, list);
		foreach (Structure item in list)
		{
			MoveInvariantNodes(item);
		}
	}

	private static void GetPermeableStructuresInnerToOuter(Structure structure, List<Structure> structureList)
	{
		foreach (Diagram diagram in structure.Diagrams)
		{
			foreach (Structure item in diagram.Nodes.OfType<Structure>())
			{
				GetPermeableStructuresInnerToOuter(item, structureList);
				if (IsPermeableStructure(item))
				{
					structureList.Add(item);
				}
			}
		}
	}

	private static bool IsPermeableStructure(Structure structure)
	{
		bool result = structure is Loop;
		if (structure is ForLoop forLoop)
		{
			result = IsForLoopLoopMaxRewired(forLoop);
		}
		return result;
	}

	private void MoveInvariantNodes(Structure structure)
	{
		NodeGroup nodeGroup = new NodeGroup();
		SyntheticExecutor syntheticExecutor = new SyntheticExecutor(_loopInvariantNodeSelector);
		foreach (Tunnel tunnel in structure.Tunnels)
		{
			if (BorderNode.IsInput(tunnel) && !tunnel.IsAutoIndexed && tunnel.GetInnerTerminal(0, 0).IsConnected)
			{
				Node parentNode = tunnel.GetInnerTerminal(0, 0).ConnectedTerminal.ParentNode;
				syntheticExecutor.FireInitialNode(parentNode);
			}
		}
		if (structure is ForLoop forLoop && forLoop.LoopMax.GetInnerTerminal(0, 0).IsConnected && IsForLoopDecomposed(forLoop))
		{
			Node parentNode2 = forLoop.LoopMax.GetInnerTerminal(0, 0).ConnectedTerminal.ParentNode;
			syntheticExecutor.FireInitialNode(parentNode2);
		}
		syntheticExecutor.FireInitialNode(structure.Diagrams[0]);
		for (Node node = syntheticExecutor.FireNextNode(); node != null; node = syntheticExecutor.FireNextNode())
		{
			nodeGroup.AddNode(node);
		}
		if (ShouldMoveNodeGroup(nodeGroup))
		{
			MoveNodeGroupBeforeStructure(nodeGroup, structure);
		}
		foreach (BorderNode borderNode in structure.BorderNodes)
		{
			borderNode.SetAttribute(ModifiedNodesAttributeToken, value: true);
		}
	}

	private static bool IsForLoopLoopMaxRewired(ForLoop forLoop)
	{
		return GetSparseAttributeTokenIfPresent("DFIRTransformForLoopHandleZeroN", forLoop);
	}

	private static bool IsForLoopDecomposed(ForLoop forLoop)
	{
		return GetSparseAttributeTokenIfPresent("DFIRTransformForLoopWireN", forLoop);
	}

	private static bool GetSparseAttributeTokenIfPresent(string attributeTokenName, ForLoop forLoop)
	{
		if (forLoop.VI.HasNamedBaseAttributeToken(attributeTokenName))
		{
			SparseAttributeToken<bool> namedSparseAttributeToken = forLoop.VI.GetNamedSparseAttributeToken<bool>(attributeTokenName);
			if (forLoop.HasAttribute(namedSparseAttributeToken))
			{
				return forLoop.GetAttribute(namedSparseAttributeToken);
			}
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool ShouldMoveNodeGroup(NodeGroup group)
	{
		foreach (Node node in group.Nodes)
		{
			if (!(node is Wire) && !(node is Constant))
			{
				return true;
			}
		}
		return false;
	}

	private void MoveNodeGroupBeforeStructure(NodeGroup loopInvariantNodeGroup, Structure structure)
	{
		foreach (Terminal perimeterTerminal in loopInvariantNodeGroup.PerimeterTerminals)
		{
			perimeterTerminal.ParentNode.SetAttribute(ModifiedNodesAttributeToken, value: true);
			if (perimeterTerminal.IsConnected)
			{
				perimeterTerminal.ConnectedTerminal.ParentNode.SetAttribute(ModifiedNodesAttributeToken, value: true);
			}
		}
		foreach (Diagram diagram in structure.Diagrams)
		{
			diagram.SetAttribute(ModifiedNodesAttributeToken, value: true);
		}
		structure.ParentDiagram.SetAttribute(ModifiedNodesAttributeToken, value: true);
		Diagram parentDiagram = structure.ParentDiagram;
		HashSet<OrderConnection> orderConnectionMap = new HashSet<OrderConnection>();
		Dictionary<Terminal, Terminal> dictionary = new Dictionary<Terminal, Terminal>();
		parentDiagram.DisconnectAndMove(loopInvariantNodeGroup, dictionary, orderConnectionMap);
		foreach (KeyValuePair<Terminal, Terminal> item in dictionary)
		{
			Terminal otherTerminal = (Terminal.IsInput(item.Key) ? item.Key : item.Value);
			Terminal terminal = (Terminal.IsInput(item.Key) ? item.Value : item.Key);
			Wire wire = (Wire)terminal.ParentNode;
			if (loopInvariantNodeGroup.Contains(wire))
			{
				terminal.WireTo(otherTerminal);
				continue;
			}
			Terminal terminal2 = wire.Terminals.First(Terminal.IsInput);
			Terminal terminal3 = null;
			terminal3 = ((!(terminal2.ConnectedTerminal.ParentNode is LoopMax loopMax)) ? Terminal.GetUltimateSourceTerminal(terminal2.ConnectedTerminal) : Terminal.GetImmediateSourceTerminal(loopMax.GetOuterTerminal(0)));
			terminal3.WireTo(otherTerminal);
			wire.DestroyOutput(terminal);
			if (wire.Terminals.Count == 1)
			{
				terminal2.Disconnect();
				wire.Destroy();
			}
		}
	}
}
