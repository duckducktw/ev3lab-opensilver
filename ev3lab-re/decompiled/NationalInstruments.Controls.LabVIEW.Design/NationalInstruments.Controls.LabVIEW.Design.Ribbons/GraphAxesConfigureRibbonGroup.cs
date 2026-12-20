using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphAxesConfigureRibbonGroup : GraphAxesRibbonGroup
{



	public GraphAxesConfigureRibbonGroup(GraphModelElement graphModel)
		: base(graphModel)
	{
		InitializeComponent();
	}

	protected void RibbonGroupLaunchDialog(object sender, EventArgs e)
	{
		RibbonGroupLaunchDialog(sender);
	}

}
