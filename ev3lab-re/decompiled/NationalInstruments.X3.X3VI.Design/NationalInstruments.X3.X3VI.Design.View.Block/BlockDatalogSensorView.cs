using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class BlockDatalogSensorView : UserControl
{




	private DatalogSensorViewModel ViewModel => ((FrameworkElement)this).DataContext as DatalogSensorViewModel;

	public BlockDatalogSensorView()
	{
		InitializeComponent();
	}

	private void DeleteButton_Activate(object sender, ActivateEventArgs e)
	{
		ViewModel.DeleteSensor();
	}

	private void AddButton_Activate(object sender, ActivateEventArgs e)
	{
		ViewModel.AddSensor();
	}

}
