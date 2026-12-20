using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.SourceModel.Shell;

public partial class StandardShowPropertiesRibbonGroup : RibbonGroup
{


	public StandardShowPropertiesRibbonGroup()
	{
		InitializeComponent();
		_showPropertiesButton.Command = DocumentCommands.ShowProperties;
	}

}
