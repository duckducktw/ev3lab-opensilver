using System;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public class CollectionEditor : ItemsControl
{
	public event EventHandler<RemoveItemEventArgs> RemoveItem;

	protected override DependencyObject GetContainerForItemOverride()
	{
		return (DependencyObject)(object)new CollectionEditorItem();
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		base.PrepareContainerForItemOverride(element, item);
		if (element is CollectionEditorItem collectionEditorItem)
		{
			collectionEditorItem.RemoveItem += OnRemoveItem;
		}
	}

	protected override void ClearContainerForItemOverride(DependencyObject element, object item)
	{
		if (element is CollectionEditorItem collectionEditorItem)
		{
			collectionEditorItem.RemoveItem -= OnRemoveItem;
		}
		base.ClearContainerForItemOverride(element, item);
	}

	private void OnRemoveItem(object sender, EventArgs e)
	{
		EventHandler<RemoveItemEventArgs> removeItem = RemoveItem;
		if (removeItem != null)
		{
			RemoveItemEventArgs e2 = new RemoveItemEventArgs();
			e2.Item = ((FrameworkElement)(sender as CollectionEditorItem)).DataContext;
			removeItem(this, e2);
		}
	}
}
