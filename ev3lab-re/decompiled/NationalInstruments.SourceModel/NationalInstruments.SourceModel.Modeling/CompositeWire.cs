using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public sealed class CompositeWire
{
	private CompositeWire()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public static List<BorderNode> GetBorderNodes(Wire startWire)
	{
		List<BorderNode> list = new List<BorderNode>();
		GetNodeTerminalsAndBorderNodesAndWires(startWire, null, list, null);
		return list;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public static List<Wire> GetWires(Wire startWire)
	{
		List<Wire> list = new List<Wire>();
		GetNodeTerminalsAndBorderNodesAndWires(startWire, null, null, list);
		return list;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public static List<NodeTerminal> GetNodeTerminals(Wire startWire)
	{
		List<NodeTerminal> list = new List<NodeTerminal>();
		GetNodeTerminalsAndBorderNodesAndWires(startWire, list, null, null);
		return list;
	}

	private static void GetNodeTerminalsAndBorderNodesAndWires(Wire startWire, List<NodeTerminal> nodeTerminals, List<BorderNode> borderNodes, List<Wire> wires)
	{
		if (nodeTerminals == null)
		{
			nodeTerminals = new List<NodeTerminal>();
		}
		if (borderNodes == null)
		{
			borderNodes = new List<BorderNode>();
		}
		if (wires == null)
		{
			wires = new List<Wire>();
		}
		Stack<Wire> stack = new Stack<Wire>();
		stack.Push(startWire);
		while (stack.Count > 0)
		{
			Wire wire = stack.Pop();
			wires.Add(wire);
			foreach (Terminal terminal in wire.Terminals)
			{
				if (!terminal.Connected)
				{
					continue;
				}
				if (terminal.ConnectedTerminal is BorderNodeTerminal)
				{
					BorderNodeTerminal borderNodeTerminal = terminal.ConnectedTerminal as BorderNodeTerminal;
					if (borderNodes.Contains(borderNodeTerminal.BorderNode))
					{
						continue;
					}
					foreach (BorderNodeTerminal oppositePrimaryTerminal in borderNodeTerminal.BorderNode.GetOppositePrimaryTerminals(borderNodeTerminal))
					{
						if (oppositePrimaryTerminal.Connected)
						{
							stack.Push(oppositePrimaryTerminal.ConnectedWireTerminal.Wire);
						}
					}
					borderNodes.Add(borderNodeTerminal.BorderNode);
				}
				else if (terminal.ConnectedTerminal is NodeTerminal)
				{
					nodeTerminals.Add(terminal.ConnectedTerminal as NodeTerminal);
				}
			}
		}
	}
}
