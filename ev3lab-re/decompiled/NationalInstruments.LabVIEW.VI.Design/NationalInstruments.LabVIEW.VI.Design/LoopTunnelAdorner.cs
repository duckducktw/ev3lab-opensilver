using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class LoopTunnelAdorner : UserControl
{
	private LoopTunnelControl _adornedElement;




	public LoopTunnelAdorner(LoopTunnelControl adornedElement)
	{
		InitializeComponent();
		_adornedElement = adornedElement;
		_autoIndex.Command = VIDiagramNodeCommands.LoopTunnelAutoIndex;
		_convertToShift.Command = VIDiagramNodeCommands.LoopTunnelReplaceWithShiftRegister;
	}

}
