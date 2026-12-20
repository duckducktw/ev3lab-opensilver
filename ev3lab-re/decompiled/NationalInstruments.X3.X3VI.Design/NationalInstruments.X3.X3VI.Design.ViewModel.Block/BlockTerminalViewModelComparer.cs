using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.Block;

[Export]
public class BlockTerminalViewModelComparer : IComparer<BlockTerminalViewModel>
{
	[Import]
	public BlockCollectionModel BlockCollectionModel { get; set; }

	public int Compare(BlockTerminalViewModel x, BlockTerminalViewModel y)
	{
		BlockDefinition blockDefinition = BlockCollectionModel.GetBlockDefinition(x.Owner.Model);
		if (blockDefinition != null)
		{
			ParamInfo paramInfo = blockDefinition.ParamInfoList.Where((ParamInfo t) => t.Name == x.Name).FirstOrDefault();
			ParamInfo paramInfo2 = blockDefinition.ParamInfoList.Where((ParamInfo t) => t.Name == y.Name).FirstOrDefault();
			if (paramInfo != null && paramInfo2 != null)
			{
				return blockDefinition.ParamInfoList.IndexOf(paramInfo).CompareTo(blockDefinition.ParamInfoList.IndexOf(paramInfo2));
			}
			if (paramInfo != null)
			{
				return 1;
			}
			if (paramInfo2 != null)
			{
				return -1;
			}
		}
		else
		{
			X3Log.DebugLog.Assert(condition: false, " Can't find definition when trying to sort terminals");
		}
		return x.Name.CompareTo(y.Name);
	}
}
