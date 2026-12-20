using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Core.Restricted;
using NationalInstruments.ProjectExplorer.ProjectFolder;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.ProjectExplorer.Modeling;

public class ProjectManager
{
	public bool DisableFolderSupport { get; set; }

	public bool DisableCutCopyPasteSupport { get; set; }

	internal Dictionary<ProjectDataItem, ProjectExplorerItem> DataItemMap { get; set; }

	internal List<ProjectExplorerItem> ProjectItemCutStateList { get; set; }

	public ProjectExplorerItem Root => Roots.FirstOrDefault();

	public ObservableCollection<ProjectExplorerItem> Roots { get; private set; }

	internal Project AssociatedProject => ProjectDataManager.AssociatedProject;

	internal ProjectDataManager ProjectDataManager { get; set; }

	private void OnProjectNameChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "StoragePath")
		{
			Root.OnPropertyChanged("FullPath");
			Root.OnPropertyChanged("DisplayName");
		}
	}

	internal ProjectManager(ProjectDataManager dataManager)
	{
		ProjectDataManager = dataManager;
		Roots = new ObservableCollection<ProjectExplorerItem>();
		DataItemMap = new Dictionary<ProjectDataItem, ProjectExplorerItem>();
		ProjectItemCutStateList = new List<ProjectExplorerItem>();
		if (AssociatedProject != null)
		{
			AssociatedProject.PropertyChanged += OnProjectNameChanged;
		}
		PopulateHierarchy(dataManager);
		if (AssociatedProject == null)
		{
			return;
		}
		IEnumerable<Lazy<IProjectExplorerInitialization>> exports = AssociatedProject.Host.CompositionContainer.GetExports<IProjectExplorerInitialization>();
		foreach (Lazy<IProjectExplorerInitialization> item in exports)
		{
			item.Value.OnProjectExplorerCreated(this);
		}
	}

	private void PopulateHierarchy(ProjectDataManager dataManager)
	{
		foreach (ProjectDataItem item in dataManager.Root.GetSelfAndDescendantsBreadthFirst(null).OfType<ProjectDataItem>())
		{
			CreateProjectItem(item);
		}
	}

	public ProjectExplorerItem FindProjectItem(Envoy projectItem)
	{
		return FindProjectItem(projectItem.Name);
	}

	public ProjectExplorerItem FindProjectItem(QualifiedName name)
	{
		if (ProjectDataManager.DataItemMap.ContainsKey(name))
		{
			return DataItemMap[ProjectDataManager.DataItemMap[name]];
		}
		return null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	internal ProjectExplorerItem CreateProjectItem(ProjectDataItem dataItem)
	{
		ProjectExplorerItem projectExplorerItem = null;
		if (dataItem is ProjectFolderDataItem)
		{
			return new ProjectFolderItem(dataItem as ProjectFolderDataItem, this);
		}
		if (dataItem is ProjectRootDataItem)
		{
			return new ProjectRootItem(dataItem as ProjectRootDataItem, this);
		}
		return new ProjectExplorerItem(dataItem, this);
	}

	internal ProjectExplorerItem CreateProjectItem(Envoy projectItem, ProjectExplorerItem parent)
	{
		ProjectDataItem parent2 = parent?.DataItem;
		ProjectDataItem dataItem = ProjectDataManager.CreateDataItem(projectItem, parent2);
		return CreateProjectItem(dataItem);
	}

	public ProjectExplorerItem CreateNewFolder(ProjectExplorerItem parent)
	{
		return CreateNewFolder(parent, "New Folder");
	}

	public ProjectExplorerItem CreateNewFolder(ProjectExplorerItem parent, string folderName)
	{
		return CreateNewFolderInternal(parent, folderName, ProjectFolderContainerType.Folder);
	}

	internal ProjectExplorerItem CreateNewFolderInternal(ProjectExplorerItem parent, string folderName, ProjectFolderContainerType folderType)
	{
		IActiveTransaction activeTransaction = null;
		if (AssociatedProject.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction)
		{
			activeTransaction = AssociatedProject.TransactionManager.BeginTransaction("Create new folder", TransactionPurpose.User);
		}
		QualifiedName name = ((!string.IsNullOrEmpty(folderName)) ? new QualifiedName(folderName) : new QualifiedName("New Folder"));
		ProjectExplorerItem projectExplorerItem = null;
		Envoy envoy = AssociatedProject.AddNewEmbeddedProjectReference("NationalInstruments.ProjectExplorer.ProjectFolder.ProjectFolderData", name);
		activeTransaction?.Commit();
		if (envoy != null)
		{
			(envoy.Definition as ProjectFolderData).Init(folderType);
			if (activeTransaction == null)
			{
				ProjectFolderDataItem folderDataItem = ProjectDataManager.CreateDataItem(envoy, parent.DataItem) as ProjectFolderDataItem;
				projectExplorerItem = new ProjectFolderItem(folderDataItem, this);
			}
			else
			{
				projectExplorerItem = FindProjectItem(envoy);
			}
			if (parent != null && !projectExplorerItem.IsChildOf(parent))
			{
				activeTransaction = projectExplorerItem.TransactionManager.BeginTransaction("Move new folder", TransactionPurpose.User);
				parent.Move(projectExplorerItem, expand: true);
				activeTransaction.Commit();
			}
		}
		return projectExplorerItem;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public ProjectExplorerItem CreateTypeFilteredFolder(string folderName, List<string> extensions)
	{
		ProjectExplorerItem projectExplorerItem = CreateNewFolderInternal(Root, folderName, ProjectFolderContainerType.TypeFilteredFolder);
		foreach (string extension in extensions)
		{
			if (!ProjectDataManager.RegisteredExtensionsMap.ContainsKey(extension))
			{
				ProjectDataManager.RegisteredExtensionsMap.Add(extension, projectExplorerItem.DataItem);
			}
		}
		return projectExplorerItem;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public ProjectExplorerItem GetItemFromClipboard()
	{
		if (PlatformClipboard.ContainsText())
		{
			string text = PlatformClipboard.GetText();
			if (text.StartsWith(ProjectExplorerItem.ClipboardTextPrefix, StringComparison.Ordinal))
			{
				string identifier = text.Substring(ProjectExplorerItem.ClipboardTextPrefix.Length);
				return FindProjectItem(new QualifiedName(identifier));
			}
		}
		return null;
	}

	public void ClearCutStateList()
	{
		while (ProjectItemCutStateList.Count > 0)
		{
			ProjectExplorerItem projectExplorerItem = ProjectItemCutStateList[0];
			projectExplorerItem.IsInCutState = false;
		}
	}
}
