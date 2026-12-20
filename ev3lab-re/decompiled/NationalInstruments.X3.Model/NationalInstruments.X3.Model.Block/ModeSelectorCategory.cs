using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.Model.Block;

public class ModeSelectorCategory
{
	public const string InternalBlockFamilyCategoryPrefix = "InternalBlockFamily_{C54E9151-B600-49E2-AA2E-4B66C0F735D3}_";

	public const string InternalBlockInterfaceCategoryPrefix = "InternalBlockInterface_{C54E9151-B600-49E2-AA2E-4B66C0F735D3}_";

	public string Name { get; set; }

	public string DisplayName { get; set; }

	public Uri Icon { get; private set; }

	public Uri IconMouseOver { get; private set; }

	public List<ModeSelectorCategory> Categories { get; private set; }

	public List<ModeSelectorBlock> Blocks { get; private set; }

	public bool Selected { get; set; }

	public IEnumerable<ModeSelectorBlock> AllBlocks => Blocks.Concat(Categories.SelectMany((ModeSelectorCategory t) => t.AllBlocks));

	public PolyGroup PolyGroup
	{
		get
		{
			if (Blocks.Count != 0)
			{
				return Blocks[0].BlockDefinition.PolyGroup;
			}
			if (!AllBlocks.Any())
			{
				return null;
			}
			return AllBlocks.First().BlockDefinition.PolyGroup;
		}
	}

	private void Initialize(string iconPath, CategoryInfo categoryInfo, IClient client)
	{
		Name = categoryInfo.Name;
		DisplayName = (string.IsNullOrEmpty(categoryInfo.DisplayName) ? categoryInfo.Name : categoryInfo.DisplayName);
		Icon = client.GetUriForFileRead(iconPath);
		IconMouseOver = client.GetUriForFileRead(BlockImageHelpers.ConstructMouseOverImagePath(iconPath));
		Categories = new List<ModeSelectorCategory>();
		Blocks = new List<ModeSelectorBlock>();
	}

	public ModeSelectorCategory(PolyGroup polyGroup, Stack<CategoryInfo> categoryStack, IClient client)
	{
		if (categoryStack != null && categoryStack.Count != 0)
		{
			if (categoryStack.Peek().Name.StartsWith("InternalBlockFamily_{C54E9151-B600-49E2-AA2E-4B66C0F735D3}_"))
			{
				InitializeForInternalBlockFamilyCategory(categoryStack.Peek(), client);
				return;
			}
			if (categoryStack.Peek().Name.StartsWith("InternalBlockInterface_{C54E9151-B600-49E2-AA2E-4B66C0F735D3}_"))
			{
				InitializeForInternalBlockInterfaceCategory(categoryStack.Peek(), client);
				return;
			}
		}
		InitializeForNormalCategory(polyGroup, categoryStack, client);
	}

	private void InitializeForNormalCategory(PolyGroup polyGroup, Stack<CategoryInfo> categoryStack, IClient client)
	{
		string categoryIconPath = polyGroup.GetCategoryIconPath(categoryStack);
		CategoryInfo categoryInfo = GetCategoryInfo(polyGroup, categoryStack);
		Initialize(categoryIconPath, categoryInfo, client);
	}

	internal static CategoryInfo GetCategoryInfo(PolyGroup polyGroup, Stack<CategoryInfo> categoryStack)
	{
		if (categoryStack == null || categoryStack.Count == 0)
		{
			return new CategoryInfo(polyGroup.Name, polyGroup.DisplayName);
		}
		return categoryStack.Peek();
	}

	private void InitializeForInternalBlockFamilyCategory(CategoryInfo internalBlockFamilyCategory, IClient client)
	{
		string path = "BlockFamily_" + internalBlockFamilyCategory.Name.Substring("InternalBlockFamily_{C54E9151-B600-49E2-AA2E-4B66C0F735D3}_".Length) + "_Category.png";
		string iconPath = client.AbsolutizePath(Path.Combine(Pseudopaths.BuiltinBlockImagesDirectory, path));
		Initialize(iconPath, internalBlockFamilyCategory, client);
	}

	private void InitializeForInternalBlockInterfaceCategory(CategoryInfo internalBlockInterfaceCategory, IClient client)
	{
		string path = "BlockInterface_" + internalBlockInterfaceCategory.Name.Substring("InternalBlockInterface_{C54E9151-B600-49E2-AA2E-4B66C0F735D3}_".Length) + "_Category.png";
		string iconPath = client.AbsolutizePath(Path.Combine(Pseudopaths.BuiltinBlockImagesDirectory, path));
		Initialize(iconPath, internalBlockInterfaceCategory, client);
	}

	public static string GetBlockInterfaceCategoryDisplayName(BlockInterface blockInterface)
	{
		return blockInterface switch
		{
			BlockInterface.Measure => NationalInstruments.X3.Localization.Blocks.MeasureCategory, 
			BlockInterface.Compare => NationalInstruments.X3.Localization.Blocks.CompareCategory, 
			BlockInterface.Change => NationalInstruments.X3.Localization.Blocks.ChangeCategory, 
			BlockInterface.Calibrate => NationalInstruments.X3.Localization.Blocks.CalibrateCategory, 
			BlockInterface.Update => NationalInstruments.X3.Localization.Blocks.UpdateCategory, 
			_ => blockInterface.ToString(), 
		};
	}

	public static Stack<CategoryInfo> GetBlockInterfaceCategoryStack(BlockDefinition block)
	{
		if (block.BlockInterface != BlockInterface.None && block.BlockInterface != BlockInterface.Calibrate)
		{
			BlockInterface categoryBlockInterface = GetCategoryBlockInterface(block);
			return new Stack<CategoryInfo>(new CategoryInfo[1]
			{
				new CategoryInfo("InternalBlockInterface_{C54E9151-B600-49E2-AA2E-4B66C0F735D3}_" + categoryBlockInterface, GetBlockInterfaceCategoryDisplayName(categoryBlockInterface))
			});
		}
		return new Stack<CategoryInfo>();
	}

	public static BlockInterface GetCategoryBlockInterface(BlockDefinition block)
	{
		if (block.BlockInterface == BlockInterface.Selector || block.BlockInterface == BlockInterface.MultiMeasure || block.BlockInterface == BlockInterface.MultiMeasureSlice)
		{
			return BlockInterface.Measure;
		}
		return block.BlockInterface;
	}

	public static Stack<CategoryInfo> GetBlockFamilyCategoryStack(BlockDefinition block)
	{
		if (block.BlockFamily == BlockFamily.Sensor)
		{
			return new Stack<CategoryInfo>(new CategoryInfo[1]
			{
				new CategoryInfo("InternalBlockFamily_{C54E9151-B600-49E2-AA2E-4B66C0F735D3}_" + block.BlockFamily, block.BlockFamily.ToString())
			});
		}
		return new Stack<CategoryInfo>();
	}

	public static void AddBlockSorted(List<ModeSelectorBlock> list, ModeSelectorBlock block)
	{
		list.Add(block);
	}

	public static void AddCategorySorted(List<ModeSelectorCategory> list, ModeSelectorCategory category)
	{
		list.Add(category);
	}
}
