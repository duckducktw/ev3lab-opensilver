using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.ProjectExplorer.Modeling;

public class ProjectRootItem : ProjectExplorerItem
{
	internal override ITransactionManager TransactionManagerForDirty => Envoy.TransactionManager;

	internal ProjectRootItem(ProjectRootDataItem rootItem, ProjectManager projectManager)
		: base(rootItem, projectManager)
	{
	}
}
