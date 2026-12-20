using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.ProjectExplorer.ProjectFolder;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ProjectExplorer.Presentation;

public partial class ProjectExplorerWindowControl : UserControl, IProvideToolWindowRibbonContent
{
	private bool _didInit;

	private bool _updateView = true;



	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void CanCreateNewFolder(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		if (TreeControl.SelectedItem != null && (TreeControl.SelectedItem.Parent == null || (TreeControl.SelectedItem.CanHaveChildren && TreeControl.SelectedItem.CanAddChildren)))
		{
			e.CanExecute = true;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void OnCreateNewFolder(object sender, ExecutedRoutedEventArgs e)
	{
		TreeControl.SelectedItem.ProjectManager.CreateNewFolder(TreeControl.SelectedItem);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void CanRenameItem(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		if (TreeControl.SelectedItem != null)
		{
			e.CanExecute = TreeControl.SelectedItem.CanRename();
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void OnRenameItem(object sender, ExecutedRoutedEventArgs e)
	{
		ProjectTreeViewItem treeViewItemFromProjectItem = GetTreeViewItemFromProjectItem(TreeControl.SelectedItem);
		treeViewItemFromProjectItem.ItemControl.StartRename();
	}

	private void CanAddExistingItem(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		if (TreeControl.SelectedItem != null && (TreeControl.SelectedItem.Parent == null || (TreeControl.SelectedItem.CanHaveChildren && TreeControl.SelectedItem.CanAddChildren)))
		{
			e.CanExecute = true;
		}
	}

	private void OnAddExistingItem(object sender, ExecutedRoutedEventArgs e)
	{
		IDocumentManager documentManager = ((DependencyObject)(object)this).GetDocumentManager();
		IStorageManager storageManager = documentManager.ActiveProject.StorageManager;
		PromptForStorageNameOptions promptForStorageNameOptions = new PromptForStorageNameOptions(null);
		promptForStorageNameOptions.OpenStream = true;
		promptForStorageNameOptions.ForProject = false;
		promptForStorageNameOptions.Title = "Add Existing File...";
		promptForStorageNameOptions.PromptForOpen = true;
		promptForStorageNameOptions.MultiSelect = false;
		promptForStorageNameOptions.AllowImport = true;
		promptForStorageNameOptions.TargetStorageManager = storageManager;
		PromptForStorageNameOptions options = promptForStorageNameOptions;
		storageManager.PromptForStorageName(options, null, OnAddComplete);
	}

	private void OnAddComplete(IEnumerable<FileStreamInfo> files, Exception errorInfo)
	{
		if (errorInfo == null && files.Count() != 0)
		{
			IDocumentManager documentManager = ((DependencyObject)(object)this).GetDocumentManager();
			Project activeProject = documentManager.ActiveProject;
			IActiveTransaction activeTransaction = activeProject.TransactionManager.BeginTransaction("Add Existing Item", TransactionPurpose.User);
			DefinitionReference projectItem = activeProject.AddFile(files.First());
			ProjectManager projectManager = ((FrameworkElement)this).DataContext as ProjectManager;
			ProjectExplorerItem selectedItem = TreeControl.SelectedItem;
			if (selectedItem != null)
			{
				projectManager.CreateProjectItem(projectItem, selectedItem);
				selectedItem.Expanded = true;
			}
			else
			{
				selectedItem.ProjectManager.CreateProjectItem(projectItem, projectManager.Root);
				projectManager.Root.Expanded = true;
			}
			activeTransaction.Commit();
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void CanRemove(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		if (TreeControl.SelectedItem != null)
		{
			bool flag = false;
			if (TreeControl.SelectedItem is ProjectFolderItem projectFolderItem)
			{
				flag = projectFolderItem.ContainerType == ProjectFolderContainerType.TypeFilteredFolder;
			}
			if (TreeControl.SelectedItem.Parent != null && TreeControl.SelectedItem.Envoy != null && !flag)
			{
				e.CanExecute = true;
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void OnRemove(object sender, ExecutedRoutedEventArgs e)
	{
		if (TreeControl.SelectedItem != null && TreeControl.SelectedItem.Envoy != null)
		{
			TreeControl.SelectedItem.Remove();
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void CanDelete(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		if (TreeControl.SelectedItem != null && TreeControl.SelectedItem.Envoy is SourceFileReference { ReferencedFileLoaded: not false } sourceFileReference)
		{
			Document document = TreeControl.SelectedItem.ProjectManager.ProjectDataManager.DocumentManager.ActiveProject.GetDocument(sourceFileReference.ReferencedFile);
			if (document != null)
			{
				e.CanExecute = true;
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void OnDelete(object sender, ExecutedRoutedEventArgs e)
	{
		if (TreeControl.SelectedItem != null && TreeControl.SelectedItem.Envoy != null)
		{
			bool prompt = true;
			if (e.Parameter is bool)
			{
				prompt = (bool)e.Parameter;
			}
			TreeControl.SelectedItem.Delete(prompt);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void CanEdit(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		if (TreeControl.SelectedItem != null && TreeControl.SelectedItem.Parent != null && !(TreeControl.SelectedItem is ProjectFolderItem) && TreeControl.SelectedItem.Envoy != null)
		{
			e.CanExecute = true;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void OnEdit(object sender, ExecutedRoutedEventArgs e)
	{
		if (TreeControl.SelectedItem != null && TreeControl.SelectedItem.Envoy != null)
		{
			TreeControl.SelectedItem.EditDocument();
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void CanCopy(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		if (TreeControl.SelectedItem != null)
		{
			e.CanExecute = TreeControl.SelectedItem.CanCopy();
		}
		e.Handled = true;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public void OnCopy(object sender, ExecutedRoutedEventArgs e)
	{
		if (TreeControl.SelectedItem != null)
		{
			TreeControl.SelectedItem.OnCopy();
		}
		e.Handled = true;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void CanCut(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		if (TreeControl.SelectedItem != null)
		{
			e.CanExecute = TreeControl.SelectedItem.CanCut();
		}
		e.Handled = true;
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void OnCut(object sender, ExecutedRoutedEventArgs e)
	{
		if (TreeControl.SelectedItem != null)
		{
			TreeControl.SelectedItem.OnCut();
		}
		e.Handled = true;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void CanPaste(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = false;
		if (TreeControl.SelectedItem != null)
		{
			e.CanExecute = TreeControl.SelectedItem.CanPaste();
		}
		e.Handled = true;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public void OnPaste(object sender, ExecutedRoutedEventArgs e)
	{
		if (TreeControl.SelectedItem != null)
		{
			TreeControl.SelectedItem.OnPaste();
		}
		e.Handled = true;
	}

	private void ProjectExplorerWindowLoaded(object sender, RoutedEventArgs e)
	{
		if (!_didInit)
		{
			_didInit = true;
			IDocumentManager documentManager = ((DependencyObject)(object)this).GetDocumentManager();
			documentManager.PropertyChanged += OnProjectPropertyChanged;
		}
		if (_updateView)
		{
			_updateView = false;
			IDocumentManager documentManager2 = ((DependencyObject)(object)this).GetDocumentManager();
			Envoy envoy = documentManager2.ActiveProject.FindProjectDataManagerProjectItem();
			ProjectDataManager projectDataManager = null;
			if (envoy != null)
			{
				projectDataManager = envoy.Definition as ProjectDataManager;
			}
			else
			{
				IActiveTransaction activeTransaction = documentManager2.ActiveProject.TransactionManager.BeginTransaction("Create a new project data manager", TransactionPurpose.User);
				projectDataManager = ProjectExplorerInitialization.CreateProjectDataManager(documentManager2.ActiveProject);
				activeTransaction.Commit();
			}
			if (projectDataManager != null)
			{
				UpdateViewModel(projectDataManager);
			}
		}
	}

	internal void UpdateViewModel(ProjectDataManager dataManager)
	{
		((FrameworkElement)this).DataContext = dataManager.ProjectManager;
		dataManager.ProjectManager.Root.Expanded = true;
	}

	private void OnProjectPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ActiveProject")
		{
			_updateView = true;
			ProjectExplorerWindowLoaded(sender, null);
		}
	}

	internal ProjectTreeViewItem GetTreeViewItemFromProjectItem(ProjectExplorerItem projectItem)
	{
		if (projectItem != null)
		{
			List<ProjectExplorerItem> list = new List<ProjectExplorerItem>();
			while (projectItem != null)
			{
				list.Insert(0, projectItem);
				projectItem = projectItem.Parent;
			}
			TreeViewItem treeViewItem = (TreeViewItem)(object)((ItemsControl)TreeControl.TreeView).ItemContainerGenerator.ContainerFromItem((object)list.First());
			list.RemoveAt(0);
			foreach (ProjectExplorerItem item in list)
			{
				treeViewItem = (TreeViewItem)(object)((ItemsControl)treeViewItem).ItemContainerGenerator.ContainerFromItem((object)item);
			}
			return treeViewItem as ProjectTreeViewItem;
		}
		return null;
	}

	private void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ProjectExplorerItem selectedItem = TreeControl.SelectedItem;
		if (selectedItem != null)
		{
			selectedItem.IsSelected = false;
			e.Handled = true;
		}
	}

	private IEnumerable<Control> CreateRibbonContent(Envoy item)
	{
		IDocumentManager exportedValue = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.GetExportedValue<IDocumentManager>();
		List<Control> list = new List<Control>();
		list.Add((Control)(object)new ProjectExplorerRibbonGroup(exportedValue.ActiveProject.GetProjectManager(), item.GetProjectItem()));
		list.Add((Control)(object)new ProjectExplorerFileRibbonGroup(DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host));
		if (item is SourceFileReference sourceFileReference)
		{
			Document document = null;
			if (sourceFileReference.ReferencedFileLoaded)
			{
				document = exportedValue.ActiveProject.GetDocument(sourceFileReference.ReferencedFile);
			}
			if (document != null)
			{
				IEnumerable<Control> enumerable = document.CreateProjectRibbonContent();
				if (enumerable != null)
				{
					foreach (Control item2 in enumerable)
					{
						list.Add(item2);
					}
				}
			}
		}
		return list;
	}

	public IEnumerable<Control> CreateRibbonContent()
	{
		if (TreeControl.SelectedItem != null)
		{
			return CreateRibbonContent(TreeControl.SelectedItem.Envoy);
		}
		return new List<Control>();
	}

	public ProjectExplorerWindowControl()
	{
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected Obj, but got Unknown
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ProjectExplorerCommands.NewFolderCommand, OnCreateNewFolder, CanCreateNewFolder));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ProjectExplorerCommands.RenameItemCommand, OnRenameItem, CanRenameItem));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ProjectExplorerCommands.AddExistingItemCommand, OnAddExistingItem, CanAddExistingItem));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ProjectExplorerCommands.RemoveCommand, OnRemove, CanRemove));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ProjectExplorerCommands.DeleteCommand, OnDelete, CanDelete));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ProjectExplorerCommands.EditCommand, OnEdit, CanEdit));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ProjectExplorerCommands.Copy, OnCopy, CanCopy));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ProjectExplorerCommands.Cut, OnCut, CanCut));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ProjectExplorerCommands.Paste, OnPaste, CanPaste));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(ProjectExplorerCommands.Copy, new KeyGesture(Key.C, ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(ProjectExplorerCommands.Copy, new KeyGesture(Key.Insert, ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(ProjectExplorerCommands.Cut, new KeyGesture(Key.X, ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(ProjectExplorerCommands.Cut, new KeyGesture(Key.Delete, ModifierKeys.Shift)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(ProjectExplorerCommands.Paste, new KeyGesture(Key.V, ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(ProjectExplorerCommands.Paste, new KeyGesture(Key.Insert, ModifierKeys.Shift)));
		// OpenSilver port: Silverlight (Key)57 is Key.F2 ((Key)57 in OpenSilver is Key.D9 which throws NotSupportedException with None)
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(ProjectExplorerCommands.RenameItemCommand, new KeyGesture(Key.F2)));
		InitializeComponent();
		((FrameworkElement)this).Loaded += ProjectExplorerWindowLoaded;
	}

}
