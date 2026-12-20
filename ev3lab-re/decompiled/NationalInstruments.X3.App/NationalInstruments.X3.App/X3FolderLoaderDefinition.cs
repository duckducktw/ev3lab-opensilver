using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.App;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(X3FolderLoaderDefinition))]
[Export(typeof(LoaderDefinition))]
[Export(typeof(Definition))]
[ModelDefinitionType("NationalInstruments.X3.App.X3FolderLoaderDefinition")]
public class X3FolderLoaderDefinition : FolderLoaderDefinition
{
	public const string X3FolderModelDefinitionTypeString = "NationalInstruments.X3.App.X3FolderLoaderDefinition";
}
