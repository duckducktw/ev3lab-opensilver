using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public class NodeGroup
{
	private List<Node> _nodeList;

	private HashSet<Node> _nodeSet;

	private HashSet<OrderConnection> _orderConnectionSet;

	private HashSet<Terminal> _terminalSet;

	public ReadOnlyCollection<Node> Nodes => _nodeList.AsReadOnly();

	public HashSet<OrderConnection> PerimeterOrderConnections => new HashSet<OrderConnection>(_orderConnectionSet);

	public HashSet<Terminal> PerimeterTerminals => new HashSet<Terminal>(_terminalSet);

	public NodeGroup()
	{
		_nodeList = new List<Node>();
		_nodeSet = new HashSet<Node>();
		_terminalSet = new HashSet<Terminal>();
		_orderConnectionSet = new HashSet<OrderConnection>();
	}

	public NodeGroup(NodeGroup source)
	{
		source.VerifyArgumentIsNotNull("source");
		_nodeList = new List<Node>(source._nodeList);
		_nodeSet = new HashSet<Node>(source._nodeSet);
		_terminalSet = new HashSet<Terminal>(source._terminalSet);
		_orderConnectionSet = new HashSet<OrderConnection>(source._orderConnectionSet);
	}

	public void AddNode(Node node)
	{
		AddNode(node, append: true);
	}

	public void AddNode(Node node, bool append)
	{
		node.VerifyArgumentIsNotNull("node");
		AddNodeHelper(node);
		if (append)
		{
			_nodeList.Add(node);
		}
		else
		{
			_nodeList.Insert(0, node);
		}
	}

	public void AddNodeAfter(Node node, Node nodeToInsertAfter)
	{
		node.VerifyArgumentIsNotNull("node");
		nodeToInsertAfter.VerifyArgumentIsNotNull("nodeToInsertAfter");
		nodeToInsertAfter.Verify(_nodeSet.Contains(nodeToInsertAfter), ExceptionGenerator.Argument, "nodeToInsertAfter");
		int index = _nodeList.IndexOf(nodeToInsertAfter) + 1;
		AddNodeHelper(node);
		_nodeList.Insert(index, node);
	}

	private void AddNodeHelper(Node node)
	{
		node.Verify(!(node is BorderNode), ExceptionGenerator.Argument, "node");
		node.Verify(!_nodeSet.Contains(node), ExceptionGenerator.Argument, "node");
		_nodeSet.Add(node);
		foreach (Terminal terminal in node.Terminals)
		{
			if (!terminal.IsConnected)
			{
				_terminalSet.Add(terminal);
				continue;
			}
			Terminal connectedTerminal = terminal.ConnectedTerminal;
			if (_terminalSet.Contains(connectedTerminal))
			{
				_terminalSet.Remove(connectedTerminal);
			}
			else
			{
				_terminalSet.Add(terminal);
			}
		}
		foreach (Node orderUpstreamNode in node.OrderUpstreamNodes)
		{
			if (_nodeSet.Contains(orderUpstreamNode))
			{
				_orderConnectionSet.Remove(new OrderConnection(orderUpstreamNode, node));
			}
			else
			{
				_orderConnectionSet.Add(new OrderConnection(orderUpstreamNode, node));
			}
		}
		foreach (Node orderDownstreamNode in node.OrderDownstreamNodes)
		{
			if (_nodeSet.Contains(orderDownstreamNode))
			{
				_orderConnectionSet.Remove(new OrderConnection(node, orderDownstreamNode));
			}
			else
			{
				_orderConnectionSet.Add(new OrderConnection(node, orderDownstreamNode));
			}
		}
	}

	public void AddNodeList(IList<Node> nodeList)
	{
		AddNodeList(nodeList, append: true);
	}

	public void AddNodeList(IList<Node> nodeList, bool append)
	{
		nodeList.VerifyArgumentIsNotNull("nodeList");
		if (append)
		{
			_nodeList.AddRange(nodeList);
		}
		else
		{
			_nodeList.InsertRange(0, nodeList.Reverse());
		}
		foreach (Node node in nodeList)
		{
			AddNodeHelper(node);
		}
	}

	public void Clear()
	{
		_nodeList.Clear();
		_nodeSet.Clear();
		_orderConnectionSet.Clear();
		_terminalSet.Clear();
	}

	public bool Contains(Node node)
	{
		node.VerifyArgumentIsNotNull("node");
		return _nodeSet.Contains(node);
	}

	public bool PerimeterContains(Node upstreamNode, Node downstreamNode)
	{
		upstreamNode.VerifyArgumentIsNotNull("upstreamNode");
		downstreamNode.VerifyArgumentIsNotNull("downstreamNode");
		return PerimeterContains(new OrderConnection(upstreamNode, downstreamNode));
	}

	public bool PerimeterContains(OrderConnection orderConnection)
	{
		orderConnection.VerifyArgumentIsNotNull("orderConnection");
		return _orderConnectionSet.Contains(orderConnection);
	}

	public bool PerimeterContains(Terminal terminal)
	{
		terminal.VerifyArgumentIsNotNull("terminal");
		return _terminalSet.Contains(terminal);
	}

	public void RecalculatePerimeter()
	{
		_orderConnectionSet.Clear();
		_terminalSet.Clear();
		foreach (Node node in _nodeList)
		{
			foreach (Terminal terminal in node.Terminals)
			{
				if (!terminal.IsConnected || !_nodeSet.Contains(terminal.ConnectedTerminal.ParentNode))
				{
					_terminalSet.Add(terminal);
				}
			}
			foreach (Node orderUpstreamNode in node.OrderUpstreamNodes)
			{
				if (!_nodeSet.Contains(orderUpstreamNode))
				{
					_orderConnectionSet.Add(new OrderConnection(orderUpstreamNode, node));
				}
			}
			foreach (Node orderDownstreamNode in node.OrderDownstreamNodes)
			{
				if (!_nodeSet.Contains(orderDownstreamNode))
				{
					_orderConnectionSet.Add(new OrderConnection(node, orderDownstreamNode));
				}
			}
		}
	}

	public void RemoveNode(Node node)
	{
		node.VerifyArgumentIsNotNull("node");
		node.Verify(_nodeSet.Contains(node), ExceptionGenerator.Argument, "node");
		foreach (Terminal terminal in node.Terminals)
		{
			if (!_terminalSet.Contains(terminal))
			{
				if (terminal.IsConnected)
				{
					_terminalSet.Add(terminal.ConnectedTerminal);
				}
			}
			else
			{
				_terminalSet.Remove(terminal);
			}
		}
		foreach (Node orderUpstreamNode in node.OrderUpstreamNodes)
		{
			if (_nodeSet.Contains(orderUpstreamNode))
			{
				_orderConnectionSet.Add(new OrderConnection(orderUpstreamNode, node));
			}
			else
			{
				_orderConnectionSet.Remove(new OrderConnection(orderUpstreamNode, node));
			}
		}
		foreach (Node orderDownstreamNode in node.OrderDownstreamNodes)
		{
			if (_nodeSet.Contains(orderDownstreamNode))
			{
				_orderConnectionSet.Add(new OrderConnection(node, orderDownstreamNode));
			}
			else
			{
				_orderConnectionSet.Remove(new OrderConnection(node, orderDownstreamNode));
			}
		}
		_nodeList.Remove(node);
		_nodeSet.Remove(node);
	}
}
