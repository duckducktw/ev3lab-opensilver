using System.ComponentModel;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Links;

[EditorBrowsable(EditorBrowsableState.Never)]
[XmlRoot(ElementName = "link", IsNullable = false)]
public class FeedLinkXml
{
	[XmlAttribute(AttributeName = "type")]
	public string ContentType { get; set; }

	[XmlAttribute(AttributeName = "href")]
	public string Href { get; set; }

	[XmlAttribute(AttributeName = "title")]
	public string Title { get; set; }
}
