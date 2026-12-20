using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

[DebuggerDisplay("{ToString()} ID= {UniqueId}")]
public abstract class Node
{
	private List<Node> _orderDownstreamNodes;

	private List<Node> _orderUpstreamNodes;

	private List<Terminal> _terminals;

	public abstract bool CausesRuntimeSideEffects { get; }

	public abstract bool CausesVIInvariantSideEffects { get; }

	public int ClumpId { get; set; }

	public abstract bool IsYielding { get; }

	public Diagram ParentDiagram => (Diagram)ParentNode;

	public ReadOnlyCollection<Node> OrderDownstreamNodes => _orderDownstreamNodes.AsReadOnly();

	public ReadOnlyCollection<Node> OrderUpstreamNodes => _orderUpstreamNodes.AsReadOnly();

	public Node ParentNode { get; private set; }

	public abstract bool ReliesOnRuntimeState { get; }

	public abstract bool ReliesOnVIInvariantState { get; }

	public string SourceNodeId { get; set; }

	public ReadOnlyCollection<Terminal> Terminals => _terminals.AsReadOnly();

	public int UniqueId { get; internal set; }

	public VirtualInstrument VI { get; private set; }

	protected Node(Node parentNode)
	{
		ParentNode = parentNode;
		_orderDownstreamNodes = new List<Node>();
		_orderUpstreamNodes = new List<Node>();
		_terminals = new List<Terminal>();
		ClumpId = -1;
		if (parentNode == null)
		{
			VI = (VirtualInstrument)this;
			UniqueId = 0;
			return;
		}
		VI = parentNode.VI;
		UniqueId = VI.GetNextUniqueId();
		if (parentNode is Diagram diagram)
		{
			diagram.AddNode(this);
		}
	}

	protected Node(Node newParentNode, Node nodeToCopy, NodeCopyInfo copyInfo)
	{
		newParentNode.VerifyArgumentIsNotNull("parentNode");
		ParentNode = newParentNode;
		ClumpId = -1;
		SourceNodeId = nodeToCopy.SourceNodeId;
		VI = newParentNode.VI;
		UniqueId = VI.GetNextUniqueId();
		if (newParentNode is Diagram diagram)
		{
			diagram.AddNode(this);
		}
		copyInfo.AddOldToNewMapping(nodeToCopy, this);
		_orderUpstreamNodes = new List<Node>(nodeToCopy.OrderUpstreamNodes.Count);
		foreach (Node orderUpstreamNode in nodeToCopy.OrderUpstreamNodes)
		{
			if (copyInfo.TryGetMappingFor(orderUpstreamNode, out var newNode))
			{
				CreateOrderConnection(newNode, this);
			}
		}
		_orderDownstreamNodes = new List<Node>(nodeToCopy.OrderDownstreamNodes.Count);
		foreach (Node orderDownstreamNode in nodeToCopy.OrderDownstreamNodes)
		{
			if (copyInfo.TryGetMappingFor(orderDownstreamNode, out var newNode2))
			{
				CreateOrderConnection(this, newNode2);
			}
		}
		_terminals = new List<Terminal>(nodeToCopy.Terminals.Count);
		foreach (Terminal terminal2 in nodeToCopy.Terminals)
		{
			if (terminal2.ParentNode == nodeToCopy)
			{
				Terminal terminal = new Terminal(this, terminal2.Index, terminal2.Direction, terminal2.DataType)
				{
					SourceTerminalId = terminal2.SourceTerminalId
				};
				_terminals.Insert(terminal2.Index, terminal);
				if (terminal2.IsConnected && copyInfo.TryGetMappingFor(terminal2.ConnectedTerminal, out var newTerminal))
				{
					terminal.ConnectTo(newTerminal);
				}
				copyInfo.AddOldToNewMapping(terminal2, terminal);
			}
		}
	}

