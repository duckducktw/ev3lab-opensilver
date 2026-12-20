using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

[DebuggerDisplay("Terminal: ID={UniqueId}, Direction={Direction}, DataType={DataType}, IsConnected={IsConnected}, ParentNode={ParentNode}")]
public sealed class Terminal
{
	public Terminal ConnectedTerminal { get; private set; }

	public IDataType DataType { get; set; }

	public Direction Direction { get; set; }

	public int Index { get; internal set; }

	public bool IsConnected => ConnectedTerminal != null;

	public Diagram ParentDiagram
	{
		get
		{
			if (ParentNode is BorderNode borderNode)
			{
				Node associatedStructureOrDiagram = borderNode.GetAssociatedStructureOrDiagram(this);
				if (associatedStructureOrDiagram is Diagram result)
				{
					return result;
				}
				return associatedStructureOrDiagram.ParentDiagram;
			}
			return ParentNode.ParentDiagram;
		}
	}

	public Node ParentNode { get; private set; }

	public int SourceTerminalId { get; set; }

	public int UniqueId { get; private set; }

	internal Terminal(Node parentNode, int index, Direction direction, IDataType dataType)
	{
		parentNode.VerifyArgumentIsNotNull("parentNode");
		index.Verify(index >= 0, ExceptionGenerator.ArgumentOutOfRange, "index");
		dataType.VerifyArgumentIsNotNull("dataType");
		ParentNode = parentNode;
		Index = index;
		Direction = direction;
		DataType = dataType;
		UniqueId = ParentNode.VI.GetNextTerminalUniqueId();
	}

	public static Terminal GetImmediateSourceTerminal(Terminal sinkTerminal)
	{
		Terminal result = null;
		if (sinkTerminal.IsConnected)
		{
			if (IsInput(sinkTerminal))
			{
				sinkTerminal = sinkTerminal.ConnectedTerminal;
			}
			if (sinkTerminal.ParentNode is Wire { SourceTerminal: var sourceTerminal })
			{
				result = ((sourceTerminal != null) ? GetImmediateSourceTerminal(sourceTerminal) : null);
			}
			else
			{
				result = sinkTerminal;
			}
		}
		return result;
	}

	public static Collection<Terminal> GetSinkTerminals(Terminal sourceTerminal)
	{
		return GetSinkTerminals(sourceTerminal, new Collection<Terminal>());
	}

	private static Collection<Terminal> GetSinkTerminals(Terminal sourceTerminal, Collection<Terminal> sinkTerminals)
	{
		if (sourceTerminal.IsConnected)
		{
			if (IsOutput(sourceTerminal))
			{
				sourceTerminal = sourceTerminal.ConnectedTerminal;
			}
			if (sourceTerminal.ParentNode is Wire wire)
			{
				foreach (Terminal item in wire.Terminals.Where(IsConnectedOutput))
				{
					GetSinkTerminals(item, sinkTerminals);
				}
			}
			else
			{
				sinkTerminals.Add(sourceTerminal);
			}
		}
		return sinkTerminals;
	}

	public static Terminal GetUltimateSourceTerminal(Terminal sinkTerminal)
	{
		Terminal immediateSourceTerminal = GetImmediateSourceTerminal(sinkTerminal);
		while (immediateSourceTerminal != null && immediateSourceTerminal.ParentDiagram != null)
		{
			Terminal terminal = null;
			if (immediateSourceTerminal.ParentNode is BorderNode borderNode && (borderNode is Tunnel { IsAutoIndexed: false } || borderNode is CaseSelector))
			{
				if (!borderNode.IsOuter(immediateSourceTerminal))
				{
					terminal = borderNode.GetOuterTerminal(0);
				}
				else if (borderNode.ParentStructure.Diagrams.Count == 1)
				{
					terminal = borderNode.GetInnerTerminal(0, 0);
				}
			}
			if (terminal == null)
			{
				break;
			}
			immediateSourceTerminal = GetImmediateSourceTerminal(terminal);
		}
		return immediateSourceTerminal;
	}

	public static Direction InvertDirection(Direction direction)
	{
		switch (direction)
		{
		case Direction.Input:
			return Direction.Output;
		case Direction.Output:
			return Direction.Input;
		case Direction.Unknown:
		case Direction.Conflict:
		case Direction.NoDirection:
			return direction;
		default:
			throw new ArgumentOutOfRangeException("direction");
		}
	}

	public static bool IsConnectedInput(Terminal terminal)
	{
		if (terminal.IsConnected)
		{
			return IsInput(terminal);
		}
		return false;
	}

	public static bool IsConnectedOutput(Terminal terminal)
	{
		if (terminal.IsConnected)
		{
			return IsOutput(terminal);
		}
		return false;
	}

	public static bool IsInput(Terminal terminal)
	{
		return terminal.Direction == Direction.Input;
	}

	public static bool IsOutput(Terminal terminal)
	{
		return terminal.Direction == Direction.Output;
	}

