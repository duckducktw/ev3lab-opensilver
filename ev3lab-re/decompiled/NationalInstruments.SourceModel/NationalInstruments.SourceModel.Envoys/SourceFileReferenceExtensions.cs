using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Envoys;

public static class SourceFileReferenceExtensions
{
	public static SourceFileReference AddNewSourceFileReference(this Project project, string modelDefinitionType, QualifiedName name)
	{
		return project.DefaultTarget.AddNewSourceFileReference(modelDefinitionType, name);
	}

	public static SourceFileReference AddNewSourceFileReference(this Envoy parent, string modelDefinitionType, QualifiedName name)
	{
		return parent.AddNewSourceFileReference(modelDefinitionType, name, persistent: true);
	}

	public static SourceFileReference AddNewSourceFileReference(this Envoy parent, string modelDefinitionType, QualifiedName name, bool persistent)
	{
		return parent.AddNewSourceFileReference(modelDefinitionType, string.Empty, name, persistent);
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static SourceFileReference AddNewSourceFileReference(this Envoy parent, string modelDefinitionType, string editorID, QualifiedName name)
	{
		return parent.AddNewSourceFileReference(modelDefinitionType, editorID, name, persistent: true);
	}

	public static SourceFileReference AddNewSourceFileReference(this Envoy parent, string modelDefinitionType, string editorID, QualifiedName name, bool persistent)
	{
		SourceFileReference sourceFileReference = null;
		sourceFileReference = parent.Project.Host.CreateInstance<SourceFileReference>();
		sourceFileReference.Persistent = persistent;
		sourceFileReference.DocumentTypeIdentifier = modelDefinitionType;
		try
		{
			parent.Children.Add(sourceFileReference);
			sourceFileReference.InitializeNew(modelDefinitionType, editorID, name);
			return sourceFileReference;
		}
		catch
		{
			if (parent.Children.Contains(sourceFileReference))
			{
				parent.Children.Remove(sourceFileReference);
			}
			throw;
		}
	}

	public static SourceFileReference AddSourceFileReference(this Project project, string storagePath)
	{
		SourceFileReference sourceFileReference = null;
		sourceFileReference = project.Host.CreateInstance<SourceFileReference>();
		try
		{
			project.DefaultTarget.Children.Add(sourceFileReference);
			sourceFileReference.InitializeToPath(storagePath, string.Empty, null);
			return sourceFileReference;
		}
		catch
		{
			if (project.DefaultTarget.Children.Contains(sourceFileReference))
			{
				project.DefaultTarget.Children.Remove(sourceFileReference);
			}
			throw;
		}
	}

	public static SourceFileReference AddSourceFileReference(this Project project, Stream stream)
	{
		return ((Envoy)project.DefaultTarget).AddSourceFileReference(stream, (QualifiedName)null);
	}

	public static SourceFileReference AddSourceFileReference(this Envoy parent, Stream stream)
	{
		return parent.AddSourceFileReference(stream, (QualifiedName)null);
	}

	public static SourceFileReference AddSourceFileReference(this Project project, Stream stream, QualifiedName name)
	{
		return project.DefaultTarget.AddSourceFileReference(stream, name);
	}

	public static SourceFileReference AddSourceFileReference(this Envoy parent, Stream stream, QualifiedName name)
	{
		SourceFileReference sourceFileReference = null;
		sourceFileReference = parent.Project.Host.CreateInstance<SourceFileReference>();
		try
		{
			parent.Children.Add(sourceFileReference);
			sourceFileReference.InitializeToStream(stream, name);
		}
		catch
		{
			if (parent.Children.Contains(sourceFileReference))
			{
				parent.Children.Remove(sourceFileReference);
			}
			throw;
		}
		if (sourceFileReference.LastLoadFailed)
		{
			parent.Children.Remove(sourceFileReference);
			System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(sourceFileReference.LastLoadException).Throw();
		}
		return sourceFileReference;
	}

	public static SourceFileReference AddNewSourceFileReference(this Envoy parent, Stream stream, QualifiedName name)
	{
		SourceFileReference sourceFileReference = parent.AddSourceFileReference(stream, name);
		if (sourceFileReference.ReferencedFileLoaded)
		{
			sourceFileReference.AddEnvoyKeywords();
			if (sourceFileReference.OverridingModelDefinitionType != null)
			{
				sourceFileReference.AddBindingKeywords(sourceFileReference.OverridingModelDefinitionType, immediate: false);
			}
			if (string.IsNullOrEmpty(sourceFileReference.OverridingModelDefinitionType))
			{
				_ = sourceFileReference.DocumentTypeIdentifier;
			}
			else
			{
				_ = sourceFileReference.OverridingModelDefinitionType;
			}
		}
		return sourceFileReference;
	}

	public static SourceFileReference AddSourceFileReference(this Project project, Stream stream, string storagePath)
	{
		return project.DefaultTarget.AddSourceFileReference(stream, storagePath);
	}

	public static SourceFileReference AddSourceFileReference(this Envoy parent, Stream stream, string storagePath)
	{
		return parent.AddSourceFileReference(stream, storagePath, persistent: true);
	}

	public static SourceFileReference AddSourceFileReference(this Envoy parent, Stream stream, string storagePath, bool persistent)
	{
		SourceFileReference sourceFileReference = null;
		sourceFileReference = parent.Project.Host.CreateInstance<SourceFileReference>();
		sourceFileReference.Persistent = persistent;
		try
		{
			parent.Children.Add(sourceFileReference);
			if (string.IsNullOrEmpty(storagePath))
			{
				sourceFileReference.InitializeToStream(stream, null);
			}
			else
			{
				sourceFileReference.InitializeToPath(storagePath, string.Empty, stream);
			}
		}
		catch
		{
			if (parent.Children.Contains(sourceFileReference))
			{
				parent.Children.Remove(sourceFileReference);
			}
			throw;
		}
		if (sourceFileReference.LastLoadFailed)
		{
			parent.Children.Remove(sourceFileReference);
			System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(sourceFileReference.LastLoadException).Throw();
		}
		return sourceFileReference;
	}

	public static void InitializeSourceFileReference(this SourceFileReference reference, Stream stream)
	{
		reference.InitializeToStream(stream, null);
		if (reference.LastLoadFailed)
		{
			throw reference.LastLoadException;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "It will only work on a project")]
	public static SourceFileReference FindProjectItem(this Project project, SourceFile sourceFile)
	{
		return (from child in project.GetDescendantsDepthFirst(null).OfType<SourceFileReference>()
			where child.ReferencedFileLoaded && child.ReferencedFile == sourceFile
			select child).FirstOrDefault();
	}
}
