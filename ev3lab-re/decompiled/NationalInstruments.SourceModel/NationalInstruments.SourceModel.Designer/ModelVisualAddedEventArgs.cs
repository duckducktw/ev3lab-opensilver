using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class ModelVisualAddedEventArgs : RoutedUIEventArgs
{
	public Element ReboundFrom { get; private set; }

	public ModelVisualAddedEventArgs(DependencyObject source, Element reboundFrom)
		: base(DesignerEditControl.ModelVisualAddedEvent, source)
	{
		ReboundFrom = reboundFrom;
	}
}
