using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model;

public static class ProjectPropertiesModelExtensions
{
	public static ProjectPropertiesModel ProjectPropertiesModel(this Project project)
	{
		ProjectSettings projectSettings = project.Children.OfType<ProjectSettings>().SingleOrDefault();
		if (projectSettings != null)
		{
			return (ProjectPropertiesModel)projectSettings.Children.Where((Element t) => t is ProjectPropertiesModel).FirstOrDefault();
		}
		return null;
	}

	public static void EnsureProjectPropertiesModelExists(this Project project, ICompositionHost host)
	{
		if (project.ProjectPropertiesModel() == null)
		{
			ProjectPropertiesModel item = host.CreateInstance<ProjectPropertiesModel>();
			ProjectSettings projectSettings = project.Children.OfType<ProjectSettings>().Single();
			projectSettings.Children.Add(item);
		}
	}
}
