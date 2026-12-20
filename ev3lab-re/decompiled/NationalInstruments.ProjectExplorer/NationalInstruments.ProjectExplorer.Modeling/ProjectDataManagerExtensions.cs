using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.ProjectExplorer.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal static class ProjectDataManagerExtensions
{
	internal static ProjectDataManager GetProjectDataManager(this Project project)
	{
		if (project != null)
		{
			Envoy envoy = (from x in project.DefaultTarget.Children.OfType<Envoy>()
				where x.DocumentTypeIdentifier == "NationalInstruments.ProjectExplorer.Modeling.ProjectDataManager"
				select x).FirstOrDefault();
			if (envoy != null)
			{
				return envoy.Definition as ProjectDataManager;
			}
		}
		return null;
	}

	internal static Envoy FindProjectDataManagerProjectItem(this Project project)
	{
		IEnumerable<Envoy> source = from x in project.DefaultTarget.Children.OfType<Envoy>()
			where x.DocumentTypeIdentifier == "NationalInstruments.ProjectExplorer.Modeling.ProjectDataManager"
			select x;
		Envoy result = null;
		if (source.Count() > 0)
		{
			result = source.First();
		}
		return result;
	}
}
