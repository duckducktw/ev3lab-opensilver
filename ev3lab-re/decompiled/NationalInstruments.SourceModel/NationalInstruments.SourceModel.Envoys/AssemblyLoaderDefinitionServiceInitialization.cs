namespace NationalInstruments.SourceModel.Envoys;

[BindsToModelDefinitionType("NationalInstruments.SourceModel.Envoys.AssemblyLoaderDefinition")]
[ExportProjectServiceFactory("NationalInstruments.SourceModel.Envoys.ILoaderDefinitionService")]
public class AssemblyLoaderDefinitionServiceInitialization : ProjectServiceInitialization<AssemblyLoaderDefinitionService>
{
}
