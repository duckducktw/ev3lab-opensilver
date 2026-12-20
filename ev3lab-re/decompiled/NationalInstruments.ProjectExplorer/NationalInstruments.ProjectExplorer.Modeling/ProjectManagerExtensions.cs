using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.ProjectExplorer.Modeling;

public static class ProjectManagerExtensions
{
	public static ProjectManager GetProjectManager(this Project project)
	{
		if (project != null)
		{
			ProjectDataManager projectDataManager = project.GetProjectDataManager();
			if (projectDataManager != null)
			{
				return projectDataManager.ProjectManager;
			}
		}
		return null;
	}

	public static ProjectExplorerItem GetProjectItem(this Envoy projectItem)
	{
		ProjectManager projectManager = projectItem.Project.GetProjectManager();
		return projectManager.FindProjectItem(projectItem);
	}
}
