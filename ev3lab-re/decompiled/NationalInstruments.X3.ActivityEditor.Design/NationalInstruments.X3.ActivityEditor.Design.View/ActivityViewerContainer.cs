using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class ActivityViewerContainer : UserControl
{
	public ActivityViewerSlideView ActivityViewerSlideView => _slideView;





	public ActivityViewerContainer()
	{
		InitializeComponent();
	}

}
