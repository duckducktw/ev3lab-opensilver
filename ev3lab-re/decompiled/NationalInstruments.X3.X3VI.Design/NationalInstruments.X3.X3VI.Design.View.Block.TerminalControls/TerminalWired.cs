using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class TerminalWired : UserControl, IValueDisplay
{

	public TerminalWired()
	{
		InitializeComponent();
	}

	public void SetValueBinding(Binding b)
	{
	}

}
