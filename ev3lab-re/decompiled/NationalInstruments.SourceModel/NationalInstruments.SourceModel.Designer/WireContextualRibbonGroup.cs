using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.SourceModel.Designer;

public partial class WireContextualRibbonGroup : RibbonGroup
{






	public WireContextualRibbonGroup()
	{
		InitializeComponent();
		_selectBranchButton.Command = WireControl.SelectBranchCommand;
		_selectSegmentButton.Command = WireControl.SelectSegmentCommand;
		_selectAllButton.Command = WireControl.SelectWireCommand;
		_deleteButton.Command = WireControl.DeleteSelectedSegmentsCommand;
		_wireCleanButton.Command = WireControl.CleanupWireCommand;
	}

}
