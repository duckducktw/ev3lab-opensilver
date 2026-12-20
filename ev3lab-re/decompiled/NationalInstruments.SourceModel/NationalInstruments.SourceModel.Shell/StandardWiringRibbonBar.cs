using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.SourceModel.Shell;

public partial class StandardWiringRibbonBar : RibbonGroup
{


	public StandardWiringRibbonBar()
	{
		InitializeComponent();
		_removeBrokenWires.Command = WiringTool.RemoveBrokenWiresCommand;
	}

}
