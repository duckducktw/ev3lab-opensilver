using System.IO;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Shell;

public interface IDocumentType
{
	string OverrideDefaultDocumentName { get; }

	Document CreateDocument();

	DefinitionReference CreateProjectItemForFile(Project project, string fileName, string filePath);

	DefinitionReference CreateProjectItemForStream(Project project, string fileName, string relativeFilePath, string fileExtension, Stream fileStream);
}
