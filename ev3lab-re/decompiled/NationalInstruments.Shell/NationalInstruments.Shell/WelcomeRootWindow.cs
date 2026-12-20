using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandDock;

namespace NationalInstruments.Shell;

public class WelcomeRootWindow : DocumentWindow
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static Guid WelcomeWindowID => new Guid("61910d06-409e-11de-8a39-0800200c9a66");

	public static string WWName => "Welcome";

	public WelcomeRootWindow(DockSite site, FrameworkElement content)
		: base(site, WWName)
	{
		((ContentControl)this).Content = content;
	}
}
