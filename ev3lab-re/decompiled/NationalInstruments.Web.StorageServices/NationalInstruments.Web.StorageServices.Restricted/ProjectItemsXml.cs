using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace NationalInstruments.Web.StorageServices.Restricted;

[XmlRoot(ElementName = "ProjectItemCollection", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class ProjectItemsXml
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "XML serialization")]
	[XmlElement("ProjectItem")]
	public ProjectItemMetadataXml[] Items { get; set; }
}
