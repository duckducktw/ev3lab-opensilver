using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class LoopCountControl : UserControl
{


	public LoopCountControl()
	{
		InitializeComponent();
		DesignerNodeProperties.SetMoveable((DependencyObject)(object)this, moveable: false);
	}

}
