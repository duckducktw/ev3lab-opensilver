using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class Diagram : Node
{
	internal class NodeCounter : NodeVisitor
	{
		protected override void VisitNode(Node node)
		{
		}

		protected override void VisitStructure(Structure structure)
		{
			base.VisitStructure(structure);
			foreach (Diagram diagram in structure.Diagrams)
			{
				diagram.AcceptVisitor(this);
			}
			foreach (BorderNode borderNode in structure.BorderNodes)
			{
				borderNode.AcceptVisitor(this);
			}
		}

		protected override void VisitDiagram(Diagram diagram)
		{
			base.VisitDiagram(diagram);
			foreach (Node node in diagram.Nodes)
			{
				node.AcceptVisitor(this);
			}
		}
	}

	private List<Node> _nodes;

	public override bool CausesRuntimeSideEffects => Nodes.Any((Node innerNode) => innerNode.CausesRuntimeSideEffects);

	public override bool CausesVIInvariantSideEffects => Nodes.Any((Node innerNode) => innerNode.CausesVIInvariantSideEffects);

	public int Depth
	{
		get
		{
			int num = 0;
			Structure parentStructure = ParentStructure;
			while (parentStructure.ParentDiagram != null)
			{
				num++;
				parentStructure = parentStructure.ParentDiagram.ParentStructure;
			}
			return num;
		}
	}

	public int Index { get; private set; }

	public override bool IsYielding => false;

	public ReadOnlyCollection<Node> Nodes => _nodes.AsReadOnly();

	public Structure ParentStructure => (Structure)ParentNode;

	public override bool ReliesOnRuntimeState => Nodes.Any((Node innerNode) => innerNode.ReliesOnRuntimeState);

	public override bool ReliesOnVIInvariantState => Nodes.Any((Node innerNode) => innerNode.ReliesOnVIInvariantState);

	internal Diagram(Structure parentStructure, int index)
		: base(parentStructure)
	{
		parentStructure.VerifyArgumentIsNotNull("parentStructure");
		index.Verify(index >= 0, ExceptionGenerator.ArgumentOutOfRange, "index");
		_nodes = new List<Node>();
		Index = index;
	}

	private Diagram(Structure newParentStructure, Diagram nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentStructure, nodeToCopy, copyInfo)
	{
		_nodes = new List<Node>();
		Index = nodeToCopy.Index;
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new Diagram((Structure)newParentNode, this, copyInfo);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public IEnumerable<Node> GetAllNodes()
	{
		foreach (Node node in Nodes)
		{
			yield return node;
			if (!(node is Structure structure))
			{
				continue;
			}
			foreach (Diagram subDiagram in structure.Diagrams)
			{
				yield return subDiagram;
				foreach (Node allNode in subDiagram.GetAllNodes())
				{
					yield return allNode;
				}
			}
			foreach (BorderNode borderNode in structure.BorderNodes)
			{
				yield return borderNode;
			}
		}
	}

	public override void Destroy()
	{
		for (int num = _nodes.Count - 1; num >= 0; num--)
		{
			_nodes[num].Destroy();
		}
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitDiagram(this);
	}

	internal void AddNode(Node node)
	{
		node.VerifyArgumentIsNotNull("node");
		_nodes.Add(node);
	}

	internal void AssociateBorderNodeTerminals(BorderNode copiedBorderNode, BorderNode nodeToCopy, Diagram diagramToCopy)
	{
		for (int i = 0; i < diagramToCopy.Terminals.Count; i++)
		{
			Terminal terminal = diagramToCopy.Terminals[i];
			if (terminal.ParentNode == nodeToCopy)
			{
				Terminal terminal2 = copiedBorderNode.Terminals[terminal.Index];
				AssociateTerminal(terminal2, i);
			}
		}
	}

	internal void CopyContents(Diagram diagramToCopy, NodeCopyInfo copyInfo)
	{
		foreach (Node node in diagramToCopy.Nodes)
		{
			node.CopyNodeInto(this, copyInfo);
		}
	}

	public NodeCopyInfo CopyNode(Node nodeToCopy)
	{
		NodeCopyInfo nodeCopyInfo = new NodeCopyInfo();
		nodeToCopy.CopyNodeInto(this, nodeCopyInfo);
		return nodeCopyInfo;
	}

	public NodeCopyInfo CopyNodesFromDiagram(Diagram contentDiagram)
	{
		contentDiagram.VerifyArgumentIsNotNull("contentDiagram");
		this.Verify(contentDiagram != this, ExceptionGenerator.InvalidOperation, "Cannot copy onto the same diagram.");
		NodeCopyInfo nodeCopyInfo = new NodeCopyInfo();
		foreach (Node node in contentDiagram.Nodes)
		{
			node.CopyNodeInto(this, nodeCopyInfo);
		}
		return nodeCopyInfo;
	}

	public void DisconnectAndMove(Node node)
	{
		NodeGroup nodeGroup = new NodeGroup();
		nodeGroup.AddNode(node);
		DisconnectAndMove(nodeGroup, new Dictionary<Terminal, Terminal>(), new HashSet<OrderConnection>());
	}

	public void DisconnectAndMove(NodeGroup nodeGroup, Dictionary<Terminal, Terminal> terminalConnectionMap, HashSet<OrderConnection> orderConnectionMap)
	{
		terminalConnectionMap.VerifyArgumentIsNotNull("terminalConnectionMap");
		orderConnectionMap.VerifyArgumentIsNotNull("orderConnectionMap");
		terminalConnectionMap.Clear();
		orderConnectionMap.Clear();
		if (nodeGroup.Nodes.Count == 0)
		{
			return;
		}
		foreach (Terminal perimeterTerminal in nodeGroup.PerimeterTerminals)
		{
			if (perimeterTerminal.IsConnected)
			{
				terminalConnectionMap.Add(perimeterTerminal, perimeterTerminal.ConnectedTerminal);
				perimeterTerminal.Disconnect();
			}
		}
		foreach (OrderConnection perimeterOrderConnection in nodeGroup.PerimeterOrderConnections)
		{
			orderConnectionMap.Add(new OrderConnection(perimeterOrderConnection.UpstreamNode, perimeterOrderConnection.DownstreamNode));
			Node.DestroyOrderConnection(perimeterOrderConnection.UpstreamNode, perimeterOrderConnection.DownstreamNode);
		}
		foreach (Node node in nodeGroup.Nodes)
		{
			node.ReparentTo(this);
		}
	}

	internal void RemoveNode(Node nodeToRemove)
	{
		bool check = _nodes.Remove(nodeToRemove);
		nodeToRemove.Verify(check, ExceptionGenerator.Argument, "Node that was asked to remove is not present in the Diagram");
	}

	public void ReorderNodes(IList<Node> reorderedNodes)
	{
		reorderedNodes.VerifyArgumentIsNotNull("reorderedNodes");
		reorderedNodes.Verify(Nodes.UnorderedReferenceEquals(reorderedNodes), ExceptionGenerator.Argument, "reorderedNodes");
		_nodes = reorderedNodes.ToList();
	}
}
