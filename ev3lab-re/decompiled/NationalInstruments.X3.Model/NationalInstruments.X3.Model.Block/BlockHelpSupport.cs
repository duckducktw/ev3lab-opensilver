using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Block;

[Export]
[PartMetadata("ForRootCatalog", null)]
public class BlockHelpSupport
{
	private const string IdPrefixGuid = "{DAB8D678-8E47-4480-8C02-C438004241F5}";

	private XmlSerializer _xmlSerializer;

	[Import]
	public ITopLevelProjectProvider TopLevelProjectProvider { get; set; }

	[Import]
	public ConfigItems ConfigItems { get; set; }

	public BlockCollectionModel GetActiveBlockCollectionModel()
	{
		Project activeProject = TopLevelProjectProvider.ActiveProject;
		if (activeProject != null && activeProject.Host != null)
		{
			return activeProject.Host.GetExportedValue<BlockCollectionModel>();
		}
		return null;
	}

	public BlockHelpSupport()
	{
		DateTime now = DateTime.Now;
		_xmlSerializer = new XmlSerializer(typeof(BlockHelpInfoCore), new Type[2]
		{
			typeof(BlockHelpInfo),
			typeof(BlockParameterHelpInfo)
		});
		DateTime now2 = DateTime.Now;
		X3Log.DebugLog.WriteLine("Generating XmlSerializer for BlockHelpSupport took (seconds): " + (now2 - now).TotalSeconds);
	}

	public string CreateBlockHelpInfoId(BlockDefinition blockDefinition, string linkingPolyGroupName)
	{
		BlockHelpInfo blockHelpInfoCore = new BlockHelpInfo();
		InitializeBlockHelpInfoCore(blockHelpInfoCore, blockDefinition, linkingPolyGroupName);
		return CreateBlockHelpInfoIdFromBlockHelpInfoCore(blockHelpInfoCore);
	}

	private static void InitializeBlockHelpInfoCore(BlockHelpInfoCore blockHelpInfoCore, BlockDefinition blockDefinition, string linkingPolyGroupName)
	{
		if (blockDefinition != null)
		{
			blockHelpInfoCore.PolyGroupInMemoryGuid = blockDefinition.PolyGroup.InMemoryGuid;
			blockHelpInfoCore.ModeName = blockDefinition.Mode;
		}
		blockHelpInfoCore.LinkingPolyGroupName = linkingPolyGroupName;
	}

	public string CreateBlockParameterHelpInfoId(BlockDefinition blockDefinition, string linkingPolyGroupName, string parameterName)
	{
		BlockParameterHelpInfo blockParameterHelpInfo = new BlockParameterHelpInfo();
		blockParameterHelpInfo.ParameterName = parameterName;
		BlockParameterHelpInfo blockHelpInfoCore = blockParameterHelpInfo;
		InitializeBlockHelpInfoCore(blockHelpInfoCore, blockDefinition, linkingPolyGroupName);
		return CreateBlockHelpInfoIdFromBlockHelpInfoCore(blockHelpInfoCore);
	}

	private string CreateBlockHelpInfoIdFromBlockHelpInfoCore(BlockHelpInfoCore blockHelpInfoCore)
	{
		using StringWriter stringWriter = new StringWriter();
		_xmlSerializer.Serialize(stringWriter, blockHelpInfoCore);
		return "{DAB8D678-8E47-4480-8C02-C438004241F5}" + stringWriter.ToString();
	}

	public bool IsBlockHelpInfoId(string helpId)
	{
		return helpId.StartsWith("{DAB8D678-8E47-4480-8C02-C438004241F5}", StringComparison.Ordinal);
	}

	private BlockHelpInfoCore ParseBlockHelpInfoId(string blockHelpInfoId)
	{
		if (IsBlockHelpInfoId(blockHelpInfoId))
		{
			using (StringReader textReader = new StringReader(blockHelpInfoId.Substring("{DAB8D678-8E47-4480-8C02-C438004241F5}".Length)))
			{
				return _xmlSerializer.Deserialize(textReader) as BlockHelpInfoCore;
			}
		}
		return null;
	}

