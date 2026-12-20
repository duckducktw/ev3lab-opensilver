using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class DataAccessorAdorner : UserControl
{








	public DataAccessorAdorner(DataAccessorEditor editor)
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = editor;
		_read.Command = VIDiagramNodeCommands.DataTerminalMakeReadCommand;
		_write.Command = VIDiagramNodeCommands.DataTerminalMakeWriteCommand;
		_findControls.Command = VIDiagramNodeCommands.DataTerminalFindControlsCommand;
		_findTerminals.Command = VIDiagramNodeCommands.DataTerminalFindTerminalsCommand;
		_changeToConstant.Command = VIDiagramNodeCommands.DataTerminalChangeToConstantCommand;
		_duplicate.Command = VIDiagramNodeCommands.DataTerminalDuplicateTerminalCommand;
	}

}
