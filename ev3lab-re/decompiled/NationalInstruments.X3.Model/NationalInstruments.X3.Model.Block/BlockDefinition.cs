using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.Model.Block;

public class BlockDefinition
{
	public const string FlagNXTOnly = "NXTOnly";

	public const string FlagPBROnly = "PBROnly";

	public const string FlagEducationOnly = "EducationOnly";

	public const string FlagRetailOnly = "RetailOnly";

	public const string FlagDeveloperOnly = "DeveloperOnly";

	public const string ImplementHideInStandardPicker = "HideInStandardPicker";

	public const string ImplementWaitFor = "WaitFor";

	public const string ImplementCaseSelector = "CaseSelector";

	public const string ImplementLoopCondition = "LoopCondition";

	public const string WaitForPolyGroupName = "Wait";

	public const string DataloggingPolyGroupName = "Datalogging";

	public const string CaseSelectorPolyGroupName = "CaseSelector";

	public const string LoopConditionPolyGroupName = "LoopCondition";

	public const string LEGOModuleName = "LEGO";

	private string _dynamicUniqueID;

	private string _nonDefaultBlockIconPath;

	public string Mode { get; set; }

	public Stack<CategoryInfo> CategoryStack { get; set; }

	public string UniqueID
	{
		get
		{
			if (!string.IsNullOrEmpty(Mode) && !string.IsNullOrEmpty(PolyGroupName))
			{
				return "PolyGroup_" + PolyGroupName + "_Mode_" + Mode;
			}
			if (_dynamicUniqueID == null)
			{
				_dynamicUniqueID = Guid.NewGuid().ToString();
			}
			return _dynamicUniqueID;
		}
	}

	public string DisplayName { get; set; }

	public string ShortDisplayName { get; set; }

	public string LongDisplayNameWithoutPolyGroup
	{
		get
		{
			List<string> longDisplayNameWithoutPolyGroupElementsCore = GetLongDisplayNameWithoutPolyGroupElementsCore();
			if (!longDisplayNameWithoutPolyGroupElementsCore.Any())
			{
				return LongDisplayName;
			}
			return string.Join(Blocks.BlockLongDisplayNameSeparator, longDisplayNameWithoutPolyGroupElementsCore);
		}
	}

	public string LongDisplayName
	{
		get
		{
			List<string> longDisplayNameWithoutPolyGroupElementsCore = GetLongDisplayNameWithoutPolyGroupElementsCore();
			longDisplayNameWithoutPolyGroupElementsCore.Insert(0, PolyGroup.DisplayName);
			return string.Join(Blocks.BlockLongDisplayNameSeparator, longDisplayNameWithoutPolyGroupElementsCore);
		}
	}

	public bool RedundantDisplayName { get; set; }

	public string Description { get; set; }

	public string LinkOverride { get; set; }

	public Dictionary<string, Tuple<string, string>> FlowContextHelp { get; set; }

	public ReferenceType ReferenceType { get; set; }

	public string ReferenceName { get; set; }

	public ReferenceSubType ReferenceSubType { get; set; }

	public BlockInterface BlockInterface { get; set; }

	public HardwarePageTreatment HardwarePageTreatment { get; set; }

	public bool ShowInHardwarePage
	{
		get
		{
			if (HardwarePageTreatment != HardwarePageTreatment.Exclude && HardwareModeInfo != null)
			{
				if (BlockInterface != BlockInterface.Measure && BlockInterface != BlockInterface.MultiMeasureSlice)
				{
					return BlockInterface == BlockInterface.Selector;
				}
				return true;
			}
			return false;
		}
	}

	public string BlockIconPath
	{
		get
		{
			if (!string.IsNullOrEmpty(_nonDefaultBlockIconPath))
			{
				return _nonDefaultBlockIconPath;
			}
			return ConstructBlockIconVariantPath("Diagram");
		}
	}

	public string BlockIconWithPolyPath => ConstructBlockIconVariantPath("PolyDiagram");

	public string BlockIconWithHardwarePath => ConstructBlockIconVariantPath("Hardware");

	public string PaletteIcon => PolyGroup.GetPaletteIconPath();

