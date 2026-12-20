using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class ActivityToggleButton : UserControl
{




	private GuidedHelpViewModel ViewModel => ((FrameworkElement)this).DataContext as GuidedHelpViewModel;

	public ActivityToggleButton()
	{
		InitializeComponent();
	}

	private void Maximize_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.Minimized = false;
		((Control)_minimizeClick2).Focus();
		((Control)_minimizeClick1).Focus();
	}

	private void Minimize_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.Minimized = true;
	}

}
