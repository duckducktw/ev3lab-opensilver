using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.ExternalFileSupport.Modeling;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ExternalFileSupport.Design;

[SmallImage("")]
[CreateNewLargeImage("")]
[UserCreatable(false)]
[DynamicFileTypeSupport(true)]
[FileExtension(".eft")]
[DefaultDocumentName("Untitled.eft")]
[Name(typeof(ExternalFileDocument))]
[RelativeImportance(0.5)]
[LargeImage("")]
[CreateNewSmallImage("")]
[ModelDefinitionType("NationalInstruments.ExternalFileSupport.Modeling.ExternalFileType")]
[Export(typeof(IDocumentType))]
public class ExternalFileDocumentType : DocumentType<ExternalFileDocument>
{
	[SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", Justification = "Intermittent CA failure - variable is used!", MessageId = "castedType")]
	public override DefinitionReference CreateProjectItemForFile(Project project, string fileName, string filePath)
	{
		EmbeddedProjectReference embeddedProjectReference = project.AddNewEmbeddedProjectReference("NationalInstruments.ExternalFileSupport.Modeling.ExternalFileType", new QualifiedName(fileName));
		ExternalFileType externalFileType = embeddedProjectReference.Definition as ExternalFileType;
		externalFileType.LastKnownGoodFullFilePath = filePath;
		externalFileType.RelativeFilePath = project.StorageManager.CreateRelativeStoragePath(filePath);
		return embeddedProjectReference;
	}

	public override DefinitionReference CreateProjectItemForStream(Project project, string fileName, string relativeFilePath, string fileExtension, Stream fileStream)
	{
		EmbeddedProjectReference embeddedProjectReference = project.AddNewEmbeddedProjectReference("NationalInstruments.ExternalFileSupport.Modeling.ExternalFileType", new QualifiedName(fileName));
		ExternalFileType externalFileType = embeddedProjectReference.Definition as ExternalFileType;
		if (!relativeFilePath.EndsWith(fileExtension, StringComparison.OrdinalIgnoreCase))
		{
			relativeFilePath += fileExtension;
		}
		externalFileType.RelativeFilePath = project.StorageManager.CreateRelativeStoragePath(relativeFilePath);
		externalFileType.TemporaryStorageStream = fileStream;
		return embeddedProjectReference;
	}
}
