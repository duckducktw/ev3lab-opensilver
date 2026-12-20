using System.IO;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.Model;

public class X3PaletteElementLeaf : PaletteElementLeaf
{
	public BlockDefinition BlockDefinition { get; private set; }

	public override string Target
	{
		get
		{
			return PaletteModel.CreateMergeScript(BlockDefinition, null);
		}
		set
		{
		}
	}

	public X3PaletteElementLeaf(BlockDefinition blockDefinition)
		: base(blockDefinition.PolyGroup.DisplayName, string.IsNullOrEmpty(blockDefinition.PaletteInfo.IconPath) ? null : Path.Combine(blockDefinition.PolyGroup.ModuleImagesDirectory, blockDefinition.PaletteInfo.IconPath), blockDefinition.PolyGroup.DisplayName, null, blockDefinition.UniqueID, blockDefinition.PaletteInfo.Weight)
	{
		BlockDefinition = blockDefinition;
	}
}
