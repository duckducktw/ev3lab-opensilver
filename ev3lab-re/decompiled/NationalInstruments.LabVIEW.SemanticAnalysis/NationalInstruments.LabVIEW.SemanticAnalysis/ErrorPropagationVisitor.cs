using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ErrorPropagationVisitor : NodeVisitor
{
	public SemanticAnalyzer CallingSemanticAnalyzer { get; private set; }

	public IAnalyzerTarget Target { get; private set; }

	internal ErrorPropagationVisitor(SemanticAnalyzer semanticAnalyzer)
	{
		CallingSemanticAnalyzer = semanticAnalyzer;
		Target = semanticAnalyzer.Target;
	}

	private void AddToTypePropErrorsForParentNode(Node node, SemanticUserMessageCollection errorsToAdd)
	{
		SemanticUserMessageCollection semanticUserMessages = node.ParentNode.GetSemanticUserMessages(CallingSemanticAnalyzer);
		semanticUserMessages.AnyErrorInThisNodeOrItsChildren |= errorsToAdd.AnyErrorInThisNodeOrItsChildren;
		semanticUserMessages.AnyWarningInThisNodeOrItsChildren |= errorsToAdd.AnyWarningInThisNodeOrItsChildren;
	}

	private void ClearPropagatedErrors(Node node)
	{
		SemanticUserMessageCollection semanticUserMessages = node.GetSemanticUserMessages(CallingSemanticAnalyzer);
		semanticUserMessages.AnyErrorInThisNodeOrItsChildren = false;
		semanticUserMessages.AnyWarningInThisNodeOrItsChildren = false;
	}

	internal static SemanticUserMessage CopyCompareResultToTerminalError(CopyCompareResult compareResult)
	{
		switch (compareResult)
		{
		case CopyCompareResult.UpcastRequired:
		case CopyCompareResult.ConversionRequired:
			return TerminalUserMessages.TypeConversion;
		case CopyCompareResult.ClassConflict:
			return TerminalUserMessages.ClassConflict;
		case CopyCompareResult.TypeConflict:
			return TerminalUserMessages.TypeConflict;
		case CopyCompareResult.DimensionConflict:
			return TerminalUserMessages.DimensionConflict;
		default:
			return SemanticUserMessage.NoError;
		}
	}

	public void PropagateErrors()
	{
		VisitStructure(CallingSemanticAnalyzer.VI);
		PropagateDataItemMessagesToVI();
	}

	private void PropagateDataItemMessagesToVI()
	{
		VirtualInstrument vI = CallingSemanticAnalyzer.VI;
		bool flag = false;
		bool flag2 = false;
		foreach (DataItem dataItem in vI.DataItems)
		{
			SemanticUserMessageCollection semanticUserMessages = dataItem.GetSemanticUserMessages(CallingSemanticAnalyzer);
			if (semanticUserMessages.AreAnyMessagesSet(SemanticUserMessageSeverity.Warning))
			{
				semanticUserMessages.AnyWarningInThisNodeOrItsChildren = true;
				flag2 = true;
			}
			if (semanticUserMessages.AreAnyMessagesSet(SemanticUserMessageSeverity.Error))
			{
				semanticUserMessages.AnyErrorInThisNodeOrItsChildren = true;
				flag = true;
			}
		}
		SemanticUserMessageCollection semanticUserMessages2 = vI.GetSemanticUserMessages(CallingSemanticAnalyzer);
		if (flag)
		{
			semanticUserMessages2.AnyErrorInThisNodeOrItsChildren = true;
		}
		if (flag2)
		{
			semanticUserMessages2.AnyWarningInThisNodeOrItsChildren = true;
		}
	}

	private SemanticUserMessageCollection SetNodeErrors(Node node, bool visitTerminals)
	{
		bool flag = false;
		bool flag2 = false;
		if (visitTerminals)
		{
			foreach (Terminal terminal in node.Terminals)
			{
				SemanticUserMessageCollection semanticUserMessages = terminal.GetSemanticUserMessages(CallingSemanticAnalyzer);
				bool flag3 = semanticUserMessages.AreAnyMessagesSet(SemanticUserMessageSeverity.Warning);
				bool flag4 = semanticUserMessages.AreAnyMessagesSet(SemanticUserMessageSeverity.Error);
				if (!flag4 && terminal.Direction == Direction.Input && InternalTypePropagationVisitor.ContainsVoid(terminal.DataType))
				{
					semanticUserMessages.AddMessage(TerminalUserMessages.VoidType);
					flag4 = true;
				}
				flag |= flag3;
				flag2 |= flag4;
			}
		}
		SemanticUserMessageCollection semanticUserMessages2 = node.GetSemanticUserMessages(CallingSemanticAnalyzer);
		flag |= semanticUserMessages2.AreAnyMessagesSet(SemanticUserMessageSeverity.Warning);
		flag2 |= semanticUserMessages2.AreAnyMessagesSet(SemanticUserMessageSeverity.Error);
		if (flag)
		{
			semanticUserMessages2.AnyWarningInThisNodeOrItsChildren = true;
		}
		if (flag2)
		{
			semanticUserMessages2.AnyErrorInThisNodeOrItsChildren = true;
		}
		return semanticUserMessages2;
	}

	protected override void VisitBuildArrayNode(BuildArrayNode buildArrayNode)
	{
		bool concatenateInputs = false;
		int arrayRank = buildArrayNode.ArrayOutTerminal.DataType.GetArrayRank();
		int numberOfInputs = buildArrayNode.NumberOfInputs;
		for (int i = 0; i < numberOfInputs; i++)
		{
			IDataType dataType = buildArrayNode.GetInputTerminal(i).DataType;
			int num = 0;
			if (dataType.IsArray)
			{
				num = dataType.GetArrayRank();
			}
			if (num == arrayRank)
			{
				concatenateInputs = true;
				break;
			}
		}
		buildArrayNode.ConcatenateInputs = concatenateInputs;
		VisitNode(buildArrayNode);
	}

	protected override void VisitDiagram(Diagram diagram)
	{
		ClearPropagatedErrors(diagram);
		foreach (Node node in diagram.Nodes)
		{
			node.AcceptVisitor(this);
		}
		AddToTypePropErrorsForParentNode(diagram, SetNodeErrors(diagram, visitTerminals: false));
	}

	protected override void VisitNode(Node node)
	{
		ClearPropagatedErrors(node);
		VisitTerminals(node);
		AddToTypePropErrorsForParentNode(node, SetNodeErrors(node, visitTerminals: true));
	}

	protected override void VisitStructure(Structure structure)
	{
		ClearPropagatedErrors(structure);
		foreach (BorderNode borderNode in structure.BorderNodes)
		{
			borderNode.AcceptVisitor(this);
		}
		foreach (Diagram diagram in structure.Diagrams)
		{
			diagram.AcceptVisitor(this);
		}
		SemanticUserMessageCollection errorsToAdd = SetNodeErrors(structure, visitTerminals: false);
		if (structure.ParentNode != null)
		{
			AddToTypePropErrorsForParentNode(structure, errorsToAdd);
		}
	}

	protected void VisitTerminals(Node node)
	{
		foreach (Terminal terminal in node.Terminals)
		{
			if (!Terminal.IsInput(terminal) || !terminal.IsConnected || terminal.DataType.Equals(terminal.ConnectedTerminal.DataType))
			{
				continue;
			}
			SemanticUserMessage semanticUserMessage = CopyCompareResultToTerminalError(Target.CompareTypesForCopy(terminal.ConnectedTerminal.DataType, terminal.DataType));
			if (semanticUserMessage != SemanticUserMessage.NoError)
			{
				SemanticUserMessageCollection semanticUserMessages = terminal.GetSemanticUserMessages(CallingSemanticAnalyzer);
				if (!semanticUserMessages.AreAnyMessagesSet(SemanticUserMessageCategory.TypeOrSemantic))
				{
					semanticUserMessages.AddMessage(semanticUserMessage);
				}
				else if (semanticUserMessage.Severity == SemanticUserMessageSeverity.Error)
				{
					semanticUserMessages.ClearMessages(SemanticUserMessageCategory.TypeOrSemantic);
					semanticUserMessages.AddMessage(semanticUserMessage);
				}
			}
		}
	}

	protected override void VisitVirtualInstrument(VirtualInstrument virtualInstrument)
	{
		PropagateErrors();
	}

	protected override void VisitWire(Wire wire)
	{
		ClearPropagatedErrors(wire);
		AddToTypePropErrorsForParentNode(wire, SetNodeErrors(wire, visitTerminals: false));
	}
}
