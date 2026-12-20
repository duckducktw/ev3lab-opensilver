using System.ComponentModel;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Endpoints;

[XmlRoot(ElementName = "service", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class ServiceXml
{
	[XmlAttribute("name")]
	public string Name { get; set; }

	[XmlAttribute("version")]
	public string Version { get; set; }

	[XmlAttribute("enabled")]
	public bool Enabled { get; set; }

	[XmlAttribute("base")]
	public string Base { get; set; }
}
