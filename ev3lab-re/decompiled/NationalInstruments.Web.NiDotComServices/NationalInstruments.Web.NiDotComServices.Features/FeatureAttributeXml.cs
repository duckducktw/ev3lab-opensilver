using System.ComponentModel;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Features;

[EditorBrowsable(EditorBrowsableState.Never)]
[XmlRoot(ElementName = "Attribute", IsNullable = false)]
public class FeatureAttributeXml
{
	[XmlAttribute("name")]
	public string Name { get; set; }

	[XmlText]
	public string Value { get; set; }
}
