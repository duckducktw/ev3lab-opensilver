using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Endpoints;

[XmlRoot(ElementName = "services", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class ServicesXml
{
	[XmlAttribute("description")]
	public string Description { get; set; }

	[XmlElement("service")]
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "XML serialization")]
	public ServiceXml[] Services { get; set; }
}
