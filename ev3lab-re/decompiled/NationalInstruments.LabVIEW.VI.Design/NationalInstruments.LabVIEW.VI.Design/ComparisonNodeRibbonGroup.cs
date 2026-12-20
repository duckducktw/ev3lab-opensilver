using System;
using System.Windows.Input;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class ComparisonNodeRibbonGroup : RibbonGroup
{



	public ComparisonNodeRibbonGroup(ComparisonModeEditor comparisonModeEditor)
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = comparisonModeEditor;
		_compareElementsButton.Command = ComparisonModeEditor.SetCompareElementsCommand;
		_compareAggregatesButton.Command = ComparisonModeEditor.SetCompareAggregatesCommand;
		comparisonModeEditor.AddCommandBindings((UIElement)(object)this);
	}

}
