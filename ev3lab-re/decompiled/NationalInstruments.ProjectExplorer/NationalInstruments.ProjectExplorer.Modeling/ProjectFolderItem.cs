using NationalInstruments.ProjectExplorer.ProjectFolder;

namespace NationalInstruments.ProjectExplorer.Modeling;

public class ProjectFolderItem : ProjectExplorerItem
{
	public ProjectFolderContainerType ContainerType => ((ProjectFolderData)Envoy.Definition).FolderType;

	public override string SortName => "_folder:" + DataItem.QualifiedName;

	internal ProjectFolderItem(ProjectFolderDataItem folderDataItem, ProjectManager projectManager)
		: base(folderDataItem, projectManager)
	{
	}
}
