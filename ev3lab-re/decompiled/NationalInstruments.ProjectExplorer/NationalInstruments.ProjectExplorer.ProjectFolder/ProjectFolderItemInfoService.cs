using System.Windows.Media;
using NationalInstruments.ProjectExplorer.DefaultServices;
using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.ProjectExplorer.ProjectFolder;

[BindsToModelDefinitionType("NationalInstruments.ProjectExplorer.ProjectFolder.ProjectFolderData")]
[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectItemInfo")]
public class ProjectFolderItemInfoService : ProjectItemInfoDefaultService
{
	private bool _isExpanded;

	public override ImageSource Icon
	{
		get
		{
			if (ProjectFolderItemHelpers.GetFolderTypeFromProjectItem(AssociatedItem) == ProjectFolderContainerType.Folder)
			{
				if (_isExpanded)
				{
					return (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(ProjectFolderItemInfoService), "Images/FolderOpen.png");
				}
				return (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(ProjectFolderItemInfoService), "Images/Folder.png");
			}
			if (ProjectFolderItemHelpers.GetFolderTypeFromProjectItem(AssociatedItem) == ProjectFolderContainerType.TypeFilteredFolder)
			{
				if (_isExpanded)
				{
					return (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(ProjectFolderItemInfoService), "Images/TypeFilteredFolderOpen.png");
				}
				return (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(ProjectFolderItemInfoService), "Images/TypeFilteredFolder.png");
			}
			return null;
		}
	}

	public override bool CanHaveChildren => true;

	public override bool CanAddChildren
	{
		get
		{
			if (ProjectFolderItemHelpers.GetFolderTypeFromProjectItem(AssociatedItem) == ProjectFolderContainerType.Folder)
			{
				return true;
			}
			return false;
		}
	}

	public override void OnRename(string name)
	{
		QualifiedName name2 = new QualifiedName(name);
		IActiveTransaction activeTransaction = AssociatedItem.TransactionManager.BeginTransaction("Rename folder", TransactionPurpose.User);
		AssociatedItem.Name = name2;
		activeTransaction.Commit();
	}

	public override void OnExpanded(bool isExpanded)
	{
		_isExpanded = isExpanded;
		AssociatedItem.Project.GetProjectManager()?.FindProjectItem(AssociatedItem)?.OnPropertyChanged("Icon");
	}
}