	public Tuple<string, string, string> GetHelpFromBlockHelpInfoId(string blockHelpInfoId)
	{
		BlockHelpInfoCore blockHelpInfoCore = ParseBlockHelpInfoId(blockHelpInfoId);
		BlockCollectionModel activeBlockCollectionModel = GetActiveBlockCollectionModel();
		if (blockHelpInfoId == null || activeBlockCollectionModel == null)
		{
			return null;
		}
		if (blockHelpInfoCore is BlockHelpInfo)
		{
			BlockHelpInfo blockHelpInfo = (BlockHelpInfo)blockHelpInfoCore;
			BlockDefinition blockDefinition = activeBlockCollectionModel.Blocks.Where((BlockDefinition t) => t.PolyGroup.InMemoryGuid == blockHelpInfo.PolyGroupInMemoryGuid && t.Mode == blockHelpInfo.ModeName && t.PolyGroup != null).FirstOrDefault();
			if (blockDefinition != null)
			{
				string text = blockDefinition.Description;
				string polyGroupNameForLink = GetPolyGroupNameForLink(blockHelpInfoCore, blockDefinition);
				string link = "ev3Help://blocks/" + blockDefinition.PolyGroup.ModuleName + "/" + polyGroupNameForLink + ".html#Mode_" + blockDefinition.Mode;
				link = ApplyLinkOverride(link, blockDefinition.LinkOverride);
				PolyGroup polyGroup = (string.IsNullOrEmpty(blockHelpInfo.LinkingPolyGroupName) ? null : activeBlockCollectionModel.GetPolyGroup(blockHelpInfo.LinkingPolyGroupName));
				if (polyGroup != null && blockDefinition.FlowContextHelp != null && blockDefinition.FlowContextHelp.ContainsKey(blockHelpInfoCore.LinkingPolyGroupName))
				{
					Tuple<string, string> tuple = blockDefinition.FlowContextHelp[blockHelpInfoCore.LinkingPolyGroupName];
					text = tuple.Item1;
					link = ApplyLinkOverride(link, tuple.Item2);
				}
				if (blockDefinition.PolyGroup.BlockFamily == BlockFamily.My)
				{
					if (string.IsNullOrEmpty(text))
					{
						text = ContextHelp.MyBlock_Content;
					}
					link = "ev3Help://editor/" + ContextHelp.MyBlock_Link;
				}
				List<string> list = new List<string>();
				if (polyGroup != null && activeBlockCollectionModel.GetPolyGroup(blockHelpInfo.LinkingPolyGroupName) != blockDefinition.PolyGroup)
				{
					list.Add(polyGroup.DisplayName);
				}
				list.Add(blockDefinition.LongDisplayName);
				string item = string.Join(Blocks.BlockLongDisplayNameSeparator, list);
				return new Tuple<string, string, string>(item, text, link);
			}
			return new Tuple<string, string, string>(MessagesWarningsErrors.Blocks_BlockMissingTooltipAndContextHelpTitle, MessagesWarningsErrors.Blocks_BlockMissingContextHelp, null);
		}
		if (blockHelpInfoCore is BlockParameterHelpInfo)
		{
			BlockParameterHelpInfo blockHelpInfo2 = (BlockParameterHelpInfo)blockHelpInfoCore;
			BlockDefinition blockDefinition2 = activeBlockCollectionModel.Blocks.Where((BlockDefinition t) => t.PolyGroup.InMemoryGuid == blockHelpInfo2.PolyGroupInMemoryGuid && t.Mode == blockHelpInfo2.ModeName && t.PolyGroup != null).FirstOrDefault();
			if (blockDefinition2 == null)
			{
				return new Tuple<string, string, string>(MessagesWarningsErrors.Blocks_BlockMissingTooltipAndContextHelpTitle, MessagesWarningsErrors.Blocks_BlockMissingContextHelp, null);
			}
			ParamInfo paramInfo = blockDefinition2.ParamInfoList.Where((ParamInfo t) => t.Name == blockHelpInfo2.ParameterName).FirstOrDefault();
			if (paramInfo != null)
			{
				string item2 = paramInfo.DisplayName;
				string item3 = paramInfo.Description;
				string polyGroupNameForLink2 = GetPolyGroupNameForLink(blockHelpInfoCore, blockDefinition2);
				string link2 = "ev3Help://blocks/" + blockDefinition2.PolyGroup.ModuleName + "/" + polyGroupNameForLink2 + ".html#Parameters";
				link2 = ApplyLinkOverride(link2, paramInfo.LinkOverride);
				if (blockDefinition2.PolyGroup.BlockFamily == BlockFamily.My)
				{
					item2 = paramInfo.Name;
					item3 = ContextHelp.MyBlockParameter_Content;
					link2 = "ev3Help://editor/" + ContextHelp.MyBlockParameter_Link;
				}
				return new Tuple<string, string, string>(item2, item3, link2);
			}
		}
		return null;
	}

	private static string ApplyLinkOverride(string link, string linkOverride)
	{
		if (!string.IsNullOrEmpty(linkOverride))
		{
			link = "ev3HelpDirect://editor/" + linkOverride;
		}
		return link;
	}

	private static string GetPolyGroupNameForLink(BlockHelpInfoCore blockHelpInfoCore, BlockDefinition blockMatch)
	{
		string result = blockMatch.PolyGroupName;
		if (!string.IsNullOrEmpty(blockHelpInfoCore.LinkingPolyGroupName) && blockMatch.PolyGroup.ModuleName == "LEGO")
		{
			result = blockHelpInfoCore.LinkingPolyGroupName;
		}
		return result;
	}
}
