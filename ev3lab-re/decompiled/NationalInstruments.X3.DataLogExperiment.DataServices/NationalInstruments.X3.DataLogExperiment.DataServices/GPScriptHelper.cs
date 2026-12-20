using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

[Export]
public class GPScriptHelper
{
	private enum BorderNodeType
	{
		IsNewZoneTerminalOut,
		ZoneValueTerminalOut,
		SensorTerminalIn
	}

	private const string GlobalVariableArrayName = "SpicyData-6098ae33-6797-43c8-8cb3-38b9e96de08f";

	private IEnumerable<VIDependency> _graphProgramVIs;

	private BlockDiagram _blockDiagram;

	private ConfigurableMethodCall _startBlock;

	private ConfigurableMethodCall _readGlobalVariableDataArrayMethodCall;

	private ConfigurableMethodCall _datalogMethodCall;

	private TypeFilteredCollection<DatalogVerticalAxisModel, Element> _axisDictionary;

	private ConfigurableWhileLoop _theWhileLoop;

	private ConfigurableCaseStructure _globalVariableCaseStructure;

	private ConfigurableMethodCall _theReadArrayAtIndexMethodCall;

	private ConfigurableCaseStructure _theZoneCaseStructure;

	private ConfigurableFlatCaseStructure _theZoneFlatCaseStructure;

	private List<string> _enabledZoneVINames;

	private List<double> _triggers;

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public BlockCollectionModel BlockCollectionModel { get; set; }

	[Import]
	public X3ScriptingSupport X3ScriptingSupport { get; set; }

	[Import]
	public DeviceModel TheDeviceModel { get; set; }

	public string DatalogFileBaseName
	{
		get
		{
			if (TheDeviceModel.RuntimeType == "PBR" && _datalogMethodCall != null)
			{
				Terminal terminal = _datalogMethodCall.Terminals.Where((Terminal t) => t.Name == "Name").SingleOrDefault();
				return ((ConfigurableMethodTerminal)terminal).ConfiguredValue;
			}
			return string.Empty;
		}
	}

