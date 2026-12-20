using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Block;

public class PolyGroup
{
	public const string MyBlockPolyGroupPrefix = "MyBlockPolyGroup_80169500-4BF0-48B5-A440-0E53A1BACD44_";

	public const string MyBlockPolyGroupTemporaryName = "MyBlockPolyGroupTemporaryName_80169500-4BF0-48B5-A440-0E53A1BACD44";

	private string _explicitName;

	private string _fallbackNameForMyBlock;

	private string _displayName;

	private List<BlockDefinition> _blocks = new List<BlockDefinition>();

	private List<ParamInfo> _paramInfoList = new List<ParamInfo>();

	public string Name
	{
		get
		{
			if (!string.IsNullOrEmpty(_explicitName) && _explicitName != "MyBlockPolyGroupTemporaryName_80169500-4BF0-48B5-A440-0E53A1BACD44")
			{
				return _explicitName;
			}
			if (BlockFamily == BlockFamily.My)
			{
				BlockDefinition blockDefinition = Blocks.FirstOrDefault();
				if (blockDefinition != null)
				{
					return "MyBlockPolyGroup_80169500-4BF0-48B5-A440-0E53A1BACD44_" + blockDefinition.ReferenceName;
				}
				if (_fallbackNameForMyBlock == null)
				{
					_fallbackNameForMyBlock = Guid.NewGuid().ToString();
				}
				return _fallbackNameForMyBlock;
			}
			return _explicitName;
		}
		private set
		{
			_explicitName = value;
		}
	}

	public string DisplayName
	{
		get
		{
			if (BlockFamily != BlockFamily.My)
			{
				return _displayName;
			}
			BlockDefinition blockDefinition = Blocks.FirstOrDefault();
			if (blockDefinition != null)
			{
				return Path.GetFileNameWithoutExtension(blockDefinition.ReferenceName);
			}
			return _displayName;
		}
		private set
		{
			_displayName = value;
		}
	}

	public string DisplayNamePrefix { get; private set; }

	public BlockFamily BlockFamily { get; private set; }

	public NEWHardwareDefinition Hardware { get; set; }

	public PolyGroupManager PolyGroupManager { get; private set; }

	public string ModuleName { get; private set; }

	public string DefiningEditorDefinitionPath => PolyGroupManager.GetDefiningEditorDefinitionPath(ModuleName);

	public string ModuleDirectory => PolyGroupManager.GetModuleDirectory(ModuleName);

	public string ModuleImagesDirectory => Path.Combine(ModuleDirectory, "images");

	private string NonDefaultPolyGroupIconBaseName { get; set; }

	public ReadOnlyCollection<BlockDefinition> Blocks { get; private set; }

	public List<string> Flags { get; private set; }

	public ReadOnlyCollection<ParamInfo> ParamInfoList { get; private set; }

	public Guid InMemoryGuid { get; private set; }

	internal PolyGroup(string name, string displayName, string displayNamePrefix, BlockFamily blockFamily, PolyGroupManager polyGroupManager, string moduleName, string nonDefaultPolyGroupIconBaseName)
	{
		Name = name;
		DisplayName = (string.IsNullOrEmpty(displayName) ? name : displayName);
		DisplayNamePrefix = (string.IsNullOrEmpty(displayNamePrefix) ? name : displayNamePrefix);
		BlockFamily = blockFamily;
		Flags = new List<string>();
		Hardware = null;
		PolyGroupManager = polyGroupManager;
		ModuleName = moduleName;
		Blocks = new ReadOnlyCollection<BlockDefinition>(_blocks);
		NonDefaultPolyGroupIconBaseName = nonDefaultPolyGroupIconBaseName;
		ParamInfoList = new ReadOnlyCollection<ParamInfo>(_paramInfoList);
		InMemoryGuid = Guid.NewGuid();
	}

	public void AddBlock(BlockDefinition block)
	{
		if (block.PolyGroup != this)
		{
			throw new ArgumentException("Can only add block with correct PolyGroup");
		}
		if (block.ReferenceType == ReferenceType.VILib && _blocks.Where((BlockDefinition t) => t.ReferenceType == ReferenceType.VILib && t.Mode == block.Mode).Any())
		{
			X3Log.DebugLog.Assert(condition: false, " Duplicate mode \"" + block.Mode + "\" in PolyGroup \"" + block.PolyGroup.Name + "\"");
		}
		_blocks.Add(block);
	}

	public void AddParamInfo(ParamInfo paramInfo)
	{
		_paramInfoList.Add(paramInfo);
	}

	public string GetDiagramIconPath()
	{
		return GetIconPath("Diagram");
	}

	public string GetPaletteIconPath()
	{
		return GetIconPath("Palette");
	}

	public string GetHardwareIconPath()
	{
		return GetIconPath("Hardware");
	}

	public bool IsMatchingPolyGroup(PolyGroup polyGroup)
	{
		if (polyGroup.Name == Name)
		{
			return true;
		}
		if (Hardware != null)
		{
			foreach (string alternativePolyGroupName in Hardware.AlternativePolyGroupNames)
			{
				if (alternativePolyGroupName == polyGroup.Name)
				{
					return true;
				}
			}
		}
		else
		{
			X3Log.DebugLog.Assert(condition: false, " null Hardware in PolyGroup unexpected");
		}
		return false;
	}

	public string GetCategoryIconPath(Stack<CategoryInfo> categoryStack)
	{
		if (categoryStack != null && categoryStack.Count != 0)
		{
			string text = string.Join("@", categoryStack.Select((CategoryInfo t) => t.Name).ToArray());
			return GetIconPath("PolyCategory_" + text);
		}
		return GetIconPath("Category");
	}

	private string GetIconPath(string forWho)
	{
		return BlockCollectionParserCore.GetImageAbsolutePathNoBuiltin(fileName: ((NonDefaultPolyGroupIconBaseName == null) ? ("PolyGroup_" + Name) : NonDefaultPolyGroupIconBaseName) + "_" + forWho + ".png", xmlFilePath: DefiningEditorDefinitionPath);
	}
}
