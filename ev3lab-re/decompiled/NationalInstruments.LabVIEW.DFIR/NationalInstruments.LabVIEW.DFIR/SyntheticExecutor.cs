using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public class SyntheticExecutor
{
	private List<Node> _readyNodeList = new List<Node>();

	private Dictionary<Node, int> _fireCountMap = new Dictionary<Node, int>();

	private readonly Func<IList<Node>, Node> _nodeSelector = (IList<Node> nodeList) => nodeList[nodeList.Count - 1];

	public SyntheticExecutor()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public SyntheticExecutor(Func<IList<Node>, Node> nodeSelector)
	{
		nodeSelector.VerifyArgumentIsNotNull("nodeSelector");
		_nodeSelector = nodeSelector;
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "TODO")]
	public void FireInitialNode(Node initialNode)
	{
		initialNode.VerifyArgumentIsNotNull("initialNode");
		FireNode(initialNode);
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "TODO")]
	public Node FireNextNode()
	{
		Node node = null;
		if (_readyNodeList.Count != 0)
		{
			node = _nodeSelector(_readyNodeList);
			if (node != null)
			{
				_readyNodeList.Remove(node);
				FireNode(node);
			}
		}
		return node;
	}

	private void FireNode(Node node)
	{
		if (node is Diagram diagram)
		{
			{
				foreach (Node node3 in diagram.Nodes)
				{
					if (Enumerable.Count(node3.Terminals, Terminal.IsConnectedInput) == 0 && node3.OrderUpstreamNodes.Count == 0)
					{
						_readyNodeList.Add(node3);
					}
				}
				return;
			}
		}
		foreach (Terminal item in node.Terminals.Where(Terminal.IsConnectedOutput))
		{
			Terminal connectedTerminal = item.ConnectedTerminal;
			Node node2 = connectedTerminal.ParentNode;
			if (node2 is BorderNode borderNode)
			{
				node2 = borderNode.GetAssociatedStructureOrDiagram(connectedTerminal);
			}
			if (!(node2 is Diagram) && SetOrDecrementFireCount(node2))
			{
				_readyNodeList.Add(node2);
			}
		}
		foreach (Node orderDownstreamNode in node.OrderDownstreamNodes)
		{
			if (SetOrDecrementFireCount(orderDownstreamNode))
			{
				_readyNodeList.Add(orderDownstreamNode);
			}
		}
	}

	private bool SetOrDecrementFireCount(Node node)
	{
		int value = 0;
		if (_fireCountMap.TryGetValue(node, out value))
		{
			value = (_fireCountMap[node] = value - 1);
		}
		else
		{
			value = Enumerable.Count(node.Terminals, Terminal.IsConnectedInput) + node.OrderUpstreamNodes.Count - 1;
			if (value == 0)
			{
				return true;
			}
			_fireCountMap.Add(node, value);
		}
		return value == 0;
	}
}
