using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class FlatSequenceRibbon : RibbonTab
{






	public FlatSequenceRibbon()
	{
		InitializeComponent();
		_addAfter.Command = VIDiagramNodeCommands.FlatAddFrameAfterCommand;
		_addBefore.Command = VIDiagramNodeCommands.FlatAddFrameBeforeCommand;
		_deleteFrame.Command = VIDiagramNodeCommands.FlatDeleteFrameCommand;
		_autoGrow.Command = VIDiagramNodeCommands.StructureAutoGrowCommand;
		_removeStructure.Command = VIDiagramNodeCommands.StructureRemoveStructureCommand;
	}

}
