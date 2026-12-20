using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design.CommandBar;

public partial class VIDataRibbonBar : RibbonGroup
{





	public VIDataRibbonBar()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_exportButton.Command = VIPanelControl.ExportDataCommand;
		_printButton.Command = VIPanelControl.PrintPanelCommand;
		_copyValuesButton.Command = VIPanelControl.CopyPanelValuesCommand;
		_exportToExcelButton.Command = VIPanelControl.ExportDataToExcelCommand;
	}

}
