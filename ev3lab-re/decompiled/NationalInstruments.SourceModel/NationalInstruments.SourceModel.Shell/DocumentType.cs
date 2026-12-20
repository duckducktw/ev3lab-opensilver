using System.ComponentModel.Composition;
using System.IO;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Shell;

public class DocumentType<T> : IDocumentType where T : Document, new()
{
	[Import]
	public ICompositionHost Host { get; set; }

	public virtual string OverrideDefaultDocumentName => null;

	protected DocumentType()
	{
	}

	public Document CreateDocument()
	{
		return Host.CreateInstance<T>();
	}

	public virtual DefinitionReference CreateProjectItemForFile(Project project, string fileName, string filePath)
	{
		return null;
	}

	public virtual DefinitionReference CreateProjectItemForStream(Project project, string fileName, string relativeFilePath, string fileExtension, Stream fileStream)
	{
		return null;
	}
}
