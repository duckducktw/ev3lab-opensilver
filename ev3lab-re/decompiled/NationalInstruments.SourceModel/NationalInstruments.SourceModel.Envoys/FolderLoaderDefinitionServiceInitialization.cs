namespace NationalInstruments.SourceModel.Envoys;

[ExportProjectServiceFactory("NationalInstruments.SourceModel.Envoys.ILoaderDefinitionService")]
[BindsToModelDefinitionType("NationalInstruments.SourceModel.Envoys.FolderLoaderDefinition")]
public class FolderLoaderDefinitionServiceInitialization : ProjectServiceInitialization<FolderLoaderDefinitionService>
{
}
