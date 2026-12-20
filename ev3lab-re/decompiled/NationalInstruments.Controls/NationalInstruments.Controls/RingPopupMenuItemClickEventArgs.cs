using System.Windows;

namespace NationalInstruments.Controls;

public class RingPopupMenuItemClickEventArgs : RoutedEventArgs
{
	public RingPopupMenuItem Item { get; set; }
}
