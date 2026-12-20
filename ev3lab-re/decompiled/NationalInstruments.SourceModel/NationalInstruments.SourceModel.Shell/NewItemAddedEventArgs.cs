using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Shell;

public class NewItemAddedEventArgs : RoutedUIEventArgs
{
	private readonly IEnumerable<IDesignerItem> _newItems;

	public IEnumerable<IDesignerItem> NewItems => _newItems;

	public NewItemAddedEventArgs(DependencyObject source, IEnumerable<FrameworkElement> newVisuals)
		: base(DocumentEditControl.NewItemAddedEvent, source)
	{
		_newItems = newVisuals.Select((FrameworkElement view) => new DesignerItem(view)).Cast<IDesignerItem>();
	}
}
