using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Optimization;

public sealed class DeadCodeElimination : IDFIRTransform
{
	private Dictionary<int, bool> IsNodePotentialDeadCodeMap { get; set; }

	public DeadCodeElimination()
	{
		IsNodePotentialDeadCodeMap = new Dictionary<int, bool>();
	}

	private static void CreateNecessaryOrderConnections(Node nodeBeingDeleted, Node sinkNode)
	{
		foreach (Node orderUpstreamNode in nodeBeingDeleted.OrderUpstreamNodes)
		{
			Node.CreateOrderConnection(orderUpstreamNode, sinkNode);
		}
		foreach (Terminal item in nodeBeingDeleted.Terminals.Where(Terminal.IsConnectedInput))
		{
			Terminal immediateSourceTerminal = Terminal.GetImmediateSourceTerminal(item);
			if (immediateSourceTerminal == null)
			{
				continue;
			}
			Node node = immediateSourceTerminal.ParentNode;
			if (node is BorderNode borderNode)
			{
				if (borderNode.ParentStructure == sinkNode.ParentDiagram.ParentStructure)
				{
					continue;
				}
				node = borderNode.ParentStructure;
			}
			Node.CreateOrderConnection(node, sinkNode);
		}
	}

	private static BorderNode GetOutputPairedBorderNode(BorderNode borderNode)
	{
		borderNode.Verify(!(borderNode is RightShiftRegister), ExceptionGenerator.Argument, "borderNode");
		if (borderNode is LeftShiftRegister leftShiftRegister)
		{
			return leftShiftRegister.AssociatedRightShiftRegister;
		}
		return null;
	}

	private static bool HasAnyConnectedOutput(Node node)
	{
		return node.Terminals.Any(Terminal.IsConnectedOutput);
	}

	private static bool IsEliminatableBorderNode(BorderNode borderNode)
	{
		if (borderNode is Tunnel tunnel)
		{
			if (BorderNode.IsInput(tunnel) && tunnel.IsAutoIndexed && tunnel.ParentStructure is ForLoop)
			{
				return false;
			}
			return IsEliminatableNode(borderNode);
		}
		if (borderNode is LeftShiftRegister || borderNode is RightShiftRegister)
		{
			return IsEliminatableNode(borderNode);
		}
		return false;
	}

	private static bool IsEliminatableNode(Node node)
	{
		if (!node.CausesRuntimeSideEffects)
		{
			return !node.CausesVIInvariantSideEffects;
		}
		return false;
	}

