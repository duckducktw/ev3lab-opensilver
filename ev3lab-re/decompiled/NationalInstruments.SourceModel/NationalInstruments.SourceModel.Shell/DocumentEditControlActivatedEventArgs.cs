using System.Windows;

namespace NationalInstruments.SourceModel.Shell;

public sealed class DocumentEditControlActivatedEventArgs : RoutedUIEventArgs
{
	public DocumentEditControl EditControl { get; private set; }

	public DocumentEditControlActivatedEventArgs(RoutedEvent routedEvent, DocumentEditControl source)
		: base(routedEvent, (DependencyObject)(object)source)
	{
		EditControl = source;
	}
}
