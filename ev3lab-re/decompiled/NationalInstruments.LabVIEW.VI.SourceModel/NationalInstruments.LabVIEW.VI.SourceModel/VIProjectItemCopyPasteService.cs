using NationalInstruments.ProjectExplorer.DefaultServices;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[BindsToModelDefinitionType("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectCopyPasteSupport")]
public class VIProjectItemCopyPasteService : ProjectItemCopyPasteDefaultService
{
}
