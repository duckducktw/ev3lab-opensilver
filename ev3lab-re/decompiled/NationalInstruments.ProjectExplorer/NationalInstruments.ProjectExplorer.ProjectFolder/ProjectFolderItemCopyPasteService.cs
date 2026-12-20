using NationalInstruments.ProjectExplorer.DefaultServices;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.ProjectExplorer.ProjectFolder;

[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectCopyPasteSupport")]
[BindsToModelDefinitionType("NationalInstruments.ProjectExplorer.ProjectFolder.ProjectFolderData")]
public class ProjectFolderItemCopyPasteService : ProjectItemCopyPasteDefaultService
{
	public override bool CanCopy()
	{
		if (ProjectFolderItemHelpers.GetFolderTypeFromProjectItem(AssociatedItem) == ProjectFolderContainerType.Folder)
		{
			return base.CanCopy();
		}
		return false;
	}

	public override bool CanCut()
	{
		if (ProjectFolderItemHelpers.GetFolderTypeFromProjectItem(AssociatedItem) == ProjectFolderContainerType.Folder)
		{
			return base.CanCut();
		}
		return false;
	}

	public override bool CanPaste()
	{
		if (ProjectFolderItemHelpers.GetFolderTypeFromProjectItem(AssociatedItem) == ProjectFolderContainerType.Folder)
		{
			return base.CanPaste();
		}
		return false;
	}
}
