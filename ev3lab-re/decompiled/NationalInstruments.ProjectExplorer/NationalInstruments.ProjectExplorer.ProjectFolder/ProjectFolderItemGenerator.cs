using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.ProjectExplorer.ProjectFolder;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(ProjectFolderItemGenerator))]
public class ProjectFolderItemGenerator : XmlModelGenerator
{
	public const string SchemaUri = "http://www.ni.com/ProjectFolder.xsd";

	internal const string ProjectFolderElementStr = "ProjectFolder";

	internal const string QualifiedNameElementStr = "QualifiedName";

	internal const string ContainerTypeElementStr = "ContainerType";

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override void Generate(Element element, PropertyContext propertyContext)
	{
		ProjectFolderData projectFolderData = element as ProjectFolderData;
		XmlWriter.WriteStartElement("ProjectFolder", "http://www.ni.com/ProjectFolder.xsd");
		XmlWriter.WriteAttributeString("QualifiedName", projectFolderData.Name.ToString());
		XmlWriter.WriteAttributeString("ContainerType", projectFolderData.FolderType.ToString());
		XmlWriter.WriteEndElement();
	}
}
