using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design.CommandBar;

public partial class FrontPanelValuesCommandBar : RibbonGroup
{



	public FrontPanelValuesCommandBar()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_saveAsDefaultsButton.Command = VIPanelControl.SaveAsDefaultsCommand;
		_revertToDefaultsButton.Command = VIPanelControl.RevertToDefaultsCommand;
	}

}
