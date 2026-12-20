using System.ComponentModel.Composition;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[Export(typeof(IXamlElementGenerator))]
[ExportMetadata("GeneratedType", typeof(StaticResourceModelElement))]
public class StaticResourceModelGenerator : IXamlElementGenerator
{
	public void GenerateXamlElement(XamlModelGenerator generator, XamlElement xamlElement, XamlGeneratingHints hints)
	{
		StaticResourceModelElement staticResourceModelElement = xamlElement as StaticResourceModelElement;
		generator.XmlWriter.WriteStartElement("StaticResource");
		generator.XmlWriter.WriteAttributeString("ResourceKey", staticResourceModelElement.ResourceKey);
		generator.XmlWriter.WriteEndElement();
	}
}
