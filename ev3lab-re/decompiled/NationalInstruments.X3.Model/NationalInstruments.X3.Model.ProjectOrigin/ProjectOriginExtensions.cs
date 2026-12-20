using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model.ProjectOrigin;

public static class ProjectOriginExtensions
{
	public static ProjectOriginModel ProjectOriginModel(this Project project)
	{
		ProjectSettings projectSettings = project.Children.OfType<ProjectSettings>().SingleOrDefault();
		if (projectSettings != null)
		{
			return (ProjectOriginModel)projectSettings.Children.Where((Element t) => t is ProjectOriginModel).FirstOrDefault();
		}
		return null;
	}

	public static void EnsureProjectOriginModelExists(this Project project, ICompositionHost host)
	{
		if (project.ProjectOriginModel() == null)
		{
			ProjectOriginModel item = host.CreateInstance<ProjectOriginModel>();
			ProjectSettings projectSettings = project.Children.OfType<ProjectSettings>().Single();
			projectSettings.Children.Add(item);
		}
	}
}
