using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls;

namespace NationalInstruments.LabVIEW.VI.Designer;

public partial class WhileLoopAdorner : UserControl
{



	public WhileLoopControl AdornedElement { get; set; }

	public WhileLoop Model => ((FrameworkElement)this).DataContext as WhileLoop;

	public WhileLoopEditor Editor { get; private set; }

	public WhileLoopAdorner(WhileLoopControl adornedElement, WhileLoopEditor editor)
	{
		InitializeComponent();
		Editor = editor;
		((FrameworkElement)this).DataContext = Editor.WhileLoop;
		AdornedElement = adornedElement;
		_itemStopIfTrue.Command = VIDiagramNodeCommands.LoopStopIfTrueCommand;
		_itemContinueIfTrue.Command = VIDiagramNodeCommands.LoopContinueIfTrueCommand;
	}

	private void AddShiftRegister_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Point val = ((UIElement)sender).TranslatePoint(default, (UIElement)(object)AdornedElement);
		Editor.AddShiftRegister(val.Y);
	}

}
