using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.ProjectExplorer.DefaultServices;

[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectCopyPasteSupport")]
[BindsToKeywords("ProjectItemCopyPasteDefaultService")]
public class ProjectItemCopyPasteDefaultService : ProjectService, IProjectCopyPasteSupport
{
	private ProjectExplorerItem _projectItem;

	public ProjectExplorerItem ProjectExplorerItem
	{
		get
		{
			if (_projectItem == null)
			{
				_projectItem = AssociatedItem.GetProjectItem();
			}
			return _projectItem;
		}
	}

	public virtual bool CanCopy()
	{
		return true;
	}

	public virtual void OnCopy()
	{
		ProjectExplorerItem.ProjectManager.ClearCutStateList();
		ProjectExplorerItem.SetClipboardText();
	}

	public virtual bool CanCut()
	{
		return true;
	}

	public virtual void OnCut()
	{
		ProjectExplorerItem.ProjectManager.ClearCutStateList();
		ProjectExplorerItem.IsInCutState = true;
		ProjectExplorerItem.SetClipboardText();
	}

	public virtual bool CanPaste()
	{
		if (ProjectExplorerItem.CanHaveChildren)
		{
			ProjectExplorerItem itemFromClipboard = ProjectExplorerItem.ProjectManager.GetItemFromClipboard();
			if (itemFromClipboard != null)
			{
				if (itemFromClipboard.IsInCutState && (object.ReferenceEquals(itemFromClipboard, ProjectExplorerItem) || itemFromClipboard.IsChildOf(ProjectExplorerItem) || ProjectExplorerItem.IsDescendantOf(itemFromClipboard)))
				{
					ProjectExplorerItem.ProjectManager.ClearCutStateList();
					return false;
				}
				return true;
			}
			ProjectExplorerItem.ProjectManager.ClearCutStateList();
			return false;
		}
		ProjectExplorerItem parent = ProjectExplorerItem.Parent;
		return parent.CanPaste();
	}

	public virtual void OnPaste()
	{
		if (ProjectExplorerItem.CanHaveChildren)
		{
			ProjectExplorerItem itemFromClipboard = ProjectExplorerItem.ProjectManager.GetItemFromClipboard();
			if (itemFromClipboard != null)
			{
				ProjectExplorerItem projectExplorerItem = ProjectExplorerItem;
				if (itemFromClipboard.IsInCutState)
				{
					IActiveTransaction activeTransaction = projectExplorerItem.TransactionManager.BeginTransaction("Paste items", TransactionPurpose.User);
					projectExplorerItem.Move(itemFromClipboard, expand: true);
					itemFromClipboard.IsInCutState = false;
					activeTransaction.Commit();
				}
				else
				{
					IActiveTransaction activeTransaction2 = AssociatedItem.Project.TransactionManager.BeginTransaction("Paste items", TransactionPurpose.User);
					projectExplorerItem.CopyItemHierarchy(itemFromClipboard);
					projectExplorerItem.Expanded = true;
					activeTransaction2.Commit();
				}
			}
		}
		else
		{
			ProjectExplorerItem parent = ProjectExplorerItem.Parent;
			parent.OnPaste();
		}
	}
}
