using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.ProjectExplorer.Presentation;

public class ProjectTreeView : TreeView
{
	protected override DependencyObject GetContainerForItemOverride()
	{
		ProjectTreeViewItem projectTreeViewItem = new ProjectTreeViewItem();
		projectTreeViewItem.Init();
		return (DependencyObject)(object)projectTreeViewItem;
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is ProjectTreeViewItem;
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		_ = ((ItemsControl)this).ItemTemplate;
		base.PrepareContainerForItemOverride(element, item);
	}
}
