using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleControlEmpty : UserControl, ISimpleControl
{



	public SimpleControlEmpty()
	{
		InitializeComponent();
	}

	public void SetMode(bool editMode)
	{
		if (editMode)
		{
			((UIElement)LayoutRoot).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)LayoutRoot).Visibility = (Visibility)1;
		}
	}

}
