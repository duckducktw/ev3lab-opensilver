using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class FlatSequenceFrameAdorner : UserControl
{




	public FlatSequenceDiagram Diagram { get; set; }

	public FlatSequence Model => ((FrameworkElement)this).DataContext as FlatSequence;

	public FlatSequenceEditor Editor { get; set; }

	public FlatSequenceFrameAdorner(FlatSequenceEditor editor, FlatSequenceDiagram diagram)
	{
		InitializeComponent();
		Diagram = diagram;
		((FrameworkElement)this).DataContext = editor.FlatSequence;
		Editor = editor;
		InitializeControls();
	}

	private void InitializeControls()
	{
		_addAfter.Command = VIDiagramNodeCommands.FlatAddFrameAfterCommand;
		_addBefore.Command = VIDiagramNodeCommands.FlatAddFrameBeforeCommand;
		_deleteFrame.Command = VIDiagramNodeCommands.FlatDeleteFrameCommand;
		Editor.SelectedDiagram = Diagram;
	}

}
