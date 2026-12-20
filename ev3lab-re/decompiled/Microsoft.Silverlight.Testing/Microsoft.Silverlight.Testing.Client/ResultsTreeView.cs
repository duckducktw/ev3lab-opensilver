using System.Windows;
using System.Windows.Data;
using Microsoft.Silverlight.Testing.Controls;

namespace Microsoft.Silverlight.Testing.Client;

public class ResultsTreeView : TreeView
{
	protected override DependencyObject GetContainerForItemOverride()
	{
		return GetSharedContainer();
	}

	public static DependencyObject GetSharedContainer()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		TreeViewItem treeViewItem = new ResultsTreeViewItem();
		Binding val = new Binding("IsExpanded");
		val.Mode = (BindingMode)1;
		((FrameworkElement)treeViewItem).SetBinding(TreeViewItem.IsExpandedProperty, val);
		Binding val2 = new Binding("IsChecked");
		val2.Mode = (BindingMode)3;
		((FrameworkElement)treeViewItem).SetBinding(TreeViewExtensions.IsCheckedProperty, val2);
		return (DependencyObject)(object)treeViewItem;
	}
}
