using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public sealed partial class FlatSequenceFrame : UserControl, INestedDiagramFrame
{






	public NestedDiagram Diagram => ((FrameworkElement)this).DataContext as FlatSequenceDiagram;

	public FlatSequenceFrame()
	{
		InitializeComponent();
	}

	public void SetNewRect(Rect newRect)
	{
		NestedDiagram diagram = Diagram;
		double num = newRect.Left - diagram.Left;
		double num2 = newRect.Top - diagram.Top;
		double num3 = newRect.Width - diagram.Width;
		double num4 = newRect.Height - diagram.Height;
		diagram.Structure.Left += num;
		diagram.Structure.Top += num2;
		diagram.Structure.Height += num4;
		diagram.Width += num3;
		diagram.Structure.Width += num3;
	}

}
