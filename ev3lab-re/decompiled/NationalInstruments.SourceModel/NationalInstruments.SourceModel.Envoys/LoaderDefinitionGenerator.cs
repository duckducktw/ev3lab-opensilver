using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.SourceModel.Envoys;

[Export(typeof(LoaderDefinitionGenerator))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class LoaderDefinitionGenerator : XmlModelGenerator
{
	public const string SchemaUri = "http://www.ni.com/LoaderDefinition.xsd";

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override void Generate(Element element, PropertyContext propertyContext)
	{
		if (element is LoaderDefinition loaderDefinition)
		{
			FolderLoaderDefinition folderLoaderDefinition = element as FolderLoaderDefinition;
			string text = null;
			text = ((folderLoaderDefinition == null) ? "AssemblyLoaderDefinition" : "FolderLoaderDefinition");
			XmlWriter.WriteStartElement("LoaderDefinition", "http://www.ni.com/LoaderDefinition.xsd");
			XmlWriter.WriteStartElement("Type");
			XmlWriter.WriteString(text);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Name");
			XmlWriter.WriteString(loaderDefinition.Name.ToString());
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("Location");
			XmlWriter.WriteString(loaderDefinition.Location);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteEndElement();
		}
	}
}
