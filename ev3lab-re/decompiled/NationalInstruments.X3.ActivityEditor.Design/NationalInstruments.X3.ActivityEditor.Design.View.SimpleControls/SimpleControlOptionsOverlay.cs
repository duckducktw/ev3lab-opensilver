using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleControlOptionsOverlay : UserControl
{






	public SimpleControlOptionsOverlay()
	{
		InitializeComponent();
	}

	private void LayoutRoot_MouseEnter(object sender, MouseEventArgs e)
	{
		((UIElement)LayoutRoot).Opacity = 1.0;
	}

	private void LayoutRoot_MouseLeave(object sender, MouseEventArgs e)
	{
		((UIElement)LayoutRoot).Opacity = 0.4;
	}

}
