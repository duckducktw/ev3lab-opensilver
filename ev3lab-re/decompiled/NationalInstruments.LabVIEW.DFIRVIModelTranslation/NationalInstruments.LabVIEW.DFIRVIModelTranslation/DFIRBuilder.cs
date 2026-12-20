using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using NationalInstruments.LabVIEW.Compiler.Interfaces;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.Modeling;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.X3.Shared;
using VirtualMachine.TextCompiler;

namespace NationalInstruments.LabVIEW.DFIRVIModelTranslation;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
public class DFIRBuilder : IVirtualInstrumentVisitor, IElementVisitor
{
	private NationalInstruments.LabVIEW.DFIR.Diagram _currentDiagram;

	private DFIRVIModelMap _map;

	private List<NationalInstruments.SourceModel.Modeling.Wire> _storedWires;

	private List<PluginNode> _nodesToDecompose;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIRVI", Justification = "TODO")]
	public NationalInstruments.LabVIEW.DFIR.VirtualInstrument DFIRVI { get; private set; }

	public DFIRVIModelMap Map => _map;

	public ElementVisitorBaseCalling BaseCalling => ElementVisitorBaseCalling.None;

	public DFIRBuilder()
	{
		_map = new DFIRVIModelMap();
		_storedWires = new List<NationalInstruments.SourceModel.Modeling.Wire>();
		_nodesToDecompose = new List<PluginNode>();
	}

	internal static IDataType TranslateDataType(IDataType dataType)
	{
		dataType = dataType ?? BuiltinDataType.Void;
		return dataType;
	}

	internal static NationalInstruments.LabVIEW.DFIR.Direction TranslateDirection(NationalInstruments.SourceModel.Modeling.Direction direction)
	{
		return direction switch
		{
			NationalInstruments.SourceModel.Modeling.Direction.Input => NationalInstruments.LabVIEW.DFIR.Direction.Input, 
			NationalInstruments.SourceModel.Modeling.Direction.Output => NationalInstruments.LabVIEW.DFIR.Direction.Output, 
			NationalInstruments.SourceModel.Modeling.Direction.Conflict => NationalInstruments.LabVIEW.DFIR.Direction.Conflict, 
			NationalInstruments.SourceModel.Modeling.Direction.None => NationalInstruments.LabVIEW.DFIR.Direction.NoDirection, 
			_ => NationalInstruments.LabVIEW.DFIR.Direction.Unknown, 
		};
	}

