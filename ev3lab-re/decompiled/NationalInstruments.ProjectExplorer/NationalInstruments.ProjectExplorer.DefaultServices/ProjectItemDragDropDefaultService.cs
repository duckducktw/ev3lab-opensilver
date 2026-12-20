using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.ProjectExplorer.ProjectFolder;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.ProjectExplorer.DefaultServices;

[BindsToKeywords("ProjectItemDragDropDefaultService")]
[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectDragDropSupport")]
public class ProjectItemDragDropDefaultService : ProjectService, IProjectDragDropSupport
{
	private ProjectExplorerItem _associatedItem;

	public ProjectExplorerItem AssociatedProjectExplorerItem
	{
		get
		{
			if (_associatedItem == null)
			{
				ProjectManager projectManager = AssociatedItem.Project.GetProjectManager();
				_associatedItem = projectManager.FindProjectItem(AssociatedItem);
			}
			return _associatedItem;
		}
	}

	public virtual bool CanDrag()
	{
		return true;
	}

	public virtual void OnDrag(NationalInstruments.Core.Platform.Restricted.IDataObject dragData)
	{
	}

	public virtual bool CanDrop(NationalInstruments.Core.Platform.Restricted.IDataObject dropItemData)
	{
		ProjectExplorerItem dragDropData = ProjectExplorerItem.GetDragDropData(dropItemData);
		if (dragDropData != null)
		{
			ProjectExplorerItem projectExplorerItem = null;
			if (AssociatedProjectExplorerItem.CanHaveChildren)
			{
				projectExplorerItem = AssociatedProjectExplorerItem;
			}
			if (projectExplorerItem != null)
			{
				if (!object.ReferenceEquals(dragDropData, projectExplorerItem) && !projectExplorerItem.IsDescendantOf(dragDropData))
				{
					if (dragDropData.Parent is ProjectFolderItem && ((ProjectFolderItem)dragDropData.Parent).ContainerType == ProjectFolderContainerType.TypeFilteredFolder)
					{
						return false;
					}
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public virtual void OnDrop(NationalInstruments.Core.Platform.Restricted.IDataObject dropItemData)
	{
		ProjectExplorerItem dragDropData = ProjectExplorerItem.GetDragDropData(dropItemData);
		if (dragDropData == null)
		{
			return;
		}
		ProjectExplorerItem projectExplorerItem = null;
		if (AssociatedProjectExplorerItem.CanHaveChildren)
		{
			projectExplorerItem = AssociatedProjectExplorerItem;
		}
		if (projectExplorerItem == null)
		{
			return;
		}
		bool flag = true;
		int dropInsertionIndexData = ProjectExplorerItem.GetDropInsertionIndexData(dropItemData);
		if (dragDropData.IsChildOf(projectExplorerItem))
		{
			int num = projectExplorerItem.IndexOfItem(dragDropData);
			if (num == dropInsertionIndexData)
			{
				flag = false;
			}
		}
		if (flag)
		{
			IActiveTransaction activeTransaction = dragDropData.TransactionManager.BeginTransaction("Moving project item", TransactionPurpose.User);
			projectExplorerItem.InsertItem(dropInsertionIndexData, dragDropData, expand: true);
			activeTransaction.Commit();
			if (!dragDropData.IsSelected)
			{
				dragDropData.IsSelected = true;
			}
		}
	}
}
