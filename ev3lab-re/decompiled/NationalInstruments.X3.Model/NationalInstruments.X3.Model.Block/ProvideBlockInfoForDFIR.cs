using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Parsing;

namespace NationalInstruments.X3.Model.Block;

[Export(typeof(IProvideBlockInfoForDFIR))]
public class ProvideBlockInfoForDFIR : IProvideBlockInfoForDFIR
{
	[Import]
	public BlockCollectionModel BlockCollectionModel { get; set; }

	public BlockInfoForDFIR GetBlockInfoForDFIR(ConfigurableMethodCall configurableMethodCall)
	{
		BlockDefinition blockDefinition = BlockCollectionModel.GetBlockDefinition(configurableMethodCall);
		string mode = null;
		string polyGroupName = null;
		string dataLogIdentifier = null;
		int result = -1;
		int modeId = -1;
		int dataloggingDataSetIndex = -1;
		Dictionary<string, IEnumerable<X3TerminalCompilerDirective>> dictionary = new Dictionary<string, IEnumerable<X3TerminalCompilerDirective>>();
		if (blockDefinition != null)
		{
			foreach (ParamInfo paramInfo in blockDefinition.ParamInfoList)
			{
				dictionary[paramInfo.Name] = paramInfo.CompilerDirectives;
			}
			if (blockDefinition.HardwareModeInfo != null)
			{
				dataLogIdentifier = blockDefinition.HardwareModeInfo.Name + "_" + blockDefinition.HardwareModeInfo.Unit;
				modeId = blockDefinition.HardwareModeInfo.DataloggingModeID;
				dataloggingDataSetIndex = blockDefinition.HardwareModeInfo.DataloggingDatasetIndex;
			}
			mode = blockDefinition.Mode;
			polyGroupName = blockDefinition.PolyGroupName;
			if (blockDefinition.PolyGroup.Hardware != null)
			{
				X3Serialization.TryParseInt32(blockDefinition.PolyGroup.Hardware.EV3AutoID, out result);
			}
		}
		return new BlockInfoForDFIR(mode, polyGroupName, dataLogIdentifier, result, modeId, dictionary, dataloggingDataSetIndex);
	}
}
