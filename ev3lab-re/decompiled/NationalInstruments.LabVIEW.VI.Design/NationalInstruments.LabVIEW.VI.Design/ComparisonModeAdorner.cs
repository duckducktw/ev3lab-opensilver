using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class ComparisonModeAdorner : UserControl
{

	private ComparisonModeEditor Editor => ((FrameworkElement)this).DataContext as ComparisonModeEditor;

	public ComparisonModeAdorner(ComparisonNode model)
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = new ComparisonModeEditor(model);
	}

	private void OnCompareAggregates(object sender, ActivateEventArgs e)
	{
		Editor.ComparisonMode = ComparisonMode.CompareAggregates;
	}

	private void OnCompareElements(object sender, ActivateEventArgs e)
	{
		Editor.ComparisonMode = ComparisonMode.CompareElements;
	}

}
