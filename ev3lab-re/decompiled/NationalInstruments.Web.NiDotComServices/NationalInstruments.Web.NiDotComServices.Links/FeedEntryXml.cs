using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Links;

[EditorBrowsable(EditorBrowsableState.Never)]
[XmlRoot(ElementName = "entry", IsNullable = false)]
public class FeedEntryXml
{
	[XmlElement(ElementName = "title")]
	public string Title { get; set; }

	[XmlElement(ElementName = "link")]
	public FeedLinkXml Link { get; set; }

	[XmlElement(ElementName = "id")]
	public string Id { get; set; }

	[XmlElement(ElementName = "updated")]
	public DateTime Updated { get; set; }
}
