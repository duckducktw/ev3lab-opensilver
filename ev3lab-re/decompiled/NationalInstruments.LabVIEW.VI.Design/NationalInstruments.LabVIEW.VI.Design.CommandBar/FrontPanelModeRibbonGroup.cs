using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design.CommandBar;

public partial class FrontPanelModeRibbonGroup : RibbonGroup
{



	public FrontPanelModeRibbonGroup()
	{
		InitializeComponent();
		_editButton.Command = VIPanelControl.EditPanelCommand;
		_operateButton.Command = VIPanelControl.EditValuesCommand;
	}

}
