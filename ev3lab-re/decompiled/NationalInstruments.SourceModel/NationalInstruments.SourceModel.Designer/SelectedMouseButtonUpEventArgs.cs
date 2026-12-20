using System.Windows;
using System.Windows.Input;

namespace NationalInstruments.SourceModel.Designer;

public class SelectedMouseButtonUpEventArgs : SelectedMouseButtonEventArgs
{
	public SelectedMouseButtonUpEventArgs(MouseButtonEventArgs buttonArgs, DependencyObject source)
		: base(buttonArgs, DesignerEditControl.SelectedMouseButtonUpEvent, source)
	{
	}
}
