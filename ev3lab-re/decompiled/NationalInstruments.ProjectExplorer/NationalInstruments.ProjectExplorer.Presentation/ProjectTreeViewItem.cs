using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Core.ValueConverters;
using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ProjectExplorer.Presentation;

public class ProjectTreeViewItem : TreeViewItem
{
	private ProjectItemControl _itemControl;

	public ProjectItemControl ItemControl
	{
		get
		{
			if (_itemControl == null)
			{
				_itemControl = FindElement((DependencyObject)(object)this, "ControlRoot") as ProjectItemControl;
			}
			return _itemControl;
		}
	}

	public static FrameworkElement FindElement(DependencyObject parent, string name)
	{
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(parent, i);
			if (child != null)
			{
				FrameworkElement val = (FrameworkElement)(object)((child is FrameworkElement) ? child : null);
				if (val != null && val.Name.Equals(name))
				{
					return val;
				}
				FrameworkElement val2 = FindElement(child, name);
				if (val2 != null)
				{
					return val2;
				}
			}
		}
		return null;
	}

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

	public void Init()
	{
		SetBindings();
		AddHandlers();
	}

	private void SetBindings()
	{
		BindIsSelected();
		BindIsExpanded();
		BindVisibility();
	}

	private void AddHandlers()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		Expanded += OnExpanded;
		Collapsed += OnCollapsed;
		Selected += OnSelected;
	}

	private void BindIsSelected()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		Binding val = new Binding("IsSelected");
		val.Mode = (BindingMode)3;
		((FrameworkElement)this).SetBinding(TreeViewItem.IsSelectedProperty, val);
	}

	private void BindIsExpanded()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		Binding val = new Binding("Expanded");
		val.Mode = (BindingMode)3;
		((FrameworkElement)this).SetBinding(TreeViewItem.IsExpandedProperty, val);
	}

	private void BindVisibility()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		Binding val = new Binding("Hidden");
		val.Mode = (BindingMode)1;
		val.Converter = (IValueConverter)(object)new InvertedBooleanToVisibilityConverter();
		((FrameworkElement)this).SetBinding(UIElement.VisibilityProperty, val);
	}

	private static void OnExpanded(object sender, RoutedEventArgs e)
	{
		ProjectTreeViewItem projectTreeViewItem = sender as ProjectTreeViewItem;
		ProjectExplorerItem projectExplorerItem = ((FrameworkElement)projectTreeViewItem).DataContext as ProjectExplorerItem;
		if (projectExplorerItem.CanHaveChildren)
		{
			projectExplorerItem.OnExpanded(isExpanded: true);
		}
	}

	private static void OnCollapsed(object sender, RoutedEventArgs e)
	{
		ProjectTreeViewItem projectTreeViewItem = sender as ProjectTreeViewItem;
		ProjectExplorerItem projectExplorerItem = ((FrameworkElement)projectTreeViewItem).DataContext as ProjectExplorerItem;
		if (projectExplorerItem.CanHaveChildren)
		{
			projectExplorerItem.OnExpanded(isExpanded: false);
		}
	}

	private void OnSelected(object sender, RoutedEventArgs e)
	{
		DocumentEditSite.GetEditSite((DependencyObject)(object)this)?.RefreshToolWindowRibbonContextGroup();
	}
}
