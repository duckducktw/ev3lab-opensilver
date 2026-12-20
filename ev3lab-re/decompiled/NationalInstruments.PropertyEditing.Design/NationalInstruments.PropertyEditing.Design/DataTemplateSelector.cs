using System.Windows;

namespace NationalInstruments.PropertyEditing.Design;

public abstract class DataTemplateSelector
{
	public abstract DataTemplate SelectTemplate(object item, DependencyObject container);
}
