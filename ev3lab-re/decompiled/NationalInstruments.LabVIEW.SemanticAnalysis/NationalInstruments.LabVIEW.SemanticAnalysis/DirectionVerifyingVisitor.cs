using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class DirectionVerifyingVisitor : NodeVisitor
{
	private class InitializeDirectionVisitor : NodeVisitor
	{
		public DirectionVerifyingVisitor DirectionVerifier { get; private set; }

		public InitializeDirectionVisitor(DirectionVerifyingVisitor directionVerifier)
		{
			DirectionVerifier = directionVerifier;
		}

		public static void VisitAdaptableTerminal(Terminal terminal)
		{
			terminal.Direction = Direction.Unknown;
		}

		protected override void VisitDiagram(Diagram diagram)
		{
			foreach (Node node in diagram.Nodes)
			{
				node.AcceptVisitor(this);
			}
			base.VisitDiagram(diagram);
		}

		protected override void VisitNode(Node node)
		{
			node.GetSemanticUserMessages(DirectionVerifier.CallingSemanticAnalyzer).ClearMessages(SemanticUserMessageCategory.Direction);
		}

		protected override void VisitStructure(Structure structure)
		{
			foreach (BorderNode borderNode in structure.BorderNodes)
			{
				borderNode.AcceptVisitor(this);
			}
			foreach (Diagram diagram in structure.Diagrams)
			{
				diagram.AcceptVisitor(this);
			}
			base.VisitStructure(structure);
		}

		protected override void VisitTunnel(Tunnel tunnel)
		{
			tunnel.SetDirection(Direction.Unknown);
			foreach (Terminal terminal in tunnel.Terminals)
			{
				DirectionVerifier.SetAdaptableTerminalDirection(terminal, adaptable: true);
				VisitAdaptableTerminal(terminal);
			}
			base.VisitTunnel(tunnel);
		}

		protected override void VisitWire(Wire wire)
		{
			DirectionVerifier.SetNodeDirection(wire, Direction.Unknown);
			foreach (Terminal terminal in wire.Terminals)
			{
				DirectionVerifier.SetAdaptableTerminalDirection(terminal, adaptable: true);
				VisitAdaptableTerminal(terminal);
			}
			base.VisitWire(wire);
		}
	}

	private class PropagateDirectionVisitor : NodeVisitor
	{
		public DirectionVerifyingVisitor DirectionVerifier { get; set; }

		public PropagateDirectionVisitor(DirectionVerifyingVisitor directionVerifier)
		{
			DirectionVerifier = directionVerifier;
		}

		public void PropagateDirectionFromConnection(Terminal inputTerminal, Direction directionToBe)
		{
			if (inputTerminal.Direction == Direction.Unknown || (DirectionVerifier.GetAdaptableTerminalDirection(inputTerminal) && inputTerminal.Direction != directionToBe && inputTerminal.Direction != Direction.Conflict))
			{
				inputTerminal.Direction = directionToBe;
				if (inputTerminal.ParentNode is Wire wire)
				{
					PropagateDirectionFromWire(wire, inputTerminal);
				}
				else if (inputTerminal.ParentNode is Tunnel tunnel)
				{
					PropagateDirectionFromTunnel(tunnel, inputTerminal);
				}
				else
				{
					inputTerminal.ParentNode.GetSemanticUserMessages(DirectionVerifier.CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.UnexpectedDirectionProblem);
				}
			}
			else if (!DirectionVerifier.GetAdaptableTerminalDirection(inputTerminal) && inputTerminal.Direction != directionToBe && Terminal.IsInput(inputTerminal) && DirectionVerifier.GetAdaptableTerminalDirection(inputTerminal.ConnectedTerminal))
			{
				inputTerminal.ConnectedTerminal.Direction = Terminal.InvertDirection(inputTerminal.Direction);
			}
		}

		public void PropagateDirectionFromOwner(Terminal terminal, Direction directionToBe)
		{
			if (terminal.Direction == Direction.Unknown || directionToBe == Direction.Conflict)
			{
				terminal.Direction = directionToBe;
				PropagateDirectionToConnection(terminal);
			}
		}

		public void PropagateDirectionFromTunnel(Tunnel tunnel, Terminal callingTerminal)
		{
			bool flag = callingTerminal == tunnel.GetOuterTerminal(0);
			Direction direction = callingTerminal.Direction;
			Direction direction2 = tunnel.Direction;
			if ((flag && direction2 == direction) || (!flag && direction2 == Terminal.InvertDirection(direction)))
			{
				return;
			}
			Direction direction3;
			if (direction2 == Direction.Unknown)
			{
				direction3 = (flag ? direction : Terminal.InvertDirection(direction));
				tunnel.SetDirection(direction3);
			}
			else
			{
				tunnel.SetDirection(Direction.Conflict);
				direction3 = Direction.Conflict;
				PropagateDirectionToConnection(callingTerminal);
			}
			if (direction3 == Direction.Conflict && tunnel is SiblingTunnel siblingTunnel)
			{
				MarkSiblingTunnelAsConflict(siblingTunnel.Sibling);
			}
			if (!flag)
			{
				PropagateDirectionToConnection(tunnel.GetOuterTerminal(0));
				if (tunnel.Direction != direction3)
				{
					return;
				}
			}
			bool flag2 = false;
			foreach (Diagram diagram in tunnel.ParentStructure.Diagrams)
			{
				foreach (Terminal terminal in diagram.Terminals)
				{
					if (terminal.ParentNode == tunnel)
					{
						if (terminal != callingTerminal)
						{
							PropagateDirectionToConnection(terminal);
						}
						if (tunnel.Direction != direction3)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (flag2)
				{
					break;
				}
			}
		}

		[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
		private void MarkSiblingTunnelAsConflict(SiblingTunnel shouldBeConflictTunnel)
		{
			shouldBeConflictTunnel.SetDirection(Direction.Conflict);
			foreach (Terminal terminal in shouldBeConflictTunnel.Terminals)
			{
				if (terminal.IsConnected)
				{
					terminal.ConnectedTerminal.Direction = Direction.Conflict;
				}
			}
		}

		public void PropagateDirectionFromWire(Wire wire, Terminal callingTerminal)
		{
			Direction direction = callingTerminal.Direction;
			switch (DirectionVerifier.GetNodeDirection(wire))
			{
			case Direction.Conflict:
				return;
			case Direction.Unknown:
				DirectionVerifier.SetNodeDirection(wire, direction);
				{
					foreach (Terminal terminal in wire.Terminals)
					{
						if (terminal != callingTerminal)
						{
							PropagateDirectionFromOwner(terminal, Terminal.InvertDirection(direction));
						}
					}
					return;
				}
			}
			if (direction == Direction.Conflict)
			{
				return;
			}
			foreach (Terminal terminal2 in wire.Terminals)
			{
				if ((Terminal.IsInput(terminal2) || terminal2.Direction == Direction.NoDirection) && terminal2.IsConnected && terminal2.ConnectedTerminal.ParentNode is Tunnel)
				{
					PropagateDirectionFromOwner(terminal2, Direction.Conflict);
				}
			}
		}

		public void PropagateDirectionToConnection(Terminal outputTerminal)
		{
			if (outputTerminal.IsConnected)
			{
				switch (outputTerminal.Direction)
				{
				case Direction.Conflict:
				case Direction.NoDirection:
				case Direction.Output:
					PropagateDirectionFromConnection(outputTerminal.ConnectedTerminal, Terminal.InvertDirection(outputTerminal.Direction));
					break;
				case Direction.Input:
					break;
				}
			}
		}

		protected override void VisitDiagram(Diagram diagram)
		{
			foreach (Node node in diagram.Nodes)
			{
				node.AcceptVisitor(this);
			}
		}

		protected override void VisitNode(Node node)
		{
			foreach (Terminal terminal in node.Terminals)
			{
				PropagateDirectionToConnection(terminal);
			}
		}

		protected override void VisitStructure(Structure structure)
		{
			foreach (BorderNode borderNode in structure.BorderNodes)
			{
				borderNode.AcceptVisitor(this);
			}
			foreach (Diagram diagram in structure.Diagrams)
			{
				diagram.AcceptVisitor(this);
			}
		}

		protected override void VisitTunnel(Tunnel tunnel)
		{
		}

		protected override void VisitWire(Wire wire)
		{
		}
	}

	private class CheckDirectionVisitor : NodeVisitor
	{
		public DirectionVerifyingVisitor DirectionVerifier { get; private set; }

		public CheckDirectionVisitor(DirectionVerifyingVisitor directionVerifier)
		{
			DirectionVerifier = directionVerifier;
		}

		protected override void VisitDiagram(Diagram diagram)
		{
			foreach (Node node in diagram.Nodes)
			{
				node.AcceptVisitor(this);
			}
		}

		protected override void VisitNode(Node node)
		{
			bool flag = false;
			foreach (Terminal terminal in node.Terminals)
			{
				flag = flag || terminal.Direction == Direction.Unknown || terminal.Direction == Direction.Conflict;
			}
			if (flag)
			{
				node.GetSemanticUserMessages(DirectionVerifier.CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.UnexpectedDirectionProblem);
			}
		}

		protected override void VisitStructure(Structure structure)
		{
			foreach (BorderNode borderNode in structure.BorderNodes)
			{
				borderNode.AcceptVisitor(this);
			}
			foreach (Diagram diagram in structure.Diagrams)
			{
				diagram.AcceptVisitor(this);
			}
		}

		protected override void VisitTunnel(Tunnel tunnel)
		{
			SemanticUserMessageCollection semanticUserMessages = tunnel.GetSemanticUserMessages(DirectionVerifier.CallingSemanticAnalyzer);
			if (tunnel.Direction == Direction.Unknown)
			{
				semanticUserMessages.AddMessage(TunnelSpecificUserMessages.NoSource);
				return;
			}
			if (tunnel.Direction == Direction.Conflict || tunnel.Direction != tunnel.GetOuterTerminal(0).Direction)
			{
				semanticUserMessages.AddMessage(TunnelSpecificUserMessages.TooManySources);
				return;
			}
			Direction direction = Terminal.InvertDirection(tunnel.Direction);
			bool flag = false;
			foreach (Diagram diagram in tunnel.ParentStructure.Diagrams)
			{
				foreach (Terminal terminal in diagram.Terminals)
				{
					if (terminal.ParentNode == tunnel && terminal.Direction != direction)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					semanticUserMessages.AddMessage(TunnelSpecificUserMessages.TooManySources);
					break;
				}
			}
		}

		protected override void VisitWire(Wire wire)
		{
			bool flag = false;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			foreach (Terminal terminal in wire.Terminals)
			{
				if (terminal.ConnectedTerminal == null)
				{
					flag = true;
				}
				switch (terminal.Direction)
				{
				default:
					num++;
					break;
				case Direction.Conflict:
					num2++;
					break;
				case Direction.Input:
					num3++;
					break;
				case Direction.Output:
					num4++;
					break;
				case Direction.NoDirection:
					num5++;
					break;
				}
			}
			SemanticUserMessageCollection semanticUserMessages = wire.GetSemanticUserMessages(DirectionVerifier.CallingSemanticAnalyzer);
			if (flag)
			{
				semanticUserMessages.AddMessage(WireSpecificUserMessages.LooseEnds);
			}
			if (wire.Terminals.Count < 2)
			{
				semanticUserMessages.AddMessage(WireSpecificUserMessages.LooseEnds);
			}
			else if (num > 0 && num2 == 0)
			{
				semanticUserMessages.AddMessage(WireSpecificUserMessages.NoSource);
			}
			else if (num5 > 0)
			{
				semanticUserMessages.AddMessage(WireSpecificUserMessages.NoSource);
			}
			else if (num2 > 0)
			{
				semanticUserMessages.AddMessage(WireSpecificUserMessages.DirectionConflictError);
			}
			else if (num3 == 0)
			{
				semanticUserMessages.AddMessage(WireSpecificUserMessages.NoSource);
			}
			else if (num3 > 1)
			{
				semanticUserMessages.AddMessage(WireSpecificUserMessages.TooManySources);
			}
			Direction direction = Direction.Unknown;
			if (num3 > 0)
			{
				direction = Direction.Input;
			}
			else if (num5 > 0)
			{
				direction = Direction.NoDirection;
			}
			else if (num2 > 0)
			{
				direction = Direction.Conflict;
			}
			if (direction == Direction.Unknown)
			{
				return;
			}
			List<Terminal> list = new List<Terminal>(wire.Terminals);
			int num6 = 0;
			for (int i = 0; i < wire.Terminals.Count; i++)
			{
				if (wire.Terminals[i].Direction == direction && i != num6++)
				{
					SwapTerminals(list, num6 - 1, i);
				}
			}
			wire.ReorderTerminals(list);
		}
	}

	internal AttributeToken<uint> TempDirectionInfoToken { get; private set; }

	internal SemanticAnalyzer CallingSemanticAnalyzer { get; private set; }

	internal DirectionVerifyingVisitor(SemanticAnalyzer semanticAnalyzer)
	{
		CallingSemanticAnalyzer = semanticAnalyzer;
		TempDirectionInfoToken = semanticAnalyzer.VI.CreateAttributeToken<uint>();
	}

	private bool GetAdaptableTerminalDirection(Terminal terminal)
	{
		return terminal.GetAttribute(TempDirectionInfoToken) != 0;
	}

	private Direction GetNodeDirection(Node node)
	{
		return (Direction)node.GetAttribute(TempDirectionInfoToken);
	}

	private void SetAdaptableTerminalDirection(Terminal terminal, bool adaptable)
	{
		if (adaptable)
		{
			terminal.SetAttribute(TempDirectionInfoToken, 1u);
		}
		else
		{
			terminal.SetAttribute(TempDirectionInfoToken, 0u);
		}
	}

	private void SetNodeDirection(Node node, Direction direction)
	{
		node.SetAttribute(TempDirectionInfoToken, (uint)direction);
	}

	private static void SwapTerminals(List<Terminal> wireTerminals, int index1, int index2)
	{
		Terminal value = wireTerminals[index1];
		wireTerminals[index1] = wireTerminals[index2];
		wireTerminals[index2] = value;
	}

	public void VerifyDirection()
	{
		VirtualInstrument vI = CallingSemanticAnalyzer.VI;
		try
		{
			InitializeDirectionVisitor visitor = new InitializeDirectionVisitor(this);
			vI.AcceptVisitor(visitor);
			PropagateDirectionVisitor visitor2 = new PropagateDirectionVisitor(this);
			vI.AcceptVisitor(visitor2);
			CheckDirectionVisitor visitor3 = new CheckDirectionVisitor(this);
			vI.AcceptVisitor(visitor3);
		}
		catch (ArgumentException)
		{
			vI.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(VirtualInstrumentSpecificUserMessages.UnknownDirectionProblem);
		}
	}

	protected override void VisitVirtualInstrument(VirtualInstrument virtualInstrument)
	{
		VerifyDirection();
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "VerifyDirection", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "VisitVirtualInstrument", Justification = "TODO")]
	protected override void VisitNode(Node node)
	{
		throw new InvalidOperationException("You should never call this method.  Call VisitVirtualInstrument(vi) or VerifyDirection()");
	}
}
