using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace NationalInstruments.Web.StorageServices.Restricted;

[XmlRoot(ElementName = "ProjectMetadataCollection", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class ProjectsXml
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "XML serialization")]
	[XmlElement("ProjectMetadata")]
	public ProjectMetadataXml[] Data { get; set; }
}
