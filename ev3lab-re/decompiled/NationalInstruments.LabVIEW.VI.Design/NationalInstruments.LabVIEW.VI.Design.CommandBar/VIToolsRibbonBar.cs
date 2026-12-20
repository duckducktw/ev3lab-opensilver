using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design.CommandBar;

public partial class VIToolsRibbonBar : RibbonGroup
{





	public VIToolsRibbonBar()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_editButton.Command = DocumentCommands.EditToolCommand;
		_operateButton.Command = DocumentCommands.OperateToolCommand;
		_navigateButton.Command = DocumentCommands.NavigateToolCommand;
		_placementButton.Command = DocumentCommands.PlacementToolCommand;
	}

}
