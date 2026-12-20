using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.DFIRVIModelTranslation;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIRVI", Justification = "TODO")]
public class DFIRVIModelMap
{
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
	private Dictionary<Element, NationalInstruments.LabVIEW.DFIR.Node> _modelToDFIRNodeMap;

	private Dictionary<NationalInstruments.LabVIEW.DFIR.Node, Element> _dfirToModelNodeMap;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
	private Dictionary<NationalInstruments.SourceModel.Modeling.Terminal, NationalInstruments.LabVIEW.DFIR.Terminal> _modelToDFIRTerminalMap;

	private Dictionary<NationalInstruments.LabVIEW.DFIR.Terminal, NationalInstruments.SourceModel.Modeling.Terminal> _dfirToModelTerminalMap;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
	private Dictionary<NationalInstruments.LabVIEW.VI.SourceModel.DataItem, NationalInstruments.LabVIEW.DFIR.DataItem> _modelToDFIRDataItemMap;

	private Dictionary<NationalInstruments.LabVIEW.DFIR.DataItem, NationalInstruments.LabVIEW.VI.SourceModel.DataItem> _dfirToModelDataItemMap;

	private Dictionary<NationalInstruments.SourceModel.Modeling.Node, PluginNodeTerminalAssociator> _modelToTerminalAssociatorMap;

	internal DFIRVIModelMap()
	{
		_modelToDFIRNodeMap = new Dictionary<Element, NationalInstruments.LabVIEW.DFIR.Node>();
		_dfirToModelNodeMap = new Dictionary<NationalInstruments.LabVIEW.DFIR.Node, Element>();
		_modelToDFIRTerminalMap = new Dictionary<NationalInstruments.SourceModel.Modeling.Terminal, NationalInstruments.LabVIEW.DFIR.Terminal>();
		_dfirToModelTerminalMap = new Dictionary<NationalInstruments.LabVIEW.DFIR.Terminal, NationalInstruments.SourceModel.Modeling.Terminal>();
		_modelToDFIRDataItemMap = new Dictionary<NationalInstruments.LabVIEW.VI.SourceModel.DataItem, NationalInstruments.LabVIEW.DFIR.DataItem>();
		_dfirToModelDataItemMap = new Dictionary<NationalInstruments.LabVIEW.DFIR.DataItem, NationalInstruments.LabVIEW.VI.SourceModel.DataItem>();
		_modelToTerminalAssociatorMap = new Dictionary<NationalInstruments.SourceModel.Modeling.Node, PluginNodeTerminalAssociator>();
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
	public NationalInstruments.LabVIEW.DFIR.DataItem GetDFIRDataItem(NationalInstruments.LabVIEW.VI.SourceModel.DataItem dataItem)
	{
		return _modelToDFIRDataItemMap[dataItem];
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
	public NationalInstruments.LabVIEW.DFIR.Node GetDFIRNode(Element element)
	{
		return _modelToDFIRNodeMap[element];
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
	public NationalInstruments.LabVIEW.DFIR.Node TryGetDFIRNode(Element element)
	{
		_modelToDFIRNodeMap.TryGetValue(element, out var value);
		return value;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
	public NationalInstruments.LabVIEW.DFIR.Terminal GetDFIRTerminal(NationalInstruments.SourceModel.Modeling.Terminal terminal)
	{
		return _modelToDFIRTerminalMap[terminal];
	}

	public NationalInstruments.LabVIEW.DFIR.Terminal TryGetDFIRTerminal(NationalInstruments.SourceModel.Modeling.Terminal terminal)
	{
		_modelToDFIRTerminalMap.TryGetValue(terminal, out var value);
		return value;
	}

	public NationalInstruments.LabVIEW.VI.SourceModel.DataItem GetModelDataItem(NationalInstruments.LabVIEW.DFIR.DataItem dataItem)
	{
		return _dfirToModelDataItemMap[dataItem];
	}

	public Element GetModelElement(NationalInstruments.LabVIEW.DFIR.Node node)
	{
		return _dfirToModelNodeMap[node];
	}

	public NationalInstruments.SourceModel.Modeling.Terminal GetModelTerminal(NationalInstruments.LabVIEW.DFIR.Terminal terminal)
	{
		return _dfirToModelTerminalMap[terminal];
	}

	internal void MapDataItem(NationalInstruments.LabVIEW.VI.SourceModel.DataItem modelDataItem, NationalInstruments.LabVIEW.DFIR.DataItem dfirDataItem)
	{
		_modelToDFIRDataItemMap.Add(modelDataItem, dfirDataItem);
		_dfirToModelDataItemMap.Add(dfirDataItem, modelDataItem);
	}

	internal void MapNode(Element element, NationalInstruments.LabVIEW.DFIR.Node node)
	{
		_modelToDFIRNodeMap.Add(element, node);
		_dfirToModelNodeMap.Add(node, element);
	}

	internal void MapTerminal(NationalInstruments.SourceModel.Modeling.Terminal modelTerminal, NationalInstruments.LabVIEW.DFIR.Terminal dfirTerminal)
	{
		_modelToDFIRTerminalMap.Add(modelTerminal, dfirTerminal);
		_dfirToModelTerminalMap.Add(dfirTerminal, modelTerminal);
	}

	internal PluginNodeTerminalAssociator GetPlugInNodeTerminalAssociator(NationalInstruments.SourceModel.Modeling.Node plugInNode)
	{
		return _modelToTerminalAssociatorMap[plugInNode];
	}

	internal void MapPlugInNodeTerminalAssociator(NationalInstruments.SourceModel.Modeling.Node plugInNode, PluginNodeTerminalAssociator associator)
	{
		_modelToTerminalAssociatorMap.Add(plugInNode, associator);
	}
}