	internal bool CascadingDisconnect()
	{
		return CascadingDisconnect(null);
	}

	internal bool CascadingDisconnect(Tunnel stoppingTunnel)
	{
		bool result = false;
		if (IsConnected)
		{
			Terminal connectedTerminal = ConnectedTerminal;
			Wire wire = (Wire)connectedTerminal.ParentNode;
			Disconnect();
			if (IsOutput(connectedTerminal))
			{
				int num = Enumerable.Count(wire.Terminals, IsOutput);
				if (num == 1)
				{
					wire.Destroy();
				}
				else
				{
					connectedTerminal.Destroy();
				}
				if (ParentNode is Tunnel { IsAutoIndexed: false } tunnel && tunnel != stoppingTunnel && ((BorderNode.IsInput(tunnel) && tunnel.ParentStructure.Diagrams.Count == 1) || (BorderNode.IsOutput(tunnel) && Enumerable.Count(tunnel.Terminals, IsConnectedInput) == 0)))
				{
					foreach (Terminal item in tunnel.Terminals.Where(IsOutput))
					{
						item.CascadingDisconnect();
					}
					tunnel.Destroy();
					result = true;
				}
			}
			else
			{
				List<Terminal> list = wire.Terminals.Where(IsConnectedOutput).ToList();
				foreach (Terminal item2 in list)
				{
					item2.ConnectedTerminal.CascadingDisconnect();
				}
			}
		}
		return result;
	}

	public void ConnectTo(Terminal terminal)
	{
		if (ConnectedTerminal != terminal)
		{
			Disconnect();
			terminal.Disconnect();
			ConnectedTerminal = terminal;
			terminal.ConnectedTerminal = this;
		}
	}

	internal void Destroy()
	{
		Disconnect();
		ParentNode.RemoveTerminalAtIndex(Index);
	}

	public void Disconnect()
	{
		if (IsConnected)
		{
			ConnectedTerminal.ConnectedTerminal = null;
			ConnectedTerminal = null;
		}
	}

	public T GetAttribute<T>(AttributeToken<T> token) where T : new()
	{
		return ParentNode.VI.GetAttribute(token, this);
	}

	public T GetAttribute<T>(SparseAttributeToken<T> token) where T : new()
	{
		return ParentNode.VI.GetAttribute(token, this);
	}

	public bool HasAttribute<T>(AttributeToken<T> token) where T : new()
	{
		return ParentNode.VI.HasAttribute(token, this);
	}

	public bool HasAttribute<T>(SparseAttributeToken<T> token) where T : new()
	{
		return ParentNode.VI.HasAttribute(token, this);
	}

	public void SetAttribute<T>(AttributeToken<T> token, T value) where T : new()
	{
		ParentNode.VI.SetAttribute(token, this, value);
	}

	public void SetAttribute<T>(SparseAttributeToken<T> token, T value) where T : new()
	{
		ParentNode.VI.SetAttribute(token, this, value);
	}

	public void WireTo(Terminal otherTerminal)
	{
		Terminal sourceTerminal = this;
		Terminal sinkTerminal = otherTerminal;
		SwapSourceFirst(ref sourceTerminal, ref sinkTerminal);
		Tunnel stoppingTunnel = sinkTerminal.ParentNode as Tunnel;
		sinkTerminal.CascadingDisconnect(stoppingTunnel);
		Diagram commonRootDiagram = GetCommonRootDiagram(sourceTerminal, sinkTerminal);
		sourceTerminal = sourceTerminal.WireOutOfDiagram(commonRootDiagram);
		sinkTerminal = sourceTerminal.WireIntoDiagram(sinkTerminal);
	}

	private Wire WireToInternal(Terminal sinkTerminal)
	{
		Diagram parentDiagram = ParentDiagram;
		Wire wire = ParentNode as Wire;
		Wire wire2 = sinkTerminal.ParentNode as Wire;
		if (wire != null && wire2 != null)
		{
			foreach (Terminal item in wire2.Terminals.Where((Terminal t) => t != sinkTerminal))
			{
				if (item.ConnectedTerminal == null)
				{
					wire.CreateBranch();
				}
				else if (!IsConnected)
				{
					ConnectTo(item.ConnectedTerminal);
				}
				else
				{
					wire.CreateBranch().ConnectTo(item.ConnectedTerminal);
				}
			}
			wire2.UnwireAndDestroy();
			return wire;
		}
		if (wire != null || wire2 != null)
		{
			ConnectTo(sinkTerminal);
			if (wire != null)
			{
				return wire;
			}
			return wire2;
		}
		Terminal connectedTerminal = ConnectedTerminal;
		if (connectedTerminal != null)
		{
			Wire wire3 = (Wire)connectedTerminal.ParentNode;
			Terminal terminal = wire3.CreateBranch();
			terminal.DataType = sinkTerminal.DataType;
			terminal.ConnectTo(sinkTerminal);
			return wire3;
		}
		return Wire.Create(parentDiagram, this, sinkTerminal);
	}

