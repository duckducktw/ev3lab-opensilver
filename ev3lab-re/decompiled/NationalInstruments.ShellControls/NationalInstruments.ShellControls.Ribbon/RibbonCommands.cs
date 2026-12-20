using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;

namespace NationalInstruments.ShellControls.Ribbon;

public static class RibbonCommands
{
	private static RoutedCommand _maximizeWindowCommand;

	private static RoutedCommand _minimizeWindowCommand;

	private static RoutedCommand _restoreWindowCommand;

	private static RoutedCommand _closeWindowCommand;

	private static RoutedCommand _customizeQuickAccessToolbarCommand;

	public static RoutedCommand MaximizeWindow => _maximizeWindowCommand ?? (_maximizeWindowCommand = new RoutedCommand("MaximizeWindow", typeof(RibbonCommands)));

	public static RoutedCommand MinimizeWindow => _minimizeWindowCommand ?? (_minimizeWindowCommand = new RoutedCommand("MinimizeWindow", typeof(RibbonCommands)));

	public static RoutedCommand RestoreWindow => _restoreWindowCommand ?? (_restoreWindowCommand = new RoutedCommand("RestoreWindow", typeof(RibbonCommands)));

	public static RoutedCommand CloseWindow => _closeWindowCommand ?? (_closeWindowCommand = new RoutedCommand("CloseWindow", typeof(RibbonCommands)));

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Toolbar", Justification = "TODO")]
	public static RoutedCommand CustomizeQuickAccessToolbar => _customizeQuickAccessToolbarCommand ?? (_customizeQuickAccessToolbarCommand = new RoutedCommand("CustomizeQuickAcessToolbar", typeof(RibbonCommands)));
}
