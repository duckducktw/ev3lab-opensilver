using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class IconShowPropertiesRibbonGroup : RibbonGroup
{


	public IconShowPropertiesRibbonGroup()
	{
		InitializeComponent();
		_showPropertiesButton.Command = VIIconEditorControl.ShowIconPropertiesCommand;
	}

}
