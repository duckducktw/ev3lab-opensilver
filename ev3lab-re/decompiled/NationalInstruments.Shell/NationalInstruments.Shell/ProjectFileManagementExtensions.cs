using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public static class ProjectFileManagementExtensions
{
	public static DefinitionReference AddExternalFile(this Project project, string filePath)
	{
		DefinitionReference definitionReference = null;
		IDocumentManager exportedValue = project.Host.GetExportedValue<IDocumentManager>();
		DocumentManager documentManager = exportedValue as DocumentManager;
		bool flag = false;
		foreach (Lazy<IDocumentType, IDocumentTypeInfo> orderedDocumentType in documentManager.OrderedDocumentTypes)
		{
			if (orderedDocumentType.Metadata.DynamicFileTypeSupport)
			{
				definitionReference = orderedDocumentType.Value.CreateProjectItemForFile(project, Path.GetFileName(filePath), filePath);
				if (definitionReference != null)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			throw new InvalidOperationException("Trying to load a file that isn't supported.");
		}
		return definitionReference;
	}

	public static DefinitionReference AddExternalFileAsCopy(this Project project, string relativeFilePath, string fileExtension, Stream fileContent)
	{
		DefinitionReference definitionReference = null;
		IDocumentManager exportedValue = project.Host.GetExportedValue<IDocumentManager>();
		DocumentManager documentManager = exportedValue as DocumentManager;
		bool flag = false;
		foreach (Lazy<IDocumentType, IDocumentTypeInfo> orderedDocumentType in documentManager.OrderedDocumentTypes)
		{
			if (orderedDocumentType.Metadata.DynamicFileTypeSupport)
			{
				fileContent.Position = 0L;
				definitionReference = orderedDocumentType.Value.CreateProjectItemForStream(project, Path.GetFileName(relativeFilePath), relativeFilePath, fileExtension, fileContent);
				if (definitionReference != null)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			throw new InvalidOperationException("Trying to load a file that isn't supported.");
		}
		return definitionReference;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "we don't want this to crash us")]
	public static DefinitionReference AddFile(this Project project, FileStreamInfo info)
	{
		DefinitionReference definitionReference = null;
		try
		{
			return project.AddSourceFileReference(info.FileStream, info.StorageName);
		}
		catch (Exception)
		{
			return project.AddExternalFile(info.StorageName);
		}
	}
}