	private void ConnectWires()
	{
		ChangeSequenceWiresToOrderConnection();
		foreach (NationalInstruments.SourceModel.Modeling.Wire storedWire in _storedWires)
		{
			List<NationalInstruments.LabVIEW.DFIR.Terminal> list = new List<NationalInstruments.LabVIEW.DFIR.Terminal>();
			List<NationalInstruments.SourceModel.Modeling.Terminal> list2 = new List<NationalInstruments.SourceModel.Modeling.Terminal>();
			foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal2 in storedWire.Terminals)
			{
				if (terminal2.ConnectedTerminal != null)
				{
					list.Add(_map.GetDFIRTerminal(terminal2.ConnectedTerminal));
				}
				else
				{
					list2.Add(terminal2);
				}
			}
			NationalInstruments.LabVIEW.DFIR.Wire wire = NationalInstruments.LabVIEW.DFIR.Wire.Create((NationalInstruments.LabVIEW.DFIR.Diagram)_map.GetDFIRNode(storedWire.Parent), list);
			MapNode(storedWire, wire);
			int num = 0;
			foreach (NationalInstruments.SourceModel.Modeling.Terminal item in storedWire.Terminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => t.ConnectedTerminal != null))
			{
				MapTerminalAndType(item, wire.Terminals[num]);
				num++;
			}
			foreach (NationalInstruments.SourceModel.Modeling.Terminal item2 in list2)
			{
				NationalInstruments.LabVIEW.DFIR.Terminal dfirTerminal = wire.CreateBranch();
				MapTerminalAndType(item2, dfirTerminal);
			}
			int num2 = Enumerable.Count(storedWire.Joints, (WireJoint j) => j.Dangling);
			for (int num3 = 0; num3 < num2; num3++)
			{
				NationalInstruments.LabVIEW.DFIR.Terminal terminal = wire.CreateBranch();
				terminal.DataType = BuiltinDataType.Void;
			}
		}
	}

	private void MapNode(Element element, NationalInstruments.LabVIEW.DFIR.Node node)
	{
		_map.MapNode(element, node);
		if (element is Connectable connectable)
		{
			node.SourceNodeId = connectable.IdentifierPath;
		}
		else
		{
			node.SourceNodeId = string.Empty;
		}
	}

	private void MapTerminalAndType(NationalInstruments.SourceModel.Modeling.Terminal modelTerminal, NationalInstruments.LabVIEW.DFIR.Terminal dfirTerminal)
	{
		_map.MapTerminal(modelTerminal, dfirTerminal);
		dfirTerminal.DataType = TranslateDataType(modelTerminal.DataType);
	}

	private void StandardMapTerminalsAndTypes(Connectable modelNode, NationalInstruments.LabVIEW.DFIR.Node dfirNode)
	{
		int num = 0;
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal item in dfirNode.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsInput))
		{
			MapTerminalAndType(modelNode.InputTerminals[num], item);
			num++;
		}
		num = 0;
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal item2 in dfirNode.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsOutput))
		{
			MapTerminalAndType(modelNode.OutputTerminals[num], item2);
			num++;
		}
	}

	private void StoreWire(NationalInstruments.SourceModel.Modeling.Wire wire)
	{
		_storedWires.Add(wire);
	}

	public void VisitArrayIndex(ArrayIndex arrayIndex)
	{
		ArrayIndexNode arrayIndexNode = ArrayIndexNode.Create(_currentDiagram, arrayIndex.Rank, arrayIndex.VerticalChunkCount);
		arrayIndexNode.NumberOfDimensions = arrayIndex.Rank;
		MapNode(arrayIndex, arrayIndexNode);
		MapTerminalAndType(arrayIndex.GetInputArrayTerminal(), arrayIndexNode.ArrayInTerminal);
		for (int i = 0; i < arrayIndex.VerticalChunkCount; i++)
		{
			MapTerminalAndType(arrayIndex.GetElementTerminal(i), arrayIndexNode.GetElementTerminal(i));
			for (int j = 0; j < arrayIndex.Rank; j++)
			{
				MapTerminalAndType(arrayIndex.GetIndexTerminal(i, j), arrayIndexNode.GetIndexTerminal(i, j));
			}
		}
	}

	public void VisitArraySubset(ArraySubset arraySubset)
	{
		ArraySubsetNode arraySubsetNode = ArraySubsetNode.Create(_currentDiagram, arraySubset.Rank);
		MapNode(arraySubset, arraySubsetNode);
		MapTerminalAndType(arraySubset.GetInputArrayTerminal(), arraySubsetNode.ArrayInTerminal);
		MapTerminalAndType(arraySubset.GetOutputArrayTerminal(), arraySubsetNode.ArrayOutTerminal);
		for (int i = 0; i < arraySubset.Rank; i++)
		{
			MapTerminalAndType(arraySubset.GetIndexTerminal(i), arraySubsetNode.GetIndexTerminal(i));
			MapTerminalAndType(arraySubset.GetLengthTerminal(i), arraySubsetNode.GetLengthTerminal(i));
		}
	}

	public void VisitBlockDiagram(BlockDiagram blockDiagram)
	{
		VisitDiagram(blockDiagram);
	}

	public void VisitBorderNode(NationalInstruments.SourceModel.Modeling.BorderNode borderNode)
	{
		throw new NotImplementedException();
	}

	public void VisitBuildArray(BuildArray buildArray)
	{
		BuildArrayNode buildArrayNode = BuildArrayNode.Create(_currentDiagram, buildArray.VerticalChunkCount, buildArray.ConcatenateInputs);
		MapNode(buildArray, buildArrayNode);
		StandardMapTerminalsAndTypes(buildArray, buildArrayNode);
	}

	public void VisitBundle(Bundle bundle)
	{
		throw new NotImplementedException();
	}

	public void VisitCaseDiagram(CaseDiagram caseDiagram)
	{
		VisitDiagram(caseDiagram);
	}

	public void VisitCaseSelector(NationalInstruments.LabVIEW.VI.SourceModel.CaseSelector caseSelector)
	{
		NationalInstruments.LabVIEW.DFIR.CaseSelector caseSelector2 = (NationalInstruments.LabVIEW.DFIR.CaseSelector)_map.GetDFIRNode(caseSelector);
		MapTerminalAndType(caseSelector.PrimaryOuterTerminal, caseSelector2.GetOuterTerminal(0));
		for (int i = 0; i < caseSelector.CaseStructure.NestedDiagrams.Count; i++)
		{
			MapTerminalAndType(caseSelector.GetPrimaryTerminal(caseSelector.CaseStructure.NestedDiagrams[i]), caseSelector2.GetInnerTerminal(i, 0));
		}
	}

	public void VisitCaseStructure(NationalInstruments.LabVIEW.VI.SourceModel.CaseStructure caseStructure)
	{
		NationalInstruments.LabVIEW.DFIR.CaseStructure caseStructure2 = NationalInstruments.LabVIEW.DFIR.CaseStructure.Create(_currentDiagram);
		MapNode(caseStructure, caseStructure2);
		MapNode(caseStructure.NestedDiagrams[0], caseStructure2.Diagrams[0]);
		for (int i = 1; i < caseStructure.NestedDiagrams.Count; i++)
		{
			NationalInstruments.LabVIEW.DFIR.Diagram node = caseStructure2.CreateDiagram();
			MapNode(caseStructure.NestedDiagrams[i], node);
		}
		foreach (NationalInstruments.SourceModel.Modeling.BorderNode borderNode in caseStructure.BorderNodes)
		{
			if (borderNode is CaseTunnel caseTunnel && caseTunnel != caseStructure.Selector)
			{
				NationalInstruments.LabVIEW.DFIR.Tunnel node2 = caseStructure2.CreateTunnel(TranslateDirection(caseTunnel.PrimaryOuterTerminal.Direction), TunnelIndexingMode.NonIndexing, TranslateDataType(caseTunnel.PrimaryOuterTerminal.DataType), TranslateDataType(caseTunnel.PrimaryInnerTerminals.First().DataType));
				MapNode(caseTunnel, node2);
			}
		}
		if (caseStructure.Selector != null)
		{
			MapNode(caseStructure.Selector, caseStructure2.Selector);
		}
		for (int j = 0; j < caseStructure.NestedDiagrams.Count; j++)
		{
			if (!(caseStructure.NestedDiagrams[j] is CaseDiagram caseDiagram))
			{
				continue;
			}
			foreach (DataRange range in caseDiagram.Ranges)
			{
				caseStructure2.Selector.CreateRange(j, range);
			}
			if (caseDiagram == caseStructure.DefaultCase)
			{
				caseStructure2.Selector.DefaultDiagramIndex = j;
			}
		}
		foreach (NationalInstruments.SourceModel.Modeling.BorderNode borderNode2 in caseStructure.BorderNodes)
		{
			borderNode2.AcceptVisitor(this);
		}
		foreach (NestedDiagram nestedDiagram in caseStructure.NestedDiagrams)
		{
			nestedDiagram.AcceptVisitor(this);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableCaseStructure(ConfigurableCaseStructure configurableCaseStructure)
	{
		VisitCaseStructure(configurableCaseStructure);
		ConnectPairedWireIfPossible(configurableCaseStructure.PairedConfigurableMethodCall, configurableCaseStructure);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableFlatCaseStructure(ConfigurableFlatCaseStructure configurableFlatCaseStructure)
	{
		VisitConfigurableCaseStructure(configurableFlatCaseStructure);
	}

	public void VisitCaseTunnel(CaseTunnel caseTunnel)
	{
		NationalInstruments.LabVIEW.DFIR.Tunnel tunnel = (NationalInstruments.LabVIEW.DFIR.Tunnel)_map.GetDFIRNode(caseTunnel);
		MapTerminalAndType(caseTunnel.PrimaryOuterTerminal, tunnel.GetOuterTerminal(0));
		for (int i = 0; i < tunnel.ParentStructure.Diagrams.Count; i++)
		{
			MapTerminalAndType(caseTunnel.GetPrimaryTerminal(caseTunnel.CaseStructure.NestedDiagrams[i]), tunnel.GetInnerTerminal(i, 0));
		}
	}

	public void VisitComparisonNode(ComparisonNode comparisonNode)
	{
		throw new NotImplementedException();
	}

	public void VisitConcatenateStrings(ConcatenateStrings concatenateStrings)
	{
		ConcatenateNode concatenateNode = ConcatenateNode.Create(_currentDiagram, concatenateStrings.VerticalChunkCount);
		MapNode(concatenateStrings, concatenateNode);
		StandardMapTerminalsAndTypes(concatenateStrings, concatenateNode);
	}

	public void VisitDataAccessor(NationalInstruments.LabVIEW.VI.SourceModel.DataAccessor dataAccessor)
	{
		dataAccessor.DataItem.VerifyArgumentIsNotNull("dataAccessor.DataItem");
		NationalInstruments.LabVIEW.DFIR.DataItem dataItem = DFIRVI.DataItems.Find((NationalInstruments.LabVIEW.DFIR.DataItem d) => d.Name == dataAccessor.DataItemName);
		NationalInstruments.LabVIEW.DFIR.DataAccessor dataAccessor2 = NationalInstruments.LabVIEW.DFIR.DataAccessor.Create(_currentDiagram, dataItem, TranslateDirection(dataAccessor.Direction));
		MapNode(dataAccessor, dataAccessor2);
		MapTerminalAndType(dataAccessor.Terminals[0], dataAccessor2.Terminal);
	}

	public void VisitDataItem(NationalInstruments.LabVIEW.VI.SourceModel.DataItem dataItem)
	{
		if (dataItem.ForCall)
		{
			DataItemConnectorPaneConfiguration configuration = dataItem.CallDirection switch
			{
				ParameterCallDirection.Input => DataItemConnectorPaneConfiguration.Input, 
				ParameterCallDirection.Output => DataItemConnectorPaneConfiguration.Output, 
				ParameterCallDirection.Passthrough => DataItemConnectorPaneConfiguration.InputOutput, 
				_ => throw new ArgumentException("DataItem is ForCall but has invalid CallDirection"), 
			};
			NationalInstruments.LabVIEW.DFIR.DataItem dfirDataItem = DFIRVI.CreateDataItem(dataItem.Name.ToString(), TranslateDataType(dataItem.DataType), dataItem.DefaultValue, dataItem.AdaptToDiagramType, dataItem.BufferSize, dataItem.IsLatched, CollectBindingInfo(dataItem), configuration, dataItem.CallIndex);
			Map.MapDataItem(dataItem, dfirDataItem);
		}
		else
		{
			NationalInstruments.LabVIEW.DFIR.DataItem dfirDataItem2 = DFIRVI.CreateDataItem(dataItem.Name.ToString(), TranslateDataType(dataItem.DataType), dataItem.DefaultValue, dataItem.AdaptToDiagramType, dataItem.BufferSize, dataItem.IsLatched, CollectBindingInfo(dataItem));
			Map.MapDataItem(dataItem, dfirDataItem2);
		}
	}

	public void VisitDecimateArray(DecimateArray decimateArray)
	{
		Decimate1DArrayNode decimate1DArrayNode = Decimate1DArrayNode.Create(_currentDiagram, decimateArray.VerticalChunkCount);
		MapNode(decimateArray, decimate1DArrayNode);
		MapTerminalAndType(decimateArray.GetArrayTerminal(), decimate1DArrayNode.ArrayInTerminal);
		for (int i = 0; i < decimateArray.VerticalChunkCount; i++)
		{
			MapTerminalAndType(decimateArray.GetElementsTerminal(i), decimate1DArrayNode.GetOutputTerminal(i));
		}
	}

	public void VisitDeleteFromArray(DeleteFromArray deleteFromArray)
	{
		DeleteFromArrayNode deleteFromArrayNode = DeleteFromArrayNode.Create(_currentDiagram, deleteFromArray.Rank);
		MapNode(deleteFromArray, deleteFromArrayNode);
		MapTerminalAndType(deleteFromArray.GetInputArrayTerminal(), deleteFromArrayNode.ArrayInTerminal);
		MapTerminalAndType(deleteFromArray.GetLengthTerminal(), deleteFromArrayNode.LengthTerminal);
		MapTerminalAndType(deleteFromArray.GetOutputArrayTerminal(), deleteFromArrayNode.ArrayOutTerminal);
		MapTerminalAndType(deleteFromArray.GetDeletedPortionTerminal(), deleteFromArrayNode.DeletedPortionTerminal);
		for (int i = 0; i < deleteFromArray.Rank; i++)
		{
			MapTerminalAndType(deleteFromArray.GetIndexTerminal(i), deleteFromArrayNode.GetIndexTerminal(i));
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitXamlElement(XamlElement proxy)
	{
		throw new NotImplementedException();
	}

	public void VisitDiagram(NationalInstruments.SourceModel.Modeling.Diagram diagram)
	{
		NationalInstruments.LabVIEW.DFIR.Diagram currentDiagram = (NationalInstruments.LabVIEW.DFIR.Diagram)_map.GetDFIRNode(diagram);
		NationalInstruments.LabVIEW.DFIR.Diagram currentDiagram2 = _currentDiagram;
		_currentDiagram = currentDiagram;
		foreach (NationalInstruments.SourceModel.Modeling.Node node in diagram.Nodes)
		{
			node.AcceptVisitor(this);
		}
		foreach (NationalInstruments.SourceModel.Modeling.Wire wire in diagram.Wires)
		{
			wire.AcceptVisitor(this);
		}
		_currentDiagram = currentDiagram2;
	}

	public void VisitElement(Element element)
	{
		throw new NotImplementedException();
	}

	public void VisitFlatSequence(FlatSequence flatSequence)
	{
		List<FlatSequenceFrame> list = new List<FlatSequenceFrame>(flatSequence.NestedDiagrams.Count);
		NationalInstruments.SourceModel.Modeling.Diagram element = flatSequence.NestedDiagrams.First();
		FlatSequenceFrame flatSequenceFrame = FlatSequenceFrame.Create(_currentDiagram);
		MapNode(flatSequence, flatSequenceFrame);
		MapNode(element, flatSequenceFrame.Diagram);
		list.Add(flatSequenceFrame);
		FlatSequenceFrame previous = flatSequenceFrame;
		foreach (NestedDiagram item in flatSequence.NestedDiagrams.Skip(1))
		{
			FlatSequenceFrame flatSequenceFrame2 = FlatSequenceFrame.Create(_currentDiagram, previous);
			MapNode(item, flatSequenceFrame2.Diagram);
			list.Add(flatSequenceFrame2);
			previous = flatSequenceFrame2;
		}
		foreach (NationalInstruments.SourceModel.Modeling.BorderNode borderNode in flatSequence.BorderNodes)
		{
			if (borderNode is FlatSequenceTunnel flatSequenceTunnel)
			{
				if (flatSequenceTunnel.Relationship == BorderNodeRelationship.AncestorToDescendant)
				{
					_ = flatSequenceTunnel.PrimaryOuterTerminal.Diagram;
					NestedDiagram nestedDiagram = (NestedDiagram)flatSequenceTunnel.PrimaryInnerTerminals.First().Diagram;
					int index = nestedDiagram.Index;
					NationalInstruments.LabVIEW.DFIR.Tunnel tunnel = list[index].CreateTunnel(TranslateDirection(flatSequenceTunnel.PrimaryOuterTerminal.Direction), TunnelIndexingMode.NonIndexing, TranslateDataType(flatSequenceTunnel.PrimaryOuterTerminal.DataType), TranslateDataType(flatSequenceTunnel.PrimaryInnerTerminals.First().DataType));
					MapNode(flatSequenceTunnel, tunnel);
					MapTerminalAndType(flatSequenceTunnel.PrimaryOuterTerminal, tunnel.GetOuterTerminal(0));
					MapTerminalAndType(flatSequenceTunnel.PrimaryInnerTerminals.First(), tunnel.GetInnerTerminal(0, 0));
				}
				else
				{
					int index2 = (flatSequenceTunnel.PrimarySiblingTerminals.ElementAt(0).Diagram as NestedDiagram).Index;
					int index3 = (flatSequenceTunnel.PrimarySiblingTerminals.ElementAt(1).Diagram as NestedDiagram).Index;
					int num;
					int num2;
					NationalInstruments.SourceModel.Modeling.Terminal terminal;
					NationalInstruments.SourceModel.Modeling.Terminal modelTerminal;
					if (index2 < index3)
					{
						num = index2;
						num2 = index3;
						terminal = flatSequenceTunnel.PrimarySiblingTerminals.ElementAt(0);
						modelTerminal = flatSequenceTunnel.PrimarySiblingTerminals.ElementAt(1);
					}
					else
					{
						num = index3;
						num2 = index2;
						terminal = flatSequenceTunnel.PrimarySiblingTerminals.ElementAt(1);
						modelTerminal = flatSequenceTunnel.PrimarySiblingTerminals.ElementAt(0);
					}
					if (num2 - num != 1)
					{
						throw new SanityException("Sibling tunnels can only exist between consecutive frames.");
					}
					SiblingTunnel siblingTunnel = list[num].CreateSiblingTunnels(NationalInstruments.LabVIEW.DFIR.Direction.Output, TunnelIndexingMode.NonIndexing, TranslateDataType(terminal.DataType), TranslateDataType(terminal.DataType));
					SiblingTunnel sibling = siblingTunnel.Sibling;
					NationalInstruments.LabVIEW.DFIR.Wire.Create(_currentDiagram, siblingTunnel.GetOuterTerminal(0), sibling.GetOuterTerminal(0));
					MapNode(flatSequenceTunnel, siblingTunnel);
					MapTerminalAndType(terminal, siblingTunnel.GetInnerTerminal(0, 0));
					MapTerminalAndType(modelTerminal, sibling.GetInnerTerminal(0, 0));
				}
			}
			borderNode.AcceptVisitor(this);
		}
		foreach (NestedDiagram nestedDiagram2 in flatSequence.NestedDiagrams)
		{
			nestedDiagram2.AcceptVisitor(this);
		}
		for (int i = 0; i < flatSequence.NestedDiagrams.Count - 1; i++)
		{
			NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(list[i], list[i + 1]);
		}
	}

	public void VisitFlatSequenceTunnel(FlatSequenceTunnel tunnel)
	{
	}

	public void VisitForLoop(NationalInstruments.LabVIEW.VI.SourceModel.ForLoop forLoop)
	{
		NationalInstruments.LabVIEW.DFIR.ForLoop forLoop2 = ((forLoop.Condition == null) ? NationalInstruments.LabVIEW.DFIR.ForLoop.Create(_currentDiagram) : NationalInstruments.LabVIEW.DFIR.ForLoop.Create(_currentDiagram, forLoop.Condition.ContinueIfTrue ? LoopConditionType.ContinueIfTrue : LoopConditionType.StopIfTrue));
		MapNode(forLoop, forLoop2);
		NationalInstruments.LabVIEW.DFIR.Diagram diagram = forLoop2.Diagram;
		MapNode(forLoop.NestedDiagram, diagram);
		foreach (NationalInstruments.SourceModel.Modeling.BorderNode borderNode in forLoop.BorderNodes)
		{
			if (borderNode is LoopTunnel loopTunnel)
			{
				NationalInstruments.LabVIEW.DFIR.Tunnel node = forLoop2.CreateTunnel(TranslateDirection(loopTunnel.PrimaryOuterTerminal.Direction), loopTunnel.AutoIndex ? TunnelIndexingMode.Indexing : TunnelIndexingMode.NonIndexing, TranslateDataType(loopTunnel.PrimaryOuterTerminal.DataType), TranslateDataType(loopTunnel.PrimaryInnerTerminals.First().DataType));
				MapNode(loopTunnel, node);
			}
		}
		foreach (NationalInstruments.SourceModel.Modeling.BorderNode borderNode2 in forLoop.BorderNodes)
		{
			borderNode2.AcceptVisitor(this);
		}
		forLoop.NestedDiagram.AcceptVisitor(this);
	}

	public void VisitFormatIntoString(FormatIntoString formatIntoString)
	{
		FormatIntoStringNode formatIntoStringNode = FormatIntoStringNode.Create(_currentDiagram, formatIntoString.VerticalChunkCount);
		MapNode(formatIntoString, formatIntoStringNode);
		MapTerminalAndType(formatIntoString.GetInitialStringTerminal(), formatIntoStringNode.InputTerminal);
		MapTerminalAndType(formatIntoString.GetFormatStringTerminal(), formatIntoStringNode.FormatStringTerminal);
		MapTerminalAndType(formatIntoString.GetErrorInTerminal(), formatIntoStringNode.ErrorInputTerminal);
		MapTerminalAndType(formatIntoString.GetResultingStringTerminal(), formatIntoStringNode.OutputTerminal);
		MapTerminalAndType(formatIntoString.GetErrorOutTerminal(), formatIntoStringNode.ErrorOutputTerminal);
		for (int i = 0; i < formatIntoString.VerticalChunkCount; i++)
		{
			MapTerminalAndType(formatIntoString.GetInputTerminal(i), formatIntoStringNode.GetElementInputTerminal(i));
		}
	}

	public void VisitFrontPanel(FrontPanel frontPanel)
	{
		throw new NotImplementedException();
	}

	public void VisitIcon(Icon icon)
	{
		throw new NotImplementedException();
	}

	public void VisitInitializeArray(InitializeArray initializeArray)
	{
		InitializeArrayNode initializeArrayNode = InitializeArrayNode.Create(_currentDiagram, initializeArray.VerticalChunkCount);
		MapNode(initializeArray, initializeArrayNode);
		MapTerminalAndType(initializeArray.GetElementTerminal(), initializeArrayNode.ElementTerminal);
		MapTerminalAndType(initializeArray.GetInitializedArrayTerminal(), initializeArrayNode.ArrayOutTerminal);
		for (int i = 0; i < initializeArray.VerticalChunkCount; i++)
		{
			MapTerminalAndType(initializeArray.GetDimensionSizeTerminal(i), initializeArrayNode.GetDimensionTerminal(i));
		}
	}

	public void VisitInRangeAndCoerce(InRangeAndCoerce inRangeAndCoerce)
	{
		InRangeAndCoercePrimitive inRangeAndCoercePrimitive = InRangeAndCoercePrimitive.Create(_currentDiagram);
		MapNode(inRangeAndCoerce, inRangeAndCoercePrimitive);
		inRangeAndCoercePrimitive.CompareAggregates = inRangeAndCoerce.ComparisonMode == ComparisonMode.CompareAggregates;
		StandardMapTerminalsAndTypes(inRangeAndCoerce, inRangeAndCoercePrimitive);
	}

	public void VisitInsertIntoArray(InsertIntoArray insertIntoArray)
	{
		InsertIntoArrayNode insertIntoArrayNode = InsertIntoArrayNode.Create(_currentDiagram, insertIntoArray.Rank, insertIntoArray.VerticalChunkCount);
		insertIntoArrayNode.NumberOfDimensions = insertIntoArray.Rank;
		MapNode(insertIntoArray, insertIntoArrayNode);
		MapTerminalAndType(insertIntoArray.GetInputArrayTerminal(), insertIntoArrayNode.ArrayInTerminal);
		MapTerminalAndType(insertIntoArray.GetOutputArrayTerminal(), insertIntoArrayNode.ArrayOutTerminal);
		for (int i = 0; i < insertIntoArray.Rank; i++)
		{
			MapTerminalAndType(insertIntoArray.GetIndexTerminal(i), insertIntoArrayNode.GetIndexTerminal(i));
		}
		for (int j = 0; j < insertIntoArray.VerticalChunkCount; j++)
		{
			MapTerminalAndType(insertIntoArray.GetElementTerminal(j), insertIntoArrayNode.GetElementTerminal(j));
		}
	}

	public void VisitInterleaveArray(InterleaveArray interleaveArray)
	{
		InterleaveArrayNode interleaveArrayNode = InterleaveArrayNode.Create(_currentDiagram, interleaveArray.VerticalChunkCount);
		MapNode(interleaveArray, interleaveArrayNode);
		MapTerminalAndType(interleaveArray.GetOutputArrayTerminal(), interleaveArrayNode.ArrayOutTerminal);
		for (int i = 0; i < interleaveArray.VerticalChunkCount; i++)
		{
			MapTerminalAndType(interleaveArray.GetInputArrayTerminal(i), interleaveArrayNode.GetInputTerminal(i));
		}
	}

	public void VisitIsEqual(IsEqual isEqual)
	{
		IsEqualPrimitive isEqualPrimitive = IsEqualPrimitive.Create(_currentDiagram);
		MapNode(isEqual, isEqualPrimitive);
		isEqualPrimitive.CompareAggregates = isEqual.ComparisonMode == ComparisonMode.CompareAggregates;
		StandardMapTerminalsAndTypes(isEqual, isEqualPrimitive);
	}

	public void VisitIsGreater(IsGreater isGreater)
	{
		IsGreaterPrimitive isGreaterPrimitive = IsGreaterPrimitive.Create(_currentDiagram);
		MapNode(isGreater, isGreaterPrimitive);
		isGreaterPrimitive.CompareAggregates = isGreater.ComparisonMode == ComparisonMode.CompareAggregates;
		StandardMapTerminalsAndTypes(isGreater, isGreaterPrimitive);
	}

	public void VisitIsGreaterOrEqual(IsGreaterOrEqual isGreaterOrEqual)
	{
		IsGreaterOrEqualPrimitive isGreaterOrEqualPrimitive = IsGreaterOrEqualPrimitive.Create(_currentDiagram);
		MapNode(isGreaterOrEqual, isGreaterOrEqualPrimitive);
		isGreaterOrEqualPrimitive.CompareAggregates = isGreaterOrEqual.ComparisonMode == ComparisonMode.CompareAggregates;
		StandardMapTerminalsAndTypes(isGreaterOrEqual, isGreaterOrEqualPrimitive);
	}

	public void VisitIsLess(IsLess isLess)
	{
		IsLessPrimitive isLessPrimitive = IsLessPrimitive.Create(_currentDiagram);
		MapNode(isLess, isLessPrimitive);
		isLessPrimitive.CompareAggregates = isLess.ComparisonMode == ComparisonMode.CompareAggregates;
		StandardMapTerminalsAndTypes(isLess, isLessPrimitive);
	}

	public void VisitIsLessOrEqual(IsLessOrEqual isLessOrEqual)
	{
		IsLessOrEqualPrimitive isLessOrEqualPrimitive = IsLessOrEqualPrimitive.Create(_currentDiagram);
		MapNode(isLessOrEqual, isLessOrEqualPrimitive);
		isLessOrEqualPrimitive.CompareAggregates = isLessOrEqual.ComparisonMode == ComparisonMode.CompareAggregates;
		StandardMapTerminalsAndTypes(isLessOrEqual, isLessOrEqualPrimitive);
	}

	public void VisitIsNotEqual(IsNotEqual isNotEqual)
	{
		IsNotEqualPrimitive isNotEqualPrimitive = IsNotEqualPrimitive.Create(_currentDiagram);
		MapNode(isNotEqual, isNotEqualPrimitive);
		isNotEqualPrimitive.CompareAggregates = isNotEqual.ComparisonMode == ComparisonMode.CompareAggregates;
		StandardMapTerminalsAndTypes(isNotEqual, isNotEqualPrimitive);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitLeftShiftRegister(NationalInstruments.LabVIEW.VI.SourceModel.LeftShiftRegister leftRegister)
	{
	}

	public void VisitLiteral(Literal literal)
	{
		Constant constant = Constant.Create(_currentDiagram, literal.Data, literal.DataType);
		MapNode(literal, constant);
		MapTerminalAndType(literal.OutputTerminal, constant.OutputTerminal);
	}

	public void VisitLoop(NationalInstruments.LabVIEW.VI.SourceModel.Loop loop)
	{
		throw new NotImplementedException();
	}

	public void VisitLoopCondition(NationalInstruments.LabVIEW.VI.SourceModel.LoopCondition loopCondition)
	{
		NationalInstruments.LabVIEW.DFIR.LoopCondition loopCondition2 = ((NationalInstruments.LabVIEW.DFIR.Loop)_map.GetDFIRNode(loopCondition.Loop)).LoopCondition;
		MapNode(loopCondition, loopCondition2);
		MapTerminalAndType(loopCondition.InputTerminals[0], loopCondition2.Terminals[0]);
	}

	public void VisitLoopCount(LoopCount loopCount)
	{
		LoopMax loopMax = ((NationalInstruments.LabVIEW.DFIR.ForLoop)_map.GetDFIRNode(loopCount.Parent)).LoopMax;
		MapNode(loopCount, loopMax);
		MapTerminalAndType(loopCount.PrimaryOuterTerminal, loopMax.GetOuterTerminal(0));
		MapTerminalAndType(loopCount.PrimaryInnerTerminals.First(), loopMax.GetInnerTerminal(0, 0));
	}

	public void VisitLoopIteration(LoopIteration loopIteration)
	{
		LoopIndex loopIndex = ((NationalInstruments.LabVIEW.DFIR.Loop)_map.GetDFIRNode(loopIteration.Loop)).LoopIndex;
		MapNode(loopIteration, loopIndex);
		MapTerminalAndType(loopIteration.OutputTerminals[0], loopIndex.Terminals[0]);
	}

	public void VisitLoopTunnel(LoopTunnel loopTunnel)
	{
		NationalInstruments.LabVIEW.DFIR.Tunnel tunnel = (NationalInstruments.LabVIEW.DFIR.Tunnel)_map.GetDFIRNode(loopTunnel);
		MapTerminalAndType(loopTunnel.PrimaryOuterTerminal, tunnel.GetOuterTerminal(0));
		MapTerminalAndType(loopTunnel.PrimaryInnerTerminals.First(), tunnel.GetInnerTerminal(0, 0));
	}

	public void VisitConfigurableLoopTunnel(ConfigurableLoopTunnel configurableLoopTunnel)
	{
		VisitLoopTunnel(configurableLoopTunnel);
	}

	public void VisitConfigurableCaseTunnel(ConfigurableCaseTunnel configurableCaseTunnel)
	{
		VisitCaseTunnel(configurableCaseTunnel);
		NationalInstruments.LabVIEW.DFIR.Node dFIRNode = _map.GetDFIRNode(configurableCaseTunnel);
		SparseAttributeToken<bool> orCreateNamedSparseAttributeToken = dFIRNode.VI.GetOrCreateNamedSparseAttributeToken<bool>("UseDefaultValuesForTunnels");
		dFIRNode.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
	}

	public void VisitMaxAndMin(MaxAndMin maxAndMin)
	{
		MaxAndMinPrimitive maxAndMinPrimitive = MaxAndMinPrimitive.Create(_currentDiagram);
		MapNode(maxAndMin, maxAndMinPrimitive);
		maxAndMinPrimitive.CompareAggregates = maxAndMin.ComparisonMode == ComparisonMode.CompareAggregates;
		StandardMapTerminalsAndTypes(maxAndMin, maxAndMinPrimitive);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitMergeScript(MergeScript script)
	{
		throw new NotImplementedException();
	}

	private void MapMethodCallTerminalsDirectly(NationalInstruments.LabVIEW.VI.SourceModel.MethodCall callStatic, NationalInstruments.LabVIEW.DFIR.MethodCall dfirMethodCall)
	{
		for (int i = 0; i < callStatic.Terminals.Count; i++)
		{
			NationalInstruments.SourceModel.Modeling.Terminal terminal = callStatic.Terminals[i];
			NationalInstruments.LabVIEW.DFIR.Terminal terminal2 = dfirMethodCall.Terminals[i];
			MapTerminalAndType(terminal, terminal2);
			terminal2.Direction = TranslateDirection(terminal.Direction);
		}
	}

	public void VisitMethodCall(NationalInstruments.LabVIEW.VI.SourceModel.MethodCall callStatic)
	{
		IEnumerable<IMethodBase> possibleMethods = callStatic.PossibleMethods;
		List<IMethodBase> list = (from o in possibleMethods
			where o != null
			select (o)).ToList();
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall = NationalInstruments.LabVIEW.DFIR.MethodCall.Create(_currentDiagram, list, callStatic.Terminals.Count, callStatic.Target);
		MapNode(callStatic, methodCall);
		IMethodBase selectedMethod = callStatic.SelectedMethod;
		if (list.Count == 1)
		{
			methodCall.ResolvedOverload = 0;
		}
		else if (selectedMethod != null)
		{
			int num = list.IndexOf(selectedMethod);
			if (num != -1)
			{
				methodCall.ResolvedOverload = num;
			}
		}
		if (methodCall.ResolvedOverload == -1)
		{
			MapMethodCallTerminalsDirectly(callStatic, methodCall);
			return;
		}
		bool flag = true;
		Dictionary<NationalInstruments.SourceModel.Modeling.Terminal, NationalInstruments.LabVIEW.DFIR.Terminal> dictionary = new Dictionary<NationalInstruments.SourceModel.Modeling.Terminal, NationalInstruments.LabVIEW.DFIR.Terminal>();
		int num2 = 0;
		IMethodBase methodBase = methodCall.Overloads[methodCall.ResolvedOverload];
		if (!methodBase.IsStatic)
		{
			string thisPointerName = NationalInstruments.LabVIEW.VI.SourceModel.MethodCall.ThisPointerName;
			NationalInstruments.SourceModel.Modeling.Terminal terminal;
			if (!callStatic.SelectedMethod.IsConstructor)
			{
				string identifier = thisPointerName + " in";
				if (!callStatic.TryGetTerminal(identifier, out terminal))
				{
					flag = false;
				}
				else
				{
					NationalInstruments.LabVIEW.DFIR.Terminal value = methodCall.Terminals[num2++];
					dictionary.Add(terminal, value);
				}
			}
			string identifier2 = thisPointerName + " out";
			if (!callStatic.TryGetTerminal(identifier2, out terminal))
			{
				flag = false;
			}
			else
			{
				NationalInstruments.LabVIEW.DFIR.Terminal value = methodCall.Terminals[num2++];
				dictionary.Add(terminal, value);
			}
		}
		IParameterInfo[] parameters = methodCall.Overloads[methodCall.ResolvedOverload].GetParameters();
		IParameterInfo[] array = parameters;
		foreach (IParameterInfo parameterInfo in array)
		{
			string name = parameterInfo.Name;
			NationalInstruments.SourceModel.Modeling.Terminal terminal2;
			if (NationalInstruments.LabVIEW.DFIR.MethodCall.ParameterNeedsTwoTerminals(parameterInfo))
			{
				string identifier3 = name + " in";
				if (!callStatic.TryGetTerminal(identifier3, out terminal2))
				{
					flag = false;
					break;
				}
				NationalInstruments.LabVIEW.DFIR.Terminal value2 = methodCall.Terminals[num2++];
				dictionary.Add(terminal2, value2);
				string identifier4 = name + " out";
				if (!callStatic.TryGetTerminal(identifier4, out terminal2))
				{
					flag = false;
					break;
				}
				value2 = methodCall.Terminals[num2++];
				dictionary.Add(terminal2, value2);
			}
			else
			{
				if (!callStatic.TryGetTerminal(name, out terminal2))
				{
					flag = false;
					break;
				}
				NationalInstruments.LabVIEW.DFIR.Terminal value2 = methodCall.Terminals[num2++];
				dictionary.Add(terminal2, value2);
			}
		}
		IParameterInfo parameterInfo2 = ((!(methodCall.Overloads[methodCall.ResolvedOverload] is IMethodInfo methodInfo)) ? null : methodInfo.ReturnParameter);
		if (parameterInfo2 != null && parameterInfo2.ParameterType != BuiltinDataType.Void)
		{
			if (!callStatic.TryGetTerminal(parameterInfo2.Name, out var terminal3))
			{
				flag = false;
			}
			else
			{
				NationalInstruments.LabVIEW.DFIR.Terminal value3 = methodCall.Terminals[num2++];
				dictionary.Add(terminal3, value3);
			}
		}
		if (num2 != callStatic.Terminals.Count)
		{
			flag = false;
		}
		if (!flag)
		{
			methodCall.ResolvedOverload = -1;
			MapMethodCallTerminalsDirectly(callStatic, methodCall);
			return;
		}
		methodCall.UpdateTerminals();
		foreach (NationalInstruments.SourceModel.Modeling.Terminal key in dictionary.Keys)
		{
			_map.MapTerminal(key, dictionary[key]);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void VisitConfigurableMethodCall(ConfigurableMethodCall callStatic)
	{
		BlockInfoForDFIR blockInfoForDFIR = callStatic.BlockInfoForDFIR;
		bool flag;
		if (callStatic.SelectedMethod == null)
		{
			flag = false;
		}
		else if (callStatic.IsMathEquation)
		{
			flag = DFIRBuildConfigurableEquation(callStatic, blockInfoForDFIR);
		}
		else if (callStatic.IsDatalog)
		{
			flag = DFIRBuildConfigurableDataLog(callStatic);
		}
		else if (callStatic.IsDatalogStop)
		{
			flag = DFIRBuildConfigurableDataLogStop(callStatic);
		}
		else if (callStatic.IsGlobal)
		{
			flag = DFIRBuildConfigurableGlobal(callStatic, blockInfoForDFIR);
		}
		else
		{
			NationalInstruments.LabVIEW.DFIR.MethodCall methodCall = CreateDFIRMethodCallForConfigurableMethodCall(callStatic, _currentDiagram);
			int num = 0;
			foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal in callStatic.Terminals)
			{
				NationalInstruments.LabVIEW.DFIR.Terminal dfirTerminal = methodCall.Terminals[num++];
				if (!terminal.Connected && terminal is ConfigurableMethodTerminal)
				{
					ConfigurableMethodCallNotConnectedTerminalHelper(_currentDiagram, null, terminal, dfirTerminal, blockInfoForDFIR);
				}
				else
				{
					MapTerminalAndType(terminal, dfirTerminal);
				}
			}
			flag = true;
		}
		if (!flag)
		{
			VisitMethodCall(callStatic);
		}
		NationalInstruments.LabVIEW.DFIR.Node node = Map.TryGetDFIRNode(callStatic);
		if (node != null)
		{
			SparseAttributeToken<bool> orCreateNamedSparseAttributeToken = _currentDiagram.VI.GetOrCreateNamedSparseAttributeToken<bool>("HasExecutionHighlighting");
			node.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
		}
		if (!(callStatic is BuiltInConfigurableMethodCall))
		{
			MarkUnwiredSequenceTerminals(callStatic);
		}
	}

	public void MarkUnwiredSequenceTerminals(Connectable connectable)
	{
		NationalInstruments.LabVIEW.DFIR.Node node = _map.TryGetDFIRNode(connectable);
		if (node != null)
		{
			SparseAttributeToken<bool> orCreateNamedSparseAttributeToken = _currentDiagram.VI.GetOrCreateNamedSparseAttributeToken<bool>("X3UnwiredSequenceOut");
			SparseAttributeToken<bool> orCreateNamedSparseAttributeToken2 = _currentDiagram.VI.GetOrCreateNamedSparseAttributeToken<bool>("X3UnwiredSequenceIn");
			IEnumerable<NationalInstruments.SourceModel.Modeling.Terminal> source = connectable.Terminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => t.DataType == X3SequenceWireDataType.DataType);
			if (source.Count((NationalInstruments.SourceModel.Modeling.Terminal t) => t.Direction == NationalInstruments.SourceModel.Modeling.Direction.Output && t.Connected) == 0)
			{
				node.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
			}
			if (source.Count((NationalInstruments.SourceModel.Modeling.Terminal t) => t.Direction == NationalInstruments.SourceModel.Modeling.Direction.Input && !t.Connected) > 0)
			{
				node.SetAttribute(orCreateNamedSparseAttributeToken2, value: true);
			}
		}
	}

	public void VisitSequenceNode(SequenceNode sequenceNode)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitPairedConfigurableMethodCall(PairedConfigurableMethodCall pairedConfigurableMethodCall)
	{
		VisitConfigurableMethodCall(pairedConfigurableMethodCall);
		ConnectPairedWireIfPossible(pairedConfigurableMethodCall, pairedConfigurableMethodCall.PairedStructure);
	}

	private void ConnectPairedWireIfPossible(PairedConfigurableMethodCall pairedConfigurableMethodCall, ConfigurableCaseStructure configurableCaseStructure)
	{
		NationalInstruments.LabVIEW.DFIR.Node node = Map.TryGetDFIRNode(pairedConfigurableMethodCall);
		NationalInstruments.LabVIEW.DFIR.CaseStructure caseStructure = Map.TryGetDFIRNode(configurableCaseStructure) as NationalInstruments.LabVIEW.DFIR.CaseStructure;
		if (node != null && caseStructure != null)
		{
			if (pairedConfigurableMethodCall.CaseTerminal == null)
			{
				X3Log.DebugLog.WriteLine("CaseTerminal is null in ConnectPairedWireIfPossible - expected on mode change");
				return;
			}
			NationalInstruments.LabVIEW.DFIR.Terminal dFIRTerminal = Map.GetDFIRTerminal(pairedConfigurableMethodCall.CaseTerminal);
			NationalInstruments.LabVIEW.DFIR.Wire.Create(caseStructure.ParentDiagram, caseStructure.Selector.GetOuterTerminal(0), dFIRTerminal);
			NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(node, caseStructure);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Work in progress")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void ConfigurableMethodCallNotConnectedTerminalHelper(NationalInstruments.LabVIEW.DFIR.Diagram currentDiagram, NationalInstruments.LabVIEW.DFIR.WhileLoop dfirLoop, NationalInstruments.SourceModel.Modeling.Terminal modelTerminal, NationalInstruments.LabVIEW.DFIR.Terminal dfirTerminal, BlockInfoForDFIR blockInfoForDFIR)
	{
		if (modelTerminal is ConfigurableMethodTerminal)
		{
			ConfigurableMethodTerminal configurableMethodTerminal = modelTerminal as ConfigurableMethodTerminal;
			bool flag = false;
			bool flag2 = false;
			if (configurableMethodTerminal.Node is BuiltInConfigurableMethodCall builtInConfigurableMethodCall && blockInfoForDFIR.TerminalHasDirective(configurableMethodTerminal.Name, X3TerminalCompilerDirective.LoopIterationCount))
			{
				flag = builtInConfigurableMethodCall.CallType == BuiltInConfigurableMethodCallType.LoopIndex;
				flag2 = builtInConfigurableMethodCall.CallType == BuiltInConfigurableMethodCallType.StopCondition;
			}
			if (!flag && !flag2)
			{
				if (configurableMethodTerminal.Direction == NationalInstruments.SourceModel.Modeling.Direction.Input && configurableMethodTerminal.ConfiguredValue != null)
				{
					if (blockInfoForDFIR.TerminalHasDirective(modelTerminal.Name, X3TerminalCompilerDirective.WaitForIteration) && dfirLoop != null)
					{
						NationalInstruments.LabVIEW.DFIR.Wire.Create(currentDiagram, dfirLoop.LoopIndex.Terminals[0], dfirTerminal);
					}
					else if (blockInfoForDFIR.TerminalHasDirective(modelTerminal.Name, X3TerminalCompilerDirective.InterruptsToListenFor))
					{
						SparseAttributeToken<bool> orCreateNamedSparseAttributeToken = currentDiagram.VI.GetOrCreateNamedSparseAttributeToken<bool>("InterruptTerminal");
						dfirTerminal.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
					}
					else if (blockInfoForDFIR.TerminalHasDirective(modelTerminal.Name, X3TerminalCompilerDirective.InterruptValue))
					{
						SparseAttributeToken<object> orCreateNamedSparseAttributeToken2 = currentDiagram.VI.GetOrCreateNamedSparseAttributeToken<object>("X3LoopInterruptName");
						int num = 0;
						Constant constant = Constant.Create(currentDiagram, num, configurableMethodTerminal.DataType);
						ConfigurableMethodTerminal configurableMethodTerminal2 = configurableMethodTerminal.ConfigurableMethodCall.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => blockInfoForDFIR.TerminalHasDirective(t.Name, X3TerminalCompilerDirective.InterruptName)).First();
						constant.SetAttribute(orCreateNamedSparseAttributeToken2, configurableMethodTerminal2.InMemoryStringConfiguredValue);
						NationalInstruments.LabVIEW.DFIR.Wire.Create(currentDiagram, constant.Terminals[0], dfirTerminal);
					}
					else if (blockInfoForDFIR.TerminalHasDirective(modelTerminal.Name, X3TerminalCompilerDirective.MailboxId))
					{
						SparseAttributeToken<object> orCreateNamedSparseAttributeToken3 = currentDiagram.VI.GetOrCreateNamedSparseAttributeToken<object>("X3UserMailboxName");
						int num2 = 0;
						Constant constant2 = Constant.Create(currentDiagram, num2, configurableMethodTerminal.DataType);
						ConfigurableMethodCall configurableMethodCall = configurableMethodTerminal.ConfigurableMethodCall;
						IDataType dataType = configurableMethodCall.Terminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => blockInfoForDFIR.TerminalHasDirective(t.Name, X3TerminalCompilerDirective.ReceivedMessage)).First().DataType;
						ConfigurableMethodTerminal configurableMethodTerminal3 = configurableMethodTerminal.ConfigurableMethodCall.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => blockInfoForDFIR.TerminalHasDirective(t.Name, X3TerminalCompilerDirective.MessageTitle)).First();
						constant2.SetAttribute(orCreateNamedSparseAttributeToken3, new Tuple<string, IDataType>(configurableMethodTerminal3.InMemoryStringConfiguredValue, dataType));
						NationalInstruments.LabVIEW.DFIR.Wire.Create(currentDiagram, constant2.Terminals[0], dfirTerminal);
					}
					else if (blockInfoForDFIR.TerminalHasDirective(modelTerminal.Name, X3TerminalCompilerDirective.TwoOutputPorts))
					{
						float num3 = MultiMotorPortStringToValue(configurableMethodTerminal.ConfiguredValue);
						Constant constant3 = Constant.Create(currentDiagram, num3, configurableMethodTerminal.DataType);
						NationalInstruments.LabVIEW.DFIR.Wire.Create(currentDiagram, constant3.Terminals[0], dfirTerminal);
					}
					else if (blockInfoForDFIR.TerminalHasDirective(modelTerminal.Name, X3TerminalCompilerDirective.OneOutputPort))
					{
						float num4 = MotorPortStringToValue(configurableMethodTerminal.ConfiguredValue);
						Constant constant4 = Constant.Create(currentDiagram, num4, configurableMethodTerminal.DataType);
						NationalInstruments.LabVIEW.DFIR.Wire.Create(currentDiagram, constant4.Terminals[0], dfirTerminal);
					}
					else if (blockInfoForDFIR.TerminalHasDirective(modelTerminal.Name, X3TerminalCompilerDirective.OneInputPort))
					{
						float num5 = InputPortStringToValue(configurableMethodTerminal.ConfiguredValue);
						Constant constant5 = Constant.Create(currentDiagram, num5, configurableMethodTerminal.DataType);
						NationalInstruments.LabVIEW.DFIR.Wire.Create(currentDiagram, constant5.Terminals[0], dfirTerminal);
					}
					else
					{
						object obj = configurableMethodTerminal.InMemoryConfiguredValue;
						if (obj == WiredValue.Singleton)
						{
							obj = configurableMethodTerminal.DataType.CreateDefaultValue();
						}
						LogicException.Assert(obj != null, "Invalid string");
						Constant constant6 = Constant.Create(currentDiagram, obj, configurableMethodTerminal.DataType);
						NationalInstruments.LabVIEW.DFIR.Wire.Create(currentDiagram, constant6.Terminals[0], dfirTerminal);
					}
				}
				else if (configurableMethodTerminal.Direction == NationalInstruments.SourceModel.Modeling.Direction.Output && blockInfoForDFIR.TerminalHasDirective(modelTerminal.Name, X3TerminalCompilerDirective.Result) && dfirLoop != null)
				{
					NationalInstruments.LabVIEW.DFIR.Wire.Create(currentDiagram, dfirTerminal, dfirLoop.LoopCondition.Terminals[0]);
				}
			}
		}
		MapTerminalAndType(modelTerminal, dfirTerminal);
	}

	private static float InputPortStringToValue(string stringValue)
	{
		float num = 0f;
		if (stringValue.Length == 3)
		{
			string[] array = stringValue.Split(new char[1] { '.' });
			num += 100f * (float)ConverterUtilities.ToData(array[0], BuiltinDataType.Single);
			return num + (float)ConverterUtilities.ToData(array[1], BuiltinDataType.Single);
		}
		if (stringValue.Length == 1)
		{
			return 100f + (float)ConverterUtilities.ToData(stringValue, BuiltinDataType.Single);
		}
		return 100f + (float)ConverterUtilities.ToData("1", BuiltinDataType.Single);
	}

	private static float MotorPortStringToValue(string stringValue)
	{
		float num = 0f;
		if (stringValue.Length == 3)
		{
			char[] separator = new char[1] { '.' };
			string[] array = stringValue.Split(separator);
			num += 100f * (float)ConverterUtilities.ToData(array[0], BuiltinDataType.Single);
			return num + PortStringToValueHelper(array[1]);
		}
		if (stringValue.Length == 1)
		{
			return num + (100f + PortStringToValueHelper(stringValue));
		}
		return num + (100f + PortStringToValueHelper("A"));
	}

	private static float PortStringToValueHelper(string portString)
	{
		float result = 0f;
		switch (portString)
		{
		case "A":
			result = 1f;
			break;
		case "B":
			result = 2f;
			break;
		case "C":
			result = 3f;
			break;
		case "D":
			result = 4f;
			break;
		}
		return result;
	}

	private static float MultiMotorPortStringToValue(string stringValue)
	{
		float num = 0f;
		if (stringValue.Length == 5)
		{
			char[] separator = new char[2] { '.', '+' };
			string[] array = stringValue.Split(separator);
			num += 100f * (float)ConverterUtilities.ToData(array[0], BuiltinDataType.Single);
			num += 10f * PortStringToValueHelper(array[1]);
			return num + PortStringToValueHelper(array[2]);
		}
		if (stringValue.Length == 3)
		{
			char[] separator2 = new char[2] { '.', '+' };
			string[] array2 = stringValue.Split(separator2);
			num += 100f;
			num += 10f * PortStringToValueHelper(array2[0]);
			return num + PortStringToValueHelper(array2[1]);
		}
		num += 100f;
		num += 10f * PortStringToValueHelper("A");
		return num + PortStringToValueHelper("B");
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "dfirMethodCall", Justification = "TODO")]
	private void ConfigurableWaitForConnectedTerminalHelper(NationalInstruments.LabVIEW.DFIR.Diagram currentDiagram, NationalInstruments.LabVIEW.DFIR.MethodCall dfirMethodCall, NationalInstruments.LabVIEW.DFIR.WhileLoop dfirLoop, NationalInstruments.SourceModel.Modeling.Terminal modelTerminal, NationalInstruments.LabVIEW.DFIR.Terminal dfirTerminal)
	{
		if (modelTerminal.DataType != X3SequenceWireDataType.DataType)
		{
			if (modelTerminal.Direction == NationalInstruments.SourceModel.Modeling.Direction.Input)
			{
				NationalInstruments.LabVIEW.DFIR.Tunnel tunnel = dfirLoop.CreateTunnel(TranslateDirection(modelTerminal.Direction), TunnelIndexingMode.NonIndexing, modelTerminal.ConnectedTerminal.DataType, modelTerminal.DataType);
				NationalInstruments.LabVIEW.DFIR.Wire.Create(currentDiagram, tunnel.GetInnerTerminal(0, 0), dfirTerminal);
				MapTerminalAndType(modelTerminal, tunnel.GetOuterTerminal(0));
			}
			else if (modelTerminal.Direction == NationalInstruments.SourceModel.Modeling.Direction.Output)
			{
				NationalInstruments.LabVIEW.DFIR.Tunnel tunnel2 = dfirLoop.CreateTunnel(TranslateDirection(modelTerminal.Direction), TunnelIndexingMode.NonIndexing, modelTerminal.DataType, modelTerminal.ConnectedTerminal.DataType);
				NationalInstruments.LabVIEW.DFIR.Wire.Create(currentDiagram, dfirTerminal, tunnel2.GetInnerTerminal(0, 0));
				MapTerminalAndType(modelTerminal, tunnel2.GetOuterTerminal(0));
			}
		}
	}

	public void VisitConfigurableMegaAccessor(ConfigurableMegaAccessor configurableMegaAccessor)
	{
		foreach (ConfigurableMethodTerminal terminal in configurableMegaAccessor.ConfigurableMethodTerminals)
		{
			ReadOnlyCollection<NationalInstruments.LabVIEW.DFIR.DataItem> dataItems = DFIRVI.DataItems;
			Predicate<NationalInstruments.LabVIEW.DFIR.DataItem> match = (NationalInstruments.LabVIEW.DFIR.DataItem d) => d.Name == terminal.Identifier;
			NationalInstruments.LabVIEW.DFIR.DataItem dataItem = dataItems.Find(match);
			NationalInstruments.LabVIEW.DFIR.DataAccessor dataAccessor = NationalInstruments.LabVIEW.DFIR.DataAccessor.Create(_currentDiagram, dataItem, TranslateDirection(terminal.Direction));
			MapTerminalAndType(terminal, dataAccessor.Terminal);
			if (terminal.ConfiguredValue != null && terminal.Direction == NationalInstruments.SourceModel.Modeling.Direction.Input && !terminal.Connected)
			{
				Constant constant = Constant.Create(_currentDiagram, terminal.InMemoryConfiguredValue, terminal.DataType);
				NationalInstruments.LabVIEW.DFIR.Wire.Create(_currentDiagram, constant.Terminals[0], dataAccessor.Terminal);
			}
		}
	}

	public void VisitInterruptsToListenForDataItem(InterruptsToListenForDataItem interruptsToListenForDataItem)
	{
		VisitDataItem(interruptsToListenForDataItem);
		NationalInstruments.LabVIEW.DFIR.DataItem dFIRDataItem = _map.GetDFIRDataItem(interruptsToListenForDataItem);
		SparseAttributeToken<object> orCreateNamedSparseAttributeToken = dFIRDataItem.ParentVI.GetOrCreateNamedSparseAttributeToken<object>("X3InterruptsToListenForDataItemToken");
		dFIRDataItem.SetAttribute(orCreateNamedSparseAttributeToken, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableWaitFor(ConfigurableWaitFor waitFor)
	{
		VisitConfigurableWaitForCore(waitFor, LoopConditionType.StopIfTrue);
	}

	private void VisitConfigurableWaitForCore(ConfigurableWaitFor waitFor, LoopConditionType loopType)
	{
		if (waitFor.SelectedMethod == null)
		{
			VisitMethodCall(waitFor);
			return;
		}
		BlockInfoForDFIR blockInfoForDFIR = waitFor.BlockInfoForDFIR;
		NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop = NationalInstruments.LabVIEW.DFIR.WhileLoop.Create(_currentDiagram, loopType);
		NationalInstruments.LabVIEW.DFIR.Diagram diagram = whileLoop.Diagrams[0];
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall = CreateDFIRMethodCallForConfigurableMethodCall(waitFor, diagram);
		int num = 0;
		foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal in waitFor.Terminals)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal dfirTerminal = methodCall.Terminals[num++];
			if (!terminal.Connected)
			{
				ConfigurableMethodCallNotConnectedTerminalHelper(diagram, whileLoop, terminal, dfirTerminal, blockInfoForDFIR);
			}
			else
			{
				ConfigurableWaitForConnectedTerminalHelper(diagram, methodCall, whileLoop, terminal, dfirTerminal);
			}
		}
		MarkUnwiredSequenceTerminals(waitFor);
		SparseAttributeToken<bool> orCreateNamedSparseAttributeToken = whileLoop.VI.GetOrCreateNamedSparseAttributeToken<bool>("X3UnwiredSequenceIn");
		if (methodCall.GetAttribute(orCreateNamedSparseAttributeToken))
		{
			whileLoop.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
		}
		orCreateNamedSparseAttributeToken = whileLoop.VI.GetOrCreateNamedSparseAttributeToken<bool>("X3UnwiredSequenceOut");
		if (methodCall.GetAttribute(orCreateNamedSparseAttributeToken))
		{
			whileLoop.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
		}
		orCreateNamedSparseAttributeToken = _currentDiagram.VI.GetOrCreateNamedSparseAttributeToken<bool>("HasExecutionHighlighting");
		methodCall.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
	}

	private NationalInstruments.LabVIEW.DFIR.MethodCall CreateDFIRMethodCallForConfigurableMethodCall(ConfigurableMethodCall callStatic, NationalInstruments.LabVIEW.DFIR.Diagram innerDiagram)
	{
		IEnumerable<IMethodBase> possibleMethods = callStatic.PossibleMethods;
		List<IMethodBase> list = (from o in possibleMethods
			where o != null
			select (o)).ToList();
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall = NationalInstruments.LabVIEW.DFIR.MethodCall.Create(innerDiagram, list, callStatic.Terminals.Count, callStatic.Target);
		MapNode(callStatic, methodCall);
		if (list.Count == 1)
		{
			methodCall.ResolvedOverload = 0;
		}
		else if (list.Count > 1)
		{
			throw new ModelParserException("Configurable Method Call needs to resolve to a single possible overload");
		}
		methodCall.UpdateTerminals();
		return methodCall;
	}

	public void VisitBuiltInConfigurableMethodCall(BuiltInConfigurableMethodCall callStatic)
	{
		VisitConfigurableMethodCall(callStatic);
	}

	public void VisitConfigurableMethodTerminal(ConfigurableMethodTerminal callStatic)
	{
		VisitNodeTerminal(callStatic);
	}

	public void VisitNamespace(Namespace n)
	{
		throw new NotImplementedException();
	}

	public void VisitNode(NationalInstruments.SourceModel.Modeling.Node node)
	{
		if (node is IDFIRPlugInProvider)
		{
			VisitPlugInNode(node);
			return;
		}
		throw new NotImplementedException();
	}

	private void VisitPlugInNode(NationalInstruments.SourceModel.Modeling.Node node)
	{
		string[] array = new string[node.Terminals.Count];
		int num = 0;
		foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal2 in node.Terminals)
		{
			array[num] = terminal2.Name;
			num++;
		}
		IDFIRPlugInProvider iDFIRPlugInProvider = node as IDFIRPlugInProvider;
		IDecomposeImplementation decomposeImplementation = iDFIRPlugInProvider.GetDecomposeImplementation();
		ITypePropagationImplementation typePropagationImplementation = iDFIRPlugInProvider.GetTypePropagationImplementation();
		PluginNode pluginNode = PluginNode.Create(_currentDiagram, decomposeImplementation, typePropagationImplementation, array);
		if (typePropagationImplementation == null)
		{
			_nodesToDecompose.Add(pluginNode);
			Map.MapPlugInNodeTerminalAssociator(node, pluginNode.GetTerminalAssociator());
		}
		else
		{
			MapNode(node, pluginNode);
		}
		num = 0;
		foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal3 in node.Terminals)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal terminal = pluginNode.Terminals[num++];
			terminal.Direction = TranslateDirection(terminal3.Direction);
			MapTerminalAndType(terminal3, terminal);
		}
	}

	public void VisitPrimitive(NationalInstruments.LabVIEW.VI.SourceModel.Primitive primitive)
	{
		NationalInstruments.LabVIEW.DFIR.Primitive primitive2 = NationalInstruments.LabVIEW.DFIR.Primitive.CreatePrimitiveOnDiagram((int)primitive.Kind, _currentDiagram);
		MapNode(primitive, primitive2);
		StandardMapTerminalsAndTypes(primitive, primitive2);
	}

	public void VisitReplaceArraySubset(ReplaceArraySubset replaceArraySubset)
	{
		ReplaceArraySubsetNode replaceArraySubsetNode = ReplaceArraySubsetNode.Create(_currentDiagram, replaceArraySubset.Rank, replaceArraySubset.VerticalChunkCount);
		replaceArraySubsetNode.NumberOfDimensions = replaceArraySubset.Rank;
		MapNode(replaceArraySubset, replaceArraySubsetNode);
		MapTerminalAndType(replaceArraySubset.GetInputArrayTerminal(), replaceArraySubsetNode.ArrayInTerminal);
		MapTerminalAndType(replaceArraySubset.GetOutputArrayTerminal(), replaceArraySubsetNode.ArrayOutTerminal);
		for (int i = 0; i < replaceArraySubset.VerticalChunkCount; i++)
		{
			for (int j = 0; j < replaceArraySubset.Rank; j++)
			{
				MapTerminalAndType(replaceArraySubset.GetIndexTerminal(i, j), replaceArraySubsetNode.GetIndexTerminal(i, j));
			}
			MapTerminalAndType(replaceArraySubset.GetElementTerminal(i), replaceArraySubsetNode.GetElementTerminal(i));
		}
	}

	public void VisitReshapeArray(ReshapeArray reshapeArray)
	{
		ReshapeArrayNode reshapeArrayNode = ReshapeArrayNode.Create(_currentDiagram, reshapeArray.VerticalChunkCount);
		MapNode(reshapeArray, reshapeArrayNode);
		MapTerminalAndType(reshapeArray.GetInputArrayTerminal(), reshapeArrayNode.ArrayInTerminal);
		MapTerminalAndType(reshapeArray.GetOutputArrayTerminal(), reshapeArrayNode.ArrayOutTerminal);
		for (int i = 0; i < reshapeArray.VerticalChunkCount; i++)
		{
			MapTerminalAndType(reshapeArray.GetDimensionSizeTerminal(i), reshapeArrayNode.GetDimensionTerminal(i));
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitRightShiftRegister(NationalInstruments.LabVIEW.VI.SourceModel.RightShiftRegister rightRegister)
	{
		NationalInstruments.LabVIEW.DFIR.Loop loop = (NationalInstruments.LabVIEW.DFIR.Loop)_map.GetDFIRNode(rightRegister.Structure);
		NationalInstruments.LabVIEW.DFIR.LeftShiftRegister leftShiftRegister = loop.CreateShiftRegister(TranslateDataType(rightRegister.Terminals[0].DataType), rightRegister.LeftShiftRegister.HistoryDepth);
		MapNode(rightRegister.LeftShiftRegister, leftShiftRegister);
		IEnumerable<TerminalPair> historyTerminals = rightRegister.LeftShiftRegister.HistoryTerminals;
		for (int i = 0; i < historyTerminals.Count(); i++)
		{
			MapTerminalAndType(historyTerminals.ElementAt(i).Outer, leftShiftRegister.GetOuterTerminal(i));
			MapTerminalAndType(historyTerminals.ElementAt(i).Inner, leftShiftRegister.GetInnerTerminal(0, i));
		}
		MapNode(rightRegister, leftShiftRegister.AssociatedRightShiftRegister);
		StandardMapTerminalsAndTypes(rightRegister, leftShiftRegister.AssociatedRightShiftRegister);
	}

	public void VisitScanFromString(ScanFromString scanFromString)
	{
		ScanFromStringNode scanFromStringNode = ScanFromStringNode.Create(_currentDiagram, scanFromString.VerticalChunkCount);
		MapNode(scanFromString, scanFromStringNode);
		MapTerminalAndType(scanFromString.GetInputStringTerminal(), scanFromStringNode.InputTerminal);
		MapTerminalAndType(scanFromString.GetFormatStringTerminal(), scanFromStringNode.FormatStringTerminal);
		MapTerminalAndType(scanFromString.GetInitialScanLocationTerminal(), scanFromStringNode.ScanPositionTerminal);
		MapTerminalAndType(scanFromString.GetErrorInTerminal(), scanFromStringNode.ErrorInputTerminal);
		MapTerminalAndType(scanFromString.GetRemainingStringTerminal(), scanFromStringNode.OutputTerminal);
		MapTerminalAndType(scanFromString.GetOffsetPastScanTerminal(), scanFromStringNode.ScanOffsetTerminal);
		MapTerminalAndType(scanFromString.GetErrorOutTerminal(), scanFromStringNode.ErrorOutputTerminal);
		for (int i = 0; i < scanFromString.VerticalChunkCount; i++)
		{
			MapTerminalAndType(scanFromString.GetDefaultTerminal(i), scanFromStringNode.GetElementDefaultValueTerminal(i));
			MapTerminalAndType(scanFromString.GetOutputTerminal(i), scanFromStringNode.GetElementOutputTerminal(i));
		}
	}

	public void VisitScanValue(ScanValue scanValue)
	{
		ScanValuePrimitive scanValuePrimitive = ScanValuePrimitive.Create(_currentDiagram);
		MapNode(scanValue, scanValuePrimitive);
		MapTerminalAndType(scanValue.GetOutputValueTerminal(), scanValuePrimitive.ValueTerminal);
		MapTerminalAndType(scanValue.GetOutputStringTerminal(), scanValuePrimitive.OutputStringTerminal);
		MapTerminalAndType(scanValue.GetDefaultInputTerminal(), scanValuePrimitive.DefaultTerminal);
		MapTerminalAndType(scanValue.GetFormatStringTerminal(), scanValuePrimitive.FormatStringTerminal);
		MapTerminalAndType(scanValue.GetInputStringTerminal(), scanValuePrimitive.StringTerminal);
	}

	public void VisitSourceFile(SourceFile sourceFile)
	{
		throw new NotImplementedException();
	}

	public void VisitStructure(NationalInstruments.SourceModel.Modeling.Structure structure)
	{
		throw new NotImplementedException();
	}

	public void VisitToMoreSpecificClass(ToMoreSpecificClass toMoreSpecificClass)
	{
		ToMoreSpecificClassPrimitive toMoreSpecificClassPrimitive = (ToMoreSpecificClassPrimitive)NationalInstruments.LabVIEW.DFIR.Primitive.CreatePrimitiveOnDiagram(8016, _currentDiagram);
		MapNode(toMoreSpecificClass, toMoreSpecificClassPrimitive);
		MapTerminalAndType(toMoreSpecificClass.GetSpecificClassReferenceOutTerminal(), toMoreSpecificClassPrimitive.SpecificClassReferenceTerminal);
		MapTerminalAndType(toMoreSpecificClass.GetErrorOutTerminal(), toMoreSpecificClassPrimitive.ErrorOutTerminal);
		MapTerminalAndType(toMoreSpecificClass.GetTargetClassInTerminal(), toMoreSpecificClassPrimitive.TargetClassTerminal);
		MapTerminalAndType(toMoreSpecificClass.GetReferenceInTerminal(), toMoreSpecificClassPrimitive.ReferenceTerminal);
		MapTerminalAndType(toMoreSpecificClass.GetErrorInTerminal(), toMoreSpecificClassPrimitive.ErrorInTerminal);
	}

	public void VisitUnbundle(Unbundle unbundle)
	{
		throw new NotImplementedException();
	}

	public void VisitVINode(VINode viNode)
	{
		throw new NotImplementedException();
	}

	public void VisitVirtualInstrument(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument vi)
	{
		DFIRVI = NationalInstruments.LabVIEW.DFIR.VirtualInstrument.Create();
		MapNode(vi, DFIRVI);
		DFIRVI.Name = vi.Name.ToString();
		DFIRVI.IsReentrant = vi.IsReentrant;
		foreach (NationalInstruments.LabVIEW.VI.SourceModel.DataItem parameterDataItem in vi.GetParameterDataItems())
		{
			parameterDataItem.AcceptVisitor(this);
		}
		foreach (NationalInstruments.LabVIEW.VI.SourceModel.DataItem item in vi.DataItems.Where((NationalInstruments.LabVIEW.VI.SourceModel.DataItem di) => !di.ForCall))
		{
			item.AcceptVisitor(this);
		}
		NationalInstruments.LabVIEW.DFIR.Diagram blockDiagram = DFIRVI.BlockDiagram;
		MapNode(vi.BlockDiagram, blockDiagram);
		vi.BlockDiagram.AcceptVisitor(this);
		ConnectWires();
		DecomposePlugInNodes();
		vi.Host.GetExportedValue<X3DFIRBuilderProvider>().ProvideDFIRBuilder(vi, this);
	}

	private void DecomposePlugInNodes()
	{
		while (_nodesToDecompose.Count > 0)
		{
			HashSet<NationalInstruments.LabVIEW.DFIR.Diagram> hashSet = new HashSet<NationalInstruments.LabVIEW.DFIR.Diagram>();
			foreach (PluginNode item in _nodesToDecompose)
			{
				hashSet.Add(PluginNodeDecomposition.DecomposePluginNode(item));
			}
			_nodesToDecompose = new List<PluginNode>();
			foreach (NationalInstruments.LabVIEW.DFIR.Diagram item2 in hashSet)
			{
				foreach (PluginNode item3 in from n in item2.Nodes.OfType<PluginNode>()
					where n.TypePropagationImplementation == null
					select n)
				{
					_nodesToDecompose.Add(item3);
				}
			}
		}
	}

	internal static List<DataItemBindingInfo> CollectBindingInfo(NationalInstruments.LabVIEW.VI.SourceModel.DataItem dataItem)
	{
		_ = dataItem.BufferSize;
		List<DataItemBindingInfo> list = new List<DataItemBindingInfo>();
		foreach (DataItemDPBinding item2 in dataItem.DPBindings())
		{
			if (item2.Control != null)
			{
				DataItemBindingInfo item = default;
				string fullName = item2.PropertyIdentifier.FullName;
				item.PropertyName = fullName;
				item.ControlName = item2.Control.Name;
				PropertyIdentifier propertyIdentifier = item2.PropertyIdentifier;
				item.PropertyType = BuiltinDataType.FromType(item2.Control.GetPropertyType(propertyIdentifier));
				item.IsReadOnly = dataItem.IsLatched;
				if (item2.Control is IProvidePropertyBindingBehavior providePropertyBindingBehavior)
				{
					item.Moderator = providePropertyBindingBehavior.CreateModerator();
				}
				else
				{
					item.Moderator = null;
				}
				list.Add(item);
			}
		}
		return list;
	}

	public void VisitWaitMs(WaitMs waitMs)
	{
		WaitPrimitive waitPrimitive = (WaitPrimitive)NationalInstruments.LabVIEW.DFIR.Primitive.CreatePrimitiveOnDiagram(1302, _currentDiagram);
		MapNode(waitMs, waitPrimitive);
		MapTerminalAndType(waitMs.GetMillisecondsToWaitTerminal(), waitPrimitive.MillisecondsToWaitTerminal);
		MapTerminalAndType(waitMs.GetMillisecondTimerValueTerminal(), waitPrimitive.MillisecondTimerValueTerminal);
	}

	public void VisitWhileLoop(NationalInstruments.LabVIEW.VI.SourceModel.WhileLoop whileLoop)
	{
		VisitWhileLoopCore(whileLoop, whileLoop.Condition.StopIfTrue);
	}

	private NationalInstruments.LabVIEW.DFIR.WhileLoop VisitWhileLoopCore(NationalInstruments.LabVIEW.VI.SourceModel.WhileLoop whileLoop, bool stopIfTrue)
	{
		NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop2 = NationalInstruments.LabVIEW.DFIR.WhileLoop.Create(_currentDiagram, (!stopIfTrue) ? LoopConditionType.ContinueIfTrue : LoopConditionType.StopIfTrue);
		MapNode(whileLoop, whileLoop2);
		NationalInstruments.LabVIEW.DFIR.Diagram diagram = whileLoop2.Diagram;
		MapNode(whileLoop.NestedDiagram, diagram);
		foreach (NationalInstruments.SourceModel.Modeling.BorderNode borderNode in whileLoop.BorderNodes)
		{
			if (borderNode is LoopTunnel loopTunnel)
			{
				NationalInstruments.LabVIEW.DFIR.Tunnel node = whileLoop2.CreateTunnel(TranslateDirection(loopTunnel.PrimaryOuterTerminal.Direction), loopTunnel.AutoIndex ? TunnelIndexingMode.Indexing : TunnelIndexingMode.NonIndexing, TranslateDataType(loopTunnel.PrimaryOuterTerminal.DataType), TranslateDataType(loopTunnel.PrimaryInnerTerminals.First().DataType));
				MapNode(loopTunnel, node);
			}
		}
		foreach (NationalInstruments.SourceModel.Modeling.BorderNode borderNode2 in whileLoop.BorderNodes)
		{
			borderNode2.AcceptVisitor(this);
		}
		whileLoop.NestedDiagram.AcceptVisitor(this);
		return whileLoop2;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableWhileLoop(ConfigurableWhileLoop configurableWhileLoop)
	{
		if (configurableWhileLoop.BuiltInMethodLoopIndex.SelectedMethod == null || configurableWhileLoop.BuiltInMethodStopCondition.SelectedMethod == null)
		{
			VisitWhileLoopCore(configurableWhileLoop, stopIfTrue: true);
			return;
		}
		NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop = VisitWhileLoopCore(configurableWhileLoop, stopIfTrue: true);
		SparseAttributeToken<object> orCreateNamedSparseAttributeToken = whileLoop.VI.GetOrCreateNamedSparseAttributeToken<object>("X3LoopInterruptName");
		whileLoop.SetAttribute(orCreateNamedSparseAttributeToken, configurableWhileLoop.InterruptName);
		List<NationalInstruments.LabVIEW.DFIR.Terminal> list = new List<NationalInstruments.LabVIEW.DFIR.Terminal>();
		list.Add(whileLoop.LoopIndex.Terminals[0]);
		List<NationalInstruments.LabVIEW.DFIR.Terminal> list2 = list;
		BlockInfoForDFIR loopIndexBlockInfoForDFIR = configurableWhileLoop.BuiltInMethodLoopIndex.BlockInfoForDFIR;
		NationalInstruments.SourceModel.Modeling.Terminal terminal = configurableWhileLoop.BuiltInMethodLoopIndex.Terminals.First((NationalInstruments.SourceModel.Modeling.Terminal t) => loopIndexBlockInfoForDFIR.TerminalHasDirective(t.Name, X3TerminalCompilerDirective.LoopIterationCount));
		NationalInstruments.LabVIEW.DFIR.Terminal dFIRTerminal = Map.GetDFIRTerminal(terminal);
		list2.Add(dFIRTerminal);
		BlockInfoForDFIR stopConditionBlockInfoForDFIR = configurableWhileLoop.BuiltInMethodStopCondition.BlockInfoForDFIR;
		NationalInstruments.SourceModel.Modeling.Terminal terminal2 = configurableWhileLoop.BuiltInMethodStopCondition.Terminals.FirstOrDefault((NationalInstruments.SourceModel.Modeling.Terminal t) => stopConditionBlockInfoForDFIR.TerminalHasDirective(t.Name, X3TerminalCompilerDirective.LoopIterationCount));
		if (terminal2 != null)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal dFIRTerminal2 = Map.GetDFIRTerminal(terminal2);
			list2.Add(dFIRTerminal2);
		}
		SparseAttributeToken<int> orCreateNamedSparseAttributeToken2 = whileLoop.VI.GetOrCreateNamedSparseAttributeToken<int>("X3SourceTerminalIndex");
		whileLoop.LoopIndex.SourceNodeId = dFIRTerminal.ParentNode.SourceNodeId;
		NationalInstruments.SourceModel.Modeling.Terminal terminal3 = configurableWhileLoop.BuiltInMethodLoopIndex.Terminals.First((NationalInstruments.SourceModel.Modeling.Terminal t) => t.Direction == NationalInstruments.SourceModel.Modeling.Direction.Output && t.DataType != X3SequenceWireDataType.DataType);
		whileLoop.LoopIndex.Terminals[0].SetAttribute(orCreateNamedSparseAttributeToken2, terminal3.Index);
		NationalInstruments.LabVIEW.DFIR.Wire.Create(whileLoop.Diagrams[0], list2);
		NationalInstruments.SourceModel.Modeling.Terminal terminal4 = configurableWhileLoop.BuiltInMethodStopCondition.Terminals.First((NationalInstruments.SourceModel.Modeling.Terminal t) => stopConditionBlockInfoForDFIR.TerminalHasDirective(t.Name, X3TerminalCompilerDirective.Result));
		NationalInstruments.LabVIEW.DFIR.Terminal dFIRTerminal3 = Map.GetDFIRTerminal(terminal4);
		NationalInstruments.LabVIEW.DFIR.Wire.Create(whileLoop.Diagrams[0], dFIRTerminal3, whileLoop.LoopCondition.Terminals[0]);
		MarkUnwiredSequenceTerminals(configurableWhileLoop);
	}

	public void VisitWire(NationalInstruments.SourceModel.Modeling.Wire wire)
	{
		StoreWire(wire);
	}

	public void VisitComment(Comment comment)
	{
	}

	public void VisitBorderNodeTerminal(BorderNodeTerminal borderNodeTerminal)
	{
		throw new NotImplementedException();
	}

	public void VisitConnectable(Connectable connectable)
	{
		throw new NotImplementedException();
	}

	public void VisitContent(Content content)
	{
		throw new NotImplementedException();
	}

	public void VisitDefinition(Definition definition)
	{
		throw new NotImplementedException();
	}

	public void VisitNestedDiagram(NestedDiagram nestedDiagram)
	{
		VisitDiagram(nestedDiagram);
	}

	public void VisitNodeTerminal(NodeTerminal nodeTerminal)
	{
		throw new NotImplementedException();
	}

	public void VisitRootDiagram(RootDiagram rootDiagram)
	{
		VisitDiagram(rootDiagram);
	}

	public void VisitRootScope(RootScope rootScope)
	{
		throw new NotImplementedException();
	}

	public void VisitSimpleStructure(SimpleStructure simpleStructure)
	{
		throw new NotImplementedException();
	}

	public void VisitSimpleTunnel(SimpleTunnel simpleTunnel)
	{
		throw new NotImplementedException();
	}

	public void VisitTerminal(NationalInstruments.SourceModel.Modeling.Terminal terminal)
	{
		throw new NotImplementedException();
	}

	public void VisitTunnel(NationalInstruments.SourceModel.Modeling.Tunnel tunnel)
	{
		throw new NotImplementedException();
	}

	public void VisitWireJoint(WireJoint wireJoint)
	{
		throw new NotImplementedException();
	}

	public void VisitWireSegment(WireSegment wireSegment)
	{
		throw new NotImplementedException();
	}

	public void VisitWireTerminal(WireTerminal wireTerminal)
	{
		throw new NotImplementedException();
	}

	public void VisitWireable(Wireable wireable)
	{
		throw new NotImplementedException();
	}

	public void VisitWireableTerminal(WireableTerminal wireableTerminal)
	{
		throw new NotImplementedException();
	}

	public void VisitJoinNumbers(JoinNumbers joinNumbers)
	{
		JoinNumbersPrimitive joinNumbersPrimitive = JoinNumbersPrimitive.Create(_currentDiagram);
		MapNode(joinNumbers, joinNumbersPrimitive);
		StandardMapTerminalsAndTypes(joinNumbers, joinNumbersPrimitive);
	}

	public void VisitSplitNumber(SplitNumber splitNumber)
	{
		SplitNumberPrimitive splitNumberPrimitive = SplitNumberPrimitive.Create(_currentDiagram);
		MapNode(splitNumber, splitNumberPrimitive);
		StandardMapTerminalsAndTypes(splitNumber, splitNumberPrimitive);
	}

	public void VisitStartBlock(StartBlock startBlock)
	{
		if (startBlock.Host.GetExportedValue<IDeviceModel>().GetRuntimeType() == "NXT")
		{
			VisitConfigurableMethodCall(startBlock);
		}
		else
		{
			VisitConfigurableWaitForCore(startBlock, LoopConditionType.ContinueIfTrue);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	private bool DFIRBuildConfigurableGlobal(ConfigurableMethodCall global, BlockInfoForDFIR blockInfoForDFIR)
	{
		if (global.IsConstantGlobal)
		{
			object obj = null;
			string globalConstantValue = global.GlobalConstantValue;
			Constant constant = Constant.Create(value: (globalConstantValue == null) ? global.GlobalDataType.CreateDefaultValue() : X3Serialization.Parse(globalConstantValue, global.GlobalDataType), parentDiagram: _currentDiagram);
			MapNode(global, constant);
			IEnumerable<NationalInstruments.SourceModel.Modeling.Terminal> source = global.Terminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => t.DataType != X3SequenceWireDataType.DataType && t.Direction == NationalInstruments.SourceModel.Modeling.Direction.Output);
			if (source.Count() != 1)
			{
				throw new InvalidOperationException("Global should only have one valid output terminal");
			}
			MapTerminalAndType(source.First(), constant.OutputTerminal);
		}
		else
		{
			ConfigurableMethodTerminal nameTerminal = global.GlobalNameTerminal;
			if (nameTerminal == null || nameTerminal.ConfiguredValue == null)
			{
				return false;
			}
			ConfigurableGlobal configurableGlobal = null;
			NationalInstruments.SourceModel.Modeling.Terminal interruptTerminal = global.Terminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => blockInfoForDFIR.TerminalHasDirective(t.Name, X3TerminalCompilerDirective.InterruptsToListenFor)).FirstOrDefault();
			IEnumerable<NationalInstruments.SourceModel.Modeling.Terminal> enumerable = global.Terminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => t.DataType != X3SequenceWireDataType.DataType && t != nameTerminal && t != interruptTerminal);
			int terminalCount = enumerable.Count();
			if (interruptTerminal != null && interruptTerminal.Direction == NationalInstruments.SourceModel.Modeling.Direction.Input)
			{
				FlatSequenceFrame flatSequenceFrame = FlatSequenceFrame.Create(_currentDiagram);
				ConfigurableGlobal configurableGlobal2 = ConfigurableGlobal.Create(flatSequenceFrame.Diagram, "X3GlobalInterruptMaster", 1);
				configurableGlobal2.Terminals[0].DataType = BuiltinDataType.Int32;
				configurableGlobal2.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Output;
				AndPrimitive andPrimitive = AndPrimitive.Create(flatSequenceFrame.Diagram);
				configurableGlobal2.Terminals[0].WireTo(andPrimitive.XTerminal);
				Constant constant2 = Constant.Create(_currentDiagram, 0, BuiltinDataType.UInt32);
				constant2.OutputTerminal.WireTo(andPrimitive.YTerminal);
				IsGreaterThan0Primitive isGreaterThan0Primitive = IsGreaterThan0Primitive.Create(flatSequenceFrame.Diagram);
				andPrimitive.IsXAndYTerminal.WireTo(isGreaterThan0Primitive.XTerminal);
				NationalInstruments.LabVIEW.DFIR.CaseStructure caseStructure = NationalInstruments.LabVIEW.DFIR.CaseStructure.Create(flatSequenceFrame.Diagram);
				isGreaterThan0Primitive.IsXGreaterThan0Terminal.WireTo(caseStructure.Selector.GetOuterTerminal(0));
				caseStructure.CreateDiagram();
				caseStructure.Selector.CreateRange(0, DataRange.CreateSingleValueRange(false));
				caseStructure.Selector.CreateRange(1, DataRange.CreateSingleValueRange(true));
				configurableGlobal = ConfigurableGlobal.Create(caseStructure.Diagrams[0], nameTerminal.InMemoryStringConfiguredValue, terminalCount);
				MapNode(global, flatSequenceFrame);
				NationalInstruments.LabVIEW.DFIR.Terminal outerTerminal = flatSequenceFrame.Tunnels[0].GetOuterTerminal(0);
				MapTerminalAndType(interruptTerminal, outerTerminal);
				SparseAttributeToken<bool> orCreateNamedSparseAttributeToken = _currentDiagram.VI.GetOrCreateNamedSparseAttributeToken<bool>("InterruptTerminal");
				outerTerminal.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
				int index = 0;
				foreach (NationalInstruments.SourceModel.Modeling.Terminal item in enumerable)
				{
					NationalInstruments.LabVIEW.DFIR.Tunnel tunnel = flatSequenceFrame.CreateTunnel(NationalInstruments.LabVIEW.DFIR.Direction.Input, TunnelIndexingMode.NonIndexing, item.DataType, item.DataType);
					NationalInstruments.LabVIEW.DFIR.Terminal terminal = configurableGlobal.Terminals[index];
					terminal.DataType = item.DataType;
					terminal.Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
					tunnel.GetInnerTerminal(0, 0).WireTo(terminal);
					if (!item.Connected && item is ConfigurableMethodTerminal)
					{
						Constant constant3 = Constant.Create(_currentDiagram, (item as ConfigurableMethodTerminal).InMemoryConfiguredValue, item.DataType);
						NationalInstruments.LabVIEW.DFIR.Wire.Create(_currentDiagram, constant3.Terminals[0], tunnel.GetOuterTerminal(0));
					}
					MapTerminalAndType(item, tunnel.GetOuterTerminal(0));
				}
			}
			else
			{
				configurableGlobal = ConfigurableGlobal.Create(_currentDiagram, nameTerminal.InMemoryStringConfiguredValue, terminalCount);
				MapNode(global, configurableGlobal);
				int num = 0;
				foreach (NationalInstruments.SourceModel.Modeling.Terminal item2 in enumerable)
				{
					NationalInstruments.LabVIEW.DFIR.Terminal terminal2 = configurableGlobal.Terminals[num++];
					terminal2.Direction = TranslateDirection(item2.Direction);
					if (!item2.Connected && item2 is ConfigurableMethodTerminal)
					{
						ConfigurableMethodCallNotConnectedTerminalHelper(_currentDiagram, null, item2, terminal2, blockInfoForDFIR);
					}
					else
					{
						MapTerminalAndType(item2, terminal2);
					}
				}
			}
		}
		return true;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	private bool DFIRBuildConfigurableEquation(ConfigurableMethodCall equationBlock, BlockInfoForDFIR blockInfoForDFIR)
	{
		IEnumerable<IMethodBase> possibleMethods = equationBlock.PossibleMethods;
		List<IMethodBase> list = (from o in possibleMethods
			where o != null
			select (o)).ToList();
		if (list.Count == 0)
		{
			return false;
		}
		FlatSequenceFrame flatSequenceFrame = FlatSequenceFrame.Create(_currentDiagram);
		MapNode(equationBlock, flatSequenceFrame);
		List<NationalInstruments.LabVIEW.DFIR.BorderNode> list2 = new List<NationalInstruments.LabVIEW.DFIR.BorderNode>();
		SparseAttributeToken<int> orCreateNamedSparseAttributeToken = flatSequenceFrame.VI.GetOrCreateNamedSparseAttributeToken<int>("X3SourceTerminalIndex");
		foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal2 in equationBlock.Terminals)
		{
			if (!blockInfoForDFIR.TerminalHasDirective(terminal2.Name, X3TerminalCompilerDirective.Equation) && (terminal2.Connected || terminal2.DataType != X3SequenceWireDataType.DataType))
			{
				NationalInstruments.LabVIEW.DFIR.Tunnel tunnel = flatSequenceFrame.CreateTunnel(TranslateDirection(terminal2.Direction), TunnelIndexingMode.NonIndexing, TranslateDataType(terminal2.DataType), TranslateDataType(terminal2.DataType));
				list2.Add(tunnel);
				tunnel.SourceNodeId = flatSequenceFrame.SourceNodeId;
				NationalInstruments.LabVIEW.DFIR.Terminal outerTerminal = tunnel.GetOuterTerminal(0);
				outerTerminal.SetAttribute(orCreateNamedSparseAttributeToken, terminal2.Index);
				if (!terminal2.Connected && terminal2 is ConfigurableMethodTerminal)
				{
					ConfigurableMethodCallNotConnectedTerminalHelper(_currentDiagram, null, terminal2, outerTerminal, blockInfoForDFIR);
				}
				else
				{
					MapTerminalAndType(terminal2, outerTerminal);
				}
			}
		}
		ConfigurableMethodTerminal configurableMethodTerminal = equationBlock.Terminals.First((NationalInstruments.SourceModel.Modeling.Terminal t) => blockInfoForDFIR.TerminalHasDirective(t.Name, X3TerminalCompilerDirective.Equation)) as ConfigurableMethodTerminal;
		string inMemoryStringConfiguredValue = configurableMethodTerminal.InMemoryStringConfiguredValue;
		NationalInstruments.LabVIEW.DFIR.Terminal terminal;
		if (inMemoryStringConfiguredValue != null)
		{
			Parser parser = new Parser();
			AstNode expression = parser.BuildAst(inMemoryStringConfiguredValue);
			if (parser.ErrorPosition == -1)
			{
				AstToDFIR astToDFIR = new AstToDFIR(flatSequenceFrame.Diagram, list2);
				terminal = astToDFIR.ToDFIR(expression);
			}
			else
			{
				terminal = Constant.Create(flatSequenceFrame.Diagram, float.NaN, BuiltinDataType.Single).OutputTerminal;
			}
		}
		else
		{
			terminal = Constant.Create(flatSequenceFrame.Diagram, 0, BuiltinDataType.Single).OutputTerminal;
		}
		NationalInstruments.LabVIEW.DFIR.Wire.Create(flatSequenceFrame.Diagram, terminal, list2.First((NationalInstruments.LabVIEW.DFIR.BorderNode t) => t.Direction == NationalInstruments.LabVIEW.DFIR.Direction.Output).GetInnerTerminal(0, 0));
		return true;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool WireTerminalIsConnectedToInnerBorderNodeTerminal(WireTerminal wireTerminal)
	{
		if (wireTerminal.ConnectedTerminal.Parent is NationalInstruments.SourceModel.Modeling.BorderNode)
		{
			return ((NationalInstruments.SourceModel.Modeling.BorderNode)wireTerminal.ConnectedTerminal.Parent).InnerTerminals.Contains((BorderNodeTerminal)wireTerminal.ConnectedTerminal);
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "modifiedSource", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "modifiedSink", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "ConfigurableWaitFor", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "ChangeSequenceWiresToOrderConnection", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<NationalInstruments.LabVIEW.DFIR.Terminal>", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void ChangeSequenceWiresToOrderConnection()
	{
		List<NationalInstruments.SourceModel.Modeling.Wire> list = _storedWires.Where((NationalInstruments.SourceModel.Modeling.Wire w) => w.Terminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => t.DataType == X3SequenceWireDataType.DataType).Any()).ToList();
		List<NationalInstruments.LabVIEW.DFIR.Node> list2 = (from b in _storedWires.SelectMany((NationalInstruments.SourceModel.Modeling.Wire w) => w.Terminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => t.DataType == X3SequenceWireDataType.DataType).Select((NationalInstruments.SourceModel.Modeling.Terminal t) =>
			{
				NationalInstruments.LabVIEW.DFIR.Terminal terminal = _map.TryGetDFIRTerminal(t.ConnectedTerminal);
				return (terminal == null || !(terminal.ParentNode is NationalInstruments.LabVIEW.DFIR.BorderNode)) ? null : terminal.ParentNode;
			})).Distinct()
			where b != null
			select b).ToList();
		list2.Concat((from b in _storedWires.SelectMany((NationalInstruments.SourceModel.Modeling.Wire w) => w.Terminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => t.DataType == X3SequenceWireDataType.DataType).Select((NationalInstruments.SourceModel.Modeling.Terminal t) =>
			{
				NationalInstruments.LabVIEW.DFIR.Node node7 = _map.TryGetDFIRNode(t.ConnectedTerminal.Parent);
				return (!(node7 is NationalInstruments.LabVIEW.DFIR.BorderNode)) ? null : node7;
			})).Distinct()
			where b != null
			select b).ToList());
		foreach (NationalInstruments.SourceModel.Modeling.Wire storedWire in _storedWires)
		{
			new List<NationalInstruments.LabVIEW.DFIR.Terminal>();
			if (storedWire.InputTerminals == null || storedWire.InputTerminals.Count == 0)
			{
				continue;
			}
			WireTerminal wireTerminal = (WireTerminal)storedWire.InputTerminals.First();
			NationalInstruments.LabVIEW.DFIR.Node node = _map.TryGetDFIRNode(wireTerminal.ConnectedTerminal.Parent);
			if (node == null)
			{
				continue;
			}
			_ = storedWire.OutputTerminals;
			foreach (NationalInstruments.SourceModel.Modeling.Terminal item in storedWire.OutputTerminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => t.ConnectedTerminal != null && t.DataType == X3SequenceWireDataType.DataType))
			{
				NationalInstruments.LabVIEW.DFIR.Node node2 = _map.TryGetDFIRNode(item.ConnectedTerminal.Parent);
				if (node2 == null)
				{
					continue;
				}
				NationalInstruments.LabVIEW.DFIR.Node node3 = null;
				NationalInstruments.LabVIEW.DFIR.Node node4 = null;
				node3 = ((!(node is NationalInstruments.LabVIEW.DFIR.BorderNode)) ? node : node.ParentNode);
				node4 = ((!(node2 is NationalInstruments.LabVIEW.DFIR.BorderNode)) ? node2 : node2.ParentNode);
				if (WireTerminalIsConnectedToInnerBorderNodeTerminal(wireTerminal) || WireTerminalIsConnectedToInnerBorderNodeTerminal((WireTerminal)item))
				{
					continue;
				}
				if (node3.ParentDiagram == node4.ParentDiagram && node3 != node4)
				{
					NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(node3, node4);
					continue;
				}
				NationalInstruments.LabVIEW.DFIR.Node node5 = node3;
				NationalInstruments.LabVIEW.DFIR.Node node6 = node4;
				ConfigurableWaitFor configurableWaitFor = wireTerminal.ConnectedTerminal.Parent as ConfigurableWaitFor;
				ConfigurableWaitFor configurableWaitFor2 = item.ConnectedTerminal.Parent as ConfigurableWaitFor;
				if (configurableWaitFor != null && configurableWaitFor.SelectedMethod != null)
				{
					node5 = ((!(configurableWaitFor is StartBlock) || !(configurableWaitFor.Host.GetExportedValue<IDeviceModel>().GetRuntimeType() == "NXT")) ? node3.ParentDiagram.ParentStructure : node3);
				}
				if (configurableWaitFor2 != null && configurableWaitFor2.SelectedMethod != null)
				{
					node6 = node4.ParentDiagram.ParentStructure;
				}
				if (node5.ParentDiagram != node6.ParentDiagram || node3 == node4)
				{
					throw new InvalidOperationException("Invalid modifiedSource/modifiedSink in ConfigurableWaitFor case of ChangeSequenceWiresToOrderConnection");
				}
				NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(node5, node6);
			}
		}
		foreach (NationalInstruments.LabVIEW.DFIR.Node item2 in list2)
		{
			item2.Destroy();
		}
		list2.Clear();
		foreach (NationalInstruments.SourceModel.Modeling.Wire item3 in list)
		{
			_storedWires.Remove(item3);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1809:AvoidExcessiveLocals", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	private void ScriptDataloggingMaster(ConfigurableMethodCall configurableDataLog, NationalInstruments.LabVIEW.DFIR.Structure targetFrame, Dictionary<string, NationalInstruments.LabVIEW.DFIR.Tunnel> terminalTunnelMap)
	{
		NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument = configurableDataLog.PossibleMethods.First() as NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument;
		DFIRBuilder dFIRBuilder = configurableDataLog.Host.GetExportedValue<X3DFIRBuilderProvider>().GetDFIRBuilder(virtualInstrument);
		if (dFIRBuilder == null)
		{
			throw new InvalidOperationException("We should always have pre-generated the DFIR for the datalogging master. What happened?");
		}
		bool flag = virtualInstrument.Name.Leaf.EndsWith("DataLogMasterOn.vix", StringComparison.Ordinal);
		NationalInstruments.LabVIEW.DFIR.Diagram diagram = targetFrame.Diagrams[0];
		diagram.CopyNodesFromDiagram(dFIRBuilder.DFIRVI.BlockDiagram);
		List<NationalInstruments.LabVIEW.DFIR.DataAccessor> list = diagram.Nodes.OfType<NationalInstruments.LabVIEW.DFIR.DataAccessor>().ToList();
		foreach (NationalInstruments.LabVIEW.DFIR.DataAccessor item in list)
		{
			NationalInstruments.LabVIEW.DFIR.Tunnel tunnel = terminalTunnelMap[item.DataItem.Name];
			LogicException.Assert(tunnel.ParentStructure == targetFrame);
			NationalInstruments.LabVIEW.DFIR.Terminal innerTerminal = tunnel.GetInnerTerminal(0, 0);
			NationalInstruments.LabVIEW.DFIR.Terminal connectedTerminal = item.Terminals.First().ConnectedTerminal;
			LogicException.Assert(connectedTerminal.DataType == innerTerminal.DataType);
			item.Destroy();
			connectedTerminal.ConnectTo(innerTerminal);
		}
		List<NationalInstruments.LabVIEW.DFIR.MethodCall> methodCallsByPrefix = GetMethodCallsByPrefix(diagram, "X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A");
		string inMemoryStringConfiguredValue = (configurableDataLog.GetTerminal("Name") as ConfigurableMethodTerminal).InMemoryStringConfiguredValue;
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall = methodCallsByPrefix.Where((NationalInstruments.LabVIEW.DFIR.MethodCall t) => t.TargetName.ToString().Contains("Mutex")).First();
		if (!flag)
		{
			ConfigurableGlobal configurableGlobal = ConfigurableGlobal.Create(methodCall.ParentDiagram, "X3DatalogLocalStopCondition" + inMemoryStringConfiguredValue, 1);
			configurableGlobal.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
			configurableGlobal.Terminals[0].DataType = BuiltinDataType.Boolean;
			Constant.Create(methodCall.ParentDiagram, true).OutputTerminal.WireTo(configurableGlobal.Terminals[0]);
			NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop = NationalInstruments.LabVIEW.DFIR.WhileLoop.Create(methodCall.ParentDiagram, LoopConditionType.ContinueIfTrue);
			ConfigurableGlobal configurableGlobal2 = ConfigurableGlobal.Create(whileLoop.Diagram, "X3DatalogMutex" + inMemoryStringConfiguredValue, 1);
			configurableGlobal2.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Output;
			configurableGlobal2.Terminals[0].DataType = BuiltinDataType.Boolean;
			configurableGlobal2.Terminals[0].WireTo(whileLoop.LoopCondition.Terminals[0]);
			NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(configurableGlobal, whileLoop);
		}
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall2 = methodCallsByPrefix.Where((NationalInstruments.LabVIEW.DFIR.MethodCall t) => t.TargetName.ToString().Contains("Header")).First();
		NationalInstruments.LabVIEW.DFIR.Diagram parentDiagram = methodCall2.ParentDiagram;
		ConfigurableGlobal configurableGlobal3 = ConfigurableGlobal.Create(parentDiagram, "X3DatalogMutex" + inMemoryStringConfiguredValue, 1);
		configurableGlobal3.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
		configurableGlobal3.Terminals[0].DataType = BuiltinDataType.Boolean;
		Constant.Create(parentDiagram, true).OutputTerminal.WireTo(configurableGlobal3.Terminals[0]);
		StringLengthPrimitive stringLengthPrimitive = parentDiagram.Nodes.OfType<StringLengthPrimitive>().FirstOrDefault();
		Constant constant = (stringLengthPrimitive.StringTerminal.ConnectedTerminal.ParentNode as NationalInstruments.LabVIEW.DFIR.Wire).SourceTerminal.ConnectedTerminal.ParentNode as Constant;
		ConfigurableGlobal configurableGlobal4 = ConfigurableGlobal.Create(parentDiagram, "X3DatalogFileName" + inMemoryStringConfiguredValue, 1);
		configurableGlobal4.Terminals[0].DataType = BuiltinDataType.String;
		configurableGlobal4.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Output;
		NationalInstruments.LabVIEW.DFIR.Terminal connectedTerminal2 = constant.OutputTerminal.ConnectedTerminal;
		constant.Destroy();
		configurableGlobal4.Terminals[0].ConnectTo(connectedTerminal2);
		NationalInstruments.LabVIEW.DFIR.CaseStructure caseStructure = parentDiagram.Nodes.OfType<NationalInstruments.LabVIEW.DFIR.CaseStructure>().First();
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall3 = caseStructure.Diagrams[1].Nodes.OfType<NationalInstruments.LabVIEW.DFIR.MethodCall>().First();
		ConfigurableGlobal configurableGlobal5 = ConfigurableGlobal.Create(caseStructure.Diagrams[1], "X3DatalogFileName" + inMemoryStringConfiguredValue, 1);
		configurableGlobal5.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
		configurableGlobal5.Terminals[0].DataType = BuiltinDataType.String;
		NationalInstruments.LabVIEW.DFIR.Wire wire = methodCall3.Terminals.Where((NationalInstruments.LabVIEW.DFIR.Terminal t) => t.Direction == NationalInstruments.LabVIEW.DFIR.Direction.Output).First().ConnectedTerminal.ParentNode as NationalInstruments.LabVIEW.DFIR.Wire;
		wire.CreateBranch().ConnectTo(configurableGlobal5.Terminals[0]);
		ConfigurableGlobal configurableGlobal6 = ConfigurableGlobal.Create(parentDiagram, "X3DatalogLocalStopCondition" + inMemoryStringConfiguredValue, 1);
		configurableGlobal6.Terminals[0].DataType = BuiltinDataType.Boolean;
		configurableGlobal6.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
		Constant.Create(parentDiagram, false).OutputTerminal.WireTo(configurableGlobal6.Terminals[0]);
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall4 = GetMethodCallsByPrefix(parentDiagram, "PBrickOpenLog").First();
		NationalInstruments.LabVIEW.DFIR.MethodCall node = GetMethodCallsByPrefix(dFIRBuilder.DFIRVI.BlockDiagram, "PBrickOpenLog").First();
		NationalInstruments.LabVIEW.VI.SourceModel.MethodCall methodCall5 = dFIRBuilder.Map.GetModelElement(node) as NationalInstruments.LabVIEW.VI.SourceModel.MethodCall;
		NationalInstruments.SourceModel.Modeling.Terminal terminal = methodCall5.GetTerminal("sensorData");
		int index = terminal.Index;
		DestroyConnectedConstant(methodCall4, index);
		string text = "sData\t";
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall6 = methodCallsByPrefix.Where((NationalInstruments.LabVIEW.DFIR.MethodCall t) => t.TargetName.ToString().Contains("SubVI")).First();
		NationalInstruments.LabVIEW.DFIR.Diagram parentDiagram2 = methodCall6.ParentDiagram;
		IEnumerable<ConfigurableMethodCall> source = configurableDataLog.SensorReadSubVIs.Where((ConfigurableMethodCall t) => t.BlockInfoForDFIR.SensorType != -1);
		IEnumerable<ConfigurableMethodCall> enumerable = configurableDataLog.SensorReadSubVIs.Where((ConfigurableMethodCall t) => t.BlockInfoForDFIR.SensorType == -1);
		int num = source.Count();
		int num2 = enumerable.Count();
		int num3 = 0;
		short[] array = new short[num];
		byte[] array2 = new byte[num];
		byte[] array3 = new byte[num];
		byte[] array4 = new byte[num];
		byte[] array5 = new byte[num];
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall7 = methodCall4;
		foreach (ConfigurableMethodCall item2 in configurableDataLog.SensorReadSubVIs.OrderByDescending((ConfigurableMethodCall x) => x.BlockInfoForDFIR.SensorType != -1))
		{
			bool flag2 = source.Contains(item2);
			int num4 = 0;
			List<NationalInstruments.SourceModel.Modeling.Terminal> list2 = item2.Terminals.Where((NationalInstruments.SourceModel.Modeling.Terminal t) => t.Direction == NationalInstruments.SourceModel.Modeling.Direction.Input && t is ConfigurableMethodTerminal).ToList();
			foreach (NationalInstruments.SourceModel.Modeling.Terminal item3 in list2)
			{
				if (item2.BlockInfoForDFIR.TerminalHasDirective(item3.Name, X3TerminalCompilerDirective.OneInputPort))
				{
					float num5 = InputPortStringToValue(((ConfigurableMethodTerminal)item3).ConfiguredValue);
					num4 = (int)num5 % 10;
					text += num4--;
					text = text + "_" + item2.BlockInfoForDFIR.DataLogIdentifier + "\t";
				}
				else if (item2.BlockInfoForDFIR.TerminalHasDirective(item3.Name, X3TerminalCompilerDirective.OneOutputPort))
				{
					float num6 = MotorPortStringToValue(((ConfigurableMethodTerminal)item3).ConfiguredValue);
					text += ((ConfigurableMethodTerminal)item3).ConfiguredValue.Last();
					num4 = (int)num6 % 10 + 3;
					text = text + "_" + item2.BlockInfoForDFIR.DataLogIdentifier + "\t";
				}
			}
			if (flag2)
			{
				List<IMethodBase> list3 = new List<IMethodBase>();
				list3.Add(BuiltinMethodInfo.FromMethodInfo(methodCall4.Overloads[0].CompiledMethod.DeclaringType.GetMethod("PBrickInputReadySI")));
				NationalInstruments.LabVIEW.DFIR.MethodCall methodCall8 = NationalInstruments.LabVIEW.DFIR.MethodCall.Create(parentDiagram, list3, 5, new QualifiedName(new string[2] { "X3.Lib", "PBrickInputReadySI" }));
				methodCall8.UpdateTerminals();
				methodCall8.ResolvedOverload = 0;
				methodCall8.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
				methodCall8.Terminals[0].DataType = BuiltinDataType.SByte;
				methodCall8.Terminals[0].WireTo(Constant.Create(parentDiagram, (byte)0).OutputTerminal);
				methodCall8.Terminals[1].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
				methodCall8.Terminals[1].DataType = BuiltinDataType.SByte;
				methodCall8.Terminals[1].WireTo(Constant.Create(parentDiagram, (byte)num4).OutputTerminal);
				methodCall8.Terminals[2].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
				methodCall8.Terminals[2].DataType = BuiltinDataType.SByte;
				methodCall8.Terminals[2].WireTo(Constant.Create(parentDiagram, 0).OutputTerminal);
				methodCall8.Terminals[3].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
				methodCall8.Terminals[3].DataType = BuiltinDataType.SByte;
				methodCall8.Terminals[3].WireTo(Constant.Create(parentDiagram, (byte)item2.BlockInfoForDFIR.ModeId).OutputTerminal);
				methodCall8.Terminals[4].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
				methodCall8.Terminals[4].DataType = BuiltinDataType.SByte;
				methodCall8.Terminals[4].WireTo(Constant.Create(parentDiagram, (byte)0).OutputTerminal);
				NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(methodCall7, methodCall8);
				methodCall8 = methodCall7;
				array[num3] = -1;
				array3[num3] = 0;
				array4[num3] = (byte)item2.BlockInfoForDFIR.ModeId;
				array5[num3] = (byte)item2.BlockInfoForDFIR.DataloggingDataSetIndex;
				array2[num3++] = (byte)num4;
			}
		}
		text = text.TrimEnd(new char[0]);
		text += "\r\n";
		Constant constant2 = Constant.Create(parentDiagram, text);
		NationalInstruments.LabVIEW.DFIR.Wire.Create(parentDiagram, constant2.OutputTerminal, methodCall4.Terminals[index]);
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall9 = GetMethodCallsByPrefix(diagram, "PBrickWriteLog").First();
		NationalInstruments.LabVIEW.DFIR.MethodCall node2 = GetMethodCallsByPrefix(dFIRBuilder.DFIRVI.BlockDiagram, "PBrickWriteLog").First();
		NationalInstruments.LabVIEW.VI.SourceModel.MethodCall methodCall10 = dFIRBuilder.Map.GetModelElement(node2) as NationalInstruments.LabVIEW.VI.SourceModel.MethodCall;
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall11 = GetMethodCallsByPrefix(parentDiagram2, "PBrickInputSample").First();
		NationalInstruments.LabVIEW.DFIR.MethodCall node3 = GetMethodCallsByPrefix(dFIRBuilder.DFIRVI.BlockDiagram, "PBrickInputSample").First();
		NationalInstruments.LabVIEW.VI.SourceModel.MethodCall methodCall12 = dFIRBuilder.Map.GetModelElement(node3) as NationalInstruments.LabVIEW.VI.SourceModel.MethodCall;
		index = methodCall10.GetTerminal("itemCount").Index;
		Constant constant3 = Constant.Create(methodCall9.ParentDiagram, (byte)(num + num2), BuiltinDataType.Byte);
		DestroyConnectedConstant(methodCall9, index);
		NationalInstruments.LabVIEW.DFIR.Wire.Create(methodCall9.ParentDiagram, constant3.OutputTerminal, methodCall9.Terminals[index]);
		index = methodCall12.GetTerminal("numberOfSamples").Index;
		Constant constant4 = Constant.Create(parentDiagram2, num);
		DestroyConnectedConstant(methodCall11, index);
		constant4.OutputTerminal.WireTo(methodCall11.Terminals[index]);
		index = methodCall12.GetTerminal("init").Index;
		DestroyConnectedConstant(methodCall11, index);
		Constant.Create(parentDiagram2, array).OutputTerminal.WireTo(methodCall11.Terminals[index]);
		index = methodCall12.GetTerminal("devices").Index;
		DestroyConnectedConstant(methodCall11, index);
		Constant.Create(parentDiagram2, array2).OutputTerminal.WireTo(methodCall11.Terminals[index]);
		index = methodCall12.GetTerminal("types").Index;
		DestroyConnectedConstant(methodCall11, index);
		Constant.Create(parentDiagram2, array3).OutputTerminal.WireTo(methodCall11.Terminals[index]);
		index = methodCall12.GetTerminal("modes").Index;
		DestroyConnectedConstant(methodCall11, index);
		Constant.Create(parentDiagram2, array4).OutputTerminal.WireTo(methodCall11.Terminals[index]);
		index = methodCall12.GetTerminal("dataSets").Index;
		DestroyConnectedConstant(methodCall11, index);
		Constant.Create(parentDiagram2, array5).OutputTerminal.WireTo(methodCall11.Terminals[index]);
		Guid guid = Guid.NewGuid();
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall13 = methodCallsByPrefix.Where((NationalInstruments.LabVIEW.DFIR.MethodCall t) => t.TargetName.ToString().Contains("StopGlobal")).FirstOrDefault();
		if (methodCall13 != null)
		{
			NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop2 = methodCall13.ParentDiagram.ParentStructure as NationalInstruments.LabVIEW.DFIR.WhileLoop;
			AddLoopStopCondition(whileLoop2, "X3DatalogLocalStopCondition" + inMemoryStringConfiguredValue);
			if (flag)
			{
				AddLoopStopCondition(whileLoop2, "X3DatalogGlobalStopCondition");
			}
			if (num2 > 0)
			{
				ConfigurableGlobal configurableGlobal7 = ConfigurableGlobal.Create(whileLoop2.Diagram, "X3DatalogIICLoopStopCondition" + guid, 1);
				configurableGlobal7.Terminals[0].DataType = BuiltinDataType.Boolean;
				configurableGlobal7.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
				NationalInstruments.LabVIEW.DFIR.Wire wire2 = whileLoop2.LoopCondition.Terminals[0].ConnectedTerminal.ParentNode as NationalInstruments.LabVIEW.DFIR.Wire;
				wire2.CreateBranch().ConnectTo(configurableGlobal7.Terminals[0]);
			}
		}
		if (num2 > 0)
		{
			NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop3 = NationalInstruments.LabVIEW.DFIR.WhileLoop.Create(diagram, LoopConditionType.StopIfTrue);
			ConfigurableGlobal configurableGlobal8 = ConfigurableGlobal.Create(diagram, "X3DatalogIICLoopStopCondition" + guid, 1);
			configurableGlobal8.Terminals[0].DataType = BuiltinDataType.Boolean;
			configurableGlobal8.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
			Constant constant5 = Constant.Create(diagram, false);
			constant5.OutputTerminal.WireTo(configurableGlobal8.Terminals[0]);
			NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(configurableGlobal8, whileLoop3);
			AddLoopStopCondition(whileLoop3, "X3DatalogIICLoopStopCondition" + guid);
			NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(parentDiagram.ParentStructure, whileLoop3);
			methodCall9.ResolvedOverload = num2;
			methodCall9.UpdateTerminals();
			LogicException.Assert(methodCall9.Terminals.Count == 4 + num2);
			NationalInstruments.LabVIEW.DFIR.Node node4 = null;
			num3 = 0;
			foreach (ConfigurableMethodCall item4 in enumerable)
			{
				List<IMethodBase> overloads = (from o in item4.PossibleMethods
					where o != null
					select (o)).ToList();
				NationalInstruments.LabVIEW.DFIR.MethodCall methodCall14 = NationalInstruments.LabVIEW.DFIR.MethodCall.Create(whileLoop3.Diagram, overloads, item4.Terminals.Count, item4.Target);
				methodCall14.ResolvedOverload = 0;
				methodCall14.UpdateTerminals();
				foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal3 in item4.Terminals)
				{
					if (item4.BlockInfoForDFIR.TerminalHasDirective(terminal3.Name, X3TerminalCompilerDirective.OneInputPort))
					{
						float num7 = InputPortStringToValue((terminal3 as ConfigurableMethodTerminal).ConfiguredValue);
						Constant constant6 = Constant.Create(whileLoop3.Diagram, num7, terminal3.DataType);
						NationalInstruments.LabVIEW.DFIR.Wire.Create(whileLoop3.Diagram, constant6.Terminals[0], methodCall14.Terminals[terminal3.Index]);
					}
					else if (item4.BlockInfoForDFIR.TerminalHasDirective(terminal3.Name, X3TerminalCompilerDirective.OneOutputPort))
					{
						float num8 = MotorPortStringToValue((terminal3 as ConfigurableMethodTerminal).ConfiguredValue);
						Constant constant7 = Constant.Create(whileLoop3.Diagram, num8, terminal3.DataType);
						NationalInstruments.LabVIEW.DFIR.Wire.Create(whileLoop3.Diagram, constant7.Terminals[0], methodCall14.Terminals[terminal3.Index]);
					}
				}
				NationalInstruments.LabVIEW.DFIR.Terminal terminal2 = methodCall14.Terminals.Where((NationalInstruments.LabVIEW.DFIR.Terminal t) => t.Direction == NationalInstruments.LabVIEW.DFIR.Direction.Output && t.DataType != X3SequenceWireDataType.DataType).First();
				ConfigurableGlobal configurableGlobal9 = ConfigurableGlobal.Create(whileLoop3.Diagram, "X3DatalogIIC" + inMemoryStringConfiguredValue + num3.ToString(CultureInfo.InvariantCulture), 1);
				configurableGlobal9.Terminals[0].DataType = BuiltinDataType.Single;
				configurableGlobal9.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
				terminal2.WireTo(configurableGlobal9.Terminals[0]);
				ConfigurableGlobal configurableGlobal10 = ConfigurableGlobal.Create(parentDiagram2, "X3DatalogIIC" + inMemoryStringConfiguredValue + num3.ToString(CultureInfo.InvariantCulture), 1);
				configurableGlobal10.Terminals[0].DataType = BuiltinDataType.Single;
				configurableGlobal10.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Output;
				configurableGlobal10.Terminals[0].WireTo(methodCall9.Terminals[4 + num3]);
				num3++;
				if (node4 != null)
				{
					NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(node4, methodCall14);
				}
				node4 = methodCall14;
			}
		}
		NationalInstruments.LabVIEW.DFIR.MethodCall methodCall15 = methodCallsByPrefix.Where((NationalInstruments.LabVIEW.DFIR.MethodCall t) => t.TargetName.ToString().Contains("Close")).First();
		NationalInstruments.LabVIEW.DFIR.MethodCall source2 = GetMethodCallsByPrefix(methodCall15.ParentDiagram, "PBrickCloseLog").First();
		ConfigurableGlobal configurableGlobal11 = ConfigurableGlobal.Create(methodCall15.ParentDiagram, "X3DatalogMutex" + inMemoryStringConfiguredValue, 1);
		configurableGlobal11.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
		configurableGlobal11.Terminals[0].DataType = BuiltinDataType.Boolean;
		Constant.Create(methodCall15.ParentDiagram, false).OutputTerminal.WireTo(configurableGlobal11.Terminals[0]);
		NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(source2, configurableGlobal11);
		methodCallsByPrefix.ForEach((NationalInstruments.LabVIEW.DFIR.MethodCall t) =>
		{
			t.UnwireAndDestroy();
		});
	}

	private static ConfigurableGlobal AddLoopStopCondition(NationalInstruments.LabVIEW.DFIR.WhileLoop loop, string conditionName)
	{
		ConfigurableGlobal configurableGlobal = ConfigurableGlobal.Create(loop.Diagram, conditionName, 1);
		configurableGlobal.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Output;
		configurableGlobal.Terminals[0].DataType = BuiltinDataType.Boolean;
		if (loop.LoopCondition.Terminals[0].IsConnected)
		{
			OrPrimitive orPrimitive = OrPrimitive.Create(loop.Diagram);
			orPrimitive.XTerminal.DataType = BuiltinDataType.Boolean;
			orPrimitive.YTerminal.DataType = BuiltinDataType.Boolean;
			orPrimitive.IsXOrYTerminal.DataType = BuiltinDataType.Boolean;
			NationalInstruments.LabVIEW.DFIR.Terminal connectedTerminal = loop.LoopCondition.Terminals[0].ConnectedTerminal;
			connectedTerminal.Disconnect();
			connectedTerminal.ConnectTo(orPrimitive.XTerminal);
			configurableGlobal.Terminals[0].WireTo(orPrimitive.YTerminal);
			orPrimitive.IsXOrYTerminal.WireTo(loop.LoopCondition.Terminals[0]);
		}
		else
		{
			configurableGlobal.Terminals[0].WireTo(loop.LoopCondition.Terminals[0]);
		}
		return configurableGlobal;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	private bool DFIRBuildConfigurableDataLog(ConfigurableMethodCall configurableDataLog)
	{
		if (configurableDataLog.Host.GetExportedValue<IDeviceModel>().GetRuntimeType() == "NXT")
		{
			return false;
		}
		if (configurableDataLog.PossibleMethods.Count() == 0)
		{
			return false;
		}
		if (configurableDataLog.SensorReadSubVIs == null || configurableDataLog.SensorReadSubVIs.Where((ConfigurableMethodCall t) => t.PossibleMethods.Count() == 0).Any())
		{
			return false;
		}
		NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument = configurableDataLog.PossibleMethods.First() as NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument;
		bool flag = virtualInstrument.Name.Leaf.EndsWith("DataLogMasterOn.vix", StringComparison.Ordinal);
		FlatSequenceFrame flatSequenceFrame = FlatSequenceFrame.Create(_currentDiagram);
		Dictionary<string, NationalInstruments.LabVIEW.DFIR.Tunnel> dictionary = new Dictionary<string, NationalInstruments.LabVIEW.DFIR.Tunnel>();
		foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal in configurableDataLog.Terminals)
		{
			if (terminal.Connected || terminal.DataType != X3SequenceWireDataType.DataType)
			{
				NationalInstruments.LabVIEW.DFIR.Tunnel tunnel = flatSequenceFrame.CreateTunnel(TranslateDirection(terminal.Direction), TunnelIndexingMode.NonIndexing, TranslateDataType(terminal.DataType), TranslateDataType(terminal.DataType));
				MapTerminalAndType(terminal, tunnel.GetOuterTerminal(0));
				dictionary.Add(terminal.Name, tunnel);
				if (!terminal.Connected && terminal.Direction == NationalInstruments.SourceModel.Modeling.Direction.Input && terminal.DataType != X3SequenceWireDataType.DataType)
				{
					object inMemoryConfiguredValue = ((ConfigurableMethodTerminal)terminal).InMemoryConfiguredValue;
					LogicException.Assert(inMemoryConfiguredValue != null, "Invalid string");
					Constant constant = Constant.Create(_currentDiagram, inMemoryConfiguredValue, terminal.DataType);
					constant.OutputTerminal.WireTo(tunnel.GetOuterTerminal(0));
				}
			}
		}
		MapNode(configurableDataLog, flatSequenceFrame);
		AttributeToken<bool> orCreateNamedAttributeToken = flatSequenceFrame.VI.GetOrCreateNamedAttributeToken<bool>("X3ScriptedSequenceFrame");
		flatSequenceFrame.SetAttribute(orCreateNamedAttributeToken, value: true);
		if (flag)
		{
			SparseAttributeToken<bool> orCreateNamedSparseAttributeToken = _currentDiagram.VI.GetOrCreateNamedSparseAttributeToken<bool>("X3VIContainsAsynchDataLoggingCall");
			_currentDiagram.VI.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
			NationalInstruments.LabVIEW.DFIR.Diagram blockDiagram = flatSequenceFrame.VI.BlockDiagram;
			Guid guid = Guid.NewGuid();
			string inMemoryStringConfiguredValue = (configurableDataLog.GetTerminal("Name") as ConfigurableMethodTerminal).InMemoryStringConfiguredValue;
			ConfigurableGlobal configurableGlobal = ConfigurableGlobal.Create(flatSequenceFrame.Diagram, "X3DatalogLocalStopCondition" + inMemoryStringConfiguredValue, 1);
			configurableGlobal.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
			configurableGlobal.Terminals[0].DataType = BuiltinDataType.Boolean;
			Constant.Create(flatSequenceFrame.Diagram, true).OutputTerminal.WireTo(configurableGlobal.Terminals[0]);
			NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop = NationalInstruments.LabVIEW.DFIR.WhileLoop.Create(flatSequenceFrame.Diagram, LoopConditionType.ContinueIfTrue);
			ConfigurableGlobal configurableGlobal2 = ConfigurableGlobal.Create(whileLoop.Diagram, "X3DatalogMutex" + inMemoryStringConfiguredValue, 1);
			configurableGlobal2.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Output;
			configurableGlobal2.Terminals[0].DataType = BuiltinDataType.Boolean;
			configurableGlobal2.Terminals[0].WireTo(whileLoop.LoopCondition.Terminals[0]);
			NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(configurableGlobal, whileLoop);
			ConfigurableGlobal configurableGlobal3 = ConfigurableGlobal.Create(flatSequenceFrame.Diagram, guid.ToString() + "X3DatalogAsynchTrigger", 1);
			configurableGlobal3.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
			configurableGlobal3.Terminals[0].DataType = BuiltinDataType.Boolean;
			Constant constant2 = Constant.Create(flatSequenceFrame.Diagram, true);
			NationalInstruments.LabVIEW.DFIR.Wire.Create(flatSequenceFrame.Diagram, constant2.OutputTerminal, configurableGlobal3.Terminals[0]);
			NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(whileLoop, configurableGlobal3);
			foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal2 in configurableDataLog.Terminals)
			{
				if (terminal2 is ConfigurableMethodTerminal && terminal2.DataType != X3SequenceWireDataType.DataType)
				{
					ConfigurableGlobal configurableGlobal4 = ConfigurableGlobal.Create(flatSequenceFrame.Diagram, guid.ToString() + terminal2.Name, 1);
					configurableGlobal4.Terminals[0].DataType = TranslateDataType(terminal2.DataType);
					configurableGlobal4.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
					NationalInstruments.LabVIEW.DFIR.Tunnel tunnel2 = Map.GetDFIRTerminal(terminal2).ParentNode as NationalInstruments.LabVIEW.DFIR.Tunnel;
					configurableGlobal4.Terminals[0].WireTo(tunnel2.GetInnerTerminal(0, 0));
					NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(configurableGlobal4, configurableGlobal3);
				}
			}
			NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop2 = NationalInstruments.LabVIEW.DFIR.WhileLoop.Create(blockDiagram, LoopConditionType.StopIfTrue);
			AddLoopStopCondition(whileLoop2, "X3DatalogGlobalStopCondition");
			NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop3 = NationalInstruments.LabVIEW.DFIR.WhileLoop.Create(whileLoop2.Diagram, LoopConditionType.StopIfTrue);
			NationalInstruments.LabVIEW.DFIR.CaseStructure caseStructure = NationalInstruments.LabVIEW.DFIR.CaseStructure.Create(whileLoop2.Diagram);
			caseStructure.CreateDiagram();
			caseStructure.Selector.CreateRange(0, DataRange.CreateSingleValueRange(false));
			caseStructure.Selector.CreateRange(1, DataRange.CreateSingleValueRange(true));
			foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal3 in configurableDataLog.Terminals)
			{
				if (terminal3.DataType != X3SequenceWireDataType.DataType)
				{
					ConfigurableGlobal configurableGlobal5 = ConfigurableGlobal.Create(whileLoop2.Diagram, guid.ToString() + terminal3.Name, 1);
					configurableGlobal5.Terminals[0].DataType = TranslateDataType(terminal3.DataType);
					configurableGlobal5.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Output;
					NationalInstruments.LabVIEW.DFIR.Tunnel tunnel3 = caseStructure.CreateTunnel(NationalInstruments.LabVIEW.DFIR.Direction.Input, TunnelIndexingMode.NonIndexing, configurableGlobal5.Terminals[0].DataType, configurableGlobal5.Terminals[0].DataType);
					dictionary[terminal3.Name] = tunnel3;
					configurableGlobal5.Terminals[0].WireTo(tunnel3.GetOuterTerminal(0));
					NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(whileLoop3, configurableGlobal5);
				}
			}
			AddLoopStopCondition(whileLoop3, guid.ToString() + "X3DatalogAsynchTrigger");
			ConfigurableGlobal configurableGlobal6 = AddLoopStopCondition(whileLoop3, "X3DatalogGlobalStopCondition");
			configurableGlobal6.Terminals[0].WireTo(caseStructure.Selector.GetOuterTerminal(0));
			NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(whileLoop3, caseStructure);
			ScriptDataloggingMaster(configurableDataLog, caseStructure, dictionary);
			ConfigurableGlobal configurableGlobal7 = ConfigurableGlobal.Create(whileLoop2.Diagram, guid.ToString() + "X3DatalogAsynchTrigger", 1);
			configurableGlobal7.Terminals[0].DataType = BuiltinDataType.Boolean;
			configurableGlobal7.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
			Constant.Create(whileLoop2.Diagram, false).OutputTerminal.WireTo(configurableGlobal7.Terminals[0]);
			NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(caseStructure, configurableGlobal7);
		}
		else
		{
			ScriptDataloggingMaster(configurableDataLog, flatSequenceFrame, dictionary);
		}
		return true;
	}

	private bool DFIRBuildConfigurableDataLogStop(ConfigurableMethodCall datalogStop)
	{
		if (datalogStop.Host.GetExportedValue<IDeviceModel>().GetRuntimeType() == "NXT")
		{
			return false;
		}
		if (datalogStop.PossibleMethods.Count() == 0)
		{
			return false;
		}
		FlatSequenceFrame flatSequenceFrame = FlatSequenceFrame.Create(_currentDiagram);
		MapNode(datalogStop, flatSequenceFrame);
		foreach (NationalInstruments.SourceModel.Modeling.Terminal terminal in datalogStop.Terminals)
		{
			if (terminal.Connected && terminal.DataType == X3SequenceWireDataType.DataType)
			{
				NationalInstruments.LabVIEW.DFIR.Tunnel tunnel = flatSequenceFrame.CreateTunnel(TranslateDirection(terminal.Direction), TunnelIndexingMode.NonIndexing, TranslateDataType(terminal.DataType), TranslateDataType(terminal.DataType));
				MapTerminalAndType(terminal, tunnel.GetOuterTerminal(0));
			}
		}
		string inMemoryStringConfiguredValue = (datalogStop.GetTerminal("Name") as ConfigurableMethodTerminal).InMemoryStringConfiguredValue;
		ConfigurableGlobal configurableGlobal = ConfigurableGlobal.Create(flatSequenceFrame.Diagram, "X3DatalogLocalStopCondition" + inMemoryStringConfiguredValue, 1);
		configurableGlobal.Terminals[0].DataType = BuiltinDataType.Boolean;
		configurableGlobal.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Input;
		Constant constant = Constant.Create(flatSequenceFrame.Diagram, true);
		constant.OutputTerminal.WireTo(configurableGlobal.Terminals[0]);
		NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop = NationalInstruments.LabVIEW.DFIR.WhileLoop.Create(flatSequenceFrame.Diagram, LoopConditionType.ContinueIfTrue);
		ConfigurableGlobal configurableGlobal2 = ConfigurableGlobal.Create(whileLoop.Diagram, "X3DatalogMutex" + inMemoryStringConfiguredValue, 1);
		configurableGlobal2.Terminals[0].Direction = NationalInstruments.LabVIEW.DFIR.Direction.Output;
		configurableGlobal2.Terminals[0].DataType = BuiltinDataType.Boolean;
		configurableGlobal2.Terminals[0].WireTo(whileLoop.LoopCondition.Terminals[0]);
		NationalInstruments.LabVIEW.DFIR.Node.CreateOrderConnection(configurableGlobal, whileLoop);
		return true;
	}

	private static void DestroyConnectedConstant(NationalInstruments.LabVIEW.DFIR.MethodCall methodCall, int terminalIndex)
	{
		methodCall.Terminals[terminalIndex].ConnectedTerminal.ParentNode.Terminals.Where((NationalInstruments.LabVIEW.DFIR.Terminal t) => t.Direction == NationalInstruments.LabVIEW.DFIR.Direction.Input).First().ConnectedTerminal.ParentNode.UnwireAndDestroy();
	}

	private List<NationalInstruments.LabVIEW.DFIR.MethodCall> GetMethodCallsByPrefix(NationalInstruments.LabVIEW.DFIR.Diagram currentDiagram, string prefix)
	{
		List<NationalInstruments.LabVIEW.DFIR.MethodCall> source = (from o in currentDiagram.Nodes
			where o is NationalInstruments.LabVIEW.DFIR.MethodCall
			select (NationalInstruments.LabVIEW.DFIR.MethodCall)o).ToList();
		source = source.Where((NationalInstruments.LabVIEW.DFIR.MethodCall t) => t.TargetName.Leaf.ToString().StartsWith(prefix, StringComparison.Ordinal)).ToList();
		foreach (NationalInstruments.LabVIEW.DFIR.Structure item in currentDiagram.Nodes.Where((NationalInstruments.LabVIEW.DFIR.Node t) => t is NationalInstruments.LabVIEW.DFIR.Structure))
		{
			foreach (NationalInstruments.LabVIEW.DFIR.Diagram diagram in item.Diagrams)
			{
				source = source.Concat(GetMethodCallsByPrefix(diagram, prefix)).ToList();
			}
		}
		return source;
	}
}
