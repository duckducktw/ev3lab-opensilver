using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Block;

[Export(typeof(ModeSelectorModel))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class ModeSelectorModel : IPartImportsSatisfiedNotification
{
	[Import]
	public IClient Client { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public BlockCollectionModel BlocksModel { get; set; }

	[Import]
	public IApplicationFeatureSet ApplicationFeatureSet { get; set; }

	[Import]
	public BlockHelpSupport BlockHelpSupport { get; set; }

	public IUserInterface UI { get; set; }

	public List<ModeSelectorCategory> ModeSelectorCategories { get; set; }

	public void OnImportsSatisfied()
	{
		UI = Host.CompositionContainer.GetExportedValue<IUserInterface>();
		BlocksModel.Blocks.CollectionChanged += Blocks_CollectionChanged;
		RefreshModeSelectors();
	}

	public void RefreshModeSelectors()
	{
		ModeSelectorCategories = new List<ModeSelectorCategory>();
		AddBlocksToModeSelectorCategories(BlocksModel.Blocks);
	}

	private void Blocks_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			AddBlocksToModeSelectorCategories(e.NewItems);
		}
	}

	private void AddBlocksToModeSelectorCategories(IList blocks)
	{
		foreach (BlockDefinition block in blocks)
		{
			AddBlockToCategories(block);
		}
	}

	private ModeSelectorCategory GetOrCreateCategory(List<ModeSelectorCategory> categoryList, PolyGroup polyGroup, Stack<CategoryInfo> categoryStack)
	{
		CategoryInfo categoryInfo = ModeSelectorCategory.GetCategoryInfo(polyGroup, categoryStack);
		ModeSelectorCategory modeSelectorCategory = categoryList.Where((ModeSelectorCategory t) => t.Name == categoryInfo.Name).FirstOrDefault();
		if (modeSelectorCategory != null)
		{
			return modeSelectorCategory;
		}
		ModeSelectorCategory modeSelectorCategory2 = new ModeSelectorCategory(polyGroup, categoryStack, Client);
		ModeSelectorCategory.AddCategorySorted(categoryList, modeSelectorCategory2);
		return modeSelectorCategory2;
	}

	private ModeSelectorCategory GetLeafCategoryCreatingAsNecessary(ModeSelectorCategory category, PolyGroup polyGroup, Stack<CategoryInfo> categoryStack)
	{
		Stack<CategoryInfo> stack = new Stack<CategoryInfo>();
		foreach (CategoryInfo item in categoryStack)
		{
			stack.Push(item);
			category = GetOrCreateCategory(category.Categories, polyGroup, stack);
		}
		return category;
	}

	private void AddBlockToCategories(BlockDefinition block)
	{
		if (block.ReferenceType != ReferenceType.VILib || !BlocksModel.IsAvailableInThisEduRetailVersion(block))
		{
			return;
		}
		if (block.GetShowInBlockVariant(BlockVariant.Normal))
		{
			ModeSelectorCategory orCreateCategory = GetOrCreateCategory(ModeSelectorCategories, block.PolyGroup, null);
			Stack<CategoryInfo> blockInterfaceCategoryStack = ModeSelectorCategory.GetBlockInterfaceCategoryStack(block);
			orCreateCategory = GetLeafCategoryCreatingAsNecessary(orCreateCategory, block.PolyGroup, blockInterfaceCategoryStack);
			orCreateCategory = GetLeafCategoryCreatingAsNecessary(orCreateCategory, block.PolyGroup, block.CategoryStack);
			ModeSelectorCategory.AddBlockSorted(orCreateCategory.Blocks, new ModeSelectorBlock(block, Client, BlockVariant.Normal, BlockHelpSupport));
		}
		ReadOnlyCollection<BlockVariant> readOnlyCollection = new ReadOnlyCollection<BlockVariant>(new BlockVariant[6]
		{
			BlockVariant.CaseSelector,
			BlockVariant.LoopCondition,
			BlockVariant.Wait,
			BlockVariant.HWPageManualInput,
			BlockVariant.HWPageManualOutput,
			BlockVariant.Datalogger
		});
		foreach (BlockVariant item in readOnlyCollection)
		{
			if (!block.GetShowInBlockVariant(item))
			{
				continue;
			}
			PolyGroup polyGroup = BlocksModel.GetPolyGroup(item.ToString());
			X3Log.DebugLog.Assert(polyGroup != null, "Warning: Can't find builtin polygroup " + item);
			if (polyGroup != null)
			{
				ModeSelectorCategory orCreateCategory2 = GetOrCreateCategory(ModeSelectorCategories, polyGroup, null);
				orCreateCategory2 = GetOrCreateCategory(orCreateCategory2.Categories, block.PolyGroup, null);
				if (item != BlockVariant.LoopCondition && item != BlockVariant.HWPageManualInput && item != BlockVariant.HWPageManualOutput && item != BlockVariant.Datalogger)
				{
					Stack<CategoryInfo> blockInterfaceCategoryStack2 = ModeSelectorCategory.GetBlockInterfaceCategoryStack(block);
					orCreateCategory2 = GetLeafCategoryCreatingAsNecessary(orCreateCategory2, block.PolyGroup, blockInterfaceCategoryStack2);
				}
				orCreateCategory2 = GetLeafCategoryCreatingAsNecessary(orCreateCategory2, block.PolyGroup, block.CategoryStack);
				ModeSelectorCategory.AddBlockSorted(orCreateCategory2.Blocks, new ModeSelectorBlock(block, Client, item, BlockHelpSupport));
			}
		}
	}
}
