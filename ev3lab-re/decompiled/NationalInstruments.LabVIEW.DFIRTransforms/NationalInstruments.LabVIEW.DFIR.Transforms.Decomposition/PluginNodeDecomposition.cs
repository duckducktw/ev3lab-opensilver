using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

public sealed class PluginNodeDecomposition : IDFIRTransform
{
	internal SparseAttributeToken<bool> ModifiedNodesAttributeToken { get; set; }

	public void Execute(VirtualInstrument dfirVI)
	{
		if (dfirVI.HasNamedBaseAttributeToken("DFIRTransformSemanticAnalysisNodeMarkingToken"))
		{
			ModifiedNodesAttributeToken = dfirVI.GetNamedSparseAttributeToken<bool>("DFIRTransformSemanticAnalysisNodeMarkingToken");
		}
		else
		{
			ModifiedNodesAttributeToken = null;
		}
		DecomposePluginNodes(dfirVI);
	}

	private void DecomposePluginNodes(Diagram diagram)
	{
		bool flag = true;
		bool flag2 = false;
		HashSet<Node> existingNodes = new HashSet<Node>(diagram.Nodes);
		while (flag)
		{
			flag = false;
			List<PluginNode> list = diagram.Nodes.OfType<PluginNode>().ToList();
			flag2 |= list.Count > 0;
			foreach (PluginNode item in list)
			{
				flag |= !item.DecomposeImplementation.SynchronizeAtNodeBoundaries;
				DecomposePluginNode(item);
			}
		}
		if (flag2)
		{
			Queue<Node> nodesToMark = new Queue<Node>(diagram.Nodes.Where((Node n) => !existingNodes.Contains(n)));
			MarkNodeAndChildrenAsModified(nodesToMark);
		}
		List<Structure> list2 = diagram.Nodes.OfType<Structure>().ToList();
		foreach (Structure item2 in list2)
		{
			DecomposePluginNodes(item2);
		}
	}

	public static Diagram DecomposePluginNode(PluginNode pluginNode)
	{
		Diagram diagram;
		if (pluginNode.DecomposeImplementation.SynchronizeAtNodeBoundaries)
		{
			Frame frame = Frame.Create(pluginNode.ParentDiagram);
			diagram = frame.Diagram;
			PluginNodeTerminalAssociator terminalAssociator = pluginNode.GetTerminalAssociator();
			pluginNode.DecomposeImplementation.Decompose(diagram, terminalAssociator);
			Dictionary<string, Terminal> dictionary = new Dictionary<string, Terminal>();
			foreach (Terminal terminal2 in pluginNode.Terminals)
			{
				Terminal connectedTerminal = terminal2.ConnectedTerminal;
				if (connectedTerminal != null)
				{
					Tunnel tunnel = frame.CreateTunnel(terminal2.Direction, TunnelIndexingMode.NonIndexing, terminal2.DataType, terminal2.DataType);
					connectedTerminal.ConnectTo(tunnel.GetOuterTerminal(0));
					tunnel.GetInnerTerminal(0, 0);
					dictionary[pluginNode.GetTerminalNameByIndex(terminal2.Index)] = tunnel.GetInnerTerminal(0, 0);
				}
				else
				{
					dictionary[pluginNode.GetTerminalNameByIndex(terminal2.Index)] = null;
				}
			}
			foreach (string key in dictionary.Keys)
			{
				Terminal terminal = dictionary[key];
				if (terminal == null)
				{
					continue;
				}
				List<Terminal> associatedTerminalsByName = terminalAssociator.GetAssociatedTerminalsByName(key);
				foreach (Terminal item in associatedTerminalsByName)
				{
					item.WireTo(terminal);
				}
				if (Terminal.IsInput(terminal))
				{
					string associatedInputFromOutputTerminalName = terminalAssociator.GetAssociatedInputFromOutputTerminalName(key);
					if (associatedInputFromOutputTerminalName != null)
					{
						dictionary[associatedInputFromOutputTerminalName]?.WireTo(terminal);
					}
				}
			}
		}
		else
		{
			diagram = pluginNode.ParentDiagram;
			PluginNodeTerminalAssociator terminalAssociator2 = pluginNode.GetTerminalAssociator();
			pluginNode.DecomposeImplementation.Decompose(diagram, terminalAssociator2);
			Dictionary<Terminal, Terminal> dictionary2 = new Dictionary<Terminal, Terminal>();
			foreach (Terminal item2 in pluginNode.Terminals.Where(Terminal.IsConnectedInput))
			{
				string terminalNameByIndex = pluginNode.GetTerminalNameByIndex(item2.Index);
				Terminal connectedTerminal2 = item2.ConnectedTerminal;
				List<Terminal> associatedTerminalsByName2 = terminalAssociator2.GetAssociatedTerminalsByName(terminalNameByIndex);
				if (associatedTerminalsByName2.Count > 0)
				{
					connectedTerminal2.Disconnect();
					dictionary2.Add(item2, connectedTerminal2);
				}
				foreach (Terminal item3 in associatedTerminalsByName2)
				{
					connectedTerminal2.WireTo(item3);
				}
			}
			foreach (Terminal item4 in pluginNode.Terminals.Where(Terminal.IsConnectedOutput))
			{
				string terminalNameByIndex2 = pluginNode.GetTerminalNameByIndex(item4.Index);
				string associatedInputFromOutputTerminalName2 = terminalAssociator2.GetAssociatedInputFromOutputTerminalName(terminalNameByIndex2);
				Terminal value;
				if (associatedInputFromOutputTerminalName2 != null)
				{
					Terminal terminalByName = pluginNode.GetTerminalByName(associatedInputFromOutputTerminalName2);
					value = terminalByName.ConnectedTerminal;
					if (value == null)
					{
						dictionary2.TryGetValue(terminalByName, out value);
					}
					if (value == null)
					{
						IDataType dataType = BuiltinDataType.Void;
						Constant constant = Constant.Create(diagram, new object(), dataType);
						value = constant.OutputTerminal;
					}
				}
				else
				{
					value = terminalAssociator2.GetAssociatedTerminalsByName(terminalNameByIndex2).FirstOrDefault();
				}
				if (value != null)
				{
					Terminal connectedTerminal3 = item4.ConnectedTerminal;
					connectedTerminal3.Disconnect();
					value.WireTo(connectedTerminal3);
				}
			}
		}
		pluginNode.UnwireAndDestroy();
		return diagram;
	}

	private void MarkNodeAndChildrenAsModified(Queue<Node> nodesToMark)
	{
		if (ModifiedNodesAttributeToken == null)
		{
			return;
		}
		while (nodesToMark.Count > 0)
		{
			Node node = nodesToMark.Dequeue();
			node.SetAttribute(ModifiedNodesAttributeToken, value: true);
			if (node is Diagram diagram)
			{
				foreach (Node node2 in diagram.Nodes)
				{
					nodesToMark.Enqueue(node2);
				}
			}
			if (!(node is Structure structure))
			{
				continue;
			}
			foreach (Diagram diagram2 in structure.Diagrams)
			{
				nodesToMark.Enqueue(diagram2);
			}
			foreach (BorderNode borderNode in structure.BorderNodes)
			{
				nodesToMark.Enqueue(borderNode);
			}
		}
	}

	private void DecomposePluginNodes(Structure structure)
	{
		foreach (Diagram diagram in structure.Diagrams)
		{
			DecomposePluginNodes(diagram);
		}
	}
}
