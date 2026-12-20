using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.X3.App;

[ExportProjectServiceFactory("NationalInstruments.SourceModel.Envoys.ILoaderDefinitionService")]
[BindsToModelDefinitionType("NationalInstruments.X3.App.X3FolderLoaderDefinition")]
public class X3FolderLoaderDefinitionServiceInitialization : ProjectServiceInitialization<X3FolderLoaderDefinitionService>
{
}
