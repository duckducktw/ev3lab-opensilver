using System.Windows.Media;
using NationalInstruments.ProjectExplorer.DefaultServices;
using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.ProjectExplorer;

[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectItemInfo")]
[BindsToModelDefinitionType("NationalInstruments.ProjectExplorer.Modeling.ProjectDataManager")]
public class ProjectRootItemInfoService : ProjectItemInfoDefaultService
{
	public override ImageSource Icon => (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(ProjectManager), "Images/Explorer.png");

	public override bool CanHaveChildren => true;

	public override string DisplayName
	{
		get
		{
			if (string.IsNullOrEmpty(AssociatedItem.Project.StoragePath))
			{
				return Project.UntitledProjectName;
			}
			return AssociatedItem.Project.StorageManager.GetFileName(AssociatedItem.Project.StoragePath);
		}
	}

	public override string FullPath
	{
		get
		{
			if (string.IsNullOrEmpty(AssociatedItem.Project.StoragePath))
			{
				return DisplayName;
			}
			return AssociatedItem.Project.StoragePath;
		}
	}
}
