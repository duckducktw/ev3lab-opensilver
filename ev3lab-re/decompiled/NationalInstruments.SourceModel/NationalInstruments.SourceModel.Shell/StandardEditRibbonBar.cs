using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.SourceModel.Shell;

public partial class StandardEditRibbonBar : RibbonGroup
{








	public StandardEditRibbonBar()
	{
		InitializeComponent();
		_cut.Command = DocumentCommands.Cut;
		_copy.Command = DocumentCommands.Copy;
		_paste.Command = DocumentCommands.Paste;
		_selectAll.Command = DocumentCommands.SelectAll;
		_delete.Command = DocumentCommands.Delete;
		_undo.Command = DocumentCommands.Undo;
		_redo.Command = DocumentCommands.Redo;
	}

}
