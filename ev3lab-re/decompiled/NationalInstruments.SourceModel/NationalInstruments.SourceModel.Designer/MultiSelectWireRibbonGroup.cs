using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "TODO")]
public partial class MultiSelectWireRibbonGroup : RibbonGroup
{





	public MultiSelectWireRibbonGroup()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_removeAllWires.Command = WiringTool.RemoveWiresCommand;
		_removeBrokenWires.Command = WiringTool.RemoveBrokenWiresFromSelectionCommand;
		_autoCreateWires.Command = WiringTool.CreateWiresCommand;
		_disconnectSelection.Command = WiringTool.DisconnectSelectionCommand;
	}

}
