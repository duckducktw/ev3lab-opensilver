using System;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.Model.Block;

public class ModeSelectorBlock
{
	public BlockDefinition BlockDefinition { get; set; }

	public string Name => BlockDefinition.UniqueID;

	public string DisplayName => BlockDefinition.DisplayName;

	public string HelpId { get; private set; }

	public Uri Icon { get; private set; }

	public Uri IconMouseOver { get; private set; }

	public bool Selected { get; set; }

	private static string GetLinkingPolyGroupName(BlockVariant blockVariant)
	{
		return blockVariant switch
		{
			BlockVariant.Wait => "Wait", 
			BlockVariant.LoopCondition => "LoopCondition", 
			BlockVariant.CaseSelector => "CaseSelector", 
			_ => null, 
		};
	}

	public ModeSelectorBlock(BlockDefinition blockDefinition, IClient client, BlockVariant blockVariant, BlockHelpSupport blockHelpSupport)
	{
		BlockDefinition = blockDefinition;
		string text = ((blockVariant != BlockVariant.HWPageManualInput && blockVariant != BlockVariant.HWPageManualOutput) ? blockDefinition.BlockIconPath : blockDefinition.BlockIconWithHardwarePath);
		Icon = client.GetUriForFileRead(text);
		IconMouseOver = client.GetUriForFileRead(BlockImageHelpers.ConstructMouseOverImagePath(text));
		if (blockVariant != BlockVariant.HWPageManualInput && blockVariant != BlockVariant.HWPageManualOutput)
		{
			HelpId = blockHelpSupport.CreateBlockHelpInfoId(blockDefinition, GetLinkingPolyGroupName(blockVariant));
		}
	}
}
