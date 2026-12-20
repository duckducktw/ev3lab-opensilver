using NationalInstruments.ProjectExplorer.DefaultServices;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.ProjectExplorer;

[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectCopyPasteSupport")]
[BindsToModelDefinitionType("NationalInstruments.ProjectExplorer.Modeling.ProjectDataManager")]
public class ProjectRootItemCopyPasteService : ProjectItemCopyPasteDefaultService
{
	public override bool CanCopy()
	{
		return false;
	}

	public override bool CanCut()
	{
		return false;
	}
}
