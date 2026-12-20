using System.Windows;

namespace NationalInstruments.SourceModel.Designer;

public class DesignerSurfacePropertiesChangedEventArgs : RoutedUIEventArgs
{
	public string Property { get; set; }

	public DesignerSurfacePropertiesChangedEventArgs(string property, DependencyObject source)
		: base(DesignerSurfaceProperties.DesignerSurfacePropertyChangedEvent, source)
	{
		Property = property;
	}
}
