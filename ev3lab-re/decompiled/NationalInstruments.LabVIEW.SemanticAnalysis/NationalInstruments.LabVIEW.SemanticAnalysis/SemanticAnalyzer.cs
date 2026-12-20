using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public class SemanticAnalyzer
{
	private class MarkNodesNeedTypePropVisitor : NodeVisitor
	{
		private enum MarkingCommand
		{
			MarkAll,
			MarkUp,
			MarkOnlyThis,
			ClearThis,
			ClearAll
		}

		public VirtualInstrument VI { get; private set; }

		internal AttributeToken<bool> NeedsTypePropAttributeToken { get; private set; }

		private MarkingCommand CurrentCommand { get; set; }

		internal MarkNodesNeedTypePropVisitor(VirtualInstrument vi)
		{
			NeedsTypePropAttributeToken = vi.CreateAttributeToken<bool>();
			VI = vi;
			CurrentCommand = MarkingCommand.MarkOnlyThis;
		}

		public void ClearAllNodesNeedTypeProp()
		{
			CurrentCommand = MarkingCommand.ClearAll;
			VI.AcceptVisitor(this);
		}

		public void ClearThisNodeNeedsTypeProp(Node node)
		{
			CurrentCommand = MarkingCommand.ClearThis;
			node.AcceptVisitor(this);
		}

		public bool IsThisNodeMarkedNeedsTypeProp(Node node)
		{
			return node.GetAttribute(NeedsTypePropAttributeToken);
		}

		public void MarkAllNodesNeedTypeProp()
		{
			CurrentCommand = MarkingCommand.MarkAll;
			VI.AcceptVisitor(this);
		}

		public void MarkOnlyThisNodeNeedsTypeProp(Node node)
		{
			CurrentCommand = MarkingCommand.MarkOnlyThis;
			node.AcceptVisitor(this);
		}

		public void MarkThisNodeNeedsTypeProp(Node node)
		{
			CurrentCommand = MarkingCommand.MarkUp;
			node.AcceptVisitor(this);
		}

		protected override void VisitBorderNode(BorderNode borderNode)
		{
			VisitNode(borderNode);
			if (CurrentCommand == MarkingCommand.MarkOnlyThis && borderNode.ParentNode != null && BorderNode.IsInput(borderNode))
			{
				borderNode.ParentNode.AcceptVisitor(this);
			}
		}

		protected override void VisitDiagram(Diagram diagram)
		{
			VisitNode(diagram);
			if (CurrentCommand != MarkingCommand.ClearAll && CurrentCommand != MarkingCommand.MarkAll)
			{
				return;
			}
			foreach (Node node in diagram.Nodes)
			{
				node.AcceptVisitor(this);
			}
		}

		protected override void VisitLeftShiftRegister(LeftShiftRegister leftShiftRegister)
		{
			VisitBorderNode(leftShiftRegister);
		}

		protected override void VisitNode(Node node)
		{
			if (CurrentCommand == MarkingCommand.ClearThis || CurrentCommand == MarkingCommand.ClearAll)
			{
				node.SetAttribute(NeedsTypePropAttributeToken, value: false);
			}
			else
			{
				node.SetAttribute(NeedsTypePropAttributeToken, value: true);
			}
			if (CurrentCommand == MarkingCommand.MarkUp && node.ParentNode != null)
			{
				node.ParentNode.AcceptVisitor(this);
			}
		}

		protected override void VisitRightShiftRegister(RightShiftRegister rightShiftRegister)
		{
			VisitBorderNode(rightShiftRegister);
		}

		protected override void VisitStructure(Structure structure)
		{
			VisitNode(structure);
			if (CurrentCommand != MarkingCommand.ClearAll && CurrentCommand != MarkingCommand.MarkAll)
			{
				return;
			}
			foreach (Diagram diagram in structure.Diagrams)
			{
				diagram.AcceptVisitor(this);
			}
			foreach (BorderNode borderNode in structure.BorderNodes)
			{
				borderNode.AcceptVisitor(this);
			}
		}
	}

	private class SemanticAnalysisNodeMessagePairVisitor : NodeVisitor
	{
		private SemanticAnalyzer Analyzer { get; set; }

		private bool IncludeWarnings { get; set; }

		private List<SemanticAnalysisNodeMessagePair> NodeMessagePairList { get; set; }

		internal SemanticAnalysisNodeMessagePairVisitor(SemanticAnalyzer analyzer, bool includeWarnings)
		{
			Analyzer = analyzer;
			IncludeWarnings = includeWarnings;
			NodeMessagePairList = new List<SemanticAnalysisNodeMessagePair>();
		}

		public List<SemanticAnalysisNodeMessagePair> CreateNodeMessagePairList()
		{
			Analyzer.VI.AcceptVisitor(this);
			return NodeMessagePairList;
		}

		private void CopyNodeMessages(Node node)
		{
			SemanticUserMessageCollection semanticUserMessages = node.GetSemanticUserMessages(Analyzer);
			foreach (SemanticUserMessage message in semanticUserMessages.Messages)
			{
				if (message.Severity == SemanticUserMessageSeverity.Error || (message.Severity == SemanticUserMessageSeverity.Warning && IncludeWarnings))
				{
					NodeMessagePairList.Add(new SemanticAnalysisNodeMessagePair(node, message));
				}
			}
		}

		private void CopyTerminalsMessages(Node node)
		{
			foreach (Terminal terminal in node.Terminals)
			{
				SemanticUserMessageCollection semanticUserMessages = terminal.GetSemanticUserMessages(Analyzer);
				foreach (SemanticUserMessage message2 in semanticUserMessages.Messages)
				{
					if (message2.Severity == SemanticUserMessageSeverity.Error || (message2.Severity == SemanticUserMessageSeverity.Warning && IncludeWarnings))
					{
						SemanticUserMessage message = new SemanticUserMessage(message2.Severity, message2.Category, message2.ResourceID, "Terminal at index " + terminal.Index + ": " + message2.Description);
						NodeMessagePairList.Add(new SemanticAnalysisNodeMessagePair(node, message));
					}
				}
			}
		}

		protected override void VisitDiagram(Diagram diagram)
		{
			CopyNodeMessages(diagram);
			foreach (Node node in diagram.Nodes)
			{
				node.AcceptVisitor(this);
			}
		}

		protected override void VisitNode(Node node)
		{
			CopyNodeMessages(node);
			CopyTerminalsMessages(node);
		}

		protected override void VisitStructure(Structure structure)
		{
			CopyNodeMessages(structure);
			foreach (Diagram diagram in structure.Diagrams)
			{
				diagram.AcceptVisitor(this);
			}
			foreach (BorderNode borderNode in structure.BorderNodes)
			{
				borderNode.AcceptVisitor(this);
			}
		}
	}

	public bool FullTypeProp { get; set; }

	private MarkNodesNeedTypePropVisitor MarkVisitor { get; set; }

	public bool TypePropagationFullCycleNeeded { get; set; }

	private AttributeToken<SemanticUserMessageCollection> UserMessagesAttributeToken { get; set; }

	public VirtualInstrument VI { get; private set; }

	public IAnalyzerTarget Target { get; private set; }

	public SemanticAnalyzer(VirtualInstrument vi, IAnalyzerTarget target)
	{
		vi.VerifyArgumentIsNotNull("vi");
		target.VerifyArgumentIsNotNull("target");
		VI = vi;
		Target = target;
		UserMessagesAttributeToken = vi.CreateAttributeToken<SemanticUserMessageCollection>();
		MarkVisitor = new MarkNodesNeedTypePropVisitor(vi);
	}

	public bool AnyErrors()
	{
		return VI.GetSemanticUserMessages(this).AnyErrorInThisNodeOrItsChildren;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<SemanticAnalysisNodeMessagePair> ListAllNodeUserMessages(bool includeWarnings)
	{
		SemanticAnalysisNodeMessagePairVisitor semanticAnalysisNodeMessagePairVisitor = new SemanticAnalysisNodeMessagePairVisitor(this, includeWarnings);
		return semanticAnalysisNodeMessagePairVisitor.CreateNodeMessagePairList();
	}

	public SemanticUserMessageCollection GetNodeUserMessages(Node node)
	{
		return node.GetAttribute(UserMessagesAttributeToken);
	}

	public SemanticUserMessageCollection GetDataItemUserMessages(DataItem dataItem)
	{
		return dataItem.GetAttribute(UserMessagesAttributeToken);
	}

	public SemanticUserMessageCollection GetTerminalUserMessages(Terminal terminal)
	{
		return terminal.GetAttribute(UserMessagesAttributeToken);
	}

	internal void ClearAllNodesNeedTypeProp()
	{
		MarkVisitor.ClearAllNodesNeedTypeProp();
	}

	internal void ClearThisNodeNeedsTypeProp(Node node)
	{
		MarkVisitor.ClearThisNodeNeedsTypeProp(node);
	}

	public bool IsThisNodeMarkedNeedsTypeProp(Node node)
	{
		return MarkVisitor.IsThisNodeMarkedNeedsTypeProp(node);
	}

	internal void MarkAllNodesNeedTypeProp()
	{
		MarkVisitor.MarkAllNodesNeedTypeProp();
	}

	internal void MarkOnlyThisNodeNeedsTypeProp(Node node)
	{
		MarkVisitor.MarkOnlyThisNodeNeedsTypeProp(node);
	}

	public void MarkThisNodeNeedsTypeProp(Node node)
	{
		MarkVisitor.MarkThisNodeNeedsTypeProp(node);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM005:BranchVariableMustBeInRangeOfCondition", Justification = "TODO")]
	public SemanticUserMessageCollection CheckSemantics()
	{
		TypePropagationFullCycleNeeded = true;
		FullTypeProp = true;
		if (FullTypeProp)
		{
			MarkAllNodesNeedTypeProp();
		}
		ComputeDataItemCompiledNames();
		uint num = 0u;
		while (TypePropagationFullCycleNeeded)
		{
			TypePropagationFullCycleNeeded = false;
			num++;
			if (num > 5)
			{
				break;
			}
			DirectionVerifyingVisitor visitor = new DirectionVerifyingVisitor(this);
			VI.AcceptVisitor(visitor);
			CycleMarkingVisitor visitor2 = new CycleMarkingVisitor(this);
			VI.AcceptVisitor(visitor2);
			ExecutionOrderSortingVisitor executionOrderSortingVisitor = new ExecutionOrderSortingVisitor(VI);
			executionOrderSortingVisitor.CycleBreakingNodeSelector = new CycleBreakingNodeSelector(this);
			VI.AcceptVisitor(executionOrderSortingVisitor);
			InternalTypePropagationVisitor visitor3 = new InternalTypePropagationVisitor(this);
			VI.AcceptVisitor(visitor3);
			ErrorPropagationVisitor visitor4 = new ErrorPropagationVisitor(this);
			VI.AcceptVisitor(visitor4);
		}
		return GetNodeUserMessages(VI);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM005:BranchVariableMustBeInRangeOfCondition", Justification = "TODO")]
	public SemanticUserMessageCollection PropagateTypesAfterTransforms(SparseAttributeToken<bool> modifiedNodesToken)
	{
		TypePropagationFullCycleNeeded = true;
		if (modifiedNodesToken == null)
		{
			FullTypeProp = true;
			MarkAllNodesNeedTypeProp();
		}
		else
		{
			FullTypeProp = false;
		}
		ComputeDataItemCompiledNames();
		uint num = 0u;
		while (TypePropagationFullCycleNeeded)
		{
			TypePropagationFullCycleNeeded = false;
			num++;
			if (num > 5)
			{
				break;
			}
			ExecutionOrderSortingVisitor executionOrderSortingVisitor = new ExecutionOrderSortingVisitor(VI);
			if (modifiedNodesToken == null)
			{
				executionOrderSortingVisitor.SortVI();
			}
			else
			{
				foreach (Diagram item in ModifiedDiagrams(VI, modifiedNodesToken))
				{
					executionOrderSortingVisitor.SortDiagram(item);
					if (item.GetAttribute(modifiedNodesToken))
					{
						MarkThisNodeNeedsTypeProp(item);
						item.SetAttribute(modifiedNodesToken, value: false);
					}
					foreach (Node item2 in item.Nodes.Where((Node n) => n.GetAttribute(modifiedNodesToken)))
					{
						MarkThisNodeNeedsTypeProp(item2);
						item2.SetAttribute(modifiedNodesToken, value: false);
						if (!(item2 is Structure structure))
						{
							continue;
						}
						foreach (BorderNode borderNode in structure.BorderNodes)
						{
							if (borderNode.GetAttribute(modifiedNodesToken))
							{
								MarkThisNodeNeedsTypeProp(borderNode);
								borderNode.SetAttribute(modifiedNodesToken, value: false);
							}
						}
					}
				}
			}
			InternalTypePropagationVisitor visitor = new InternalTypePropagationVisitor(this);
			VI.AcceptVisitor(visitor);
			ErrorPropagationVisitor visitor2 = new ErrorPropagationVisitor(this);
			VI.AcceptVisitor(visitor2);
		}
		return GetNodeUserMessages(VI);
	}

	internal static List<Diagram> ModifiedDiagrams(VirtualInstrument vi, SparseAttributeToken<bool> modifiedNodesToken)
	{
		vi.VerifyArgumentIsNotNull("vi");
		modifiedNodesToken.VerifyArgumentIsNotNull("modifiedNodesToken");
		List<Diagram> list = new List<Diagram>();
		List<Diagram> list2 = new List<Diagram>();
		list2.AddRange(vi.Diagrams);
		while (list2.Count > 0)
		{
			Diagram diagram = list2.Last();
			list2.RemoveAt(list2.Count - 1);
			foreach (Structure item in diagram.Nodes.Where((Node n) => n is Structure))
			{
				list2.AddRange(item.Diagrams);
				if (item.BorderNodes.Any((BorderNode n) => n.GetAttribute(modifiedNodesToken)))
				{
					item.SetAttribute(modifiedNodesToken, value: true);
				}
			}
			if (diagram.GetAttribute(modifiedNodesToken) || diagram.ParentNode.GetAttribute(modifiedNodesToken) || diagram.Nodes.Any((Node n) => n.GetAttribute(modifiedNodesToken)))
			{
				list.Add(diagram);
			}
		}
		return list;
	}

	private void ComputeDataItemCompiledNames()
	{
		HashSet<string> hashSet = new HashSet<string>(Target.GetReservedPropertyNames());
		foreach (DataItem dataItem in VI.DataItems)
		{
			string text = Target.ConvertToValidCompiledName(dataItem.Name.ToString());
			string text2 = text;
			int num = 2;
			while (hashSet.Contains(text2))
			{
				text2 = text + num.ToString(CultureInfo.InvariantCulture);
				num++;
			}
			hashSet.Add(text2);
			dataItem.CompiledName = text2;
		}
	}
}
