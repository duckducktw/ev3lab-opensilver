using System.Windows.Input;

namespace NationalInstruments.SourceModel.SilverlightSupport;

public static class ApplicationCommands
{
	public static readonly RoutedCommand Open = new RoutedCommand("Open", typeof(ApplicationCommands));

	public static readonly RoutedCommand Save = new RoutedCommand("Save", typeof(ApplicationCommands));

	public static readonly RoutedCommand SaveAs = new RoutedCommand("Save As", typeof(ApplicationCommands));

	public static readonly RoutedCommand Delete = new RoutedCommand("Delete", typeof(ApplicationCommands));
}
