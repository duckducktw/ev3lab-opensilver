using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class VIOptionsRibbonBar : RibbonGroup
{


	public VIOptionsRibbonBar()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_reentrantExecutionCheckBox.Command = VIDocument.ReentrantExecutionCommand;
	}

}