	public string PaletteModeIcon => ConstructBlockIconVariantPath("Palette");

	public PaletteInfo PaletteInfo { get; set; }

	public PolyGroup PolyGroup { get; private set; }

	public string PolyGroupName
	{
		get
		{
			if (PolyGroup == null)
			{
				return null;
			}
			return PolyGroup.Name;
		}
	}

	public BlockFamily BlockFamily
	{
		get
		{
			if (PolyGroup == null)
			{
				return BlockFamily.Undefined;
			}
			return PolyGroup.BlockFamily;
		}
	}

	public List<string> Flags { get; set; }

	public List<ParamInfo> ParamInfoList { get; set; }

	public string Hardware { get; set; }

	public NEWHardwareModeInfo HardwareModeInfo { get; set; }

	public BlockDefinition(PolyGroup polyGroup)
	{
		PolyGroup = polyGroup;
		Flags = new List<string>();
		ParamInfoList = new List<ParamInfo>();
	}

	private List<string> GetLongDisplayNameWithoutPolyGroupElementsCore()
	{
		List<string> list = new List<string>();
		BlockInterface categoryBlockInterface = ModeSelectorCategory.GetCategoryBlockInterface(this);
		if (categoryBlockInterface != BlockInterface.None)
		{
			list.Add(ModeSelectorCategory.GetBlockInterfaceCategoryDisplayName(categoryBlockInterface));
		}
		foreach (CategoryInfo item in CategoryStack)
		{
			list.Add(item.DisplayName);
		}
		if (PolyGroup.BlockFamily != BlockFamily.My && !RedundantDisplayName)
		{
			list.Add(DisplayName);
		}
		return list;
	}

	public bool GetShowInBlockVariant(BlockVariant blockVariant)
	{
		if (blockVariant != BlockVariant.HWPageManualInput && blockVariant != BlockVariant.HWPageManualOutput && HardwarePageTreatment == HardwarePageTreatment.Only)
		{
			return false;
		}
		switch (blockVariant)
		{
		case BlockVariant.Normal:
			if (BlockInterface != BlockInterface.Change && BlockInterface != BlockInterface.Update)
			{
				return BlockInterface != BlockInterface.MultiMeasureSlice;
			}
			return false;
		case BlockVariant.CaseSelector:
			if (BlockInterface != BlockInterface.Selector)
			{
				return BlockInterface == BlockInterface.Compare;
			}
			return true;
		case BlockVariant.LoopCondition:
			return BlockInterface == BlockInterface.Compare;
		case BlockVariant.Wait:
			if (BlockInterface != BlockInterface.Compare && BlockInterface != BlockInterface.Change)
			{
				return BlockInterface == BlockInterface.Update;
			}
			return true;
		case BlockVariant.HWPageManualInput:
			if (PolyGroup.Hardware != null)
			{
				if (ShowInHardwarePage)
				{
					return PolyGroup.Hardware.Direction == PortDirection.Input;
				}
				return false;
			}
			return false;
		case BlockVariant.HWPageManualOutput:
			if (PolyGroup.Hardware != null)
			{
				if (ShowInHardwarePage)
				{
					return PolyGroup.Hardware.Direction == PortDirection.Output;
				}
				return false;
			}
			return false;
		case BlockVariant.Datalogger:
			if (PolyGroup.Hardware != null)
			{
				if (BlockInterface == BlockInterface.Measure || BlockInterface == BlockInterface.MultiMeasureSlice || BlockInterface == BlockInterface.Selector)
				{
					return PolyGroup.BlockFamily == BlockFamily.Sensor;
				}
				return false;
			}
			return false;
		default:
			return false;
		}
	}

	public void SetNonDefaultBlockIconPath(string nonDefaultBlockIconPath)
	{
		_nonDefaultBlockIconPath = nonDefaultBlockIconPath;
	}

	private string ConstructBlockIconVariantPath(string suffix)
	{
		return BlockCollectionParserCore.GetImageAbsolutePathNoBuiltin(PolyGroup.DefiningEditorDefinitionPath, UniqueID + "_" + suffix + ".png");
	}
}
