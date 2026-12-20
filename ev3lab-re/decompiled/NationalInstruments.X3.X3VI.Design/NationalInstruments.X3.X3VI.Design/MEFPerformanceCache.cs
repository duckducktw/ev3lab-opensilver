using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;
using NationalInstruments.X3.X3VI.Design.ViewModel;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design;

[Export]
public class MEFPerformanceCache
{
	[Import]
	public ICompositionHost Host { get; set; }

	[ImportMany]
	public IEnumerable<Lazy<IValueDisplayType, IValueDisplayTypeInfo>> ValueDisplayTypes { get; set; }

	[Import]
	public DefinitionParser ValueDisplayDefinitionParser { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public BlockCollectionModel BlocksModel { get; set; }

	[Import]
	public ModeSelectorModel ModeSelectorModel { get; set; }

	[Import]
	public IApplicationFeatureSet ApplicationFeatureSet { get; set; }

	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public BlockHelpSupport BlockHelpSupport { get; set; }

	[Import]
	public PortClaimerModel PortClaimerModel { get; set; }

	[Import]
	public BlockTerminalViewModelComparer BlockTerminalViewModelComparer { get; set; }

	[Import]
	public PortClaimerModel PortConfigurator { get; set; }

	[Import]
	public DeviceViewModel DeviceViewModel { get; set; }

	[Import]
	public MultiProjectSupport MultiProjectSupport { get; set; }

	[Import]
	public CurrentProjectSupport CurrentProjectSupport { get; set; }

	[Import]
	public AdobeAnalyticsLogger Logger { get; set; }
}
