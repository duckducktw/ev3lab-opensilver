using NationalInstruments.ProjectExplorer.DefaultServices;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectItemInfo")]
[BindsToModelDefinitionType("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
public class VIProjectItemInfoService : ProjectItemInfoDefaultService
{
}
