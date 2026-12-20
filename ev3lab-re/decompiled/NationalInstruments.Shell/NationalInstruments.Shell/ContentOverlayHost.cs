using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Shell;

public partial class ContentOverlayHost : UserControl
{
	public Grid ContentOverlay => _contentOverlay;




	public ContentOverlayHost()
	{
		InitializeComponent();
	}

}
