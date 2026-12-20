using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls;

namespace NationalInstruments.Shell;

public class StudioWindowStatusBar : Control
{
	public StudioWindowStatusBar()
	{
		base.DefaultStyleKey = typeof(StudioWindowStatusBar);
		((FrameworkElement)this).Style = ThemeHelpers.GetThemeStyle(typeof(StudioWindowStatusBar));
	}
}
