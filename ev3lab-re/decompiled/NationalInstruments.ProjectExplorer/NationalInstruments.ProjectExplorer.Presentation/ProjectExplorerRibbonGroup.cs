using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls.Primitives;
using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.ProjectExplorer.Presentation;

public partial class ProjectExplorerRibbonGroup : RibbonGroup
{
	private ProjectManager _projectManager;

	private ProjectExplorerItem _currentItem;









	public bool ShowFolderContent { get; set; }

	public ProjectExplorerRibbonGroup(ProjectManager projectManager, ProjectExplorerItem currentItem)
	{
		InitializeComponent();
		_projectManager = projectManager;
		_currentItem = currentItem;
		_NewFolderButton.Command = ProjectExplorerCommands.NewFolderCommand;
		_RenameItemButton.Command = ProjectExplorerCommands.RenameItemCommand;
		_AddExistingItemButton.Command = ProjectExplorerCommands.AddExistingItemCommand;
		ShowFolderContent = !_projectManager.DisableFolderSupport && currentItem != null && currentItem.CanHaveChildren;
		UpdateSortTypeComboBox();
		((FrameworkElement)this).DataContext = this;
	}

	private void UpdateSortTypeComboBox()
	{
		if (_currentItem != null && ShowFolderContent)
		{
			switch (_currentItem.SortType)
			{
			case ContainerSortType.ByName:
				((Selector)_SortType).SelectedItem = _SortType_Name;
				break;
			case ContainerSortType.Custom:
				((Selector)_SortType).SelectedItem = _SortType_Custom;
				break;
			case ContainerSortType.SameAsParent:
				((Selector)_SortType).SelectedItem = _SortType_Parent;
				break;
			}
			((UIElement)_SortType_Parent).Visibility = (_currentItem is ProjectRootItem ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	internal void OnSortTypeChanged(object sender, RoutedEventArgs e)
	{
		RibbonComboBoxItem ribbonComboBoxItem = ((Selector)_SortType).SelectedItem as RibbonComboBoxItem;
		switch (((FrameworkElement)ribbonComboBoxItem).Name)
		{
		case "_SortType_Name":
			_currentItem.UpdateSortType(ContainerSortType.ByName);
			break;
		case "_SortType_Custom":
			_currentItem.UpdateSortType(ContainerSortType.Custom);
			break;
		case "_SortType_Parent":
			_currentItem.UpdateSortType(ContainerSortType.SameAsParent);
			break;
		}
	}

}
