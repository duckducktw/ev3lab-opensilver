using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Shell;

public partial class ItemsRibbonBar : RibbonGroup
{


	public ItemsRibbonBar()
	{
		InitializeComponent();
		_openButton.Command = ShellCommands.Open;
	}

}
