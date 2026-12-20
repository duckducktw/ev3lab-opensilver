using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model.Block;

[Export]
public class X3ScriptingSupport
{
	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public BlockCollectionModel BlockCollectionModel { get; set; }

	private MergeResult ScriptMergeScriptString(string mergeScriptString, Diagram target)
	{
		MergeScript script = MergeScript.FromString(mergeScriptString, Host);
		MergeScriptResolver mergeScriptResolver = new MergeScriptResolver(script, Host);
		return mergeScriptResolver.Merge(target);
	}

	public ConfigurableMethodCall ScriptBlock(BlockDefinition blockDefinition, Diagram target)
	{
		return ScriptBlockCore(blockDefinition, target, null);
	}

	private ConfigurableMethodCall ScriptBlockCore(BlockDefinition blockDefinition, Diagram target, ReferenceSubType? referenceSubType)
	{
		if (blockDefinition.ReferenceType == ReferenceType.Comment || blockDefinition.ReferenceType == ReferenceType.ConfigurableCaseStructure || blockDefinition.ReferenceType == ReferenceType.ConfigurableFlatCaseStructure || blockDefinition.ReferenceType == ReferenceType.ConfigurableWhileLoop || blockDefinition.ReferenceType == ReferenceType.None)
		{
			throw new ArgumentException("ScriptBlock only works for blockDefinitions that represent a ConfigurableMethodCall");
		}
		MergeResult mergeResult = ScriptMergeScriptString(PaletteModel.CreateMergeScript(blockDefinition, referenceSubType), target);
		return mergeResult.ElementsAdded[0] as ConfigurableMethodCall;
	}

	public ConfigurableWaitFor ScriptWaitFor(BlockDefinition blockDefinition, Diagram target)
	{
		return (ConfigurableWaitFor)ScriptBlockCore(blockDefinition, target, ReferenceSubType.ConfigurableWaitFor);
	}

	public ConfigurableMethodCall ScriptDatalogBlockWithSensors(BlockDefinition datalogBlockDefinition, IEnumerable<BlockDefinition> sensorDefinitions, Diagram target)
	{
		MergeResult mergeResult = ScriptMergeScriptString(PaletteModel.CreateMergeScriptForDatalogBlock(datalogBlockDefinition, sensorDefinitions), target);
		return mergeResult.ElementsAdded[0] as ConfigurableMethodCall;
	}

	public ConfigurableWhileLoop ScriptWhileLoop(BlockDefinition stopCondition, Diagram target)
	{
		if (stopCondition == null)
		{
			stopCondition = BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.PolyGroup.Name == "LoopCondition" && t.Mode == "Boolean").Single();
		}
		return ScriptMergeScriptString(PaletteModel.CreateMergeScriptForLoop(stopCondition), target).ElementsAdded[0] as ConfigurableWhileLoop;
	}

	public ConfigurableFlatCaseStructure ScriptFlatCase(BlockDefinition caseSelector, Diagram target)
	{
		if (caseSelector == null)
		{
			caseSelector = BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.PolyGroup.Name == "CaseSelector" && t.Mode == "Boolean").Single();
		}
		return (ConfigurableFlatCaseStructure)ScriptMergeScriptString(PaletteModel.CreateMergeScriptForFlatCase(caseSelector), target).ElementsAdded.Where((Element t) => t is ConfigurableFlatCaseStructure).Single();
	}

	public ConfigurableCaseStructure ScriptCase(BlockDefinition caseSelector, Diagram target)
	{
		if (caseSelector == null)
		{
			caseSelector = BlockCollectionModel.Blocks.Where((BlockDefinition t) => t.PolyGroup.Name == "CaseSelector" && t.Mode == "Boolean").Single();
		}
		return (ConfigurableCaseStructure)ScriptMergeScriptString(PaletteModel.CreateMergeScriptForCase(caseSelector), target).ElementsAdded.Where((Element t) => t is ConfigurableCaseStructure).Single();
	}

	public void SetTerminalConfiguredValue(ConfigurableMethodCall configurableMethodCall, string terminalId, string configuredValue)
	{
		configurableMethodCall.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => t.Identifier == terminalId).Single().ConfiguredValue = configuredValue;
	}

	public void SetTerminalInMemoryConfiguredValue(ConfigurableMethodCall configurableMethodCall, string terminalId, object inMemoryConfiguredValue)
	{
		configurableMethodCall.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => t.Identifier == terminalId).Single().InMemoryConfiguredValue = inMemoryConfiguredValue;
	}
}
