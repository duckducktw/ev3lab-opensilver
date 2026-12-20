using System.ComponentModel;

namespace NationalInstruments.SourceModel.Modeling;

public interface IModelGeneratorExportInfo
{
	[DefaultValue("")]
	string SchemaName { get; }
}
