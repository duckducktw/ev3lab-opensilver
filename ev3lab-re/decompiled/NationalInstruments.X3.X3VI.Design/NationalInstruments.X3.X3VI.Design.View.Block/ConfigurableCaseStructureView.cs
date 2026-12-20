using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class ConfigurableCaseStructureView : UserControl
{


	private ConfigurableCaseStructureViewModel ViewModel => ((FrameworkElement)this).DataContext as ConfigurableCaseStructureViewModel;

	public ConfigurableCaseStructureView()
	{
		InitializeComponent();
	}

}
