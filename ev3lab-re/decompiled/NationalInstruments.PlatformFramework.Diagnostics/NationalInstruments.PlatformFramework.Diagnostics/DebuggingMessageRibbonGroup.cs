using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics;

[Export("NationalInstruments.PlatformFramework.Diagnostics.Debugging.RibbonGroup", typeof(RibbonGroup))]
public partial class DebuggingMessageRibbonGroup : RibbonGroup
{


	public DebuggingMessageRibbonGroup()
	{
		InitializeComponent();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void _showWindowButton_Click(object sender, RoutedEventArgs e)
	{
		DocumentEditSite.GetEditSite((DependencyObject)(object)this).ShowToolWindow(new Guid("{95D29A0E-0F6B-4F46-9A0D-586CC0DD8696}"), activate: true);
	}

}
