using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.ProjectExplorer.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ProjectRootDataItem : ProjectDataItem
{
	internal ProjectRootDataItem(QualifiedName itemName, ProjectDataManager dataManager)
		: base(itemName, dataManager, null)
	{
		ProjectDataManager.Children.Add(this);
	}
}
