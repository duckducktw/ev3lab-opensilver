using System.Windows;
using System.Windows.Input;

namespace NationalInstruments.SourceModel.Designer;

public class SelectedMouseButtonDownEventArgs : SelectedMouseButtonEventArgs
{
	public SelectedMouseButtonDownEventArgs(MouseButtonEventArgs buttonArgs, DependencyObject source)
		: base(buttonArgs, DesignerEditControl.SelectedMouseButtonDownEvent, source)
	{
	}
}
