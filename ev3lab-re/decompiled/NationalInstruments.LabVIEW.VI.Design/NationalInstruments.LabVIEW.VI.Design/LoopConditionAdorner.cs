using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class LoopConditionAdorner : UserControl
{



	public Loop Model => ((FrameworkElement)this).DataContext as Loop;

	public LoopEditor Editor { get; private set; }

	public LoopConditionAdorner(LoopEditor editor)
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = editor.Loop;
		Editor = editor;
		_itemStopIfTrue.Command = VIDiagramNodeCommands.LoopStopIfTrueCommand;
		_itemContinueIfTrue.Command = VIDiagramNodeCommands.LoopContinueIfTrueCommand;
	}

}
