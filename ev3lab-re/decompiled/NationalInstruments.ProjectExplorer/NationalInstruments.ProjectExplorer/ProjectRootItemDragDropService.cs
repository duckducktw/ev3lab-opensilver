using NationalInstruments.ProjectExplorer.DefaultServices;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.ProjectExplorer;

[BindsToModelDefinitionType("NationalInstruments.ProjectExplorer.Modeling.ProjectDataManager")]
[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectDragDropSupport")]
public class ProjectRootItemDragDropService : ProjectItemDragDropDefaultService
{
	public override bool CanDrag()
	{
		return false;
	}
}
