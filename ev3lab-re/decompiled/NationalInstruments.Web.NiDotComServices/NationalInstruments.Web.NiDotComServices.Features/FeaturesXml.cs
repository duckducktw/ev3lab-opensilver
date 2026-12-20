using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace NationalInstruments.Web.NiDotComServices.Features;

[EditorBrowsable(EditorBrowsableState.Never)]
[XmlRoot(ElementName = "Features", IsNullable = false)]
public class FeaturesXml
{
	[XmlElement("Feature")]
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "XML serialization")]
	public FeatureXml[] Features { get; set; }
}
