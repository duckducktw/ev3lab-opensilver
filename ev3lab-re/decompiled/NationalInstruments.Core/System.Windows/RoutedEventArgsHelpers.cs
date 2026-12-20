namespace System.Windows;

public static class RoutedEventArgsHelpers
{
	public static void SetHandled(this RoutedEventArgs args, bool handled)
	{
		// OpenSilver port: RoutedEventArgs has Handled directly; avoids InvalidCastException on non-RoutedUIEventArgs
		args.Handled = handled;
	}
}
