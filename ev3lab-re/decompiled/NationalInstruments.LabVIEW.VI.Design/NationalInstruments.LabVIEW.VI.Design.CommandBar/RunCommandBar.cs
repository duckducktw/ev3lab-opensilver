using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design.CommandBar;

public partial class RunCommandBar : RibbonGroup
{



	public RunCommandBar()
	{
		InitializeComponent();
		_runButton.Command = VIDocument.RunCommand;
		_abortButton.Command = VIDocument.AbortCommand;
	}

}
