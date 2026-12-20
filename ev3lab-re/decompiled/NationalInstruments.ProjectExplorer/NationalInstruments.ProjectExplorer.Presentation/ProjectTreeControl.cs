using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ProjectExplorer.Modeling;

namespace NationalInstruments.ProjectExplorer.Presentation;

[TemplatePart(Name = "PART_ProjectExplorerTree", Type = typeof(TreeView))]
public class ProjectTreeControl : Control
{
	public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(ObservableCollection<ProjectExplorerItem>), typeof(ProjectTreeControl), (PropertyMetadata)null);

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public ObservableCollection<ProjectExplorerItem> ItemsSource
	{
		get
		{
			return (ObservableCollection<ProjectExplorerItem>)((DependencyObject)this).GetValue(ItemsSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemsSourceProperty, (object)value);
		}
	}

	public TreeView TreeView { get; internal set; }

	public ProjectExplorerItem SelectedItem
	{
		get
		{
			if (TreeView != null)
			{
				return TreeView.SelectedItem as ProjectExplorerItem;
			}
			return null;
		}
	}

	public ProjectTreeControl()
	{
		base.DefaultStyleKey = typeof(ProjectTreeControl);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		TreeView = base.GetTemplateChild("PART_ProjectExplorerTree") as TreeView;
	}
}
