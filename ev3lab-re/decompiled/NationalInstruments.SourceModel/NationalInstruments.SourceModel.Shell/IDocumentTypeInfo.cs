using System.ComponentModel;

namespace NationalInstruments.SourceModel.Shell;

public interface IDocumentTypeInfo
{
	string Name { get; }

	[DefaultValue(0.1)]
	double RelativeImportance { get; }

	[DefaultValue("")]
	string FileExtension { get; }

	[DefaultValue(false)]
	bool DynamicFileTypeSupport { get; }

	string ModelDefinitionType { get; }

	[DefaultValue("")]
	string SmallImage { get; }

	[DefaultValue("")]
	string LargeImage { get; }

	[DefaultValue("")]
	string CreateNewSmallImage { get; }

	[DefaultValue("")]
	string CreateNewLargeImage { get; }

	[DefaultValue(true)]
	bool UserCreatable { get; }

	string DefaultDocumentName { get; }
}
