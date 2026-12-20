using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[Export("VirtualInstrumentManhattanWiringBehavior", typeof(IWiringBehavior))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[BindsToModelDefinitionType("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
[ExportMetadata("Order", "1")]
[ExportProjectService("NationalInstruments.SourceModel.Modeling.IWiringBehavior")]
public class VirtualInstrumentWiringBehavior : ManhattanWiringBehavior
{
	private void ConfigureTunnel(Tunnel tunnel, BorderNodeTerminal wiredTerminalDeterminingDirection, Direction itsDirection)
	{
		WireTerminal connectedWireTerminal = wiredTerminalDeterminingDirection.ConnectedWireTerminal;
		Wire wire = connectedWireTerminal.Wire;
		IDataType dataType = GetWireDataType(wire);
		SetTunnelDirectionsFromWiredTerminalDirection(tunnel, wiredTerminalDeterminingDirection, itsDirection);
		if (dataType == BuiltinDataType.Void && wire.Terminals.Count == 2)
		{
			WireTerminal wireTerminal = wire.WireTerminals.Where((WireTerminal wt) => wt != connectedWireTerminal).First();
			if (wireTerminal.ConnectedTerminal.Parent is Tunnel tunnel2 && wireTerminal.Direction == Direction.None)
			{
				BorderNodeTerminal wiredTerminalDeterminingDirection2 = (from t in tunnel2.GetOppositePrimaryTerminals((BorderNodeTerminal)wireTerminal.ConnectedTerminal)
					where t.ConnectedTerminal != null
					select t).First();
				ConfigureTunnel(tunnel2, wiredTerminalDeterminingDirection2, itsDirection);
				dataType = wireTerminal.DataType;
			}
		}
		bool isIndexingTunnel = ShouldTunnelBeIndexing(tunnel, wiredTerminalDeterminingDirection, dataType);
		SetTunnelDataTypes(tunnel, isIndexingTunnel, dataType, wiredTerminalDeterminingDirection);
	}

	public override void ConfigureTunnels(IEnumerable<Tunnel> tunnels)
	{
		foreach (Tunnel tunnel in tunnels)
		{
			UnConfigureTunnel(tunnel);
		}
		foreach (Tunnel tunnel2 in tunnels)
		{
			ConfigureTunnel(tunnel2);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void UnConfigureTunnel(Tunnel tunnel)
	{
		if (tunnel.Terminals[0].Direction == Direction.None)
		{
			return;
		}
		foreach (Terminal terminal in tunnel.Terminals)
		{
			terminal.Direction = Direction.None;
		}
		if (tunnel is LoopTunnel loopTunnel)
		{
			loopTunnel.AutoIndex = false;
		}
	}

	private void ConfigureTunnel(Tunnel tunnel)
	{
		if (tunnel.Terminals[0].Direction != Direction.None)
		{
			return;
		}
		BorderNodeTerminal borderNodeTerminal = null;
		foreach (BorderNodeTerminal item in tunnel.BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Connected))
		{
			Terminal terminal = FindUltimateWiredSource(item, new List<Tunnel>());
			if (terminal != null)
			{
				if (terminal.Direction == Direction.Input)
				{
					ConfigureTunnel(tunnel, item, Direction.Input);
					return;
				}
				if (borderNodeTerminal == null && terminal.Direction == Direction.Output)
				{
					borderNodeTerminal = item;
				}
			}
		}
		if (borderNodeTerminal != null)
		{
			ConfigureTunnel(tunnel, borderNodeTerminal, Direction.Output);
		}
	}

	public override void ConfigureWires(IEnumerable<Wire> wires)
	{
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private IDataType GetWireDataType(Wire wire)
	{
		IDataType dataType = wire.DataType;
		if (dataType == BuiltinDataType.Void)
		{
			Terminal terminal = wire.WireTerminals.Where((WireTerminal t) => t.DataType != BuiltinDataType.Void && t.DataType != null && t.Direction != Direction.None).FirstOrDefault();
			if (terminal != null)
			{
				dataType = terminal.DataType;
			}
		}
		return dataType;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SetTunnelDataTypes(Tunnel tunnel, IDataType innerTerminalType, IDataType outerTerminalType)
	{
		tunnel.PrimaryOuterTerminal.DataType = outerTerminalType;
		foreach (BorderNodeTerminal primaryInnerTerminal in tunnel.PrimaryInnerTerminals)
		{
			primaryInnerTerminal.DataType = innerTerminalType;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SetTunnelDataTypes(Tunnel tunnel, IDataType type)
	{
		foreach (Terminal terminal in tunnel.Terminals)
		{
			terminal.DataType = type;
		}
	}

	private WireTerminal FindUltimateWiredSource(BorderNodeTerminal wiredterminal, List<Tunnel> visitedTunnels)
	{
		visitedTunnels.Add(wiredterminal.BorderNode as Tunnel);
		Wire wire = wiredterminal.ConnectedWireTerminal.Wire;
		switch (wire.WireTerminals.Count)
		{
		case 1:
			return null;
		case 2:
		{
			WireTerminal wireTerminal3 = wire.WireTerminals[0];
			if (wireTerminal3 == wiredterminal.ConnectedWireTerminal)
			{
				wireTerminal3 = wire.WireTerminals[1];
			}
			if (wireTerminal3.Direction == Direction.Input || wireTerminal3.Direction == Direction.Output)
			{
				return wireTerminal3;
			}
			if (wireTerminal3.ConnectedTerminal is BorderNodeTerminal borderNodeTerminal)
			{
				BorderNodeTerminal borderNodeTerminal2 = (from t in borderNodeTerminal.BorderNode.GetOppositePrimaryTerminals(borderNodeTerminal)
					where t.Connected
					select t).FirstOrDefault();
				if (borderNodeTerminal2 != null && !visitedTunnels.Contains(borderNodeTerminal2.BorderNode as Tunnel))
				{
					return FindUltimateWiredSource(borderNodeTerminal2, visitedTunnels);
				}
				return null;
			}
			return null;
		}
		default:
		{
			WireTerminal wireTerminal = null;
			WireTerminal wireTerminal2 = null;
			foreach (WireTerminal wireTerminal4 in wire.WireTerminals)
			{
				if (wireTerminal4.Direction == Direction.Input)
				{
					wireTerminal = wireTerminal4;
				}
				else if (wireTerminal4.Direction == Direction.Output)
				{
					wireTerminal2 = wireTerminal4;
				}
			}
			if (wireTerminal != null)
			{
				return wireTerminal;
			}
			if (wireTerminal2 != null)
			{
				return wireTerminal2;
			}
			return null;
		}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SetTunnelDirectionsFromWiredTerminalDirection(BorderNode tunnel, BorderNodeTerminal wiredTerminal, Direction wiredTerminalDirection)
	{
		wiredTerminal.Direction = wiredTerminalDirection;
		BorderNodeTerminalRole role = wiredTerminal.Role;
		if (role == BorderNodeTerminalRole.Inner)
		{
			tunnel.PrimaryOuterTerminal.Direction = Terminal.GetOppositeDirection(wiredTerminalDirection);
		}
		if (role == BorderNodeTerminalRole.Inner || role == BorderNodeTerminalRole.Outer)
		{
			Direction direction = ((role == BorderNodeTerminalRole.Inner) ? wiredTerminalDirection : Terminal.GetOppositeDirection(wiredTerminalDirection));
			foreach (BorderNodeTerminal primaryInnerTerminal in tunnel.PrimaryInnerTerminals)
			{
				primaryInnerTerminal.Direction = direction;
			}
		}
		if (role != BorderNodeTerminalRole.Sibling)
		{
			return;
		}
		Direction oppositeDirection = Terminal.GetOppositeDirection(wiredTerminalDirection);
		foreach (BorderNodeTerminal oppositePrimaryTerminal in tunnel.GetOppositePrimaryTerminals(wiredTerminal))
		{
			oppositePrimaryTerminal.Direction = oppositeDirection;
		}
	}

	private bool ShouldTunnelBeIndexing(Tunnel tunnel, BorderNodeTerminal wiredTerminal, IDataType connectedWireDataType)
	{
		Direction direction = wiredTerminal.Direction;
		if (direction == Direction.None || !(tunnel is LoopTunnel) || !(tunnel.Structure is ForLoop))
		{
			return false;
		}
		bool flag = wiredTerminal == tunnel.PrimaryOuterTerminal;
		bool flag2 = (!flag || direction != Direction.Output) && (flag || direction != Direction.Input) && flag && !IsIndexableType(connectedWireDataType);
		return !flag2;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool IsIndexableType(IDataType typeToIndex)
	{
		return typeToIndex.IsArray;
	}

	private void SetTunnelDataTypes(Tunnel tunnel, bool isIndexingTunnel, IDataType connectedWireDataType, BorderNodeTerminal wiredTerminal)
	{
		if (!isIndexingTunnel)
		{
			SetTunnelDataTypes(tunnel, connectedWireDataType);
			return;
		}
		LoopTunnel loopTunnel = (LoopTunnel)tunnel;
		loopTunnel.AutoIndex = true;
		IDataType innerTerminalType = connectedWireDataType;
		IDataType outerTerminalType = connectedWireDataType;
		if (wiredTerminal != tunnel.PrimaryOuterTerminal)
		{
			outerTerminalType = ((!connectedWireDataType.IsArray) ? connectedWireDataType.MakeArrayDataType() : connectedWireDataType.GetElementType().MakeArrayDataType(connectedWireDataType.GetArrayRank() + 1));
		}
		else
		{
			if (!connectedWireDataType.IsArray)
			{
				connectedWireDataType = connectedWireDataType.MakeArrayDataType();
				outerTerminalType = connectedWireDataType;
			}
			innerTerminalType = IndexDataType(connectedWireDataType);
		}
		SetTunnelDataTypes(tunnel, innerTerminalType, outerTerminalType);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private IDataType IndexDataType(IDataType typeToIndex)
	{
		return typeToIndex.GetElementType().MakeArrayOrScalar(typeToIndex.GetArrayRank() - 1);
	}
}
