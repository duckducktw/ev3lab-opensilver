using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform;

namespace NationalInstruments.Shell;

public partial class OpenDataDialog : BaseWindow
{



	public OpenDataDialog()
	{
		InitializeComponent();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnClose(object sender, RoutedEventArgs e)
	{
		Close();
	}

}
