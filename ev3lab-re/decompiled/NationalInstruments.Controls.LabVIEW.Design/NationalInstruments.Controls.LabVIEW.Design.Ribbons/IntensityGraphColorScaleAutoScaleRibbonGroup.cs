using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class IntensityGraphColorScaleAutoScaleRibbonGroup : IntensityGraphRibbonGroupBase
{



	public IntensityGraphColorScaleAutoScaleRibbonGroup(XamlElement graphModel, IntensityGraphColorScaleViewModel vm)
		: base(graphModel, vm)
	{
		InitializeComponent();
	}

}
