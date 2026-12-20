using System.ComponentModel;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Base;

[XmlRoot(ElementName = "link", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class StatusResourceLinkXml
{
	[XmlAttribute("href")]
	public string Href { get; set; }

	[XmlAttribute("title")]
	public string Title { get; set; }
}
