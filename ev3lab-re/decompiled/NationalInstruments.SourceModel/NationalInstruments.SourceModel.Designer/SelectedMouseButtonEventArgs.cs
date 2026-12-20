using System.Windows;
using System.Windows.Input;

namespace NationalInstruments.SourceModel.Designer;

public class SelectedMouseButtonEventArgs : RoutedUIEventArgs
{
	public MouseButtonEventArgs MouseButtonEventArgs { get; set; }

	protected SelectedMouseButtonEventArgs(MouseButtonEventArgs buttonArgs, RoutedEvent uiEvent, DependencyObject source)
		: base(uiEvent, source)
	{
		MouseButtonEventArgs = buttonArgs;
	}
}
