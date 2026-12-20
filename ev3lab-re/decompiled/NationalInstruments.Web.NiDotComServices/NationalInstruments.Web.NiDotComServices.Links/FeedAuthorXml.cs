using System.ComponentModel;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Links;

[XmlRoot(ElementName = "author", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class FeedAuthorXml
{
	[XmlElement(ElementName = "name")]
	public string Name { get; set; }
}
