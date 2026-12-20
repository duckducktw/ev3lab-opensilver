using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.ProjectExplorer.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ProjectFolderDataItem : ProjectDataItem
{
	internal ProjectFolderDataItem(QualifiedName itemName, ProjectDataManager dataManager, ProjectDataItem parent)
		: base(itemName, dataManager, parent)
	{
		SortType = ContainerSortType.SameAsParent;
	}
}
