using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.DeviceManager;

[Export(typeof(IConfigureTerminalsForX3))]
public class ConfigureDefaultValueForPortTerminal : IConfigureTerminalsForX3
{
	[Import(typeof(DaisyChainModel))]
	public DaisyChainModel DaisyChainModel { get; set; }

	[Import]
	public BlockCollectionModel BlocksModel { get; set; }

	[Import]
	public PortClaimerModel PortConfigurator { get; set; }

	public void Configure(ConfigurableMethodCall configurableMethodCall)
	{
		if (!configurableMethodCall.FreshlyDroppedFromPalette && !configurableMethodCall.PolyGroupChangedByUser)
		{
			return;
		}
		BlockDefinition blockDefinition = BlocksModel.GetBlockDefinition(configurableMethodCall);
		BlockInfoForDFIR blockInfoForDFIR = configurableMethodCall.BlockInfoForDFIR;
		IEnumerable<ConfigurableMethodTerminal> enumerable = configurableMethodCall.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => blockInfoForDFIR.TerminalIsAnyKindOfPort(t.Name));
		foreach (ConfigurableMethodTerminal item in enumerable)
		{
			if (item != null)
			{
				PortType portTypeFromDirectives = BlockCollectionModel.GetPortTypeFromDirectives(blockInfoForDFIR.GetTerminalCompilerDirectives(item.Name));
				if (blockDefinition.PolyGroup.Hardware == null)
				{
					X3Log.DebugLog.Assert(condition: false, " PolyGroup with null Hardware in ConfigureDefaultValueForPortTerminal???");
					break;
				}
				string portIDForAvailableHardware = PortConfigurator.GetPortIDForAvailableHardware(blockDefinition.PolyGroup, portTypeFromDirectives, DaisyChainModel.DaisyChainMode);
				if (!string.IsNullOrEmpty(portIDForAvailableHardware))
				{
					item.ConfiguredValue = portIDForAvailableHardware;
				}
			}
		}
	}
}
