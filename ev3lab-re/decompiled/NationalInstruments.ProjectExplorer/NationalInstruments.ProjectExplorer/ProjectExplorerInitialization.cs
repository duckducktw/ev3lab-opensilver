using System.ComponentModel.Composition;
using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.ProjectExplorer;

[Export(typeof(IProjectInitialization))]
[Export(typeof(ProjectExplorerInitialization))]
public class ProjectExplorerInitialization : IProjectInitialization
{
	public void OnProjectCreated(Project project)
	{
		CreateProjectDataManager(project);
	}

	internal static ProjectDataManager CreateProjectDataManager(Project project)
	{
		ProjectDataManager projectDataManager = null;
		Envoy defaultTarget = project.DefaultTarget;
		if (defaultTarget != null)
		{
			EmbeddedProjectReference embeddedProjectReference = defaultTarget.AddNewEmbeddedProjectReference("NationalInstruments.ProjectExplorer.Modeling.ProjectDataManager", new QualifiedName("ProjectExplorer"));
			projectDataManager = embeddedProjectReference.Definition as ProjectDataManager;
			projectDataManager.Init(null);
		}
		return projectDataManager;
	}

	public void InitializeTarget(TargetEnvoy target)
	{
	}
}
