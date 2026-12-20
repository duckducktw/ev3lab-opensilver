using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleNoControlFound : UserControl, ISimpleControl
{



	public SimpleNoControlFound()
	{
		InitializeComponent();
	}

	public void SetMode(bool editMode)
	{
	}

}
