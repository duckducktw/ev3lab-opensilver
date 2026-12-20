using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.LabVIEW.Compiler.Interfaces;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.SemanticAnalysis;
using NationalInstruments.LabVIEW.VI.Modeling;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.DFIRVIModelTranslation;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public class SemanticAnalysisReflectionVisitor : IVirtualInstrumentVisitor, IElementVisitor
{
	public static readonly string TypePropCategoryString = "Type Propagation";

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument ModelVI { get; set; }

	private DFIRVIModelMap ModelMap { get; set; }

	private SemanticAnalyzer TypePropVisitor { get; set; }

	public ElementVisitorBaseCalling BaseCalling => ElementVisitorBaseCalling.None;

	public SemanticAnalysisReflectionVisitor(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument modelVI, DFIRVIModelMap map, SemanticAnalyzer typePropVisitor)
	{
		modelVI.VerifyArgumentIsNotNull("modelVI");
		map.VerifyArgumentIsNotNull("dfirBuilder");
		typePropVisitor.VerifyArgumentIsNotNull("typePropVisitor");
		ModelVI = modelVI;
		ModelMap = map;
		TypePropVisitor = typePropVisitor;
		modelVI.MessageScope.AllMessages.ClearByCategory(TypePropCategoryString);
	}

	public static MessageSeverity TranslateMessageSeverity(NationalInstruments.LabVIEW.SemanticAnalysis.SemanticUserMessageSeverity messageSeverity)
	{
		return messageSeverity switch
		{
			NationalInstruments.LabVIEW.SemanticAnalysis.SemanticUserMessageSeverity.Error => MessageSeverity.Error, 
			NationalInstruments.LabVIEW.SemanticAnalysis.SemanticUserMessageSeverity.Information => MessageSeverity.Information, 
			NationalInstruments.LabVIEW.SemanticAnalysis.SemanticUserMessageSeverity.Warning => MessageSeverity.Warning, 
			_ => throw new ArgumentOutOfRangeException("messageSeverity", "MessageSeverity has an invalid enum value, " + messageSeverity), 
		};
	}

	internal void CopyNodeErrors(Element element)
	{
		NationalInstruments.LabVIEW.DFIR.Node dFIRNode = ModelMap.GetDFIRNode(element);
		SemanticUserMessageCollection semanticUserMessages = dFIRNode.GetSemanticUserMessages(TypePropVisitor);
		foreach (SemanticUserMessage message in semanticUserMessages.Messages)
		{
			if ((message != CommonNodeUserMessages.MemberOfDataCycle || element is NationalInstruments.SourceModel.Modeling.Wire) && message != WireSpecificUserMessages.CycleBackedge)
			{
				element.Messages.Add(new Message(element, TranslateMessageSeverity(message.Severity), TypePropCategoryString, 0, message.ToString()));
			}
		}
	}

	internal void CopyDataItemErrors(NationalInstruments.LabVIEW.VI.SourceModel.DataItem dataItem)
	{
		NationalInstruments.LabVIEW.DFIR.DataItem dFIRDataItem = ModelMap.GetDFIRDataItem(dataItem);
		SemanticUserMessageCollection semanticUserMessages = dFIRDataItem.GetSemanticUserMessages(TypePropVisitor);
		foreach (SemanticUserMessage message in semanticUserMessages.Messages)
		{
			dataItem.Messages.Add(new Message(dataItem, TranslateMessageSeverity(message.Severity), TypePropCategoryString, 0, message.ToString()));
		}
	}

	internal void CopyTerminalsTypesAndErrors(Connectable node)
	{
		foreach (NationalInstruments.SourceModel.Modeling.Terminal item in node.Terminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => t.DataType != X3SequenceWireDataType.DataType))
		{
			NationalInstruments.LabVIEW.DFIR.Terminal dFIRTerminal = ModelMap.GetDFIRTerminal(item);
			CopyTerminalTypeAndErrors(item, dFIRTerminal);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void CopyTerminalTypeAndErrors(NationalInstruments.SourceModel.Modeling.Terminal sourceTerminal, NationalInstruments.LabVIEW.DFIR.Terminal dfirTerminal)
	{
		if (!(sourceTerminal is ConfigurableMethodTerminal) && sourceTerminal.DataType != dfirTerminal.DataType)
		{
			sourceTerminal.DataType = dfirTerminal.DataType;
		}
		SemanticUserMessageCollection semanticUserMessages = dfirTerminal.GetSemanticUserMessages(TypePropVisitor);
		foreach (SemanticUserMessage message in semanticUserMessages.Messages)
		{
			if (message == TerminalUserMessages.TypeConversion)
			{
				continue;
			}
			if (message is TerminalTypeConflictUserMessage)
			{
				IDataType dataType = dfirTerminal.ConnectedTerminal.DataType;
				TerminalTypeConflictUserMessage terminalTypeConflictUserMessage = message as TerminalTypeConflictUserMessage;
				sourceTerminal.Messages.Add(new TypeMismatchMessage(sourceTerminal, TranslateMessageSeverity(message.Severity), TypePropCategoryString, 0, terminalTypeConflictUserMessage.GetErrorString(dataType, sourceTerminal.DataType)));
				continue;
			}
			string text;
			if (message is TerminalConnectionUserMessage)
			{
				TerminalConnectionUserMessage terminalConnectionUserMessage = message as TerminalConnectionUserMessage;
				text = terminalConnectionUserMessage.GetErrorString(dfirTerminal.Direction);
			}
			else
			{
				text = message.ToString();
			}
			sourceTerminal.Messages.Add(new Message(sourceTerminal, TranslateMessageSeverity(message.Severity), TypePropCategoryString, 0, text));
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dfir", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
	protected void CopyNodeErrorsForMultipleDFIRNodes(Element modelElement, IEnumerable<NationalInstruments.LabVIEW.DFIR.Node> dfirNodes)
	{
		SemanticUserMessageCollection semanticUserMessages = dfirNodes.First().GetSemanticUserMessages(TypePropVisitor);
		foreach (NationalInstruments.LabVIEW.DFIR.Node item in dfirNodes.Skip(1))
		{
			SemanticUserMessageCollection semanticUserMessages2 = item.GetSemanticUserMessages(TypePropVisitor);
			foreach (SemanticUserMessage message in semanticUserMessages2.Messages)
			{
				semanticUserMessages.AddMessage(message);
			}
		}
		foreach (SemanticUserMessage message2 in semanticUserMessages.Messages)
		{
			modelElement.Messages.Add(new Message(modelElement, TranslateMessageSeverity(message2.Severity), TypePropCategoryString, 0, message2.ToString()));
		}
	}

	internal static bool TypeContainsVoid(IDataType type)
	{
		if (type.IsArray)
		{
			return TypeContainsVoid(type.GetElementType());
		}
		return type.Equals(BuiltinDataType.Void);
	}

	public static bool MatchInput(NationalInstruments.SourceModel.Modeling.Terminal terminal)
	{
		return terminal.Direction == NationalInstruments.SourceModel.Modeling.Direction.Input;
	}

	public static bool MatchOutput(NationalInstruments.SourceModel.Modeling.Terminal terminal)
	{
		return terminal.Direction == NationalInstruments.SourceModel.Modeling.Direction.Output;
	}

	internal static NationalInstruments.SourceModel.Modeling.Direction TranslateDirection(NationalInstruments.LabVIEW.DFIR.Direction direction)
	{
		return direction switch
		{
			NationalInstruments.LabVIEW.DFIR.Direction.Input => NationalInstruments.SourceModel.Modeling.Direction.Input, 
			NationalInstruments.LabVIEW.DFIR.Direction.Output => NationalInstruments.SourceModel.Modeling.Direction.Output, 
			NationalInstruments.LabVIEW.DFIR.Direction.Conflict => NationalInstruments.SourceModel.Modeling.Direction.Conflict, 
			NationalInstruments.LabVIEW.DFIR.Direction.NoDirection => NationalInstruments.SourceModel.Modeling.Direction.None, 
			_ => NationalInstruments.SourceModel.Modeling.Direction.Unknown, 
		};
	}

	public void VisitArrayIndex(ArrayIndex arrayIndex)
	{
		if (!(ModelMap.GetDFIRNode(arrayIndex) is ArrayIndexNode arrayIndexNode))
		{
			arrayIndex.Messages.Add(new Message(arrayIndex, MessageSeverity.Error, TypePropCategoryString, 0, "Error in reporting type propagation errors.  Cannot find DFIR equivalent of " + arrayIndex));
			return;
		}
		int rank = arrayIndex.Rank;
		int numberOfDimensions = arrayIndexNode.NumberOfDimensions;
		if (rank != numberOfDimensions)
		{
			arrayIndex.Rank = numberOfDimensions;
			if (rank < numberOfDimensions)
			{
				for (int i = 0; i < arrayIndex.VerticalChunkCount; i++)
				{
					for (int j = rank; j < numberOfDimensions; j++)
					{
						ModelMap.MapTerminal(arrayIndex.GetIndexTerminal(i, j), arrayIndexNode.GetIndexTerminal(i, j));
					}
				}
			}
		}
		VisitNode(arrayIndex);
	}

	public void VisitArraySubset(ArraySubset arraySubset)
	{
		if (!(ModelMap.GetDFIRNode(arraySubset) is ArraySubsetNode arraySubsetNode))
		{
			arraySubset.Messages.Add(new Message(arraySubset, MessageSeverity.Error, TypePropCategoryString, 0, "Error in reporting type propagation errors.  Cannot find DFIR equivalent of " + arraySubset));
			return;
		}
		int rank = arraySubset.Rank;
		int numberOfDimensions = arraySubsetNode.NumberOfDimensions;
		if (rank != numberOfDimensions)
		{
			arraySubset.Rank = numberOfDimensions;
			if (rank < numberOfDimensions)
			{
				for (int i = rank; i < numberOfDimensions; i++)
				{
					ModelMap.MapTerminal(arraySubset.GetIndexTerminal(i), arraySubsetNode.GetIndexTerminal(i));
					ModelMap.MapTerminal(arraySubset.GetLengthTerminal(i), arraySubsetNode.GetLengthTerminal(i));
				}
			}
		}
		VisitNode(arraySubset);
	}

	public void VisitBlockDiagram(BlockDiagram blockDiagram)
	{
		VisitDiagram(blockDiagram);
	}

	public void VisitBorderNode(NationalInstruments.SourceModel.Modeling.BorderNode borderNode)
	{
		VisitConnectable(borderNode);
	}

	public void VisitBuildArray(BuildArray buildArray)
	{
		VisitNode(buildArray);
	}

	public void VisitBundle(Bundle bundle)
	{
		bundle.Messages.Add(new Message(bundle, MessageSeverity.Error, TypePropCategoryString, 0, "Type Propagation on this node is not supported ."));
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitCaseDiagram(CaseDiagram diagram)
	{
		VisitDiagram(diagram);
	}

	public void VisitCaseSelector(NationalInstruments.LabVIEW.VI.SourceModel.CaseSelector caseSelector)
	{
		VisitCaseTunnel(caseSelector);
	}

	public void VisitCaseStructure(NationalInstruments.LabVIEW.VI.SourceModel.CaseStructure caseStructure)
	{
		VisitCaseStructureCore(caseStructure, caseStructure.SelectorType);
	}

	private void VisitCaseStructureCore(NationalInstruments.LabVIEW.VI.SourceModel.CaseStructure caseStructure, IDataType oldSelectorType)
	{
		VisitStructure(caseStructure);
		IDataType selectorType = caseStructure.SelectorType;
		if (oldSelectorType.Equals(selectorType))
		{
			return;
		}
		if (!(ModelMap.GetDFIRNode(caseStructure) is NationalInstruments.LabVIEW.DFIR.CaseStructure caseStructure2))
		{
			caseStructure.Messages.Add(new Message(caseStructure, MessageSeverity.Error, TypePropCategoryString, 0, "Error in reporting type propagation errors.  Cannot find DFIR equivalent of " + caseStructure));
			return;
		}
		foreach (CaseDiagram nestedDiagram in caseStructure.NestedDiagrams)
		{
			NationalInstruments.LabVIEW.DFIR.Diagram dfirDiagram = ModelMap.GetDFIRNode(nestedDiagram) as NationalInstruments.LabVIEW.DFIR.Diagram;
			if (dfirDiagram == null)
			{
				nestedDiagram.Messages.Add(new Message(nestedDiagram, MessageSeverity.Error, TypePropCategoryString, 0, "Error in reporting type propagation errors.  Cannot find DFIR equivalent of " + nestedDiagram));
				continue;
			}
			IEnumerable<DataRange> ranges = from range in caseStructure2.Selector.Ranges
				where range.DiagramIndex == dfirDiagram.Index
				select range.Range;
			nestedDiagram.Ranges = ranges;
		}
		int defaultDiagramIndex = caseStructure2.Selector.DefaultDiagramIndex;
		if (defaultDiagramIndex >= 0)
		{
			NationalInstruments.LabVIEW.DFIR.Diagram node = caseStructure2.Diagrams[defaultDiagramIndex];
			if (ModelMap.GetModelElement(node) is CaseDiagram caseDiagram2 && caseDiagram2 != caseStructure.DefaultCase)
			{
				caseStructure.DefaultCase = caseDiagram2;
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableCaseStructure(ConfigurableCaseStructure configurableCaseStructure)
	{
		IDataType selectorType = configurableCaseStructure.SelectorType;
		configurableCaseStructure.SelectorType = ((NationalInstruments.LabVIEW.DFIR.CaseStructure)ModelMap.GetDFIRNode(configurableCaseStructure)).Selector.GetOuterTerminal(0).DataType;
		VisitCaseStructureCore(configurableCaseStructure, selectorType);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableFlatCaseStructure(ConfigurableFlatCaseStructure configurableFlatCaseStructure)
	{
		VisitConfigurableCaseStructure(configurableFlatCaseStructure);
	}

	public void VisitCaseTunnel(CaseTunnel caseTunnel)
	{
		VisitTunnel(caseTunnel);
	}

	public void VisitComparisonNode(ComparisonNode comparisonNode)
	{
		VisitNode(comparisonNode);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConnectable(Connectable node)
	{
		VisitElement(node);
		CopyTerminalsTypesAndErrors(node);
	}

	public void VisitConcatenateStrings(ConcatenateStrings concatenateStrings)
	{
		VisitNode(concatenateStrings);
	}

	public void VisitDataAccessor(NationalInstruments.LabVIEW.VI.SourceModel.DataAccessor dataAccessor)
	{
		VisitNode(dataAccessor);
	}

	public void VisitDataItem(NationalInstruments.LabVIEW.VI.SourceModel.DataItem dataItem)
	{
		NationalInstruments.LabVIEW.DFIR.DataItem dFIRDataItem = ModelMap.GetDFIRDataItem(dataItem);
		if (!dataItem.DataType.Equals(dFIRDataItem.DataType))
		{
			dataItem.DataType = dFIRDataItem.DataType;
		}
		if (TypeContainsVoid(dFIRDataItem.DataType))
		{
			dataItem.Messages.Add(new Message(dataItem, MessageSeverity.Error, TypePropCategoryString, 0, "Data type is undefined."));
		}
		if (dataItem.CompiledName != dFIRDataItem.CompiledName)
		{
			dataItem.CompiledName = dFIRDataItem.CompiledName;
		}
		CopyDataItemErrors(dataItem);
	}

	public void VisitDecimateArray(DecimateArray decimateArray)
	{
		VisitNode(decimateArray);
	}

	public void VisitDecomposedPluginNode(NationalInstruments.SourceModel.Modeling.Node pluginNode)
	{
		PluginNodeTerminalAssociator plugInNodeTerminalAssociator = ModelMap.GetPlugInNodeTerminalAssociator(pluginNode);
		CopyPlugInNodeInputTerminalTypesAndErrors(pluginNode, plugInNodeTerminalAssociator, out var nodeProblem, out var terminalProblem);
		if (nodeProblem)
		{
			SemanticUserMessage scriptedNodeHasErrors = PluginNodeUserMessages.ScriptedNodeHasErrors;
			pluginNode.Messages.Add(new Message(pluginNode, TranslateMessageSeverity(scriptedNodeHasErrors.Severity), TypePropCategoryString, 0, scriptedNodeHasErrors.ToString()));
		}
		if (terminalProblem)
		{
			SemanticUserMessage scriptedTypeError = PluginNodeUserMessages.ScriptedTypeError;
			pluginNode.Messages.Add(new Message(pluginNode, TranslateMessageSeverity(scriptedTypeError.Severity), TypePropCategoryString, 0, scriptedTypeError.ToString()));
		}
		CopyPlugInNodeOutputTypes(pluginNode, plugInNodeTerminalAssociator);
	}

	private void CopyPlugInNodeInputTerminalTypesAndErrors(NationalInstruments.SourceModel.Modeling.Node plugInNode, PluginNodeTerminalAssociator associator, out bool nodeProblem, out bool terminalProblem)
	{
		HashSet<NationalInstruments.LabVIEW.DFIR.Terminal> hashSet = new HashSet<NationalInstruments.LabVIEW.DFIR.Terminal>();
		foreach (NationalInstruments.SourceModel.Modeling.Terminal outputTerminal in plugInNode.OutputTerminals)
		{
			List<NationalInstruments.LabVIEW.DFIR.Terminal> associatedTerminalsByName = associator.GetAssociatedTerminalsByName(outputTerminal.Name);
			hashSet.AddRange(associatedTerminalsByName);
		}
		nodeProblem = false;
		terminalProblem = false;
		foreach (NationalInstruments.SourceModel.Modeling.Terminal inputTerminal in plugInNode.InputTerminals)
		{
			List<NationalInstruments.LabVIEW.DFIR.Terminal> associatedTerminalsByName2 = associator.GetAssociatedTerminalsByName(inputTerminal.Name);
			if (associatedTerminalsByName2.Count > 0)
			{
				SearchDownstreamForErrors(associatedTerminalsByName2, hashSet, ref terminalProblem, ref nodeProblem);
				NationalInstruments.LabVIEW.DFIR.Terminal terminal = associatedTerminalsByName2.FirstOrDefault((NationalInstruments.LabVIEW.DFIR.Terminal t) => t.GetSemanticUserMessages(TypePropVisitor).AreAnyMessagesSet(NationalInstruments.LabVIEW.SemanticAnalysis.SemanticUserMessageSeverity.Error));
				if (terminal == null)
				{
					terminal = associatedTerminalsByName2.First();
				}
				CopyTerminalTypeAndErrors(inputTerminal, terminal);
			}
			else if (inputTerminal.ConnectedTerminal != null)
			{
				Element parent = inputTerminal.ConnectedTerminal.Parent;
				NationalInstruments.LabVIEW.DFIR.Wire wire = (NationalInstruments.LabVIEW.DFIR.Wire)ModelMap.GetDFIRNode(parent);
				NationalInstruments.LabVIEW.DFIR.Terminal terminal2 = wire.Terminals.FirstOrDefault(NationalInstruments.LabVIEW.DFIR.Terminal.IsInput);
				if (terminal2 != null)
				{
					IDataType dataType = terminal2.DataType;
					if (inputTerminal.DataType != dataType)
					{
						inputTerminal.DataType = dataType;
					}
				}
			}
			else
			{
				SemanticUserMessage requiredTerminalUnconnected = TerminalUserMessages.RequiredTerminalUnconnected;
				inputTerminal.Messages.Add(new Message(inputTerminal, TranslateMessageSeverity(requiredTerminalUnconnected.Severity), TypePropCategoryString, 0, requiredTerminalUnconnected.ToString()));
			}
		}
	}

	private static void CopyPlugInNodeOutputTypes(NationalInstruments.SourceModel.Modeling.Node plugInNode, PluginNodeTerminalAssociator associator)
	{
		foreach (NationalInstruments.SourceModel.Modeling.Terminal outputTerminal in plugInNode.OutputTerminals)
		{
			List<NationalInstruments.LabVIEW.DFIR.Terminal> associatedTerminalsByName = associator.GetAssociatedTerminalsByName(outputTerminal.Name);
			IDataType dataType = BuiltinDataType.Void;
			if (associatedTerminalsByName.Count > 0)
			{
				dataType = associatedTerminalsByName.First().DataType;
			}
			else
			{
				string associatedInputFromOutputTerminalName = associator.GetAssociatedInputFromOutputTerminalName(outputTerminal.Name);
				if (associatedInputFromOutputTerminalName != null && plugInNode.TryGetTerminal(associatedInputFromOutputTerminalName, out var terminal))
				{
					dataType = terminal.DataType;
				}
			}
			if (outputTerminal.DataType != dataType)
			{
				outputTerminal.DataType = dataType;
			}
		}
	}

	private void SearchDownstreamForErrors(List<NationalInstruments.LabVIEW.DFIR.Terminal> startingPlugInNodeTerminals, HashSet<NationalInstruments.LabVIEW.DFIR.Terminal> endTerminals, ref bool typeError, ref bool nodeError)
	{
		List<NationalInstruments.LabVIEW.DFIR.Terminal> list = new List<NationalInstruments.LabVIEW.DFIR.Terminal>();
		HashSet<NationalInstruments.LabVIEW.DFIR.Terminal> hashSet = new HashSet<NationalInstruments.LabVIEW.DFIR.Terminal>();
		int num = 0;
		bool flag = false;
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal startingPlugInNodeTerminal in startingPlugInNodeTerminals)
		{
			flag |= startingPlugInNodeTerminal.GetSemanticUserMessages(TypePropVisitor).AreAnyMessagesSet(NationalInstruments.LabVIEW.SemanticAnalysis.SemanticUserMessageSeverity.Error);
			hashSet.Add(startingPlugInNodeTerminal);
			list.Add(startingPlugInNodeTerminal);
			num++;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (flag && nodeError)
			{
				break;
			}
			NationalInstruments.LabVIEW.DFIR.Node parentNode = list[i].ParentNode;
			if (!nodeError && parentNode.GetSemanticUserMessages(TypePropVisitor).AreAnyMessagesSet(NationalInstruments.LabVIEW.SemanticAnalysis.SemanticUserMessageSeverity.Error))
			{
				nodeError = true;
			}
			if (i >= num && !flag)
			{
				NationalInstruments.LabVIEW.DFIR.Terminal terminal = list[i];
				if (terminal.GetSemanticUserMessages(TypePropVisitor).AreAnyMessagesSet(NationalInstruments.LabVIEW.SemanticAnalysis.SemanticUserMessageSeverity.Error))
				{
					flag = true;
					startingPlugInNodeTerminals[0].GetSemanticUserMessages(TypePropVisitor).AddMessage(TerminalUserMessages.PossibleTypeConflict);
					typeError = true;
				}
			}
			foreach (NationalInstruments.LabVIEW.DFIR.Terminal item in parentNode.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsConnectedOutput))
			{
				if (!endTerminals.Contains(item))
				{
					NationalInstruments.LabVIEW.DFIR.Terminal connectedTerminal = item.ConnectedTerminal;
					if (!hashSet.Contains(connectedTerminal))
					{
						hashSet.Add(connectedTerminal);
						list.Add(connectedTerminal);
					}
				}
			}
		}
	}

	public void VisitDeleteFromArray(DeleteFromArray deleteFromArray)
	{
		if (!(ModelMap.GetDFIRNode(deleteFromArray) is DeleteFromArrayNode deleteFromArrayNode))
		{
			deleteFromArray.Messages.Add(new Message(deleteFromArray, MessageSeverity.Error, TypePropCategoryString, 0, "Error in reporting type propagation errors.  Cannot find DFIR equivalent of " + deleteFromArray));
			return;
		}
		int rank = deleteFromArray.Rank;
		int numberOfDimensions = deleteFromArrayNode.NumberOfDimensions;
		if (rank != numberOfDimensions)
		{
			deleteFromArray.Rank = numberOfDimensions;
			if (rank < numberOfDimensions)
			{
				for (int i = rank; i < numberOfDimensions; i++)
				{
					ModelMap.MapTerminal(deleteFromArray.GetIndexTerminal(i), deleteFromArrayNode.GetIndexTerminal(i));
				}
			}
		}
		VisitNode(deleteFromArray);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitXamlElement(XamlElement proxy)
	{
		proxy.Messages.Add(new Message(proxy, MessageSeverity.Error, TypePropCategoryString, 0, "Type Propagation on this node is not supported ."));
	}

	public void VisitDiagram(NationalInstruments.SourceModel.Modeling.Diagram diagram)
	{
		foreach (NationalInstruments.SourceModel.Modeling.Node node in diagram.Nodes)
		{
			node.AcceptVisitor(this);
		}
		foreach (NationalInstruments.SourceModel.Modeling.Wire wire in diagram.Wires)
		{
			wire.AcceptVisitor(this);
		}
	}

	public void VisitElement(Element element)
	{
		CopyNodeErrors(element);
	}

	public void VisitFlatSequence(FlatSequence flatSequence)
	{
		FlatSequenceFrame flatSequenceFrame = ModelMap.GetDFIRNode(flatSequence) as FlatSequenceFrame;
		if (flatSequenceFrame == null)
		{
			flatSequence.Messages.Add(new Message(flatSequence, MessageSeverity.Error, TypePropCategoryString, 0, "Error in reporting type propagation errors.  Cannot find DFIR equivalent of " + flatSequence));
		}
		else
		{
			List<NationalInstruments.LabVIEW.DFIR.Node> list = new List<NationalInstruments.LabVIEW.DFIR.Node>(flatSequence.NestedDiagrams.Count);
			while (flatSequenceFrame != null)
			{
				list.Add(flatSequenceFrame);
				flatSequenceFrame = flatSequenceFrame.NextFrame;
			}
			CopyNodeErrorsForMultipleDFIRNodes(flatSequence, list);
		}
		VisitStructureComponents(flatSequence);
	}

	public void VisitFlatSequenceTunnel(FlatSequenceTunnel tunnel)
	{
		if (tunnel.Relationship == BorderNodeRelationship.SiblingToSibling)
		{
			if (!(ModelMap.GetDFIRNode(tunnel) is SiblingTunnel siblingTunnel))
			{
				tunnel.Messages.Add(new Message(tunnel, MessageSeverity.Error, TypePropCategoryString, 0, "Error in reporting type propagation errors.  Cannot find DFIR equivalent of " + tunnel));
			}
			else
			{
				SemanticUserMessageCollection semanticUserMessages = siblingTunnel.GetSemanticUserMessages(TypePropVisitor);
				SemanticUserMessageCollection semanticUserMessages2 = siblingTunnel.Sibling.GetSemanticUserMessages(TypePropVisitor);
				foreach (SemanticUserMessage message in semanticUserMessages2.Messages)
				{
					semanticUserMessages.AddMessage(message);
				}
			}
		}
		VisitTunnel(tunnel);
	}

	public void VisitForLoop(NationalInstruments.LabVIEW.VI.SourceModel.ForLoop forLoop)
	{
		VisitLoop(forLoop);
	}

	public void VisitFormatIntoString(FormatIntoString formatIntoString)
	{
		VisitNode(formatIntoString);
	}

	public void VisitFrontPanel(FrontPanel frontPanel)
	{
		frontPanel.Messages.Add(new Message(frontPanel, MessageSeverity.Error, TypePropCategoryString, 0, "Type Propagation on this node is not supported ."));
	}

	public void VisitIcon(Icon icon)
	{
		icon.Messages.Add(new Message(icon, MessageSeverity.Error, TypePropCategoryString, 0, "Type Propagation on this node is not supported ."));
	}

	public void VisitInitializeArray(InitializeArray initializeArray)
	{
		VisitNode(initializeArray);
	}

	public void VisitInRangeAndCoerce(InRangeAndCoerce inRangeAndCoerce)
	{
		VisitComparisonNode(inRangeAndCoerce);
	}

	public void VisitInsertIntoArray(InsertIntoArray insertIntoArray)
	{
		if (!(ModelMap.GetDFIRNode(insertIntoArray) is InsertIntoArrayNode insertIntoArrayNode))
		{
			insertIntoArray.Messages.Add(new Message(insertIntoArray, MessageSeverity.Error, TypePropCategoryString, 0, "Error in reporting type propagation errors.  Cannot find DFIR equivalent of " + insertIntoArray));
			return;
		}
		int rank = insertIntoArray.Rank;
		int numberOfDimensions = insertIntoArrayNode.NumberOfDimensions;
		if (rank != numberOfDimensions)
		{
			insertIntoArray.Rank = numberOfDimensions;
			if (rank < numberOfDimensions)
			{
				for (int i = rank; i < numberOfDimensions; i++)
				{
					ModelMap.MapTerminal(insertIntoArray.GetIndexTerminal(i), insertIntoArrayNode.GetIndexTerminal(i));
				}
			}
		}
		VisitNode(insertIntoArray);
	}

	public void VisitInterleaveArray(InterleaveArray interleaveArray)
	{
		VisitNode(interleaveArray);
	}

	public void VisitIsEqual(IsEqual isEqual)
	{
		VisitComparisonNode(isEqual);
	}

	public void VisitIsGreater(IsGreater isGreater)
	{
		VisitComparisonNode(isGreater);
	}

	public void VisitIsGreaterOrEqual(IsGreaterOrEqual isGreaterOrEqual)
	{
		VisitComparisonNode(isGreaterOrEqual);
	}

	public void VisitIsLess(IsLess isLess)
	{
		VisitComparisonNode(isLess);
	}

	public void VisitIsLessOrEqual(IsLessOrEqual isLessOrEqual)
	{
		VisitComparisonNode(isLessOrEqual);
	}

	public void VisitIsNotEqual(IsNotEqual isNotEqual)
	{
		VisitComparisonNode(isNotEqual);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitLeftShiftRegister(NationalInstruments.LabVIEW.VI.SourceModel.LeftShiftRegister leftRegister)
	{
		VisitBorderNode(leftRegister);
	}

	public void VisitLiteral(Literal literal)
	{
		VisitNode(literal);
	}

	public void VisitLoop(NationalInstruments.LabVIEW.VI.SourceModel.Loop loop)
	{
		VisitStructure(loop);
	}

	public void VisitLoopCondition(NationalInstruments.LabVIEW.VI.SourceModel.LoopCondition loopCondition)
	{
		VisitNode(loopCondition);
	}

	public void VisitLoopCount(LoopCount loopCount)
	{
		VisitBorderNode(loopCount);
	}

	public void VisitLoopIteration(LoopIteration loopIteration)
	{
		VisitNode(loopIteration);
	}

	public void VisitLoopTunnel(LoopTunnel loopTunnel)
	{
		VisitTunnel(loopTunnel);
	}

	public void VisitConfigurableLoopTunnel(ConfigurableLoopTunnel configurableLoopTunnel)
	{
		VisitLoopTunnel(configurableLoopTunnel);
	}

	public void VisitConfigurableCaseTunnel(ConfigurableCaseTunnel configurableCaseTunnel)
	{
		VisitCaseTunnel(configurableCaseTunnel);
	}

	public void VisitMaxAndMin(MaxAndMin maxAndMin)
	{
		VisitNode(maxAndMin);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitMergeScript(MergeScript script)
	{
		script.Messages.Add(new Message(script, MessageSeverity.Error, TypePropCategoryString, 0, "Type Propagation on this node is not supported ."));
	}

	public void VisitMethodCall(NationalInstruments.LabVIEW.VI.SourceModel.MethodCall callStatic)
	{
		if (!(ModelMap.GetDFIRNode(callStatic) is NationalInstruments.LabVIEW.DFIR.MethodCall methodCall))
		{
			callStatic.Messages.Add(new Message(callStatic, MessageSeverity.Error, TypePropCategoryString, 0, "Error in reporting type propagation errors.  Cannot find DFIR equivalent of " + callStatic));
			return;
		}
		if (methodCall.Terminals.Count != callStatic.Terminals.Count)
		{
			callStatic.Messages.Add(new Message(callStatic, MessageSeverity.Error, TypePropCategoryString, 0, "Error in MethodCall.  The node appears to have an incorrect number of terminals for the method selected."));
		}
		VisitNode(callStatic);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableMethodCall(ConfigurableMethodCall configurableMethodCall)
	{
		if (ModelMap.TryGetDFIRNode(configurableMethodCall) != null)
		{
			if (configurableMethodCall.IsGlobal || configurableMethodCall.IsMathEquation || configurableMethodCall.IsDatalog || configurableMethodCall.IsDatalogStop)
			{
				VisitElement(configurableMethodCall);
			}
			else
			{
				VisitMethodCall(configurableMethodCall);
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitPairedConfigurableMethodCall(PairedConfigurableMethodCall pairedConfigurableMethodCall)
	{
		VisitConfigurableMethodCall(pairedConfigurableMethodCall);
	}

	public void VisitSequenceNode(SequenceNode sequenceNode)
	{
	}

	public void VisitConfigurableWaitFor(ConfigurableWaitFor callStatic)
	{
		VisitMethodCall(callStatic);
	}

	public void VisitConfigurableMegaAccessor(ConfigurableMegaAccessor configurableMegaAccessor)
	{
		CopyTerminalsTypesAndErrors(configurableMegaAccessor);
	}

	public void VisitInterruptsToListenForDataItem(InterruptsToListenForDataItem interruptsToListenForDataItem)
	{
		VisitDataItem(interruptsToListenForDataItem);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitBuiltInConfigurableMethodCall(BuiltInConfigurableMethodCall builtInConfigurableMethodCall)
	{
		VisitConfigurableMethodCall(builtInConfigurableMethodCall);
	}

	public void VisitNamespace(Namespace n)
	{
		n.Messages.Add(new Message(n, MessageSeverity.Error, TypePropCategoryString, 0, "Type Propagation on this node is not supported ."));
	}

	public void VisitNode(NationalInstruments.SourceModel.Modeling.Node node)
	{
		if (node is IDFIRPlugInProvider && ModelMap.TryGetDFIRNode(node) == null)
		{
			VisitDecomposedPluginNode(node);
		}
		else
		{
			VisitConnectable(node);
		}
	}

	public void VisitPrimitive(NationalInstruments.LabVIEW.VI.SourceModel.Primitive primitive)
	{
		VisitNode(primitive);
	}

	public void VisitReplaceArraySubset(ReplaceArraySubset replaceArraySubset)
	{
		if (!(ModelMap.GetDFIRNode(replaceArraySubset) is ReplaceArraySubsetNode replaceArraySubsetNode))
		{
			replaceArraySubset.Messages.Add(new Message(replaceArraySubset, MessageSeverity.Error, TypePropCategoryString, 0, "Error in reporting type propagation errors.  Cannot find DFIR equivalent of " + replaceArraySubset));
			return;
		}
		int rank = replaceArraySubset.Rank;
		int numberOfDimensions = replaceArraySubsetNode.NumberOfDimensions;
		if (rank != numberOfDimensions)
		{
			replaceArraySubset.Rank = numberOfDimensions;
			if (rank < numberOfDimensions)
			{
				for (int i = 0; i < replaceArraySubset.VerticalChunkCount; i++)
				{
					for (int j = rank; j < numberOfDimensions; j++)
					{
						ModelMap.MapTerminal(replaceArraySubset.GetIndexTerminal(i, j), replaceArraySubsetNode.GetIndexTerminal(i, j));
					}
				}
			}
		}
		VisitNode(replaceArraySubset);
	}

	public void VisitReshapeArray(ReshapeArray reshapeArray)
	{
		VisitNode(reshapeArray);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitRightShiftRegister(NationalInstruments.LabVIEW.VI.SourceModel.RightShiftRegister rightRegister)
	{
		VisitBorderNode(rightRegister);
	}

	public void VisitSourceFile(SourceFile sourceFile)
	{
		sourceFile.Messages.Add(new Message(sourceFile, MessageSeverity.Error, TypePropCategoryString, 0, "Type Propagation on this node is not supported ."));
	}

	public void VisitStructure(NationalInstruments.SourceModel.Modeling.Structure structure)
	{
		CopyNodeErrors(structure);
		VisitStructureComponents(structure);
	}

	private void VisitStructureComponents(NationalInstruments.SourceModel.Modeling.Structure structure)
	{
		foreach (NationalInstruments.SourceModel.Modeling.BorderNode borderNode in structure.BorderNodes)
		{
			borderNode.AcceptVisitor(this);
		}
		foreach (NestedDiagram nestedDiagram in structure.NestedDiagrams)
		{
			nestedDiagram.AcceptVisitor(this);
		}
	}

	public void VisitToMoreSpecificClass(ToMoreSpecificClass toMoreSpecificClass)
	{
		VisitNode(toMoreSpecificClass);
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO - I don't know why this can't be the base type")]
	public void VisitTunnel(NationalInstruments.SourceModel.Modeling.Tunnel tunnel)
	{
		if (tunnel.Terminals.Any((NationalInstruments.SourceModel.Modeling.Terminal t) => t.DataType == X3SequenceWireDataType.DataType))
		{
			return;
		}
		VisitBorderNode(tunnel);
		foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal in tunnel.Terminals)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal dFIRTerminal = ModelMap.GetDFIRTerminal(terminal);
			if (dFIRTerminal != null)
			{
				NationalInstruments.SourceModel.Modeling.Direction direction = TranslateDirection(dFIRTerminal.Direction);
				if (direction != terminal.Direction)
				{
					terminal.Direction = direction;
				}
			}
		}
	}

	public void VisitUnbundle(Unbundle unbundle)
	{
		unbundle.Messages.Add(new Message(unbundle, MessageSeverity.Error, TypePropCategoryString, 0, "Type Propagation on this node is not supported ."));
	}

	public void VisitVINode(VINode viNode)
	{
		viNode.Messages.Add(new Message(viNode, MessageSeverity.Error, TypePropCategoryString, 0, "Type Propagation on this node is not supported ."));
	}

	public void VisitVirtualInstrument(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument vi)
	{
		CopyNodeErrors(vi);
		foreach (NationalInstruments.LabVIEW.VI.SourceModel.DataItem dataItem in vi.DataItems)
		{
			VisitDataItem(dataItem);
		}
		vi.BlockDiagram.AcceptVisitor(this);
	}

	public void VisitWaitMs(WaitMs waitMs)
	{
		VisitNode(waitMs);
	}

	public void VisitWhileLoop(NationalInstruments.LabVIEW.VI.SourceModel.WhileLoop whileLoop)
	{
		VisitStructure(whileLoop);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableWhileLoop(ConfigurableWhileLoop configurableWhileLoop)
	{
		VisitStructure(configurableWhileLoop);
	}

	public void VisitWire(NationalInstruments.SourceModel.Modeling.Wire wire)
	{
		if (!wire.Terminals.Any((NationalInstruments.SourceModel.Modeling.Terminal t) => t.DataType == X3SequenceWireDataType.DataType))
		{
			VisitElement(wire);
		}
	}

	public void VisitComment(Comment comment)
	{
	}

	public void VisitBorderNodeTerminal(BorderNodeTerminal borderNodeTerminal)
	{
		throw new NotSupportedException();
	}

	public void VisitContent(Content content)
	{
		throw new NotSupportedException();
	}

	public void VisitDefinition(Definition definition)
	{
		throw new NotSupportedException();
	}

	public void VisitNestedDiagram(NestedDiagram nestedDiagram)
	{
		VisitDiagram(nestedDiagram);
	}

	public void VisitNodeTerminal(NodeTerminal nodeTerminal)
	{
		throw new NotSupportedException();
	}

	public void VisitRootDiagram(RootDiagram rootDiagram)
	{
		VisitDiagram(rootDiagram);
	}

	public void VisitRootScope(RootScope rootScope)
	{
		throw new NotSupportedException();
	}

	public void VisitScanFromString(ScanFromString scanFromString)
	{
		if (!(ModelMap.GetDFIRNode(scanFromString) is ScanFromStringNode scanFromStringNode))
		{
			scanFromString.Messages.Add(new Message(scanFromString, MessageSeverity.Error, TypePropCategoryString, 0, "Error in reporting type propagation errors.  Cannot find DFIR equivalent of " + scanFromString));
			return;
		}
		int verticalChunkCount = scanFromString.VerticalChunkCount;
		int numberOfChunks = scanFromStringNode.NumberOfChunks;
		if (verticalChunkCount != numberOfChunks)
		{
			scanFromString.SetVerticalChunkCount(numberOfChunks, GrowNodeResizeDirection.Bottom);
			if (verticalChunkCount < numberOfChunks)
			{
				for (int i = verticalChunkCount; i < numberOfChunks; i++)
				{
					ModelMap.MapTerminal(scanFromString.GetDefaultTerminal(i), scanFromStringNode.GetElementDefaultValueTerminal(i));
					ModelMap.MapTerminal(scanFromString.GetOutputTerminal(i), scanFromStringNode.GetElementOutputTerminal(i));
				}
			}
		}
		VisitNode(scanFromString);
	}

	public void VisitScanValue(ScanValue scanValue)
	{
		VisitNode(scanValue);
	}

	public void VisitSimpleStructure(SimpleStructure simpleStructure)
	{
		VisitStructure(simpleStructure);
	}

	public void VisitSimpleTunnel(SimpleTunnel simpleTunnel)
	{
		throw new NotSupportedException();
	}

	public void VisitTerminal(NationalInstruments.SourceModel.Modeling.Terminal terminal)
	{
		throw new NotSupportedException();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableMethodTerminal(ConfigurableMethodTerminal configurableMethodTerminal)
	{
		VisitTerminal(configurableMethodTerminal);
	}

	public void VisitWireJoint(WireJoint wireJoint)
	{
		throw new NotSupportedException();
	}

	public void VisitWireSegment(WireSegment wireSegment)
	{
		throw new NotSupportedException();
	}

	public void VisitWireTerminal(WireTerminal wireTerminal)
	{
		throw new NotSupportedException();
	}

	public void VisitWireable(Wireable wireable)
	{
		throw new NotSupportedException();
	}

	public void VisitWireableTerminal(WireableTerminal wireableTerminal)
	{
		throw new NotSupportedException();
	}

	public void VisitJoinNumbers(JoinNumbers joinNumbers)
	{
		VisitNode(joinNumbers);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitSplitNumber(SplitNumber splitNumbers)
	{
		VisitNode(splitNumbers);
	}

	public void VisitStartBlock(StartBlock startBlock)
	{
		VisitMethodCall(startBlock);
	}
}
