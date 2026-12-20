using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Block;

[Export(typeof(IConfigureTerminalDefaultValuesForX3))]
public class ConfigureDefaultTerminalValues : IConfigureTerminalDefaultValuesForX3
{
	[Import]
	public BlockCollectionModel BlockCollectionModel { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	public void SetDefaultsForUnconfiguredTerminals(ConfigurableMethodCall configurableMethodCall)
	{
		if (configurableMethodCall is ConfigurableMegaAccessor)
		{
			foreach (ConfigurableMethodTerminal item in configurableMethodCall.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => t.Direction == Direction.Input && t.DefaultValue == null))
			{
				item.InMemoryConfiguredValue = item.DataType.CreateDefaultValue();
			}
			return;
		}
		if (ConfigTokens.BlocksXmlForTheWin)
		{
			BlockDefinition blockDefinition = BlockCollectionModel.GetBlockDefinition(configurableMethodCall);
			foreach (ConfigurableMethodTerminal configurableMethodTerminal in configurableMethodCall.ConfigurableMethodTerminals)
			{
				ParamInfo paramInfo = blockDefinition?.ParamInfoList.Where((ParamInfo t) => t.Name == configurableMethodTerminal.Identifier).FirstOrDefault();
				if (paramInfo != null)
				{
					IDataType dataType = null;
					bool flag = BlockCollectionParserCore.TryParseDataType(paramInfo.DataType, out dataType) && dataType.Equals(configurableMethodTerminal.DataType);
					X3Log.DebugLog.Assert(flag, "Warning: Datatypes don't match for parameter between ConfigurableMethodCall and blocks.xml: " + paramInfo.Name + ". VI " + configurableMethodCall.FileName);
					Direction direction = Direction.None;
					if (paramInfo.Direction == TerminalDirection.Input)
					{
						direction = Direction.Input;
					}
					else if (paramInfo.Direction == TerminalDirection.Output)
					{
						direction = Direction.Output;
					}
					bool flag2 = configurableMethodTerminal.Direction == direction;
					X3Log.DebugLog.Assert(flag2, "Warning: Directions don't match for parameter between ConfigurableMethodCall and blocks.xml: " + paramInfo.Name + ". VI " + configurableMethodCall.FileName);
					bool flag3 = paramInfo.TrySanityCheck();
					X3Log.DebugLog.Assert(flag3, "Warning: Sanity check failed for parameter: " + paramInfo.Name + ". VI " + configurableMethodCall.FileName);
					if (configurableMethodTerminal.Direction == Direction.Input && configurableMethodTerminal.ConfiguredValue == null && flag && flag2 && flag3)
					{
						configurableMethodTerminal.ConfiguredValue = paramInfo.DefaultValue;
					}
				}
				if (configurableMethodTerminal.Direction == Direction.Input && configurableMethodTerminal.ConfiguredValue == null)
				{
					if (paramInfo == null && blockDefinition != null && !BlockInfoForDFIR.TerminalHasImplicitDirective(configurableMethodTerminal.Name, X3TerminalCompilerDirective.InterruptsToListenFor))
					{
						X3Log.DebugLog.Assert(condition: false, " Can't find ParamInfo for parameter: " + configurableMethodTerminal.Identifier + ". VI " + configurableMethodCall.FileName);
					}
					configurableMethodTerminal.InMemoryConfiguredValue = configurableMethodTerminal.DataType.CreateDefaultValue();
				}
			}
			if (blockDefinition == null && (!configurableMethodCall.IsGlobal || configurableMethodCall.IsUserVisibleGlobal))
			{
				X3Log.DebugLog.Assert(condition: false, " Can't find definition for " + configurableMethodCall.FileName);
			}
			return;
		}
		VirtualInstrument virtualInstrument = configurableMethodCall.SelectedMethod as VirtualInstrument;
		foreach (ConfigurableMethodTerminal terminal in configurableMethodCall.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => t.Direction == Direction.Input && t.ConfiguredValue == null))
		{
			object obj = null;
			if (virtualInstrument != null)
			{
				DataItem dataItem = virtualInstrument.DataItems.Where((DataItem t) => t.Name.ToString() == terminal.Name && t.DefaultValue != null).FirstOrDefault();
				if (dataItem != null)
				{
					obj = dataItem.DefaultValue;
				}
			}
			terminal.InMemoryConfiguredValue = obj ?? terminal.DataType.CreateDefaultValue();
		}
	}

	public void FixPastedBlocksWithFileNames(ConfigurableMethodCall configurableMethodCall)
	{
		if (configurableMethodCall is ConfigurableMegaAccessor)
		{
			return;
		}
		BlockDefinition blockDefinition = BlockCollectionModel.GetBlockDefinition(configurableMethodCall);
		if (blockDefinition == null)
		{
			return;
		}
		if (blockDefinition.UniqueID == "PolyGroup_Display_Mode_File")
		{
			ConfigurableMethodTerminal configurableMethodTerminal = configurableMethodCall.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal a) => a.Name == "Filename").First();
			if (configurableMethodTerminal.InMemoryConfiguredValue != WiredValue.Singleton)
			{
				string fileName = configurableMethodTerminal.ConfiguredValue + ".rgf";
				if (!ArbitraryFileHelper.DoesFileExistInProject(fileName))
				{
					configurableMethodTerminal.ConfiguredValue = string.Empty;
				}
			}
		}
		else
		{
			if (!(blockDefinition.UniqueID == "PolyGroup_Sound_Mode_File"))
			{
				return;
			}
			ConfigurableMethodTerminal configurableMethodTerminal2 = configurableMethodCall.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal a) => a.Name == "Name").FirstOrDefault();
			if (configurableMethodTerminal2.InMemoryConfiguredValue != WiredValue.Singleton)
			{
				string fileName2 = configurableMethodTerminal2.ConfiguredValue + ".rsf";
				if (!ArbitraryFileHelper.DoesFileExistInProject(fileName2))
				{
					configurableMethodTerminal2.ConfiguredValue = string.Empty;
				}
			}
		}
	}
}
