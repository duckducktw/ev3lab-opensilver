using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Shell;

public partial class ProjectRibbonTab : RibbonTab
{
	public RibbonGroup NewItemRibbonGroup => _newRibbonGroup;




	public ProjectRibbonTab()
	{
		InitializeComponent();
	}

}
