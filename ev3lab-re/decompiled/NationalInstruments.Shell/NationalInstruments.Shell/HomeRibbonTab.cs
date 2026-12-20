using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Shell;

public partial class HomeRibbonTab : RibbonTab
{
	public RibbonGroup FileGroup => _newButtonGroup;




	public HomeRibbonTab()
	{
		InitializeComponent();
	}

	internal void CreateFileGroup()
	{
		_newButtonGroup = new ItemsRibbonBar();
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)_newButtonGroup);
	}

}
