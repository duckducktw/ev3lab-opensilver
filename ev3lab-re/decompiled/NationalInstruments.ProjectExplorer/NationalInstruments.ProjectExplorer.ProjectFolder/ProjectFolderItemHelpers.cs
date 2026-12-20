using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.ProjectExplorer.ProjectFolder;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal static class ProjectFolderItemHelpers
{
	internal static ProjectFolderContainerType GetFolderTypeFromProjectItem(Envoy item)
	{
		ProjectFolderData projectFolderData = item.Definition as ProjectFolderData;
		return projectFolderData.FolderType;
	}
}