	public void ScriptCreateDataLoggingProgram(BlockDiagram blockDiagram, double duration, DatalogDurationUnit durationUnit, double rate, DatalogRateMode rateMode, List<DatalogExpPortConfigInfo> configInfoList)
	{
		blockDiagram.Children.Clear();
		BlockDefinition blockDefinition = BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.ReferenceSubType == ReferenceSubType.StartBlock).First();
		ConfigurableMethodCall configurableMethodCall = X3ScriptingSupport.ScriptBlock(blockDefinition, blockDiagram);
		ConfigurableMethodCall configurableMethodCall2 = CreateConfiguredDatalogBlock(blockDiagram, duration, durationUnit, rate, rateMode, configInfoList);
		blockDiagram.WireWithin(configurableMethodCall.SequenceOutTerminal, configurableMethodCall2.SequenceInTerminal);
	}

	public void ScriptDatalogProgram(BlockDiagram blockDiagram, double duration, DatalogDurationUnit durationUnit, double rate, DatalogRateMode rateMode, List<DatalogExpPortConfigInfo> configInfoList, TypeFilteredCollection<DatalogVerticalAxisModel, Element> axisDictionary, IEnumerable<VIDependency> graphProgramVIs)
	{
		if (TheDeviceModel.RuntimeType == "NXT")
		{
			ScriptDatalogProgramNXT(blockDiagram, duration, durationUnit, configInfoList);
		}
		else
		{
			ScriptDatalogProgramEV3(blockDiagram, duration, durationUnit, rate, rateMode, configInfoList, axisDictionary, graphProgramVIs);
		}
	}

	public void ScriptDatalogProgramNXT(BlockDiagram blockDiagram, double duration, DatalogDurationUnit durationUnit, List<DatalogExpPortConfigInfo> configInfoList)
	{
		_blockDiagram = blockDiagram;
		_blockDiagram.Children.Clear();
		BlockDefinition blockDefinition = BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.ReferenceSubType == ReferenceSubType.StartBlock).First();
		_startBlock = X3ScriptingSupport.ScriptBlock(blockDefinition, blockDiagram);
		ConfigurableMethodCall configurableMethodCall = _startBlock;
		IEnumerable<DatalogExpPortConfigInfo> enumerable = configInfoList.Where((DatalogExpPortConfigInfo t) => t.SelectedHardware != null);
		IEnumerable<BlockDefinition> second = enumerable.Select((DatalogExpPortConfigInfo t) => t.SelectedMode.BlockDefinition);
		IEnumerable<KeyValuePair<DatalogExpPortConfigInfo, BlockDefinition>> enumerable2 = enumerable.Zip(second);
		foreach (KeyValuePair<DatalogExpPortConfigInfo, BlockDefinition> item in enumerable2)
		{
			ConfigurableMethodCall configurableMethodCall2 = X3ScriptingSupport.ScriptBlock(item.Value, blockDiagram);
			string name = item.Value.ParamInfoList.Where((ParamInfo t) => t.IsPort).Single().Name;
			X3ScriptingSupport.SetTerminalConfiguredValue(configurableMethodCall2, name, item.Key.SelectedPort);
			blockDiagram.WireWithin(configurableMethodCall.SequenceOutTerminal, configurableMethodCall2.SequenceInTerminal);
			configurableMethodCall = configurableMethodCall2;
		}
		BlockDefinition blockDefinition2 = GetBlockDefinition("LoopCondition", "Unlimited");
		_theWhileLoop = X3ScriptingSupport.ScriptWhileLoop(blockDefinition2, blockDiagram);
		blockDiagram.WireWithin(configurableMethodCall.SequenceOutTerminal, _theWhileLoop.SequenceInTerminal);
	}

	public void ScriptDatalogProgramEV3(BlockDiagram blockDiagram, double duration, DatalogDurationUnit durationUnit, double rate, DatalogRateMode rateMode, List<DatalogExpPortConfigInfo> configInfoList, TypeFilteredCollection<DatalogVerticalAxisModel, Element> axisDictionary, IEnumerable<VIDependency> graphProgramVIs)
	{
		_blockDiagram = blockDiagram;
		_axisDictionary = axisDictionary;
		_graphProgramVIs = graphProgramVIs;
		_blockDiagram.Children.Clear();
		BlockDefinition blockDefinition = BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.ReferenceSubType == ReferenceSubType.StartBlock).First();
		_startBlock = X3ScriptingSupport.ScriptBlock(blockDefinition, blockDiagram);
		int count = configInfoList.Count;
		float[] array = new float[count];
		for (int num = 0; num < count; num++)
		{
			array[num] = float.NaN;
		}
		ConfigurableMethodCall configurableMethodCall = CreateAndConfigureArrayConstantBlock(array, _blockDiagram);
		blockDiagram.WireWithin(_startBlock.SequenceOutTerminal, configurableMethodCall.SequenceInTerminal);
		ConfigurableMethodCall configurableMethodCall2 = CreateAndConfigureGlobalVariableDataArrayBlock("WriteNumericArray", _blockDiagram);
		blockDiagram.WireWithin(configurableMethodCall.SequenceOutTerminal, configurableMethodCall2.SequenceInTerminal);
		blockDiagram.WireWithin(GetNodeTerminal(configurableMethodCall, "valueOut"), GetNodeTerminal(configurableMethodCall2, "valueIn"));
		_datalogMethodCall = CreateConfiguredDatalogBlock(blockDiagram, duration, durationUnit, rate, rateMode, configInfoList);
		blockDiagram.WireWithin(configurableMethodCall2.SequenceOutTerminal, _datalogMethodCall.SequenceInTerminal);
		ConfigurableMethodCall configurableMethodCall3 = CreateBlockOnDiagram("Interrupt", "Interrupt", _blockDiagram);
		blockDiagram.WireWithin(_datalogMethodCall.SequenceOutTerminal, configurableMethodCall3.SequenceInTerminal);
		ConfigurableMethodCall configurableMethodCall4 = CreateBlockOnDiagram("Constant", "Boolean", _blockDiagram);
		X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall4, "valueIn", true);
		blockDiagram.WireWithin(configurableMethodCall2.SequenceOutTerminal, configurableMethodCall4.SequenceInTerminal);
		_globalVariableCaseStructure = X3ScriptingSupport.ScriptCase(null, _blockDiagram);
		blockDiagram.WireWithin(configurableMethodCall4.SequenceOutTerminal, _globalVariableCaseStructure.PairedConfigurableMethodCall.SequenceInTerminal);
		blockDiagram.WireWithin(GetNodeTerminal(configurableMethodCall4, "valueOut"), GetNodeTerminal(_globalVariableCaseStructure.PairedConfigurableMethodCall, "Boolean"));
		BlockDefinition blockDefinition2 = GetBlockDefinition("LoopCondition", "Unlimited");
		_theWhileLoop = X3ScriptingSupport.ScriptWhileLoop(blockDefinition2, blockDiagram);
		blockDiagram.WireWithin(_globalVariableCaseStructure.SequenceOutTerminal, _theWhileLoop.SequenceInTerminal);
		_readGlobalVariableDataArrayMethodCall = CreateAndConfigureGlobalVariableDataArrayBlock("ReadNumericArray", _theWhileLoop.NestedDiagram);
		_theWhileLoop.NestedDiagram.WireWithin(_theWhileLoop.BuiltInMethodLoopIndex.SequenceOutTerminal, _readGlobalVariableDataArrayMethodCall.SequenceInTerminal);
		IEnumerable<DatalogExpPortConfigInfo> enumerable = configInfoList.Where((DatalogExpPortConfigInfo t) => t.SelectedHardware != null);
		IEnumerable<BlockDefinition> second = enumerable.Select((DatalogExpPortConfigInfo t) => t.SelectedMode.BlockDefinition);
		string text = "PreviousZone";
		int num2 = 0;
		IEnumerable<KeyValuePair<DatalogExpPortConfigInfo, BlockDefinition>> enumerable2 = enumerable.Zip(second);
		foreach (KeyValuePair<DatalogExpPortConfigInfo, BlockDefinition> item in enumerable2)
		{
			ScriptGraphProgramForSensor(item, text + num2.ToString(CultureInfo.InvariantCulture), num2);
			num2++;
		}
	}

	private ConfigurableMethodCall CreateConfiguredDatalogBlock(BlockDiagram blockDiagram, double duration, DatalogDurationUnit durationUnit, double rate, DatalogRateMode rateMode, List<DatalogExpPortConfigInfo> ConfigInfoList)
	{
		string datalogTargetName = ((durationUnit == DatalogDurationUnit.Seconds) ? "X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_DataLogMaster.vix" : "X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_DataLogMasterMinutes.vix");
		BlockDefinition datalogBlockDefinition = BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.ReferenceName == datalogTargetName).Single();
		IEnumerable<DatalogExpPortConfigInfo> enumerable = ConfigInfoList.Where((DatalogExpPortConfigInfo t) => t.SelectedHardware != null);
		IEnumerable<BlockDefinition> sensorDefinitions = enumerable.Select((DatalogExpPortConfigInfo t) => t.SelectedMode.BlockDefinition);
		ConfigurableMethodCall configurableMethodCall = X3ScriptingSupport.ScriptDatalogBlockWithSensors(datalogBlockDefinition, sensorDefinitions, blockDiagram);
		X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall, "Duration", Convert.ToSingle(duration));
		X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall, "Rate", Convert.ToSingle(rate));
		double value = 0.0;
		if (rateMode == DatalogRateMode.SecondsBetweenSamples)
		{
			value = 1.0;
		}
		X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall, "Rate Mode", Convert.ToSingle(value));
		IEnumerable<KeyValuePair<DatalogExpPortConfigInfo, ConfigurableMethodCall>> enumerable2 = enumerable.Zip(configurableMethodCall.SensorReadSubVIs);
		foreach (KeyValuePair<DatalogExpPortConfigInfo, ConfigurableMethodCall> item in enumerable2)
		{
			DatalogExpPortConfigInfo key = item.Key;
			ConfigurableMethodCall value2 = item.Value;
			string name = key.SelectedMode.BlockDefinition.ParamInfoList.Where((ParamInfo t) => t.IsPort).Single().Name;
			X3ScriptingSupport.SetTerminalConfiguredValue(value2, name, key.SelectedPort);
		}
		return configurableMethodCall;
	}

	private void ScriptGraphProgramForSensor(KeyValuePair<DatalogExpPortConfigInfo, BlockDefinition> sensorConfigInfoAndBlockDefinition, string variableName, int sensorIndex)
	{
		DetermineEnabledZonesAndTriggers(sensorConfigInfoAndBlockDefinition.Key.ID);
		if (_enabledZoneVINames.Count <= 0)
		{
			return;
		}
		if (_enabledZoneVINames.Count == 1)
		{
			ScriptSingleZone(variableName);
			return;
		}
		CreateAndConfigureVariableBlock(variableName);
		_theReadArrayAtIndexMethodCall = CreateAndConfigureReadArrayAtIndexBlock(sensorIndex, _theWhileLoop.NestedDiagram);
		_theWhileLoop.NestedDiagram.WireWithin(_readGlobalVariableDataArrayMethodCall.SequenceOutTerminal, _theReadArrayAtIndexMethodCall.SequenceInTerminal);
		_theWhileLoop.NestedDiagram.WireWithin(GetNodeTerminal(_readGlobalVariableDataArrayMethodCall, "valueOut"), GetNodeTerminal(_theReadArrayAtIndexMethodCall, "arrayInNumeric"));
		ConfigurableMethodCall configurableMethodCall = CreateBlockOnDiagram("Compare", "GreaterOrEqual", _theWhileLoop.NestedDiagram);
		X3ScriptingSupport.SetTerminalConfiguredValue(configurableMethodCall, "y", "0");
		_theWhileLoop.NestedDiagram.WireWithin(_theReadArrayAtIndexMethodCall.SequenceOutTerminal, configurableMethodCall.SequenceInTerminal);
		_theWhileLoop.NestedDiagram.WireWithin(GetNodeTerminal(_theReadArrayAtIndexMethodCall, "valueOut"), GetNodeTerminal(configurableMethodCall, "x"));
		ConfigurableMethodCall configurableMethodCall2 = CreateBlockOnDiagram("Compare", "LessOrEqual", _theWhileLoop.NestedDiagram);
		X3ScriptingSupport.SetTerminalConfiguredValue(configurableMethodCall2, "y", "0");
		_theWhileLoop.NestedDiagram.WireWithin(configurableMethodCall.SequenceOutTerminal, configurableMethodCall2.SequenceInTerminal);
		_theWhileLoop.NestedDiagram.WireWithin(GetNodeTerminal(_theReadArrayAtIndexMethodCall, "valueOut"), GetNodeTerminal(configurableMethodCall2, "x"));
		ConfigurableMethodCall configurableMethodCall3 = CreateBlockOnDiagram("BooleanOperations", "Or", _theWhileLoop.NestedDiagram);
		_theWhileLoop.NestedDiagram.WireWithin(configurableMethodCall2.SequenceOutTerminal, configurableMethodCall3.SequenceInTerminal);
		_theWhileLoop.NestedDiagram.WireWithin(GetNodeTerminal(configurableMethodCall, "Result"), GetNodeTerminal(configurableMethodCall3, "A"));
		_theWhileLoop.NestedDiagram.WireWithin(GetNodeTerminal(configurableMethodCall2, "Result"), GetNodeTerminal(configurableMethodCall3, "B"));
		ConfigurableCaseStructure configurableCaseStructure = X3ScriptingSupport.ScriptCase(null, _theWhileLoop.NestedDiagram);
		_theWhileLoop.NestedDiagram.WireWithin(configurableMethodCall3.SequenceOutTerminal, configurableCaseStructure.PairedConfigurableMethodCall.SequenceInTerminal);
		_theWhileLoop.NestedDiagram.WireWithin(GetNodeTerminal(configurableMethodCall3, "Result"), GetNodeTerminal(configurableCaseStructure.PairedConfigurableMethodCall, "Boolean"));
		CaseDiagram caseDiagram = GetCaseDiagram(configurableCaseStructure, "True");
		ConfigurableMethodCall configurableMethodCall4 = CreateAndConfigureCompareGreaterThanBlock(caseDiagram, _triggers[0]);
		caseDiagram.WireWithin(((ConfigurableCaseDiagram)caseDiagram).LeftSequenceNode.SequenceTerminal, configurableMethodCall4.SequenceInTerminal);
		caseDiagram.WireWithin(_theReadArrayAtIndexMethodCall.SequenceOutTerminal, configurableMethodCall4.SequenceInTerminal);
		_blockDiagram.WireBetween(GetNodeTerminal(_theReadArrayAtIndexMethodCall, "valueOut"), GetNodeTerminal(configurableMethodCall4, "x"));
		ConfigurableCaseStructure configurableCaseStructure2 = X3ScriptingSupport.ScriptCase(null, caseDiagram);
		caseDiagram.WireWithin(configurableMethodCall4.SequenceOutTerminal, configurableCaseStructure2.PairedConfigurableMethodCall.SequenceInTerminal);
		caseDiagram.WireWithin(GetNodeTerminal(configurableMethodCall4, "Result"), GetNodeTerminal(configurableCaseStructure2.PairedConfigurableMethodCall, "Boolean"));
		_theZoneCaseStructure = X3ScriptingSupport.ScriptCase(null, caseDiagram);
		caseDiagram.WireWithin(configurableCaseStructure2.SequenceOutTerminal, _theZoneCaseStructure.PairedConfigurableMethodCall.SequenceInTerminal);
		CaseDiagram caseDiagram2 = GetCaseDiagram(_theZoneCaseStructure, "True");
		_theZoneFlatCaseStructure = X3ScriptingSupport.ScriptFlatCase(GetBlockDefinition("CaseSelector", "Numeric"), caseDiagram2);
		caseDiagram2.WireWithin(((ConfigurableCaseDiagram)caseDiagram2).LeftSequenceNode.SequenceTerminal, _theZoneFlatCaseStructure.PairedConfigurableMethodCall.SequenceInTerminal);
		_theZoneFlatCaseStructure.SelectorType = BuiltinDataType.Int32;
		CaseDiagram caseDiagram3 = GetCaseDiagram(_theZoneFlatCaseStructure, "True");
		caseDiagram3.Pattern = "0";
		CaseDiagram caseDiagram4 = GetCaseDiagram(_theZoneFlatCaseStructure, "False");
		caseDiagram4.Pattern = "1";
		for (int i = 2; i < _enabledZoneVINames.Count; i++)
		{
			NestedDiagram nestedDiagram = _theZoneFlatCaseStructure.CreateNestedDiagram();
			_theZoneFlatCaseStructure.Children.Add(nestedDiagram);
			((CaseDiagram)nestedDiagram).Pattern = i.ToString(CultureInfo.InvariantCulture);
		}
		for (int j = 0; j < _enabledZoneVINames.Count; j++)
		{
			AddZoneVIToGraphProgram(_enabledZoneVINames[j], GetZoneDiagram(_theZoneFlatCaseStructure, j.ToString(CultureInfo.InvariantCulture)));
		}
		ScriptMultipleZones(configurableCaseStructure2, 1, variableName, null, null, null);
	}

	private void DetermineEnabledZonesAndTriggers(string axisID)
	{
		_enabledZoneVINames = new List<string>();
		_triggers = new List<double>();
		DatalogVerticalAxisModel datalogVerticalAxisModel = null;
		try
		{
			datalogVerticalAxisModel = _axisDictionary.Where((DatalogVerticalAxisModel t) => t.ID == axisID).SingleOrDefault();
		}
		catch (InvalidOperationException)
		{
			X3Log.DebugLog.WriteLine("Multiple axes have the same ID! Do not script any zones associated with this axis.");
			return;
		}
		if (datalogVerticalAxisModel != null)
		{
			if (datalogVerticalAxisModel.IsZone0Enabled)
			{
				_enabledZoneVINames.Add(datalogVerticalAxisModel.Zone0VIName);
			}
			if (datalogVerticalAxisModel.IsZone1Enabled)
			{
				_enabledZoneVINames.Add(datalogVerticalAxisModel.Zone1VIName);
			}
			if (datalogVerticalAxisModel.IsZone2Enabled)
			{
				_enabledZoneVINames.Add(datalogVerticalAxisModel.Zone2VIName);
			}
			if (datalogVerticalAxisModel.IsTrigger0Enabled)
			{
				_triggers.Add(datalogVerticalAxisModel.Trigger0Value);
			}
			if (datalogVerticalAxisModel.IsTrigger1Enabled)
			{
				_triggers.Add(datalogVerticalAxisModel.Trigger1Value);
			}
		}
	}

	private void ScriptSingleZone(string variableName)
	{
		CreateAndConfigureVariableBlock(variableName);
		ConfigurableMethodCall configurableMethodCall = CreateBlockOnDiagram("Variable", "ReadNumeric", _theWhileLoop.NestedDiagram);
		X3ScriptingSupport.SetTerminalConfiguredValue(configurableMethodCall, "name", variableName);
		ConfigurableMethodCall configurableMethodCall2 = CreateBlockOnDiagram("Constant", "Numeric", _theWhileLoop.NestedDiagram);
		X3ScriptingSupport.SetTerminalConfiguredValue(configurableMethodCall2, "valueIn", "0");
		ConfigurableMethodCall configurableMethodCall3 = CreateBlockOnDiagram("Compare", "NotEqual", _theWhileLoop.NestedDiagram);
		ConfigurableMethodCall configurableMethodCall4 = CreateBlockOnDiagram("Variable", "WriteNumeric", _theWhileLoop.NestedDiagram);
		X3ScriptingSupport.SetTerminalConfiguredValue(configurableMethodCall4, "name", variableName);
		_theWhileLoop.NestedDiagram.WireWithin(_theWhileLoop.BuiltInMethodLoopIndex.SequenceOutTerminal, configurableMethodCall.SequenceInTerminal);
		_theWhileLoop.NestedDiagram.WireWithin(configurableMethodCall.SequenceOutTerminal, configurableMethodCall2.SequenceInTerminal);
		_theWhileLoop.NestedDiagram.WireWithin(configurableMethodCall2.SequenceOutTerminal, configurableMethodCall3.SequenceInTerminal);
		_theWhileLoop.NestedDiagram.WireWithin(configurableMethodCall3.SequenceOutTerminal, configurableMethodCall4.SequenceInTerminal);
		_theWhileLoop.NestedDiagram.WireWithin(GetNodeTerminal(configurableMethodCall, "valueOut"), GetNodeTerminal(configurableMethodCall3, "x"));
		_theWhileLoop.NestedDiagram.WireWithin(GetNodeTerminal(configurableMethodCall2, "valueOut"), GetNodeTerminal(configurableMethodCall3, "y"));
		_theWhileLoop.NestedDiagram.WireWithin(GetNodeTerminal(configurableMethodCall2, "valueOut"), GetNodeTerminal(configurableMethodCall4, "valueIn"));
		ConfigurableCaseStructure configurableCaseStructure = X3ScriptingSupport.ScriptCase(null, _theWhileLoop.NestedDiagram);
		_theWhileLoop.NestedDiagram.WireWithin(configurableMethodCall4.SequenceOutTerminal, configurableCaseStructure.PairedConfigurableMethodCall.SequenceInTerminal);
		_theWhileLoop.NestedDiagram.WireWithin(GetNodeTerminal(configurableMethodCall3, "Result"), GetNodeTerminal(configurableCaseStructure.PairedConfigurableMethodCall, "Boolean"));
		CaseDiagram caseDiagram = GetCaseDiagram(configurableCaseStructure, "True");
		AddZoneVIToGraphProgram(_enabledZoneVINames[0], caseDiagram);
	}

	private void ScriptMultipleZones(ConfigurableCaseStructure caseStructure, int index, string variableName, BorderNodeTerminal sensorValueIn, BorderNodeTerminal zoneValueOut, BorderNodeTerminal isNewZoneOut)
	{
		Tuple<NodeTerminal, NodeTerminal> tuple = CreateFourBlockZoneLogic(caseStructure, "True", index - 1, variableName);
		if (zoneValueOut == null && isNewZoneOut == null)
		{
			_blockDiagram.WireBetween(tuple.Item1, GetNodeTerminal(_theZoneCaseStructure.PairedConfigurableMethodCall, "Boolean"));
			_blockDiagram.WireBetween(tuple.Item2, GetNodeTerminal(_theZoneFlatCaseStructure.PairedConfigurableMethodCall, "Number"));
		}
		else
		{
			GetCaseDiagram(caseStructure, "True");
			_blockDiagram.WireBetween(tuple.Item1, isNewZoneOut);
			_blockDiagram.WireBetween(tuple.Item2, zoneValueOut);
		}
		CaseDiagram caseDiagram = GetCaseDiagram(caseStructure, "False");
		if (index < _triggers.Count)
		{
			ConfigurableMethodCall configurableMethodCall = CreateAndConfigureCompareGreaterThanBlock(caseDiagram, _triggers[index]);
			caseDiagram.WireWithin(((ConfigurableCaseDiagram)caseDiagram).LeftSequenceNode.SequenceTerminal, configurableMethodCall.SequenceInTerminal);
			if (sensorValueIn == null)
			{
				_blockDiagram.WireBetween(GetOutputTerminal(_theReadArrayAtIndexMethodCall), GetNodeTerminal(configurableMethodCall, "x"));
			}
			else
			{
				caseDiagram.WireWithin(sensorValueIn, GetNodeTerminal(configurableMethodCall, "x"));
			}
			ConfigurableCaseStructure configurableCaseStructure = X3ScriptingSupport.ScriptCase(null, caseDiagram);
			caseDiagram.WireWithin(configurableMethodCall.SequenceOutTerminal, configurableCaseStructure.PairedConfigurableMethodCall.SequenceInTerminal);
			caseDiagram.WireWithin(GetNodeTerminal(configurableMethodCall, "Result"), GetNodeTerminal(configurableCaseStructure.PairedConfigurableMethodCall, "Boolean"));
			ScriptMultipleZones(configurableCaseStructure, index + 1, variableName, GetBorderNodeTerminal(caseDiagram, BorderNodeType.SensorTerminalIn), GetBorderNodeTerminal(caseDiagram, BorderNodeType.ZoneValueTerminalOut), GetBorderNodeTerminal(caseDiagram, BorderNodeType.IsNewZoneTerminalOut));
		}
		else
		{
			Tuple<NodeTerminal, NodeTerminal> tuple2 = CreateFourBlockZoneLogic(caseStructure, "False", index, variableName);
			caseDiagram.WireWithin(tuple2.Item1, GetBorderNodeTerminal(caseDiagram, BorderNodeType.IsNewZoneTerminalOut));
			caseDiagram.WireWithin(tuple2.Item2, GetBorderNodeTerminal(caseDiagram, BorderNodeType.ZoneValueTerminalOut));
		}
	}

	private void ConfigureZoneVariableNodesInCaseDiagram(Diagram diagram, string zoneVariableName)
	{
		foreach (Node node in diagram.Nodes)
		{
			if (node is ConfigurableMethodCall && (((MethodCall)node).FileName == "GlobalSetSingle" || ((MethodCall)node).FileName == "GlobalGetSingle"))
			{
				X3ScriptingSupport.SetTerminalConfiguredValue((ConfigurableMethodCall)node, "name", zoneVariableName);
			}
		}
	}

	private void AddZoneVIToGraphProgram(string viName, Diagram diagram)
	{
		VirtualInstrument graphProgrammingVI = GetGraphProgrammingVI(viName);
		if (graphProgrammingVI == null)
		{
			return;
		}
		ElementSelection elementSelection = new ElementSelection();
		elementSelection.SelectedElements.AddRange(graphProgrammingVI.BlockDiagram.Children);
		string xml;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SerializationReason", SerializationReason.Copy.ToString());
			elementSelection.Copy(memoryStream, dictionary);
			byte[] array = memoryStream.ToArray();
			xml = Encoding.UTF8.GetString(array, 0, array.Length);
		}
		MergeScript script = MergeScript.FromString(xml, Host);
		MergeScriptResolver mergeScriptResolver = new MergeScriptResolver(script, Host);
		mergeScriptResolver.Merge(diagram);
		Node node = diagram.Nodes.Where((Node t) => (object)t.GetType() == typeof(StartBlock)).Single();
		NodeTerminal nodeTerminal = node.NodeTerminals.Where((NodeTerminal t) => t.Identifier == "SequenceOut").Single();
		if (nodeTerminal.ConnectedWireTerminal != null)
		{
			Wire wire = nodeTerminal.ConnectedWireTerminal.Wire;
			Wireable wireable = nodeTerminal.ConnectedWireTerminal.Wire.ConnectedWireables.Where((Wireable t) => (object)t.GetType() != typeof(StartBlock)).Single();
			wire.Delete();
			node.Delete();
			if (diagram is ConfigurableCaseDiagram)
			{
				diagram.WireWithin(((ConfigurableCaseDiagram)diagram).LeftSequenceNode.SequenceTerminal, ((ConfigurableMethodCall)wireable).SequenceInTerminal);
			}
			else if (diagram is NestedDiagram)
			{
				diagram.WireWithin(((ConfigurableWhileLoop)diagram.Parent).BuiltInMethodLoopIndex.SequenceOutTerminal, ((ConfigurableMethodCall)wireable).SequenceInTerminal);
			}
		}
		else
		{
			node.Delete();
		}
	}

	private Tuple<NodeTerminal, NodeTerminal> CreateFourBlockZoneLogic(ConfigurableCaseStructure caseStructure, string casePattern, int index, string variableName)
	{
		CaseDiagram caseDiagram = GetCaseDiagram(caseStructure, casePattern);
		ConfigurableMethodCall configurableMethodCall = CreateBlockOnDiagram("Variable", "ReadNumeric", caseDiagram);
		X3ScriptingSupport.SetTerminalConfiguredValue(configurableMethodCall, "name", variableName);
		ConfigurableMethodCall configurableMethodCall2 = CreateBlockOnDiagram("Constant", "Numeric", caseDiagram);
		X3ScriptingSupport.SetTerminalConfiguredValue(configurableMethodCall2, "valueIn", index.ToString(CultureInfo.InvariantCulture));
		ConfigurableMethodCall configurableMethodCall3 = CreateBlockOnDiagram("Compare", "NotEqual", caseDiagram);
		ConfigurableMethodCall configurableMethodCall4 = CreateBlockOnDiagram("Variable", "WriteNumeric", caseDiagram);
		X3ScriptingSupport.SetTerminalConfiguredValue(configurableMethodCall4, "name", variableName);
		caseDiagram.WireWithin(((ConfigurableCaseDiagram)caseDiagram).LeftSequenceNode.SequenceTerminal, configurableMethodCall.SequenceInTerminal);
		caseDiagram.WireWithin(configurableMethodCall.SequenceOutTerminal, configurableMethodCall2.SequenceInTerminal);
		caseDiagram.WireWithin(configurableMethodCall2.SequenceOutTerminal, configurableMethodCall3.SequenceInTerminal);
		caseDiagram.WireWithin(configurableMethodCall3.SequenceOutTerminal, configurableMethodCall4.SequenceInTerminal);
		caseDiagram.WireWithin(GetNodeTerminal(configurableMethodCall, "valueOut"), GetNodeTerminal(configurableMethodCall3, "x"));
		caseDiagram.WireWithin(GetNodeTerminal(configurableMethodCall2, "valueOut"), GetNodeTerminal(configurableMethodCall3, "y"));
		caseDiagram.WireWithin(GetNodeTerminal(configurableMethodCall2, "valueOut"), GetNodeTerminal(configurableMethodCall4, "valueIn"));
		return new Tuple<NodeTerminal, NodeTerminal>(GetNodeTerminal(configurableMethodCall3, "Result"), GetNodeTerminal(configurableMethodCall2, "valueOut"));
	}

	private VirtualInstrument GetGraphProgrammingVI(string name)
	{
		return _graphProgramVIs.Where((VIDependency t) => t.Name.ToString().Equals(name, StringComparison.Ordinal)).FirstOrDefault()?.VirtualInstrument;
	}

	private NodeTerminal GetNodeTerminal(ConfigurableMethodCall node, string terminalName)
	{
		return node.NodeTerminals.Where((NodeTerminal t) => t.Name == terminalName).Single();
	}

	private static NodeTerminal GetOutputTerminal(ConfigurableMethodCall node)
	{
		return node.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => t.Direction == Direction.Output).Single();
	}

	private static NestedDiagram GetZoneDiagram(ConfigurableCaseStructure structure, string caseName)
	{
		return structure.NestedDiagrams.Where((NestedDiagram t) => ((CaseDiagram)t).Pattern == caseName).Single();
	}

	private BlockDefinition GetBlockDefinition(string polyGroupName, string mode)
	{
		return BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.PolyGroupName == polyGroupName && t.Mode == mode).Single();
	}

	private ConfigurableMethodCall CreateBlockOnDiagram(string polyGroupName, string mode, Diagram diagram)
	{
		BlockDefinition blockDefinition = BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.PolyGroupName == polyGroupName && t.Mode == mode).Single();
		return X3ScriptingSupport.ScriptBlock(blockDefinition, diagram);
	}

	private ConfigurableMethodCall CreateAndConfigureVariableBlock(string variableName)
	{
		CaseDiagram caseDiagram = GetCaseDiagram(_globalVariableCaseStructure, "True");
		ConfigurableMethodCall configurableMethodCall = (ConfigurableMethodCall)caseDiagram.Nodes.Where((Node t) => (t is ConfigurableMethodCall configurableMethodCall3 && !configurableMethodCall3.SequenceOutTerminal.Connected) ? true : false).SingleOrDefault();
		ConfigurableMethodCall configurableMethodCall2 = CreateBlockOnDiagram("Variable", "WriteNumeric", caseDiagram);
		X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall2, "name", variableName);
		X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall2, "valueIn", Convert.ToSingle(-1));
		if (configurableMethodCall == null)
		{
			caseDiagram.WireWithin(((ConfigurableCaseDiagram)caseDiagram).LeftSequenceNode.SequenceTerminal, configurableMethodCall2.SequenceInTerminal);
		}
		else
		{
			caseDiagram.WireWithin(configurableMethodCall.SequenceOutTerminal, configurableMethodCall2.SequenceInTerminal);
		}
		return configurableMethodCall2;
	}

	private ConfigurableMethodCall CreateAndConfigureCompareGreaterThanBlock(Diagram diagram, double compareValue)
	{
		ConfigurableMethodCall configurableMethodCall = CreateBlockOnDiagram("Compare", "GreaterThan", diagram);
		X3ScriptingSupport.SetTerminalConfiguredValue(configurableMethodCall, "y", compareValue.ToString(CultureInfo.InvariantCulture));
		return configurableMethodCall;
	}

	private CaseDiagram GetCaseDiagram(ConfigurableCaseStructure caseStructure, string caseName)
	{
		return (CaseDiagram)caseStructure.NestedDiagrams.Where((NestedDiagram t) => ((CaseDiagram)t).Pattern == caseName).Single();
	}

	private BorderNodeTerminal GetBorderNodeTerminal(CaseDiagram caseDiagram, BorderNodeType borderNodeType)
	{
		CaseStructure caseStructure = (CaseStructure)caseDiagram.Parent;
		string text = string.Empty;
		CaseDiagram caseDiagram2;
		switch (borderNodeType)
		{
		case BorderNodeType.IsNewZoneTerminalOut:
			caseDiagram2 = GetCaseDiagram((ConfigurableCaseStructure)caseStructure, "True");
			text = "Comparison_NotEqual.vix";
			break;
		case BorderNodeType.ZoneValueTerminalOut:
			caseDiagram2 = GetCaseDiagram((ConfigurableCaseStructure)caseStructure, "True");
			text = "GlobalConstSingle";
			break;
		case BorderNodeType.SensorTerminalIn:
			caseDiagram2 = GetCaseDiagram((ConfigurableCaseStructure)caseStructure, "False");
			break;
		default:
			return null;
		}
		foreach (BorderNode borderNode in caseStructure.BorderNodes)
		{
			foreach (WireableTerminal wireableTerminal in borderNode.WireableTerminals)
			{
				if (wireableTerminal.Diagram != caseDiagram2)
				{
					continue;
				}
				if (borderNodeType == BorderNodeType.SensorTerminalIn)
				{
					if (wireableTerminal.ConnectedWireTerminal == null)
					{
						return (BorderNodeTerminal)borderNode.WireableTerminals.Where((WireableTerminal t) => t.Diagram == caseDiagram).Single();
					}
					continue;
				}
				foreach (Wireable connectedWireable in wireableTerminal.ConnectedWireTerminal.Wire.ConnectedWireables)
				{
					if (connectedWireable is ConfigurableMethodCall configurableMethodCall && configurableMethodCall.FileName == text)
					{
						return (BorderNodeTerminal)borderNode.WireableTerminals.Where((WireableTerminal t) => t.Diagram == caseDiagram).Single();
					}
				}
			}
		}
		return null;
	}

	private ConfigurableMethodCall CreateAndConfigureGlobalVariableDataArrayBlock(string mode, Diagram diagram)
	{
		ConfigurableMethodCall configurableMethodCall = CreateBlockOnDiagram("Variable", mode, diagram);
		X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall, "name", "SpicyData-6098ae33-6797-43c8-8cb3-38b9e96de08f");
		return configurableMethodCall;
	}

	private ConfigurableMethodCall CreateAndConfigureReadArrayAtIndexBlock(float index, Diagram diagram)
	{
		ConfigurableMethodCall configurableMethodCall = CreateBlockOnDiagram("ArrayOperations", "ReadAtIndex_Numeric", diagram);
		X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall, "Index", index);
		return configurableMethodCall;
	}

	private ConfigurableMethodCall CreateAndConfigureArrayConstantBlock(float[] values, Diagram diagram)
	{
		ConfigurableMethodCall configurableMethodCall = CreateBlockOnDiagram("Constant", "NumericArray", diagram);
		X3ScriptingSupport.SetTerminalInMemoryConfiguredValue(configurableMethodCall, "valueIn", values);
		return configurableMethodCall;
	}
}
