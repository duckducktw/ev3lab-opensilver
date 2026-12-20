using NationalInstruments.ProjectExplorer.DefaultServices;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectDragDropSupport")]
[BindsToModelDefinitionType("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
public class VIProjectItemDragDropService : ProjectItemDragDropDefaultService
{
}
