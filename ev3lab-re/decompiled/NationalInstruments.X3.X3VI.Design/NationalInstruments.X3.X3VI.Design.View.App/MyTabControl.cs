using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.X3VI.Design.View.App;

public class MyTabControl : TabControl
{
	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		object selectedItem = SelectedItem;
		base.OnItemsChanged(e);
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Contains(selectedItem))
		{
			SelectedItem = selectedItem;
		}
	}
}
