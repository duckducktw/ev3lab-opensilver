using System.Windows;

namespace NationalInstruments.Controls;

public class RingValueChangedEventArgs<T> : RoutedEventArgs
{
	public T OldValue { get; set; }

	public T NewValue { get; set; }
}
