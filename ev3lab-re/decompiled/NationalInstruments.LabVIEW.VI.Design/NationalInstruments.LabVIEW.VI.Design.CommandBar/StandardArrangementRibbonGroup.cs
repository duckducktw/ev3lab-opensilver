using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design.CommandBar;

public partial class StandardArrangementRibbonGroup : RibbonGroup
{






	public StandardArrangementRibbonGroup()
	{
		InitializeComponent();
		_bringToFrontButton.Command = DocumentCommands.MoveToFront;
		_bringForwardsButton.Command = DocumentCommands.BringForward;
		_sendToBackButton.Command = DocumentCommands.MoveToBack;
		_moveBackwardsButton.Command = DocumentCommands.SendBackwards;
	}

}