	public bool EliminateDeadCode(Structure structure)
	{
		IsNodePotentialDeadCodeMap.Clear();
		return EliminateDeadCode(structure, isFirstTraversal: true);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private bool EliminateDeadCode(Structure structure, bool isFirstTraversal)
	{
		bool flag = false;
		bool flag2 = isFirstTraversal;
		bool flag3 = false;
		for (int num = structure.BorderNodes.Count - 1; num >= 0; num--)
		{
			BorderNode borderNode = structure.BorderNodes[num];
			if (BorderNode.IsOutput(borderNode))
			{
				if (!IsNodePotentialDeadCodeMap.TryGetValue(borderNode.UniqueId, out var value))
				{
					value = IsEliminatableBorderNode(borderNode);
					IsNodePotentialDeadCodeMap.Add(borderNode.UniqueId, value);
				}
				if (value)
				{
					if (!HasAnyConnectedOutput(borderNode))
					{
						flag2 = true;
						if (borderNode is Tunnel tunnel)
						{
							EliminateTunnel(tunnel);
							flag = true;
						}
					}
					else if (ConnectedToPotentialDeadOutputNodesOnly(borderNode))
					{
						flag3 = true;
					}
					else
					{
						IsNodePotentialDeadCodeMap[borderNode.UniqueId] = false;
						flag2 = true;
					}
				}
			}
		}
		if (!flag2)
		{
			return flag;
		}
		bool isFirstTraversal2 = isFirstTraversal;
		do
		{
			flag2 = false;
			List<Node> list = new List<Node>(0);
			foreach (Diagram diagram in structure.Diagrams)
			{
				list.AddRange(diagram.Nodes.Where((Node node2) => !(node2 is Wire)));
			}
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				Node node = list[num2];
				if (!IsNodePotentialDeadCodeMap.TryGetValue(node.UniqueId, out var value2))
				{
					value2 = IsEliminatableNode(node);
					IsNodePotentialDeadCodeMap.Add(node.UniqueId, value2);
				}
				if (value2)
				{
					if (!HasAnyConnectedOutput(node))
					{
						EliminateNode(node);
						flag = true;
						continue;
					}
					if (!ConnectedToPotentialDeadOutputNodesOnly(node))
					{
						IsNodePotentialDeadCodeMap[node.UniqueId] = false;
					}
				}
				if (node is Structure structure2)
				{
					flag = EliminateDeadCode(structure2, isFirstTraversal2) || flag;
				}
			}
			isFirstTraversal2 = false;
			List<BorderNode> list2 = new List<BorderNode>(0);
			for (int num3 = structure.BorderNodes.Count - 1; num3 >= 0; num3--)
			{
				BorderNode borderNode2 = structure.BorderNodes[num3];
				if (BorderNode.IsInput(borderNode2))
				{
					if (!IsNodePotentialDeadCodeMap.TryGetValue(borderNode2.UniqueId, out var value3))
					{
						value3 = IsEliminatableBorderNode(borderNode2);
						IsNodePotentialDeadCodeMap.Add(borderNode2.UniqueId, value3);
					}
					if (borderNode2 is Tunnel tunnel2)
					{
						if (value3)
						{
							if (!HasAnyConnectedOutput(borderNode2))
							{
								EliminateTunnel(tunnel2);
								flag = true;
							}
							else if (!ConnectedToPotentialDeadOutputNodesOnly(borderNode2))
							{
								IsNodePotentialDeadCodeMap[borderNode2.UniqueId] = false;
							}
						}
					}
					else
					{
						BorderNode outputPairedBorderNode = GetOutputPairedBorderNode(borderNode2);
						if (outputPairedBorderNode != null)
						{
							if (value3)
							{
								value3 = ConnectedToPotentialDeadOutputNodesOnly(borderNode2);
								IsNodePotentialDeadCodeMap[borderNode2.UniqueId] = value3;
							}
							if (value3)
							{
								if (IsNodePotentialDeadCodeMap[outputPairedBorderNode.UniqueId])
								{
									if (!flag3)
									{
										list2.Add(borderNode2);
									}
								}
								else
								{
									IsNodePotentialDeadCodeMap[borderNode2.UniqueId] = false;
								}
							}
							else if (IsNodePotentialDeadCodeMap[outputPairedBorderNode.UniqueId])
							{
								IsNodePotentialDeadCodeMap[outputPairedBorderNode.UniqueId] = false;
								flag2 = true;
							}
						}
					}
				}
			}
			if (flag2 || list2.Count <= 0)
			{
				continue;
			}
			flag2 = true;
			flag = true;
			foreach (BorderNode item in list2)
			{
				EliminatePairedBorderNodes(item);
			}
		}
		while (flag2);
		return flag;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void EliminateNode(Node nodeToBeDeleted)
	{
		foreach (Node orderDownstreamNode in nodeToBeDeleted.OrderDownstreamNodes)
		{
			CreateNecessaryOrderConnections(nodeToBeDeleted, orderDownstreamNode);
		}
		nodeToBeDeleted.UnwireAndDestroy();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void EliminatePairedBorderNodes(BorderNode leftBorderNode)
	{
		CreateNecessaryOrderConnections(leftBorderNode, leftBorderNode.ParentStructure);
		BorderNode outputPairedBorderNode = GetOutputPairedBorderNode(leftBorderNode);
		outputPairedBorderNode.UnwireAndDestroy();
		leftBorderNode.UnwireAndDestroy();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void EliminateTunnel(Tunnel tunnel)
	{
		if (BorderNode.IsInput(tunnel))
		{
			CreateNecessaryOrderConnections(tunnel, tunnel.ParentStructure);
		}
		tunnel.UnwireAndDestroy();
	}

	private bool ConnectedToPotentialDeadOutputNodesOnly(Node node)
	{
		foreach (Terminal item in node.Terminals.Where(Terminal.IsConnectedOutput))
		{
			foreach (Terminal sinkTerminal in Terminal.GetSinkTerminals(item))
			{
				if (!IsNodePotentialDeadCodeMap[sinkTerminal.ParentNode.UniqueId])
				{
					return false;
				}
			}
		}
		return true;
	}

	void IDFIRTransform.Execute(VirtualInstrument dfirVI)
	{
		EliminateDeadCode(dfirVI);
	}
}