	public static void CreateOrderConnection(Node source, Node sink)
	{
		source.VerifyValueIsNotNull("source");
		sink.VerifyValueIsNotNull("sink");
		source.Verify(!(source is Diagram) && !(source is BorderNode), ExceptionGenerator.Argument, "source");
		sink.Verify(!(sink is Diagram) && !(sink is BorderNode), ExceptionGenerator.Argument, "sink");
		sink.Verify(sink != source, ExceptionGenerator.Argument, "sink", "sink and source should not be same for creating order connection");
		sink.Verify(sink.ParentDiagram == source.ParentDiagram, ExceptionGenerator.InvalidOperation, "order connections should be for nodes on the same diagram");
		if (!source._orderDownstreamNodes.Contains(sink))
		{
			source._orderDownstreamNodes.Add(sink);
			sink._orderUpstreamNodes.Add(source);
		}
	}

	public static void DestroyOrderConnection(Node source, Node sink)
	{
		source.VerifyValueIsNotNull("source");
		sink.VerifyValueIsNotNull("sink");
		source.Verify(!(source is Diagram) && !(source is BorderNode), ExceptionGenerator.Argument, "source");
		sink.Verify(!(sink is Diagram) && !(sink is BorderNode), ExceptionGenerator.Argument, "sink");
		source._orderDownstreamNodes.Remove(sink);
		sink._orderUpstreamNodes.Remove(source);
	}

	public static bool IsTerminalOn(Terminal terminal, Node node)
	{
		return node.Terminals.Contains(terminal);
	}

	public abstract void AcceptVisitor(INodeVisitor visitor);

	internal void AssociateTerminal(Terminal terminal)
	{
		terminal.Verify(terminal.ParentNode is BorderNode, ExceptionGenerator.Argument, "terminal");
		this.Verify(this is Diagram || this is Structure, ExceptionGenerator.Argument, "this");
		_terminals.Add(terminal);
	}

	internal void AssociateTerminal(Terminal terminal, int index)
	{
		terminal.Verify(terminal.ParentNode is BorderNode, ExceptionGenerator.Argument, "terminal");
		this.Verify(this is Diagram || this is Structure, ExceptionGenerator.Argument, "this");
		this.Verify(index >= _terminals.Count || _terminals[index] == null, ExceptionGenerator.InvalidOperation, "A terminal already exists at the given index");
		_terminals.Insert(index, terminal);
	}

