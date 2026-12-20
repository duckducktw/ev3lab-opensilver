namespace System.Windows;

// OpenSilver port: forward routedEvent/source to base RoutedEventArgs and sync Event/Handled with base properties
public class RoutedUIEventArgs : RoutedEventArgs
{
	private DependencyObject _source;

	public new DependencyObject Source => _source;

	public RoutedEvent Event
	{
		get
		{
			return base.RoutedEvent;
		}
		set
		{
			base.RoutedEvent = value;
		}
	}

	public new bool Handled
	{
		get
		{
			return base.Handled;
		}
		set
		{
			base.Handled = value;
		}
	}

	public RoutedUIEventArgs(RoutedEvent routedEvent, DependencyObject source)
		: base(routedEvent, source)
	{
		_source = source;
	}
}