	private Terminal WireIntoDiagram(Terminal sinkTerminal)
	{
		Diagram parentDiagram = ParentDiagram;
		Diagram parentDiagram2 = sinkTerminal.ParentDiagram;
		if (parentDiagram == parentDiagram2)
		{
			WireToInternal(sinkTerminal);
			return sinkTerminal;
		}
		Diagram parentDiagram3 = sinkTerminal.ParentDiagram;
		while (parentDiagram3.ParentStructure.ParentDiagram != parentDiagram)
		{
			parentDiagram3 = parentDiagram3.ParentStructure.ParentDiagram;
		}
		Structure parentStructure = parentDiagram3.ParentStructure;
		foreach (Tunnel tunnel2 in parentStructure.Tunnels)
		{
			if (!tunnel2.IsAutoIndexed && BorderNode.IsInput(tunnel2))
			{
				Terminal outerTerminal = tunnel2.GetOuterTerminal(0);
				Terminal immediateSourceTerminal = GetImmediateSourceTerminal(outerTerminal);
				if (immediateSourceTerminal == this)
				{
					Terminal innerTerminal = tunnel2.GetInnerTerminal(parentDiagram3.Index, 0);
					innerTerminal.WireIntoDiagram(sinkTerminal);
					return outerTerminal;
				}
			}
		}
		Tunnel tunnel = parentStructure.CreateTunnel(Direction.Input, TunnelIndexingMode.NonIndexing, DataType, DataType);
		Terminal innerTerminal2 = tunnel.GetInnerTerminal(parentDiagram3.Index, 0);
		innerTerminal2.WireIntoDiagram(sinkTerminal);
		Terminal outerTerminal2 = tunnel.GetOuterTerminal(0);
		WireToInternal(outerTerminal2);
		return outerTerminal2;
	}

	private Terminal WireOutOfDiagram(Diagram goalDiagram)
	{
		Diagram parentDiagram = ParentDiagram;
		if (parentDiagram == goalDiagram)
		{
			return this;
		}
		Structure parentStructure = parentDiagram.ParentStructure;
		foreach (Tunnel tunnel2 in parentStructure.Tunnels)
		{
			if (!tunnel2.IsAutoIndexed && BorderNode.IsOutput(tunnel2))
			{
				Terminal innerTerminal = tunnel2.GetInnerTerminal(parentDiagram.Index, 0);
				Terminal immediateSourceTerminal = GetImmediateSourceTerminal(innerTerminal);
				if (immediateSourceTerminal == this)
				{
					return tunnel2.GetOuterTerminal(0).WireOutOfDiagram(goalDiagram);
				}
			}
		}
		Terminal terminal = this;
		while (terminal.ParentDiagram != goalDiagram)
		{
			Diagram parentDiagram2 = terminal.ParentDiagram;
			Structure parentStructure2 = parentDiagram2.ParentStructure;
			Tunnel tunnel = parentStructure2.CreateTunnel(Direction.Output, TunnelIndexingMode.NonIndexing, terminal.DataType, terminal.DataType);
			Terminal innerTerminal2 = tunnel.GetInnerTerminal(parentDiagram2.Index, 0);
			terminal.WireToInternal(innerTerminal2);
			terminal = tunnel.GetOuterTerminal(0);
		}
		return terminal;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Diagram GetCommonRootDiagram(Terminal terminal1, Terminal terminal2)
	{
		int depth = terminal1.ParentDiagram.Depth;
		int depth2 = terminal2.ParentDiagram.Depth;
		int num = depth2 - depth;
		Diagram diagram = terminal1.ParentDiagram;
		Diagram diagram2 = terminal2.ParentDiagram;
		Diagram diagram3 = ((num >= 0) ? diagram2 : diagram);
		int num2 = Math.Abs(num);
		for (int i = 0; i < num2; i++)
		{
			Structure parentStructure = diagram3.ParentStructure;
			diagram3 = parentStructure.ParentDiagram;
		}
		if (num >= 0)
		{
			diagram2 = diagram3;
		}
		else
		{
			diagram = diagram3;
		}
		int num3 = Math.Min(depth, depth2);
		for (int j = 0; j < num3 + 1; j++)
		{
			if (diagram == diagram2)
			{
				return diagram;
			}
			diagram = diagram.ParentStructure.ParentDiagram;
			diagram2 = diagram2.ParentStructure.ParentDiagram;
		}
		return null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool SwapSourceFirst(ref Terminal sourceTerminal, ref Terminal sinkTerminal)
	{
		bool flag = false;
		switch (sourceTerminal.Direction)
		{
		case Direction.Input:
			flag = true;
			break;
		case Direction.Unknown:
		case Direction.Conflict:
		case Direction.NoDirection:
			if (IsOutput(sinkTerminal))
			{
				flag = true;
			}
			break;
		}
		if (flag)
		{
			Terminal terminal = sourceTerminal;
			sourceTerminal = sinkTerminal;
			sinkTerminal = terminal;
		}
		return flag;
	}
}
