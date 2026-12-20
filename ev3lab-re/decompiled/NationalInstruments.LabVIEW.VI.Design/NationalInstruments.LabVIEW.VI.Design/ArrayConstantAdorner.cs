using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class ArrayConstantAdorner : UserControl
{




	public ArrayConstantAdorner()
	{
		InitializeComponent();
		_insertBefore.Command = VIDiagramNodeCommands.ArrayConstantInsertBeforeElement;
		_insertAfter.Command = VIDiagramNodeCommands.ArrayConstantInsertAfterElement;
		_deleteElement.Command = VIDiagramNodeCommands.ArrayConstantDeleteElement;
	}

}
