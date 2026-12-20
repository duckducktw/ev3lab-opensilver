using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Features;

[XmlRoot(ElementName = "Feature", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class FeatureXml
{
	[XmlElement("Name")]
	public string Name { get; set; }

	[XmlArray(ElementName = "Attributes")]
	[XmlArrayItem(ElementName = "Attribute")]
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "XML serialization")]
	public FeatureAttributeXml[] Attributes { get; set; }
}
