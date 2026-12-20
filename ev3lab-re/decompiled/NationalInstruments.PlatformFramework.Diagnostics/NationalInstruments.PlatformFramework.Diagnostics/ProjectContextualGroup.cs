using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.Shell;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public partial class ProjectContextualGroup : RibbonGroup
{





	public ProjectContextualGroup()
	{
		InitializeComponent();
		_saveAllButton.Command = ShellCommands.SaveAll;
		_saveProjectAsButton.Command = ShellCommands.SaveProjectAs;
		_closeProjectButton.Command = ShellCommands.CloseProject;
		_exportProjectButton.Command = ShellCommands.ExportProject;
	}

}
