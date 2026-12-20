using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class CycleMarkingVisitor : NodeVisitor, IComparer<Node>
{
	internal enum CycleNodeColor
	{
		White,
		Gray,
		Black
	}

	internal SemanticAnalyzer CallingSemanticAnalyzer { get; private set; }

	internal AttributeToken<int> TempNodeTimeToken { get; private set; }

	internal CycleMarkingVisitor(SemanticAnalyzer semanticAnalyzer)
	{
		CallingSemanticAnalyzer = semanticAnalyzer;
		TempNodeTimeToken = semanticAnalyzer.VI.CreateAttributeToken<int>();
	}

	public int Compare(Node node1, Node node2)
	{
		if (node1 == node2)
		{
			return 0;
		}
		uint nodeTime = GetNodeTime(node1);
		uint nodeTime2 = GetNodeTime(node2);
		if (nodeTime >= nodeTime2)
		{
			return -1;
		}
		return 1;
	}

	private CycleNodeColor GetNodeColor(Node node)
	{
		int attribute = node.GetAttribute(TempNodeTimeToken);
		if (attribute != 0)
		{
			if (attribute >= 0)
			{
				return CycleNodeColor.Black;
			}
			return CycleNodeColor.Gray;
		}
		return CycleNodeColor.White;
	}

	private uint GetNodeTime(Node node)
	{
		return (uint)Math.Abs(node.GetAttribute(TempNodeTimeToken));
	}

	private void SetNodeTime(Node node, int time)
	{
		node.SetAttribute(TempNodeTimeToken, time);
	}

	private void SetNodeTimeAndColor(Node node, CycleNodeColor color, uint time)
	{
		if (color == CycleNodeColor.White)
		{
			SetNodeTime(node, 0);
			return;
		}
		if (time == 0)
		{
			throw new ArgumentException(string.Concat(new object[4] { "SetNodeTimeAndColor: where color is not white but time is 0? Node: ", node, " Color: ", color }));
		}
		SetNodeTime(node, (int)((color == CycleNodeColor.Black) ? time : (0 - time)));
	}

	public void MarkCycles()
	{
		VirtualInstrument vI = CallingSemanticAnalyzer.VI;
		try
		{
			VisitStructure(vI);
		}
		catch (ArgumentException)
		{
			vI.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(VirtualInstrumentSpecificUserMessages.UnknownDirectionProblem);
		}
	}

	private bool VisitDepthFirstSearch(Node node, bool transposePhase, uint startTime, ref uint currentTime)
	{
		if (node is BorderNode borderNode)
		{
			return VisitDepthFirstSearch(borderNode, transposePhase, startTime, ref currentTime);
		}
		if (GetNodeColor(node) != CycleNodeColor.White)
		{
			if (transposePhase)
			{
				if (GetNodeColor(node) != CycleNodeColor.Gray)
				{
					return GetNodeTime(node) > startTime;
				}
				return true;
			}
			return false;
		}
		SetNodeTimeAndColor(node, CycleNodeColor.Gray, currentTime++);
		bool flag = false;
		IEnumerable<Node> enumerable = (transposePhase ? node.OrderUpstreamNodes : node.OrderDownstreamNodes);
		foreach (Node item in enumerable)
		{
			if (VisitDepthFirstSearch(item, transposePhase, startTime, ref currentTime))
			{
				flag = true;
			}
		}
		foreach (Terminal terminal in node.Terminals)
		{
			if (VisitDepthFirstSearch(terminal, transposePhase, startTime, ref currentTime))
			{
				flag = true;
				if (GetNodeTime(node) == startTime && terminal.ConnectedTerminal.ParentNode is Wire node2)
				{
					node2.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(WireSpecificUserMessages.CycleBackedge);
				}
			}
		}
		SetNodeTimeAndColor(node, CycleNodeColor.Black, currentTime++);
		if (flag)
		{
			node.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.MemberOfDataCycle);
		}
		return flag;
	}

	private bool VisitDepthFirstSearch(BorderNode borderNode, bool transposePhase, uint startTime, ref uint currentTime)
	{
		Direction direction = (transposePhase ? Direction.Output : Direction.Input);
		if (borderNode.Direction == direction)
		{
			return VisitDepthFirstSearch(borderNode.ParentStructure, transposePhase, startTime, ref currentTime);
		}
		return false;
	}

	private bool VisitDepthFirstSearch(Terminal terminal, bool transposePhase, uint startTime, ref uint currentTime)
	{
		bool flag = false;
		Direction direction = (transposePhase ? Direction.Input : Direction.Output);
		if (terminal.IsConnected && terminal.Direction == direction && terminal.ConnectedTerminal.Direction == Terminal.InvertDirection(direction) && VisitDepthFirstSearch(terminal.ConnectedTerminal.ParentNode, transposePhase, startTime, ref currentTime))
		{
			flag = true;
		}
		if (flag)
		{
			terminal.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(TerminalUserMessages.MemberOfCycle);
			terminal.ConnectedTerminal.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(TerminalUserMessages.MemberOfCycle);
		}
		return flag;
	}

	protected override void VisitDiagram(Diagram diagram)
	{
		foreach (Node node in diagram.Nodes)
		{
			node.AcceptVisitor(this);
			SetNodeTime(node, 0);
		}
		uint currentTime = 1u;
		foreach (Node node2 in diagram.Nodes)
		{
			VisitDepthFirstSearch(node2, transposePhase: false, currentTime, ref currentTime);
		}
		List<Node> list = new List<Node>(diagram.Nodes);
		list.Sort(this);
		diagram.ReorderNodes(list);
		foreach (Node node3 in diagram.Nodes)
		{
			SetNodeTime(node3, 0);
		}
		currentTime = 1u;
		foreach (Node node4 in diagram.Nodes)
		{
			VisitDepthFirstSearch(node4, transposePhase: true, currentTime, ref currentTime);
		}
	}

	protected override void VisitNode(Node node)
	{
		node.GetSemanticUserMessages(CallingSemanticAnalyzer).ClearMessages(SemanticUserMessageCategory.Cycle);
		foreach (Terminal terminal in node.Terminals)
		{
			terminal.GetSemanticUserMessages(CallingSemanticAnalyzer).ClearMessages(SemanticUserMessageCategory.Cycle);
		}
	}

	protected override void VisitStructure(Structure structure)
	{
		VisitNode(structure);
		foreach (Diagram diagram in structure.Diagrams)
		{
			diagram.AcceptVisitor(this);
		}
	}

	protected override void VisitVirtualInstrument(VirtualInstrument virtualInstrument)
	{
		MarkCycles();
	}
}
