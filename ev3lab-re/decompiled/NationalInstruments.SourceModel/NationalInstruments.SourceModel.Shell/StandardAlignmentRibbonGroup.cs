using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.SourceModel.Shell;

public partial class StandardAlignmentRibbonGroup : RibbonGroup
{





	public StandardAlignmentRibbonGroup()
	{
		InitializeComponent();
		_snapToGridButton.Command = DocumentCommands.SnapToGrid;
		_snapToObjectsButton.Command = DocumentCommands.SnapToObjects;
		_showGridlinesButton.Command = DocumentCommands.ShowGridlines;
		_showSnaplinesButton.Command = DocumentCommands.ShowSnaplines;
	}

}
