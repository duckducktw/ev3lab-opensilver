using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.ExternalFileSupport.Modeling;

[Export(typeof(ExternalFileTypeGenerator))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class ExternalFileTypeGenerator : XmlModelGenerator
{
	public const string SchemaUri = "http://www.ni.com/ExternalFile.xsd";

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override void Generate(Element element, PropertyContext propertyContext)
	{
		if (element is ExternalFileType externalFileType)
		{
			XmlWriter.WriteStartElement("ExternalFile", "http://www.ni.com/ExternalFile.xsd");
			XmlWriter.WriteStartElement("RelativeStoragePath");
			XmlWriter.WriteString(externalFileType.RelativeFilePath);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteStartElement("StoragePath");
			XmlWriter.WriteString(externalFileType.LastKnownGoodFullFilePath);
			XmlWriter.WriteEndElement();
			XmlWriter.WriteEndElement();
		}
	}
}
