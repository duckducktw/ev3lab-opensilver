using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Envoys;

public static class EmbeddedProjectReferenceExtensions
{
	public static EmbeddedProjectReference AddNewEmbeddedProjectReference(this Project project, string modelDefinitionType, QualifiedName name)
	{
		return project.DefaultTarget.AddNewEmbeddedProjectReference(modelDefinitionType, name);
	}

	public static EmbeddedProjectReference AddNewEmbeddedProjectReference(this Envoy parent, string modelDefinitionType, QualifiedName name)
	{
		return parent.AddNewEmbeddedProjectReference(modelDefinitionType, string.Empty, name);
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static EmbeddedProjectReference AddNewEmbeddedProjectReference(this Envoy parent, string modelDefinitionType, string editorID, QualifiedName name)
	{
		return AddNewEmbeddedProjectReference(parent.Project, parent, modelDefinitionType, editorID, name);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unscoped", Justification = "TODO")]
	public static EmbeddedProjectReference AddNewUnscopedEmbeddedProjectReference(this Project project, string modelDefinitionType, QualifiedName name)
	{
		return AddNewEmbeddedProjectReference(project, project, modelDefinitionType, string.Empty, name);
	}

	private static EmbeddedProjectReference AddNewEmbeddedProjectReference(Project project, Element parent, string modelDefinitionType, string editorID, QualifiedName name)
	{
		EmbeddedProjectReference embeddedProjectReference = project.Host.CreateInstance<EmbeddedProjectReference>();
		embeddedProjectReference.DocumentTypeIdentifier = modelDefinitionType;
		parent.Children.Add(embeddedProjectReference);
		embeddedProjectReference.InitializeNew(modelDefinitionType, editorID, name);
		return embeddedProjectReference;
	}
}
