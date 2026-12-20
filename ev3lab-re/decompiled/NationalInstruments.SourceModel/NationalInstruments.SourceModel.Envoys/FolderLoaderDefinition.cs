using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Envoys;

[Export(typeof(Definition))]
[ModelDefinitionType("NationalInstruments.SourceModel.Envoys.FolderLoaderDefinition")]
[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(FolderLoaderDefinition))]
[Export(typeof(LoaderDefinition))]
public class FolderLoaderDefinition : LoaderDefinition
{
	public const string FolderModelDefinitionTypeString = "NationalInstruments.SourceModel.Envoys.FolderLoaderDefinition";
}