	protected internal abstract Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo);

	protected Terminal CreateTerminal(Direction direction)
	{
		return CreateTerminal(direction, BuiltinDataType.Void);
	}

	protected Terminal CreateTerminal(Direction direction, IDataType type)
	{
		Terminal terminal = new Terminal(this, _terminals.Count, direction, type);
		_terminals.Add(terminal);
		return terminal;
	}

	protected Terminal CreateTerminalAtIndex(Direction direction, IDataType type, int terminalIndex)
	{
		type.VerifyArgumentIsNotNull("type");
		terminalIndex.Verify(terminalIndex >= 0 && terminalIndex <= _terminals.Count, ExceptionGenerator.ArgumentOutOfRange, "terminalIndex");
		Terminal terminal = new Terminal(this, terminalIndex, direction, type);
		_terminals.Insert(terminalIndex, terminal);
		for (int i = terminalIndex + 1; i < _terminals.Count; i++)
		{
			_terminals[i].Index = i;
		}
		return terminal;
	}

	public void UnwireAndDestroy()
	{
		bool flag = false;
		bool flag2 = this is Tunnel;
		List<Terminal> list = Terminals.ToList();
		foreach (Terminal item in list)
		{
			flag = item.CascadingDisconnect() || flag;
		}
		if (!flag2 || !flag)
		{
			Destroy();
		}
	}

	public virtual void Destroy()
	{
		for (int num = OrderDownstreamNodes.Count - 1; num >= 0; num--)
		{
			DestroyOrderConnection(this, OrderDownstreamNodes[num]);
		}
		for (int num2 = OrderUpstreamNodes.Count - 1; num2 >= 0; num2--)
		{
			DestroyOrderConnection(OrderUpstreamNodes[num2], this);
		}
		for (int num3 = _terminals.Count - 1; num3 >= 0; num3--)
		{
			_terminals[num3].Destroy();
		}
		if (ParentNode is Diagram)
		{
			ParentDiagram.RemoveNode(this);
		}
		ParentNode = null;
	}

	internal void DisassociateTerminal(Terminal borderNodeTerminal)
	{
		this.Verify(this is Structure || this is Diagram, ExceptionGenerator.Argument, "this");
		borderNodeTerminal.Verify(borderNodeTerminal.ParentNode is BorderNode, ExceptionGenerator.Argument, "borderNodeTerminal");
		bool check = _terminals.Remove(borderNodeTerminal);
		borderNodeTerminal.Verify(check, ExceptionGenerator.Argument, "A non-existent terminal was asked to be Disassociated");
	}

	public T GetAttribute<T>(AttributeToken<T> token) where T : new()
	{
		return VI.GetAttribute(token, this);
	}

	public T GetAttribute<T>(SparseAttributeToken<T> token) where T : new()
	{
		return VI.GetAttribute(token, this);
	}

	public bool HasAttribute<T>(AttributeToken<T> token) where T : new()
	{
		return VI.HasAttribute(token, this);
	}

	public bool HasAttribute<T>(SparseAttributeToken<T> token) where T : new()
	{
		return VI.HasAttribute(token, this);
	}

	internal void ReparentTo(Diagram newParentDiagram)
	{
		ParentDiagram.RemoveNode(this);
		ParentNode = newParentDiagram;
		newParentDiagram.AddNode(this);
	}

	protected internal void RemoveTerminalAtIndex(int index)
	{
		index.Verify(index >= 0 && index < _terminals.Count, ExceptionGenerator.ArgumentOutOfRange, "index");
		index.Verify(!_terminals[index].IsConnected, ExceptionGenerator.Argument, "index", "Cannot remove a terminal that is currently wired.");
		_terminals.RemoveAt(index);
		for (int i = index; i < _terminals.Count; i++)
		{
			Terminal terminal = _terminals[i];
			if (terminal.ParentNode == this)
			{
				terminal.Index = i;
			}
		}
	}

	protected void ReorderTerminals(IList<Terminal> reorderedTerminals)
	{
		reorderedTerminals.VerifyArgumentIsNotNull("reorderedTerminals");
		reorderedTerminals.Verify(_terminals.UnorderedReferenceEquals(reorderedTerminals), ExceptionGenerator.Argument, "reorderedTerminals");
		_terminals = reorderedTerminals.ToList();
		for (int i = 0; i < _terminals.Count; i++)
		{
			_terminals[i].Index = i;
		}
	}

	public void SetAttribute<T>(AttributeToken<T> token, T value) where T : new()
	{
		VI.SetAttribute(token, this, value);
	}

	public void SetAttribute<T>(SparseAttributeToken<T> token, T value) where T : new()
	{
		VI.SetAttribute(token, this, value);
	}

	protected void SetAllDataTypes(IDataType dataType)
	{
		dataType.VerifyArgumentIsNotNull("dataType");
		foreach (Terminal terminal in Terminals)
		{
			terminal.DataType = dataType;
		}
	}

	protected void SetNumberOfTerminals(int numberOfTerminals)
	{
		numberOfTerminals.Verify(numberOfTerminals >= 0, ExceptionGenerator.Argument, "numberOfTerminals");
		int count = _terminals.Count;
		for (int i = count; i < numberOfTerminals; i++)
		{
			CreateTerminal(Direction.Unknown);
		}
		for (int j = numberOfTerminals; j < count; j++)
		{
			RemoveTerminalAtIndex(_terminals.Count - 1);
		}
	}
}
