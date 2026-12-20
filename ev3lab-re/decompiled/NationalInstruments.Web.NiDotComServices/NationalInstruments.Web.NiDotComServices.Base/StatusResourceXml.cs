using System.ComponentModel;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Base;

[XmlRoot(ElementName = "resource", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class StatusResourceXml
{
	[XmlElement("Id")]
	public string Id { get; set; }

	[XmlElement("Link")]
	public StatusResourceLinkXml Link { get; set; }
}
