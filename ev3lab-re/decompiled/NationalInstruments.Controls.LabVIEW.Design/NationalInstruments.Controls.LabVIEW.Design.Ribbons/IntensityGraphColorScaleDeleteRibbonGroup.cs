using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class IntensityGraphColorScaleDeleteRibbonGroup : IntensityGraphRibbonGroupBase
{


	public IntensityGraphColorScaleDeleteRibbonGroup(XamlElement graphModel, IntensityGraphColorScaleViewModel colorScaleVM)
		: base(graphModel, colorScaleVM)
	{
		InitializeComponent();
	}

}
