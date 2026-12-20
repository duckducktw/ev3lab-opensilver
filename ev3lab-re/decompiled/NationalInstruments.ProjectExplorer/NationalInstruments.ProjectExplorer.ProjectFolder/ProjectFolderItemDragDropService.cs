using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.ProjectExplorer.DefaultServices;
using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.ProjectExplorer.ProjectFolder;

[BindsToModelDefinitionType("NationalInstruments.ProjectExplorer.ProjectFolder.ProjectFolderData")]
[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectDragDropSupport")]
public class ProjectFolderItemDragDropService : ProjectItemDragDropDefaultService
{
	public override bool CanDrop(NationalInstruments.Core.Platform.Restricted.IDataObject dropItemData)
	{
		if (ProjectFolderItemHelpers.GetFolderTypeFromProjectItem(AssociatedItem) == ProjectFolderContainerType.TypeFilteredFolder)
		{
			ProjectExplorerItem dragDropData = ProjectExplorerItem.GetDragDropData(dropItemData);
			if (dragDropData != null && dragDropData.IsChildOf(AssociatedProjectExplorerItem))
			{
				return true;
			}
			return false;
		}
		return base.CanDrop(dropItemData);
	}
}
