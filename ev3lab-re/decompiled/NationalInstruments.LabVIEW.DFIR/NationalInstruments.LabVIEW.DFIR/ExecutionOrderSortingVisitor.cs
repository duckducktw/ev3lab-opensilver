using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public class ExecutionOrderSortingVisitor : NodeVisitor
{
	private class SyntheticRunQueue
	{
		private int DiagramNodeListCount { get; set; }

		private List<Node> RunList { get; set; }

		private List<Node> ExecutedNodes { get; set; }

		public ExecutionOrderSortingVisitor Sorter { get; private set; }

		public SyntheticRunQueue(ExecutionOrderSortingVisitor sorter, int diagramNodeListSize)
		{
			RunList = new List<Node>(diagramNodeListSize);
			ExecutedNodes = new List<Node>(diagramNodeListSize);
			Sorter = sorter;
			DiagramNodeListCount = diagramNodeListSize;
		}

		public void CopyIntoDiagramNodeList(Diagram diagram)
		{
			diagram.ReorderNodes(ExecutedNodes);
		}

		public Node Dequeue()
		{
			if (!IsEmpty())
			{
				int index = Sorter.RunQueueNodeSelector.Select(RunList);
				Node node = RunList[index];
				int index2 = RunList.Count - 1;
				RunList[index] = RunList[index2];
				RunList.RemoveAt(index2);
				ExecutedNodes.Add(node);
				return node;
			}
			return null;
		}

		public void Enqueue(Node node)
		{
			if (!Sorter.GetVisited(node))
			{
				RunList.Add(node);
				Sorter.SetVisited(node);
			}
		}

		public bool IsFinished()
		{
			return ExecutedNodes.Count >= DiagramNodeListCount;
		}

		public bool IsEmpty()
		{
			return RunList.Count == 0;
		}
	}

	private INodeSelector _runQueueNodeSelector;

	public INodeSelector RunQueueNodeSelector
	{
		get
		{
			return _runQueueNodeSelector;
		}
		set
		{
			value.VerifyArgumentIsNotNull("value");
			_runQueueNodeSelector = value;
		}
	}

	public INodeSelector CycleBreakingNodeSelector { get; set; }

	public VirtualInstrument VI { get; private set; }

	private bool TraverseIntoStructures { get; set; }

	private AttributeToken<uint> FireCountToken { get; set; }

	private AttributeToken<bool> VisitedToken { get; set; }

	public ExecutionOrderSortingVisitor(VirtualInstrument vi)
	{
		VI = vi;
		VisitedToken = vi.CreateAttributeToken<bool>();
		FireCountToken = vi.CreateAttributeToken<uint>();
		RunQueueNodeSelector = new DefaultNodeSelector();
		TraverseIntoStructures = true;
		CycleBreakingNodeSelector = null;
	}

	public void SortVI()
	{
		TraverseIntoStructures = true;
		VisitStructure(VI);
	}

	[SuppressMessage("Microsoft.Design", "CA1011", Justification = "I'll leave it as an exercise to the reader as to why SortDiagram takes a Diagram.")]
	public void SortDiagram(Diagram diagram)
	{
		TraverseIntoStructures = false;
		diagram.AcceptVisitor(this);
	}

	private uint GetFireCount(Node node)
	{
		return node.GetAttribute(FireCountToken);
	}

	private bool GetVisited(Node node)
	{
		return node.GetAttribute(VisitedToken);
	}

	private void DecrementNodeFireCount(Node node, SyntheticRunQueue runQueue)
	{
		uint fireCount = GetFireCount(node);
		if (fireCount != 0)
		{
			fireCount--;
			SetFireCount(node, fireCount);
			if (fireCount == 0)
			{
				runQueue.Enqueue(node);
			}
		}
	}

	private void PropagateOutput(Terminal terminal, SyntheticRunQueue runQueue)
	{
		if (terminal.IsConnected)
		{
			Node parentNode = terminal.ConnectedTerminal.ParentNode;
			if (parentNode is BorderNode)
			{
				parentNode = parentNode.ParentNode;
			}
			DecrementNodeFireCount(parentNode, runQueue);
		}
	}

	private void PropagateOutputs(Node node, SyntheticRunQueue runQueue)
	{
		foreach (Terminal terminal in node.Terminals)
		{
			if (!Terminal.IsInput(terminal))
			{
				PropagateOutput(terminal, runQueue);
			}
		}
		foreach (Node orderDownstreamNode in node.OrderDownstreamNodes)
		{
			DecrementNodeFireCount(orderDownstreamNode, runQueue);
		}
	}

	private void PropagateOutputs(Diagram diagram, SyntheticRunQueue runQueue)
	{
		foreach (Terminal terminal in diagram.Terminals)
		{
			if (Terminal.IsOutput(terminal))
			{
				PropagateOutput(terminal, runQueue);
			}
		}
	}

	private void SetFireCount(Node node, uint newFireCount)
	{
		node.SetAttribute(FireCountToken, newFireCount);
	}

	private void SetVisited(Node node)
	{
		node.SetAttribute(VisitedToken, value: true);
	}

	protected override void VisitDiagram(Diagram diagram)
	{
		foreach (Node node4 in diagram.Nodes)
		{
			node4.AcceptVisitor(this);
		}
		SyntheticRunQueue syntheticRunQueue = new SyntheticRunQueue(this, diagram.Nodes.Count);
		foreach (Node node5 in diagram.Nodes)
		{
			if (GetFireCount(node5) == 0)
			{
				syntheticRunQueue.Enqueue(node5);
			}
		}
		PropagateOutputs(diagram, syntheticRunQueue);
		while (true)
		{
			if (!syntheticRunQueue.IsEmpty())
			{
				Node node = syntheticRunQueue.Dequeue();
				PropagateOutputs(node, syntheticRunQueue);
				continue;
			}
			if (syntheticRunQueue.IsFinished())
			{
				break;
			}
			if (CycleBreakingNodeSelector != null)
			{
				List<Node> list = new List<Node>(diagram.Nodes.Where((Node node4) => !GetVisited(node4)));
				syntheticRunQueue.Enqueue(list[CycleBreakingNodeSelector.Select(list)]);
				continue;
			}
			Node node2 = diagram.Nodes.Where((Node node4) => node4 is Wire && !GetVisited(node4)).FirstOrDefault();
			if (node2 != null)
			{
				syntheticRunQueue.Enqueue(node2);
				continue;
			}
			Node node3 = diagram.Nodes.Where((Node node4) => !GetVisited(node4)).First();
			syntheticRunQueue.Enqueue(node3);
		}
		syntheticRunQueue.CopyIntoDiagramNodeList(diagram);
	}

	protected override void VisitNode(Node node)
	{
		uint num = 0u;
		foreach (Terminal terminal in node.Terminals)
		{
			if (terminal.IsConnected && Terminal.IsInput(terminal))
			{
				num++;
			}
		}
		num += (uint)node.OrderUpstreamNodes.Count;
		SetFireCount(node, num);
	}

	protected override void VisitStructure(Structure structure)
	{
		if (TraverseIntoStructures)
		{
			foreach (Diagram diagram in structure.Diagrams)
			{
				diagram.AcceptVisitor(this);
			}
		}
		uint num = 0u;
		foreach (Terminal terminal in structure.Terminals)
		{
			if (terminal.IsConnected && !Terminal.IsOutput(terminal))
			{
				num++;
			}
		}
		num += (uint)structure.OrderUpstreamNodes.Count;
		SetFireCount(structure, num);
	}

	protected override void VisitVirtualInstrument(VirtualInstrument virtualInstrument)
	{
		SortVI();
	}

	protected override void VisitWire(Wire wire)
	{
		uint num = 0u;
		if (wire.Terminals.Count > 0 && Terminal.IsInput(wire.Terminals[0]))
		{
			foreach (Terminal terminal in wire.Terminals)
			{
				if (Terminal.IsInput(terminal))
				{
					num++;
				}
			}
		}
		num += (uint)wire.OrderUpstreamNodes.Count;
		SetFireCount(wire, num);
	}
}
