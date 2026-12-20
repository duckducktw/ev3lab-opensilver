using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model.Wiring;

public static class X3WireHelper
{
	private static double Padding => 1.0;

	private static double PaddingWhileLoop => 3.0;

	public static bool RemoveDanglingWireEnds(Wire wire)
	{
		return ConfigurableMethodTerminal.RemoveDanglingWireEnds(wire);
	}

	public static bool IsWireSnapped(Wire wire)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (wire.DataType != X3SequenceWireDataType.DataType)
		{
			throw new ArgumentException("Only Sequence Wires can be snapped.");
		}
		if (wire.InputTerminals.Count == 1 && wire.OutputTerminals.Count == 1)
		{
			foreach (WireJoint joint in wire.Joints)
			{
				if (joint.IsCompositeBranch)
				{
					return false;
				}
			}
			WireableTerminal wireableTerminal = wire.InputTerminals[0].ConnectedTerminal as WireableTerminal;
			WireableTerminal wireableTerminal2 = wire.OutputTerminals[0].ConnectedTerminal as WireableTerminal;
			return WireJoint.ArePointsEqual(wireableTerminal.DiagramHotspot(), wireableTerminal2.DiagramHotspot());
		}
		return false;
	}

	public static WireableTerminal GetNodeSequenceTerminal(SnapperWrapper thisNode, Direction direction)
	{
		return thisNode.WireableTerminals.Where((WireableTerminal t) =>
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			if (t.DataType == X3SequenceWireDataType.DataType && t.Direction == direction && t.Diagram == thisNode.TerminalDiagram)
			{
				Rect bounds = t.Bounds;
				if (bounds.Width != 0.0)
				{
					Rect bounds2 = t.Bounds;
					return bounds2.Height != 0.0;
				}
			}
			return false;
		}).FirstOrDefault();
	}

	public static WireableTerminal GetNodeSequenceTerminal(Node thisNode, Direction direction)
	{
		return GetNodeSequenceTerminal(new SnapperWrapper(thisNode), direction);
	}

	public static IEnumerable<WireableTerminal> GetNodeTerminals(Node thisNode, Direction direction)
	{
		return thisNode.WireableTerminals.Where((WireableTerminal t) => t.Direction == direction);
	}

	public static IEnumerable<WireableTerminal> GetNodeTerminalsWithoutDirection(Node thisNode, Direction direction)
	{
		return thisNode.WireableTerminals.Where((WireableTerminal t) => t.Direction != direction);
	}

	public static WireTerminal GetWireSequenceTerminal(Wire wire, Direction direction)
	{
		return GetWireSequenceTerminals(wire, direction).FirstOrDefault();
	}

	public static IEnumerable<WireTerminal> GetWireSequenceTerminals(Wire wire, Direction direction)
	{
		return wire.WireTerminals.Where((WireTerminal t) => t.DataType == X3SequenceWireDataType.DataType && t.Direction == direction);
	}

	public static IEnumerable<WireTerminal> GetWireTerminals(Wire wire, Direction direction)
	{
		return wire.WireTerminals.Where((WireTerminal t) => t.Direction == direction);
	}

	public static IEnumerable<WireTerminal> GetWireTerminalsWithoutDirection(Wire wire, Direction direction)
	{
		return wire.WireTerminals.Where((WireTerminal t) => t.Direction != direction);
	}

	public static Point DiagramHotspot(this WireableTerminal wireableTerminal)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return wireableTerminal.TransformActualHotspot(wireableTerminal.Diagram);
	}

	public static Point HotspotSubtract(this WireableTerminal thisTerminal, WireableTerminal otherTerminal)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Point val = thisTerminal.DiagramHotspot();
		Point val2 = otherTerminal.DiagramHotspot();
		return new Point(val.X - val2.X, val.Y - val2.Y);
	}

	public static Wire GetWireIfConnected(this WireableTerminal snappableOutputNodeOutSeqTerm)
	{
		if (!snappableOutputNodeOutSeqTerm.Connected)
		{
			return null;
		}
		return snappableOutputNodeOutSeqTerm.ConnectedWireTerminal.Wire;
	}

	public static Node GetNextNode(Node n, bool upstream)
	{
		Direction direction = (upstream ? Direction.Input : Direction.Output);
		if (upstream && n is ConfigurableCaseStructure)
		{
			return ((ConfigurableCaseStructure)n).PairedConfigurableMethodCall;
		}
		if (!upstream && n is PairedConfigurableMethodCall)
		{
			return ((PairedConfigurableMethodCall)n).PairedStructure;
		}
		WireableTerminal nodeSequenceTerminal = GetNodeSequenceTerminal(n, direction);
		if (nodeSequenceTerminal != null && nodeSequenceTerminal.Connected)
		{
			Wire wire = nodeSequenceTerminal.ConnectedWireTerminal.Wire;
			WireTerminal wireTerminal = null;
			if (direction == Direction.Output)
			{
				WireTerminal wireSequenceTerminal = GetWireSequenceTerminal(wire, Direction.Input);
				if (wireSequenceTerminal != null)
				{
					WireableTerminal positioningTerminal = wireSequenceTerminal.ConnectedWireableTerminal;
					if (positioningTerminal != null)
					{
						(from t in GetWireSequenceTerminals(wire, direction)
							select t.ConnectedWireableTerminal into t
							where t != null
							select t).OrderBy((WireableTerminal t) =>
						{
							//IL_0001: Unknown result type (might be due to invalid IL or missing references)
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							//IL_0014: Unknown result type (might be due to invalid IL or missing references)
							//IL_0019: Unknown result type (might be due to invalid IL or missing references)
							Point val = t.DiagramHotspot();
							double y = val.Y;
							Point val2 = positioningTerminal.DiagramHotspot();
							return Math.Abs(y - val2.Y);
						}).FirstOrDefault();
					}
				}
			}
			if (wireTerminal == null)
			{
				wireTerminal = GetWireSequenceTerminal(wire, direction);
			}
			if (wireTerminal != null && wireTerminal.ConnectedTerminal.Parent is Node node)
			{
				if (node.Diagram == n.Diagram)
				{
					return node;
				}
				return null;
			}
		}
		return null;
	}
}
