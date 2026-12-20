using System.ComponentModel;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Feedback;

[XmlRoot(ElementName = "Feedback", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class FeedbackXml
{
	[XmlElement("Category")]
	public string Category { get; set; }

	[XmlElement("Text")]
	public string Text { get; set; }
}
