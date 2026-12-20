using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Links;

[EditorBrowsable(EditorBrowsableState.Never)]
[XmlRoot(ElementName = "feed", IsNullable = false, Namespace = "http://www.w3.org/2005/Atom")]
public class FeedXml
{
	[XmlElement(ElementName = "title")]
	public string Title { get; set; }

	[XmlElement(ElementName = "id")]
	public string Id { get; set; }

	[XmlElement(ElementName = "updated")]
	public DateTime Updated { get; set; }

	[XmlElement(ElementName = "author")]
	public FeedAuthorXml Author { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "XML serialization")]
	[XmlElement("entry")]
	public FeedEntryXml[] Entries { get; set; }
}
